namespace CloudPBX.API.Middleware;

/// <summary>
/// Extracts tenant context from JWT claims and adds to HttpContext.
/// </summary>
public class TenantMiddleware
{
    private readonly RequestDelegate _next;

    public TenantMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        var tenantIdClaim = context.User?.FindFirst("tenantId")?.Value;
        if (Guid.TryParse(tenantIdClaim, out var tenantId))
            context.Items["TenantId"] = tenantId;

        var resellerIdClaim = context.User?.FindFirst("resellerId")?.Value;
        if (Guid.TryParse(resellerIdClaim, out var resellerId))
            context.Items["ResellerId"] = resellerId;

        await _next(context);
    }
}
