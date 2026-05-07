namespace DenganAuditTrail.Services;

using DenganAuditTrail.Models;

public interface IAuditLogger
{
    Task LogAsync(AuditEntry entry);
    List<AuditEntry> GetAll();
    List<AuditEntry> GetByCorrelationId(Guid correlationId);
}

public class AuditLogger : IAuditLogger
{
    private static readonly List<AuditEntry> _logs = new();
    private static int _nextId = 1;
    private readonly ILogger<AuditLogger> _logger;

    public AuditLogger(ILogger<AuditLogger> logger)
    {
        _logger = logger;
    }

    public Task LogAsync(AuditEntry entry)
    {
        entry.Id        = _nextId++;
        entry.Timestamp = DateTime.UtcNow;
        _logs.Add(entry);

        // Tampilkan di console dengan format yang mudah dibaca
        _logger.LogInformation(
            "[AUDIT | {CorrId}] {Action} | Entity: {Type}#{Id} | {Payload}",
            entry.CorrelationId.ToString()[..8],
            entry.Action,
            entry.EntityType ?? "-",
            entry.EntityId   ?? "-",
            entry.Payload    ?? entry.Reason ?? ""
        );

        return Task.CompletedTask;
    }

    public List<AuditEntry> GetAll() =>
        _logs.OrderByDescending(l => l.Timestamp).ToList();

    public List<AuditEntry> GetByCorrelationId(Guid correlationId) =>
        _logs.Where(l => l.CorrelationId == correlationId)
             .OrderBy(l => l.Timestamp)
             .ToList();
}
