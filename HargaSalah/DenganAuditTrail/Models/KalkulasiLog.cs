namespace DenganAuditTrail.Models;

// Setiap langkah kalkulasi dicatat sebagai KalkulasiStep.
// Inilah inti "Keep an Audit Trail" — jejak setiap langkah proses.
public class KalkulasiStep
{
    public string  Langkah     { get; set; } = string.Empty;  // nama langkah
    public string  Keterangan  { get; set; } = string.Empty;  // penjelasan
    public decimal NilaiInput  { get; set; }                  // nilai sebelum langkah ini
    public decimal NilaiOutput { get; set; }                  // nilai sesudah langkah ini
    public string? Peringatan  { get; set; }                  // jika ada yang mencurigakan
}

public class KalkulasiLog
{
    public DateTime Waktu    { get; set; } = DateTime.Now;
    public OrderRequest Input { get; set; } = null!;
    public List<KalkulasiStep> Langkah { get; set; } = new();
    public decimal TotalAkhir { get; set; }
    public bool    AdaBug     { get; set; }
}
