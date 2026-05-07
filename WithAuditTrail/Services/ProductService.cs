namespace WithAuditTrail.Services;

using System.Text.Json;
using WithAuditTrail.Models;

// DENGAN Audit Trail:
// Setiap operasi mencatat: nilai sebelum, nilai sesudah, siapa, kapan.
// Debugging jadi sangat mudah — kita bisa trace persis apa yang terjadi.
public class ProductService
{
    private static readonly List<Product> _products = new()
    {
        new Product { Id = 1, Name = "Laptop",   Price = 15_000_000, Stock = 10 },
        new Product { Id = 2, Name = "Mouse",    Price = 250_000,    Stock = 50 },
        new Product { Id = 3, Name = "Keyboard", Price = 450_000,    Stock = 30 },
    };

    private readonly IAuditService _audit;
    private readonly ILogger<ProductService> _logger;

    public ProductService(IAuditService audit, ILogger<ProductService> logger)
    {
        _audit  = audit;
        _logger = logger;
    }

    public List<Product> GetAll()
    {
        _logger.LogInformation("Fetching all products — total in memory: {Count}", _products.Count);
        return _products;
    }

    public Product? GetById(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);

        if (product is null)
            _logger.LogWarning("Product ID {Id} not found", id);

        return product;
    }

    public Product Create(Product product, string? userId, string? ip)
    {
        product.Id = _products.Any() ? _products.Max(p => p.Id) + 1 : 1;
        _products.Add(product);

        // Catat jejak: produk baru apa yang dibuat, oleh siapa
        _audit.Log(new AuditLog
        {
            Action      = "CREATE",
            EntityName  = "Product",
            EntityId    = product.Id.ToString(),
            NewValues   = JsonSerializer.Serialize(product),
            HttpMethod  = "POST",
            Endpoint    = "/api/products",
            StatusCode  = 201,
            UserId      = userId,
            IpAddress   = ip,
        });

        return product;
    }

    public bool Update(int id, Product updated, string? userId, string? ip)
    {
        var product = GetById(id);
        if (product is null) return false;

        // Simpan snapshot nilai SEBELUM diubah — ini kunci audit trail
        var oldValues = JsonSerializer.Serialize(product);

        product.Name  = updated.Name;
        product.Price = updated.Price;
        product.Stock = updated.Stock;

        // Catat jejak: apa yang berubah (before vs after)
        _audit.Log(new AuditLog
        {
            Action      = "UPDATE",
            EntityName  = "Product",
            EntityId    = id.ToString(),
            OldValues   = oldValues,                          // <-- sebelum diubah
            NewValues   = JsonSerializer.Serialize(product),  // <-- sesudah diubah
            HttpMethod  = "PUT",
            Endpoint    = $"/api/products/{id}",
            StatusCode  = 204,
            UserId      = userId,
            IpAddress   = ip,
        });

        return true;
    }

    public bool Delete(int id, string? userId, string? ip)
    {
        var product = GetById(id);
        if (product is null) return false;

        // Simpan data SEBELUM dihapus — sehingga bisa diinvestigasi nanti
        var snapshot = JsonSerializer.Serialize(product);
        _products.Remove(product);

        // Catat jejak: produk mana yang dihapus, oleh siapa
        _audit.Log(new AuditLog
        {
            Action      = "DELETE",
            EntityName  = "Product",
            EntityId    = id.ToString(),
            OldValues   = snapshot,   // data yang dihapus tersimpan di sini
            HttpMethod  = "DELETE",
            Endpoint    = $"/api/products/{id}",
            StatusCode  = 204,
            UserId      = userId,
            IpAddress   = ip,
        });

        return true;
    }
}
