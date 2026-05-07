using WithAuditTrail.Middleware;
using WithAuditTrail.Services;

// ============================================================
// PROJECT: DENGAN AUDIT TRAIL
// Keuntungan:
//   - Setiap request HTTP dicatat (method, path, status, durasi)
//   - Setiap perubahan data dicatat (before & after values)
//   - Catat siapa melakukan apa, kapan, dari mana
//   - Ada endpoint /api/audit untuk investigasi riwayat
//   - Debugging sangat mudah karena semua jejak tersimpan
// ============================================================

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title       = "With Audit Trail API",
        Version     = "v1",
        Description = "Demo teknik debugging: Keep an Audit Trail",
    });
});

// Daftarkan AuditService sebagai Singleton agar log tersimpan sepanjang aplikasi berjalan
builder.Services.AddSingleton<IAuditService, AuditService>();
builder.Services.AddSingleton<ProductService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// Pasang AuditMiddleware untuk mencatat setiap HTTP request
app.UseMiddleware<AuditMiddleware>();

app.UseAuthorization();
app.MapControllers();

app.Run();
