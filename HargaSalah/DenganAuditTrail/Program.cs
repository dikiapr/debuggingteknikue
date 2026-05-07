// ============================================================
// DENGAN AUDIT TRAIL
//
// Skenario bug yang sama: "Total harga order selalu salah"
//
// Coba kirim request ini ke POST /api/order:
// {
//   "items": [{ "nama": "Laptop", "harga": 10000000, "qty": 2 }],
//   "diskon": 5,
//   "pajak": 11
// }
//
// Hasil yang benar  : Rp 21.090.000
// Hasil yang keluar : Rp 228.570.000  <- SALAH
//
// TAPI SEKARANG: response langsung menyertakan audit trail yang
// menunjukkan PERSIS di langkah mana bug terjadi dan kenapa!
// ============================================================

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
    c.SwaggerDoc("v1", new() { Title = "Dengan Audit Trail - Harga Salah", Version = "v1" }));

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();
