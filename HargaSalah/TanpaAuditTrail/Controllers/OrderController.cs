using Microsoft.AspNetCore.Mvc;
using TanpaAuditTrail.Models;

namespace TanpaAuditTrail.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    // =====================================================================
    // MASALAH: Total harga selalu salah, tapi kita tidak tahu KENAPA.
    // Tidak ada jejak kalkulasi — developer hanya bisa menebak-nebak.
    // =====================================================================

    [HttpPost]
    public IActionResult HitungTotal([FromBody] OrderRequest request)
    {
        // Langkah 1: hitung subtotal
        decimal subtotal = request.Items.Sum(i => i.Harga * i.Qty);

        // Langkah 2: terapkan diskon
        decimal setelahDiskon = subtotal - (subtotal * request.Diskon / 100);

        // Langkah 3: tambahkan pajak
        // *** BUG ADA DI SINI ***
        // Pajak seharusnya dibagi 100 terlebih dahulu (11% = 0.11)
        // Tapi kode ini langsung mengalikan dengan nilai mentah (11),
        // sehingga pajak dihitung 1100% bukan 11%!
        decimal totalAkhir = setelahDiskon + (setelahDiskon * request.Pajak);
        //                                                    ^^^^^^^^^^^^
        //  Ketika request.Pajak = 11, ini berarti: setelahDiskon * 11
        //  Seharusnya: setelahDiskon * (request.Pajak / 100)

        return Ok(new
        {
            totalAkhir = totalAkhir
            // Hasil yang dikembalikan SALAH, tapi kita tidak tahu di mana bugnya
            // karena tidak ada catatan langkah-langkah kalkulasi
        });
    }
}
