namespace TanpaAuditTrail.Services;

using TanpaAuditTrail.Models;
using TanpaAuditTrail.Repositories;

// ============================================================
// TANPA AUDIT TRAIL
//
// Ketika user komplain: "uang saya terpotong tapi tidak ada
// transaksi tercatat" — kita tidak punya cara untuk tahu
// apa yang sebenarnya terjadi. Tidak ada jejak sama sekali.
// ============================================================
public class PaymentProcessor
{
    private readonly AccountRepository     _accountRepo;
    private readonly TransactionRepository _transactionRepo;

    public PaymentProcessor(AccountRepository accountRepo, TransactionRepository transactionRepo)
    {
        _accountRepo     = accountRepo;
        _transactionRepo = transactionRepo;
    }

    public async Task<PaymentResult> ProcessPaymentAsync(PaymentRequest request)
    {
        var account = await _accountRepo.GetAsync(request.AccountId);

        if (account is null)
            return PaymentResult.Failed("Akun tidak ditemukan");

        if (account.Balance < request.Amount)
            return PaymentResult.Failed("Saldo tidak cukup");

        account.Balance -= request.Amount;
        await _accountRepo.UpdateAsync(account);

        var transaction = new Transaction
        {
            AccountId = account.Id,
            Amount    = request.Amount,
            Timestamp = DateTime.UtcNow
        };

        await _transactionRepo.SaveAsync(transaction);

        // Jika ada bug di sini (misal SaveAsync gagal setelah balance sudah terpotong),
        // kita tidak punya BUKTI APAPUN untuk investigasi.
        // Kita tidak tahu: kapan tepatnya gagal, state akun sebelumnya berapa,
        // request dari siapa, dan langkah mana yang berhasil/gagal.

        return PaymentResult.Success(transaction.Id);
    }
}
