namespace WithAuditTrail.Models;

// Model ini menyimpan setiap jejak perubahan yang terjadi di sistem.
// Inilah inti dari teknik "Keep an Audit Trail".
public class AuditLog
{
    public int    Id          { get; set; }
    public string Action      { get; set; } = string.Empty;  // CREATE | UPDATE | DELETE | READ
    public string EntityName  { get; set; } = string.Empty;  // Nama entitas, mis. "Product"
    public string EntityId    { get; set; } = string.Empty;  // ID entitas yang terpengaruh
    public string? OldValues  { get; set; }                  // JSON data sebelum diubah
    public string? NewValues  { get; set; }                  // JSON data sesudah diubah
    public string HttpMethod  { get; set; } = string.Empty;  // GET | POST | PUT | DELETE
    public string Endpoint    { get; set; } = string.Empty;  // URL endpoint yang dipanggil
    public int    StatusCode  { get; set; }                  // HTTP status code response
    public string? UserId     { get; set; }                  // Siapa yang melakukan aksi
    public string? IpAddress  { get; set; }                  // Dari IP mana request berasal
    public DateTime Timestamp { get; set; } = DateTime.UtcNow; // Kapan terjadi
    public long   DurationMs  { get; set; }                  // Berapa lama proses berlangsung
    public string? ErrorMessage { get; set; }                // Pesan error jika ada
}
