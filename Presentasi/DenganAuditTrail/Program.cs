// ================================================================
//  DENGAN AUDIT TRAIL
//  Bug yang sama — tapi sekarang setiap langkah dicatat,
//  sehingga kita langsung tahu di mana masalahnya.
// ================================================================

var app = WebApplication.Create(args);

app.MapPost("/hitung", (OrderRequest req) =>
{
    var jejak = new List<string>(); // <-- AUDIT TRAIL: catatan langkah kalkulasi

    // Langkah 1
    decimal subtotal = req.Harga * req.Qty;
    jejak.Add($"[1] Subtotal     : {req.Qty} x Rp{req.Harga:N0} = Rp{subtotal:N0}");

    // Langkah 2
    decimal potongan    = subtotal * req.Diskon / 100;
    decimal stlhDiskon  = subtotal - potongan;
    jejak.Add($"[2] Diskon {req.Diskon,2}%   : -Rp{potongan:N0} → Rp{stlhDiskon:N0}");

    // Langkah 3  << BUG ADA DI SINI, dan audit trail langsung memperlihatkannya
    decimal tambahPajak = stlhDiskon * req.Pajak;           // BUG: harusnya / 100
    decimal total       = stlhDiskon + tambahPajak;
    jejak.Add($"[3] Pajak x{req.Pajak}    : +Rp{tambahPajak:N0} → Rp{total:N0}  " +
              $"<< ANEH! Pajak {req.Pajak} terlalu besar, harusnya {req.Pajak}/100 = {req.Pajak/100}");

    // Hasil yang benar untuk perbandingan
    decimal totalBenar = stlhDiskon + (stlhDiskon * req.Pajak / 100);
    jejak.Add($"[FIX] Seharusnya : Rp{totalBenar:N0}");

    return new { total, jejak };
});

app.Run();

record OrderRequest(decimal Harga, int Qty, decimal Diskon, decimal Pajak);

// ----------------------------------------------------------------
// Coba kirim:  POST /hitung
// Body:        { "harga": 100000, "qty": 3, "diskon": 10, "pajak": 11 }
//
// Response akan menyertakan jejak kalkulasi:
// {
//   "total": 3240000,
//   "jejak": [
//     "[1] Subtotal      : 3 x Rp100.000 = Rp300.000",
//     "[2] Diskon 10%    : -Rp30.000 → Rp270.000",
//     "[3] Pajak x11     : +Rp2.970.000 → Rp3.240.000  << ANEH! harusnya 11/100 = 0.11",
//     "[FIX] Seharusnya  : Rp299.700"
//   ]
// }
//
// Bug langsung terlihat di baris [3]: Pajak x11 menghasilkan +Rp2.970.000
// padahal seharusnya hanya +Rp29.700. Masalahnya jelas: lupa dibagi 100!
// ----------------------------------------------------------------
