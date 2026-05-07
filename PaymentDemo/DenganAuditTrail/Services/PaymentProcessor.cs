namespace DenganAuditTrail.Services;

using System.Text.Json;
using DenganAuditTrail.Models;
using DenganAuditTrail.Repositories;

// ============================================================
// DENGAN AUDIT TRAIL
//
// Setiap langkah dicatat: state sebelum, state sesudah,
// alasan penolakan, dan CorrelationId sebagai pengikat.
//
// Ketika user komplain "uang saya hilang tapi tidak ada
// transaksi" — kita tinggal cari CorrelationId dan langsung
// tahu persis apa yang terjadi di setiap langkah.
// ============================================================
public class PaymentProcessor
{
    private readonly AccountRepository     _accountRepo;
    private readonly TransactionRepository _transactionRepo;
    private readonly IAuditLogger          _auditLogger;
    private readonly ILogger<PaymentProcessor> _logger;

    public PaymentProcessor(
        AccountRepository accountRepo,
        TransactionRepository transactionRepo,
        IAuditLogger auditLogger,
        ILogger<PaymentProcessor> logger)
    {
        _accountRepo     = accountRepo;
        _transactionRepo = transactionRepo;
        _auditLogger     = auditLogger;
        _logger          = logger;
    }

    public async Task<PaymentResult> ProcessPaymentAsync(PaymentRequest request)
    {
        // CorrelationId = ID unik yang mengikat SEMUA log dalam satu request ini.
        // Jika ada masalah, cukup cari CorrelationId ini untuk melihat seluruh riwayatnya.
        var correlationId = Guid.NewGuid();

        using var scope = _logger.BeginScope(new Dictionary<string, object>
        {
            ["CorrelationId"] = correlationId,
            ["AccountId"]     = request.AccountId,
            ["Amount"]        = request.Amount
        });

        _logger.LogInformation("Memulai pemrosesan pembayaran Rp{Amount:N0} untuk akun {AccountId}",
            request.Amount, request.AccountId);

        // LANGKAH 1: Catat percobaan pembayaran — SEBELUM ada perubahan apapun
        await _auditLogger.LogAsync(new AuditEntry
        {
            CorrelationId = correlationId,
            Action        = "PaymentAttempt",
            EntityType    = "Account",
            EntityId      = request.AccountId.ToString(),
            Payload       = JsonSerializer.Serialize(new { request.AccountId, request.Amount }),
        });

        // LANGKAH 2: Ambil data akun
        var account = await _accountRepo.GetAsync(request.AccountId);

        if (account is null)
        {
            _logger.LogWarning("Akun {AccountId} tidak ditemukan", request.AccountId);

            await _auditLogger.LogAsync(new AuditEntry
            {
                CorrelationId = correlationId,
                Action        = "PaymentRejected",
                EntityType    = "Account",
                EntityId      = request.AccountId.ToString(),
                Reason        = "AccountNotFound",
            });

            return PaymentResult.Failed("Akun tidak ditemukan", correlationId);
        }

        var balanceSebelum = account.Balance;
        _logger.LogInformation("Saldo saat ini: Rp{Balance:N0}", balanceSebelum);

        // LANGKAH 3: Cek saldo cukup atau tidak
        if (account.Balance < request.Amount)
        {
            _logger.LogWarning("Saldo tidak cukup. Saldo: Rp{Balance:N0}, Diminta: Rp{Amount:N0}",
                account.Balance, request.Amount);

            await _auditLogger.LogAsync(new AuditEntry
            {
                CorrelationId = correlationId,
                Action        = "PaymentRejected",
                EntityType    = "Account",
                EntityId      = account.Id.ToString(),
                Reason        = "SaldoTidakCukup",
                Payload       = JsonSerializer.Serialize(new
                {
                    SaldoSaatIni = account.Balance,
                    JumlahDiminta = request.Amount,
                    Kekurangan = request.Amount - account.Balance
                }),
            });

            return PaymentResult.Failed("Saldo tidak cukup", correlationId);
        }

        // LANGKAH 4: Potong saldo — catat before & after
        account.Balance -= request.Amount;
        await _accountRepo.UpdateAsync(account);

        await _auditLogger.LogAsync(new AuditEntry
        {
            CorrelationId = correlationId,
            Action        = "BalanceUpdated",
            EntityType    = "Account",
            EntityId      = account.Id.ToString(),
            Payload       = JsonSerializer.Serialize(new
            {
                BalanceSebelum = balanceSebelum,          // state SEBELUM
                BalanceSesudah = account.Balance,          // state SESUDAH
                Dipotong       = request.Amount
            }),
        });

        _logger.LogInformation("Saldo dipotong: Rp{Sebelum:N0} → Rp{Sesudah:N0}",
            balanceSebelum, account.Balance);

        // LANGKAH 5: Simpan transaksi
        var transaction = new Transaction
        {
            CorrelationId = correlationId,
            AccountId     = account.Id,
            Amount        = request.Amount,
            Timestamp     = DateTime.UtcNow
        };

        await _transactionRepo.SaveAsync(transaction);

        await _auditLogger.LogAsync(new AuditEntry
        {
            CorrelationId = correlationId,
            Action        = "TransactionSaved",
            EntityType    = "Transaction",
            EntityId      = transaction.Id.ToString(),
            Payload       = JsonSerializer.Serialize(new
            {
                transaction.Id,
                transaction.AccountId,
                transaction.Amount,
                transaction.Timestamp
            }),
        });

        _logger.LogInformation("Pembayaran berhasil. TransactionId: {TxId}", transaction.Id);

        return PaymentResult.Success(transaction.Id, correlationId);
    }
}
