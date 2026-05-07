using Microsoft.AspNetCore.Mvc;
using DenganAuditTrail.Services;

namespace DenganAuditTrail.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuditController : ControllerBase
{
    private readonly IAuditLogger _auditLogger;

    public AuditController(IAuditLogger auditLogger)
    {
        _auditLogger = auditLogger;
    }

    /// <summary>Lihat semua audit log</summary>
    [HttpGet]
    public IActionResult GetAll() => Ok(_auditLogger.GetAll());

    /// <summary>
    /// Investigasi satu request dari awal sampai akhir menggunakan CorrelationId.
    /// Ini menjawab: "Apa yang terjadi pada transaksi ini step by step?"
    /// </summary>
    [HttpGet("{correlationId}")]
    public IActionResult GetByCorrelationId(Guid correlationId) =>
        Ok(_auditLogger.GetByCorrelationId(correlationId));
}
