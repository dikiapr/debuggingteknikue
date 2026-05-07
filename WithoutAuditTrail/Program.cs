using WithoutAuditTrail.Services;

// ============================================================
// PROJECT: TANPA AUDIT TRAIL
// Masalah:
//   - Tidak ada log request/response
//   - Tidak tahu siapa mengubah data, kapan, dan apa yang diubah
//   - Jika ada bug atau data rusak, tidak ada jejak untuk ditelusuri
//   - Debugging harus dilakukan dengan menebak-nebak
// ============================================================

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Without Audit Trail API", Version = "v1" });
});

builder.Services.AddSingleton<ProductService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthorization();
app.MapControllers();

app.Run();
