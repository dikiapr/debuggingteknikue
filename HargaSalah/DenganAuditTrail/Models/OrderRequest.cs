namespace DenganAuditTrail.Models;

public class OrderRequest
{
    public List<ItemOrder> Items { get; set; } = new();
    public decimal Diskon { get; set; }  // dalam persen, contoh: 5  = 5%
    public decimal Pajak  { get; set; }  // dalam persen, contoh: 11 = 11%
}

public class ItemOrder
{
    public string  Nama  { get; set; } = string.Empty;
    public decimal Harga { get; set; }
    public int     Qty   { get; set; }
}
