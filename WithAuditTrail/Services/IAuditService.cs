namespace WithAuditTrail.Services;

using WithAuditTrail.Models;

public interface IAuditService
{
    void Log(AuditLog entry);
    List<AuditLog> GetAll();
    List<AuditLog> GetByEntity(string entityName, string entityId);
    List<AuditLog> GetByAction(string action);
}
