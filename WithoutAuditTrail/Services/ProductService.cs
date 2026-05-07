namespace WithoutAuditTrail.Services;

using WithoutAuditTrail.Models;

// TANPA Audit Trail:
// Tidak ada pencatatan siapa yang mengubah data, kapan, dan apa yang diubah.
// Ketika ada bug atau data tidak konsisten, kita tidak tahu apa yang terjadi.

public class ProductService
{
    private static readonly List<Product> _products = new()
    {
        new Product { Id = 1, Name = "Laptop",  Price = 15_000_000, Stock = 10 },
        new Product { Id = 2, Name = "Mouse",   Price = 250_000,    Stock = 50 },
        new Product { Id = 3, Name = "Keyboard", Price = 450_000,   Stock = 30 },
    };

    public List<Product> GetAll() => _products;

    public Product? GetById(int id) => _products.FirstOrDefault(p => p.Id == id);

    public Product Create(Product product)
    {
        product.Id = _products.Any() ? _products.Max(p => p.Id) + 1 : 1;
        _products.Add(product);
        return product;
        // Tidak ada catatan: siapa yang membuat, kapan, data apa yang ditambahkan
    }

    public bool Update(int id, Product updated)
    {
        var product = GetById(id);
        if (product == null) return false;

        // Tidak ada catatan nilai sebelum diubah (old values)
        product.Name  = updated.Name;
        product.Price = updated.Price;
        product.Stock = updated.Stock;
        return true;
        // Jika ada bug di sini, kita tidak bisa trace apa yang terjadi
    }

    public bool Delete(int id)
    {
        var product = GetById(id);
        if (product == null) return false;

        _products.Remove(product);
        return true;
        // Data hilang tanpa jejak — tidak ada catatan data apa yang dihapus
    }
}
