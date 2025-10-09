using SuperApp.Constants;

namespace SuperApp.TenantResolvers;

public interface ITenantResolver
{
    Tenant ResolveTenant(IServiceProvider sp);
}
