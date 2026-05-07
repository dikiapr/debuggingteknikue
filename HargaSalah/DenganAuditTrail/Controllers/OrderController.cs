using Microsoft.AspNetCore.Mvc;
using DenganAuditTrail.Models;

namespace DenganAuditTrail.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    // =====================================================================
    // DENGAN AUDIT TRAIL
    //
    // Setiap langkah kalkulasi dicatat lengkap.
    // Ketika total salah, kita langsung bisa lihat di langkah mana bugnya.
    // =====================================================================

    private readonly ILogger<OrderController> _logger;

    public OrderController(ILogger<OrderController> logger)
    {
        _logger = logger;
    }

    [HttpPost]
    public IActionResult HitungTotal([FromBody] OrderRequest request)
    {
        var log = new KalkulasiLog { Input = request };

        _logger.LogInformation("=== MULAI KALKULASI ORDER ===");
        _logger.LogInformation("Input: {JumlahItem} item, Diskon: {Diskon}%, Pajak: {Pajak}%",
            request.Items.Count, request.Diskon, request.Pajak);

        // ------------------------------------------------------------------
        // LANGKAH 1: Hitung Subtotal
        // ------------------------------------------------------------------
        decimal subtotal = request.Items.Sum(i => i.Harga * i.Qty);

        log.Langkah.Add(new KalkulasiStep
        {
            Langkah     = "1. Hitung Subtotal",
            Keterangan  = string.Join(", ", request.Items.Select(i =>
                              $"{i.Qty}x {i.Nama} @ Rp{i.Harga:N0}")),
            NilaiInput  = 0,
            NilaiOutput = subtotal,
        });

        _logger.LogInformation("[Langkah 1] Subtotal = Rp {Subtotal:N0}", subtotal);

        // ------------------------------------------------------------------
        // LANGKAH 2: Terapkan Diskon
        // ------------------------------------------------------------------
        decimal potonganDiskon  = subtotal * request.Diskon / 100;
        decimal setelahDiskon   = subtotal - potonganDiskon;

        log.Langkah.Add(new KalkulasiStep
        {
            Langkah     = "2. Terapkan Diskon",
            Keterangan  = $"Diskon {request.Diskon}% = Rp{potonganDiskon:N0}",
            NilaiInput  = subtotal,
            NilaiOutput = setelahDiskon,
        });

        _logger.LogInformation("[Langkah 2] Diskon {Diskon}% = -Rp{Potongan:N0} → Rp{Sesudah:N0}",
            request.Diskon, potonganDiskon, setelahDiskon);

        // ------------------------------------------------------------------
        // LANGKAH 3: Tambahkan Pajak  ← BUG ADA DI SINI
        // ------------------------------------------------------------------

        // Periksa: apakah nilai pajak mencurigakan?
        string? peringatan = null;
        if (request.Pajak > 1)
        {
            // Audit trail mendeteksi nilai yang tidak wajar dan memberi peringatan!
            peringatan = $"PERINGATAN: Pajak = {request.Pajak}. " +
                         $"Apakah maksudnya {request.Pajak}% (seharusnya dikirim {request.Pajak / 100})? " +
                         $"Nilai pajak > 1 sangat tidak wajar untuk sebuah persentase.";

            _logger.LogWarning("[Langkah 3] {Peringatan}", peringatan);
            log.AdaBug = true;
        }

        // *** BUG: Pajak tidak dibagi 100, jadi 11 dianggap 1100% bukan 11% ***
        decimal tambahPajak = setelahDiskon * request.Pajak;
        decimal totalAkhir  = setelahDiskon + tambahPajak;

        // Nilai yang BENAR seharusnya:
        decimal pajakBenar       = setelahDiskon * (request.Pajak / 100);
        decimal totalSeharusnya  = setelahDiskon + pajakBenar;

        log.Langkah.Add(new KalkulasiStep
        {
            Langkah     = "3. Tambahkan Pajak",
            Keterangan  = $"Pajak x{request.Pajak} (BUG!) = +Rp{tambahPajak:N0} | Seharusnya: {request.Pajak}% = +Rp{pajakBenar:N0}",
            NilaiInput  = setelahDiskon,
            NilaiOutput = totalAkhir,
            Peringatan  = peringatan,
        });

        _logger.LogError("[Langkah 3] Pajak x{Pajak} (BUG) = +Rp{Tambah:N0} → Total: Rp{Total:N0}",
            request.Pajak, tambahPajak, totalAkhir);
        _logger.LogInformation("[Langkah 3] Seharusnya: Pajak {Pajak}% = +Rp{Benar:N0} → Total: Rp{Seharusnya:N0}",
            request.Pajak, pajakBenar, totalSeharusnya);

        log.TotalAkhir = totalAkhir;

        _logger.LogInformation("=== SELESAI | Total (SALAH): Rp{Total:N0} | Seharusnya: Rp{Benar:N0} ===",
            totalAkhir, totalSeharusnya);

        // Response lengkap dengan seluruh jejak kalkulasi
        return Ok(new
        {
            totalAkhir       = totalAkhir,        // hasil yang keluar (SALAH)
            totalSeharusnya  = totalSeharusnya,    // hasil yang benar
            selisih          = totalAkhir - totalSeharusnya,
            auditTrail       = log,                // jejak setiap langkah kalkulasi
            kesimpulan       = log.AdaBug
                ? $"BUG DITEMUKAN di Langkah 3: Pajak {request.Pajak} dipakai langsung " +
                  $"tanpa dibagi 100. Harusnya {request.Pajak}/100 = {request.Pajak/100}."
                : "Kalkulasi normal."
        });
    }

    // Endpoint bonus: simulasi REQUEST YANG BENAR untuk perbandingan
    [HttpPost("benar")]
    public IActionResult HitungTotalBenar([FromBody] OrderRequest request)
    {
        _logger.LogInformation("=== KALKULASI BENAR (pajak sudah dibagi 100) ===");

        decimal subtotal      = request.Items.Sum(i => i.Harga * i.Qty);
        decimal setelahDiskon = subtotal - (subtotal * request.Diskon / 100);
        decimal totalAkhir    = setelahDiskon + (setelahDiskon * request.Pajak / 100); // BENAR

        _logger.LogInformation("Subtotal: Rp{S:N0} | Setelah Diskon: Rp{D:N0} | Total: Rp{T:N0}",
            subtotal, setelahDiskon, totalAkhir);

        return Ok(new { totalAkhir });
    }
}
