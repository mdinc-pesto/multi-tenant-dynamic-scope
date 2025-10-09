using SuperApp.Constants;

namespace SuperApp.TenantResolvers;

public class DefaultConfigurationTenantResolver(IConfiguration configuration) : ITenantResolver
{
    public Tenant ResolveTenant(IServiceProvider sp)
    {
        string? tenantvalue = configuration["Tenant"];

        return Enum.TryParse<Tenant>(tenantvalue, ignoreCase: true, out var t) ? t : Tenant.Slayz;
    }
}
