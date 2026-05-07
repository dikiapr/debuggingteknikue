using Microsoft.AspNetCore.Mvc;
using WithAuditTrail.Models;
using WithAuditTrail.Services;

namespace WithAuditTrail.Controllers;

// DENGAN Audit Trail:
// Setiap aksi dicatat lengkap — siapa, dari mana, kapan, data apa.
// Debugging jauh lebih mudah karena ada jejak yang bisa ditelusuri.
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ProductService _service;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(ProductService service, ILogger<ProductsController> logger)
    {
        _service = service;
        _logger  = logger;
    }

    // Helper: ambil user ID dan IP dari konteks request
    private string? UserId => User.Identity?.Name ?? "anonymous";
    private string? ClientIp => HttpContext.Connection.RemoteIpAddress?.ToString();

    [HttpGet]
    public IActionResult GetAll()
    {
        _logger.LogInformation("GetAll called by {User} from {Ip}", UserId, ClientIp);
        var products = _service.GetAll();
        _logger.LogInformation("GetAll returned {Count} products", products.Count);
        return Ok(products);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        _logger.LogInformation("GetById({Id}) called by {User}", id, UserId);

        var product = _service.GetById(id);
        if (product is null)
        {
            _logger.LogWarning("GetById({Id}) -> 404 Not Found", id);
            return NotFound(new { message = $"Product with ID {id} not found." });
        }

        return Ok(product);
    }

    [HttpPost]
    public IActionResult Create([FromBody] Product product)
    {
        _logger.LogInformation("Create called | Name: {Name} | Price: {Price} | by {User}",
            product.Name, product.Price, UserId);

        var created = _service.Create(product, UserId, ClientIp);

        _logger.LogInformation("Product created successfully with ID {Id}", created.Id);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, new
        {
            data      = created,
            createdBy = UserId,
            createdAt = DateTime.UtcNow,
        });
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] Product product)
    {
        _logger.LogInformation("Update({Id}) called by {User} | NewName: {Name}", id, UserId, product.Name);

        var success = _service.Update(id, product, UserId, ClientIp);
        if (!success)
        {
            _logger.LogWarning("Update({Id}) -> 404 Not Found", id);
            return NotFound(new { message = $"Product with ID {id} not found." });
        }

        _logger.LogInformation("Product ID {Id} updated successfully", id);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        _logger.LogInformation("Delete({Id}) called by {User}", id, UserId);

        var success = _service.Delete(id, UserId, ClientIp);
        if (!success)
        {
            _logger.LogWarning("Delete({Id}) -> 404 Not Found", id);
            return NotFound(new { message = $"Product with ID {id} not found." });
        }

        _logger.LogInformation("Product ID {Id} deleted successfully", id);
        return NoContent();
    }
}
