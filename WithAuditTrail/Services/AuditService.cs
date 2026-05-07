namespace WithAuditTrail.Services;

using WithAuditTrail.Models;

// AuditService adalah pusat pencatatan jejak di seluruh aplikasi.
// Semua aksi CRUD dan request HTTP dicatat di sini.
public class AuditService : IAuditService
{
    private static readonly List<AuditLog> _logs = new();
    private static int _nextId = 1;
    private readonly ILogger<AuditService> _logger;

    public AuditService(ILogger<AuditService> logger)
    {
        _logger = logger;
    }

    public void Log(AuditLog entry)
    {
        entry.Id        = _nextId++;
        entry.Timestamp = DateTime.UtcNow;
        _logs.Add(entry);

        // Tampilkan ringkasan di console log terstruktur
        _logger.LogInformation(
            "[AUDIT] {Action} {EntityName}#{EntityId} | {Method} {Endpoint} | Status: {Status} | {Duration}ms | User: {User} | IP: {Ip}",
            entry.Action, entry.EntityName, entry.EntityId,
            entry.HttpMethod, entry.Endpoint,
            entry.StatusCode, entry.DurationMs,
            entry.UserId ?? "anonymous", entry.IpAddress ?? "-"
        );

        // Catat perubahan data jika ada (sangat berguna saat debugging)
        if (entry.OldValues is not null)
            _logger.LogDebug("[AUDIT] Before: {OldValues}", entry.OldValues);

        if (entry.NewValues is not null)
            _logger.LogDebug("[AUDIT] After:  {NewValues}", entry.NewValues);

        // Catat error jika ada
        if (entry.ErrorMessage is not null)
            _logger.LogError("[AUDIT] ERROR on {Action} {EntityName}#{EntityId}: {Error}",
                entry.Action, entry.EntityName, entry.EntityId, entry.ErrorMessage);
    }

    public List<AuditLog> GetAll() =>
        _logs.OrderByDescending(l => l.Timestamp).ToList();

    public List<AuditLog> GetByEntity(string entityName, string entityId) =>
        _logs.Where(l => l.EntityName.Equals(entityName, StringComparison.OrdinalIgnoreCase)
                      && l.EntityId   == entityId)
             .OrderByDescending(l => l.Timestamp)
             .ToList();

    public List<AuditLog> GetByAction(string action) =>
        _logs.Where(l => l.Action.Equals(action, StringComparison.OrdinalIgnoreCase))
             .OrderByDescending(l => l.Timestamp)
             .ToList();
}
