// ============================================================
// TANPA AUDIT TRAIL
//
// Skenario bug: "Total harga order selalu salah"
//
// Coba kirim request ini ke POST /api/order:
// {
//   "items": [{ "nama": "Laptop", "harga": 10000000, "qty": 2 }],
//   "diskon": 5,
//   "pajak": 11
// }
//
// Hasil yang benar  : Rp 21.090.000
// Hasil yang keluar : Rp 228.570.000  <- SALAH, tapi kita tidak tahu kenapa!
// ============================================================

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
    c.SwaggerDoc("v1", new() { Title = "Tanpa Audit Trail - Harga Salah", Version = "v1" }));

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();
