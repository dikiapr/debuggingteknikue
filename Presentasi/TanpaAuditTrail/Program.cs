// ================================================================
//  TANPA AUDIT TRAIL
//  Bug: total harga selalu salah — tapi kita tidak tahu kenapa
// ================================================================

var app = WebApplication.Create(args);

app.MapPost("/hitung", (OrderRequest req) =>
{
    decimal subtotal     = req.Harga * req.Qty;
    decimal setelahDiskon = subtotal - (subtotal * req.Diskon / 100);
    decimal total         = setelahDiskon + (setelahDiskon * req.Pajak); // << BUG

    // Hanya mengembalikan hasil akhir.
    // Ketika total salah, tidak ada jejak untuk ditelusuri.
    return new { total };
});

app.Run();

record OrderRequest(decimal Harga, int Qty, decimal Diskon, decimal Pajak);

// ----------------------------------------------------------------
// Coba kirim:  POST /hitung
// Body:        { "harga": 100000, "qty": 3, "diskon": 10, "pajak": 11 }
//
// Hasil keluar   : Rp 3.240.000   <- SALAH
// Hasil seharusnya: Rp   299.700   <- BENAR
//
// Kita tidak tahu di mana bug-nya karena tidak ada jejak!
// ----------------------------------------------------------------
