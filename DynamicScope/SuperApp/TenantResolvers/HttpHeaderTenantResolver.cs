using SuperApp.Constants;

namespace SuperApp.TenantResolvers;

public class HttpHeaderTenantResolver(IHttpContextAccessor httpContextAccessor) : ITenantResolver
{
    public Tenant ResolveTenant(IServiceProvider sp)
    {
        var hc = httpContextAccessor.HttpContext;
        if (hc == null) throw new InvalidOperationException("No HttpContext available to resolve tenant.");

        if (hc.Request.Headers.TryGetValue("X-Tenant", out var val)
            && Enum.TryParse<Tenant>(val.ToString(), ignoreCase: true, out var t))
            return t;

        // fallback
        return Tenant.Slayz;
    }
}
