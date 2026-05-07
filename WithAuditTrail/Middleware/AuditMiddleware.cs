namespace WithAuditTrail.Middleware;

using System.Diagnostics;
using WithAuditTrail.Models;
using WithAuditTrail.Services;

// Middleware ini mencatat SETIAP request HTTP yang masuk:
// method, path, status code, durasi, IP, dan error jika ada.
// Ini adalah lapisan pertama audit trail — pada level HTTP.
public class AuditMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<AuditMiddleware> _logger;

    public AuditMiddleware(RequestDelegate next, ILogger<AuditMiddleware> logger)
    {
        _next   = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, IAuditService auditService)
    {
        var sw        = Stopwatch.StartNew();
        var requestId = Guid.NewGuid().ToString("N")[..8].ToUpper();
        var method    = context.Request.Method;
        var path      = context.Request.Path;
        var ip        = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var userId    = context.User.Identity?.Name ?? "anonymous";

        _logger.LogInformation(
            ">> [REQ-{RequestId}] {Method} {Path} | IP: {Ip} | User: {User}",
            requestId, method, path, ip, userId);

        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            sw.Stop();
            _logger.LogError(ex,
                "<< [REQ-{RequestId}] {Method} {Path} | EXCEPTION after {Duration}ms | {Message}",
                requestId, method, path, sw.ElapsedMilliseconds, ex.Message);

            // Catat request yang gagal ke audit log
            auditService.Log(new AuditLog
            {
                Action       = "HTTP_ERROR",
                EntityName   = "Request",
                EntityId     = requestId,
                HttpMethod   = method,
                Endpoint     = path,
                StatusCode   = 500,
                UserId       = userId,
                IpAddress    = ip,
                DurationMs   = sw.ElapsedMilliseconds,
                ErrorMessage = ex.Message,
            });

            throw;
        }
        finally
        {
            sw.Stop();
            _logger.LogInformation(
                "<< [REQ-{RequestId}] {Method} {Path} | Status: {Status} | {Duration}ms",
                requestId, method, path, context.Response.StatusCode, sw.ElapsedMilliseconds);
        }
    }
}
