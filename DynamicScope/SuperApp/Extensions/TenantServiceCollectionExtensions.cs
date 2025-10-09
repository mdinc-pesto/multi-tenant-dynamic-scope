using Microsoft.Extensions.DependencyInjection.Extensions;
using SuperApp.Constants;
using SuperApp.TenantResolvers;

namespace SuperApp.Extensions;

//public static class TenantServiceCollectionExtensions
//{
//    public static TenantServiceBuilder<TService> AddTenantScoped<TService>(this IServiceCollection services)
//        where TService : class, ITenantFactory
//    {
//        ArgumentNullException.ThrowIfNull(services);

//        var builder = new TenantServiceBuilder<TService>(services);

//        // Single, small factory that resolves the implementation for the current tenant.
//        services.AddScoped(sp =>
//        {
//            var tenant = GetTenantValue(sp); // demo resolver — replace later with real resolver

//            if (!builder.TryGetImplementation(tenant, out var implType) || implType == null)
//            {
//                implType = builder.DefaultImplementation
//                           ?? throw new InvalidOperationException($"process_not_supported_for_this_tenant.");
//            }

//            // Resolve if registered; otherwise create with ActivatorUtilities so ctor DI works.
//            var instance = sp.GetService(implType) ?? ActivatorUtilities.CreateInstance(sp, implType);
//            return (TService)instance!;
//        });

//        return builder;
//    }

//    // Demo tenant resolver for examples. Use IHttpContextAccessor, AsyncLocal, header, claim, etc. in real apps.
//    private static Tenant GetTenantValue(IServiceProvider sp)
//    {
//        var configuration = sp.GetRequiredService<IConfiguration>();

//        string? tenantvalue = configuration["Tenant"];

//        return tenantvalue switch
//        {
//            TenantConstants.Slayz => Tenant.Slayz,
//            TenantConstants.Mergen => Tenant.Mergen,
//            TenantConstants.TfCapital => Tenant.TfCapital,
//            _ => Tenant.Slayz
//        };
//    }
//}

public static class TenantServiceCollectionExtensions
{
    public static TenantServiceBuilder<TService> AddTenantScoped<TService>(this IServiceCollection services)
        where TService : class, ITenantFactory
    {
        ArgumentNullException.ThrowIfNull(services);

        var builder = new TenantServiceBuilder<TService>(services);

        // register the factory for TService which will dispatch to concrete per-tenant factory
        services.AddScoped(sp =>
        {
            // once builder used, seal it to prevent accidental changes at runtime
            builder.Seal();

            var tenantResolver = sp.GetRequiredService<ITenantResolver>();
            var tenant = tenantResolver.ResolveTenant(sp);

            if (!builder.TryGetFactory(tenant, out var factory) || factory == null)
            {
                throw new InvalidOperationException($"No implementation registered for tenant {tenant} and no default provided for {typeof(TService).Name}.");
            }

            return factory(sp);
        });

        return builder;
    }

    public static void ValidateTenantMappings<TService>(this IServiceProvider sp) 
        where TService : class, ITenantFactory
    {
    }
}