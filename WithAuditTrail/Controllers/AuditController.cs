using Microsoft.AspNetCore.Mvc;
using WithAuditTrail.Services;

namespace WithAuditTrail.Controllers;

// Endpoint khusus untuk membaca seluruh audit log.
// Dengan ini, kita bisa menjawab pertanyaan:
//   - "Siapa yang menghapus produk ini?"
//   - "Kapan terakhir kali produk ini diubah?"
//   - "Apa nilai sebelum dan sesudah perubahan?"
[ApiController]
[Route("api/[controller]")]
public class AuditController : ControllerBase
{
    private readonly IAuditService _auditService;

    public AuditController(IAuditService auditService)
    {
        _auditService = auditService;
    }

    /// <summary>Tampilkan semua audit log</summary>
    [HttpGet]
    public IActionResult GetAll() => Ok(_auditService.GetAll());

    /// <summary>
    /// Tampilkan audit log untuk entitas tertentu.
    /// Contoh: GET /api/audit/Product/1 -> semua riwayat perubahan produk ID 1
    /// </summary>
    [HttpGet("{entityName}/{entityId}")]
    public IActionResult GetByEntity(string entityName, string entityId) =>
        Ok(_auditService.GetByEntity(entityName, entityId));

    /// <summary>
    /// Filter audit log berdasarkan jenis aksi.
    /// Contoh: GET /api/audit/action/DELETE -> semua data yang pernah dihapus
    /// </summary>
    [HttpGet("action/{action}")]
    public IActionResult GetByAction(string action) =>
        Ok(_auditService.GetByAction(action));
}
