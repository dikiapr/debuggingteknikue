namespace DenganAuditTrail.Models;

public class Account
{
    public Guid    Id      { get; set; } = Guid.NewGuid();
    public string  Nama    { get; set; } = string.Empty;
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
    public Guid?  CorrelationId { get; set; }

    public static PaymentResult Success(Guid txId, Guid corrId) =>
        new() { IsSuccess = true,  Message = "Pembayaran berhasil", TransactionId = txId, CorrelationId = corrId };
    public static PaymentResult Failed(string msg, Guid corrId) =>
        new() { IsSuccess = false, Message = msg, CorrelationId = corrId };
}

public class Transaction
{
    public Guid     Id            { get; set; } = Guid.NewGuid();
    public Guid     CorrelationId { get; set; }
    public Guid     AccountId     { get; set; }
    public decimal  Amount        { get; set; }
    public DateTime Timestamp     { get; set; } = DateTime.UtcNow;
}

// Model inti dari teknik Keep an Audit Trail
public class AuditEntry
{
    public int      Id            { get; set; }
    public Guid     CorrelationId { get; set; }  // pengikat semua langkah dalam 1 request
    public string   Action        { get; set; } = string.Empty;  // apa yang terjadi
    public string?  EntityType    { get; set; }  // objek apa yang terlibat
    public string?  EntityId      { get; set; }  // ID objek tersebut
    public string?  Payload       { get; set; }  // data detail (JSON)
    public string?  Reason        { get; set; }  // alasan jika ada penolakan/error
    public DateTime Timestamp     { get; set; } = DateTime.UtcNow;
}
