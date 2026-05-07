using Microsoft.AspNetCore.Mvc;
using DenganAuditTrail.Models;
using DenganAuditTrail.Repositories;
using DenganAuditTrail.Services;

namespace DenganAuditTrail.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentController : ControllerBase
{
    private readonly PaymentProcessor      _processor;
    private readonly AccountRepository     _accountRepo;
    private readonly TransactionRepository _transactionRepo;

    public PaymentController(PaymentProcessor processor, AccountRepository accountRepo, TransactionRepository transactionRepo)
    {
        _processor       = processor;
        _accountRepo     = accountRepo;
        _transactionRepo = transactionRepo;
    }

    /// <summary>Proses pembayaran</summary>
    [HttpPost]
    public async Task<IActionResult> Bayar([FromBody] PaymentRequest request)
    {
        var result = await _processor.ProcessPaymentAsync(request);

        // CorrelationId dikembalikan ke client — mereka bisa pakai ini untuk investigasi
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    /// <summary>Lihat semua akun (untuk keperluan demo)</summary>
    [HttpGet("akun")]
    public IActionResult GetAkun() => Ok(_accountRepo.GetAll());

    /// <summary>Lihat semua transaksi</summary>
    [HttpGet("transaksi")]
    public IActionResult GetTransaksi() => Ok(_transactionRepo.GetAll());
}
