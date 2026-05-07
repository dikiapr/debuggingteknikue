using Microsoft.AspNetCore.Mvc;
using WithoutAuditTrail.Models;
using WithoutAuditTrail.Services;

namespace WithoutAuditTrail.Controllers;

// TANPA Audit Trail:
// Controller tidak mencatat request masuk, siapa yang memanggil,
// atau apa hasilnya. Debugging sangat sulit karena tidak ada jejak.

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ProductService _service;

    public ProductsController(ProductService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        // Tidak ada log — kita tidak tahu kapan endpoint ini dipanggil
        return Ok(_service.GetAll());
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var product = _service.GetById(id);
        if (product == null)
            return NotFound(); // Tidak ada log warning ketika data tidak ditemukan

        return Ok(product);
    }

    [HttpPost]
    public IActionResult Create(Product product)
    {
        // Tidak ada validasi log, tidak ada catatan siapa yang membuat
        var created = _service.Create(product);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Product product)
    {
        // Tidak ada catatan nilai sebelum dan sesudah perubahan
        if (!_service.Update(id, product))
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        // Tidak ada catatan data yang dihapus — data hilang tanpa jejak
        if (!_service.Delete(id))
            return NotFound();

        return NoContent();
    }
}
