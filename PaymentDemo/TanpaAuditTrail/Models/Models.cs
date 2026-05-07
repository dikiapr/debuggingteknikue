namespace TanpaAuditTrail.Models;

public class Account
{
    public Guid   Id      { get; set; } = Guid.NewGuid();
    public string Nama    { get; set; } = string.Empty;
    public decimal Balance { get; set; }
}

public class PaymentRequest
{
    public Guid    AccountId { get; set; }
    public decimal Amount    { get; set; }
}

public class PaymentResult
{
    public bool   IsSuccess     { get; set; }
    public string Message       { get; set; } = string.Empty;
    public Guid?  TransactionId { get; set; }

    public static PaymentResult Success(Guid id)   => new() { IsSuccess = true,  Message = "Pembayaran berhasil", TransactionId = id };
    public static PaymentResult Failed(string msg) => new() { IsSuccess = false, Message = msg };
}

public class Transaction
{
    public Guid     Id        { get; set; } = Guid.NewGuid();
    public Guid     AccountId { get; set; }
    public decimal  Amount    { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
