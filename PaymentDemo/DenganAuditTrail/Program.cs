using DenganAuditTrail.Repositories;
using DenganAuditTrail.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
    c.SwaggerDoc("v1", new() { Title = "Payment API — Dengan Audit Trail", Version = "v1" }));

builder.Services.AddSingleton<AccountRepository>();
builder.Services.AddSingleton<TransactionRepository>();
builder.Services.AddSingleton<IAuditLogger, AuditLogger>();
builder.Services.AddScoped<PaymentProcessor>();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();
