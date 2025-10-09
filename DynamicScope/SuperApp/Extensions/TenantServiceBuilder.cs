using Microsoft.Extensions.DependencyInjection.Extensions;
using SuperApp.Constants;
using System.Collections.Concurrent;

namespace SuperApp.Extensions;

//public sealed class TenantServiceBuilder<TService>(IServiceCollection services)
//    where TService : class, ITenantFactory
//{
//    private readonly ConcurrentDictionary<Tenant, Type> _map = [];

//    /// <summary>The default implementation type (if any).</summary>
//    internal Type? DefaultImplementation { get; private set; }

//    /// <summary>Map a tenant key to a concrete implementation (compile-time safe).</summary>
//    public TenantServiceBuilder<TService> Map<TImpl>(Tenant tenant)
//        where TImpl : class, TService
//    {
//        var implType = typeof(TImpl);

//        // Register the concrete implementation (so DI can satisfy ctor dependencies).
//        services.AddScoped<TImpl>();

//        _map[tenant] = implType;
//        return this;
//    }

//    /// <summary>Set the default implementation (fallback).</summary>
//    public TenantServiceBuilder<TService> Default<TImpl>()
//        where TImpl : class, TService
//    {
//        var implType = typeof(TImpl);
//        services.AddScoped<TImpl>();
//        DefaultImplementation = implType;
//        return this;
//    }

//    /// <summary>Attempt to get the mapped implementation type for a tenant.</summary>
//    internal bool TryGetImplementation(Tenant tenant, out Type? implType) =>
//        _map.TryGetValue(tenant, out implType);
//}

// Builder + registry that stores compiled factories
public sealed class TenantServiceBuilder<TService>(IServiceCollection services) 
    where TService : class, ITenantFactory
{
    private readonly ConcurrentDictionary<Tenant, Func<IServiceProvider, TService>> _factories = [];
    private readonly ConcurrentDictionary<Tenant, Type> _map = [];
    private Type? _defaultImpl;    
    private bool _sealed;

    // Map with compile-time safety. Registers the implementation type (so its ctor deps get resolved).
    public TenantServiceBuilder<TService> Map<TImpl>(Tenant tenant, ServiceLifetime lifetime = ServiceLifetime.Scoped)
        where TImpl : class, TService
    {
        ThrowIfSealed();
        var implType = typeof(TImpl);

        // Register concrete with requested lifetime; prefer TryAdd to avoid multiple registrations clobbering others.
        switch (lifetime)
        {
            case ServiceLifetime.Singleton:
                services.TryAddSingleton(implType);
                break;
            case ServiceLifetime.Scoped:
                services.TryAddScoped(implType);
                break;
            case ServiceLifetime.Transient:
                services.TryAddTransient(implType);
                break;
        }

        if (!_map.TryAdd(tenant, implType))
            throw new InvalidOperationException($"Tenant {tenant} already mapped for service {typeof(TService).Name}.");

        // create and cache a lightweight factory delegate that resolves the instance using service provider
        _factories[tenant] = sp => (TService)(sp.GetService(implType) ?? ActivatorUtilities.CreateInstance(sp, implType));

        return this;
    }

    public TenantServiceBuilder<TService> Default<TImpl>(ServiceLifetime lifetime = ServiceLifetime.Scoped)
        where TImpl : class, TService
    {
        ThrowIfSealed();
        var implType = typeof(TImpl);
        switch (lifetime)
        {
            case ServiceLifetime.Singleton:
                services.TryAddSingleton(implType);
                break;
            case ServiceLifetime.Scoped:
                services.TryAddScoped(implType);
                break;
            case ServiceLifetime.Transient:
                services.TryAddTransient(implType);
                break;
        }

        _defaultImpl = implType;
        _factories[default] = sp => (TService)(sp.GetService(implType) ?? ActivatorUtilities.CreateInstance(sp, implType));
        return this;
    }

    // internal helpers used by extension registration
    internal bool TryGetFactory(Tenant tenant, out Func<IServiceProvider, TService>? factory)
    {
        if (_factories.TryGetValue(tenant, out var f))
        {
            factory = f;
            return true;
        }

        // fallback to default factory
        if (_defaultImpl != null && _factories.TryGetValue(default, out var df))
        {
            factory = df;
            return true;
        }

        factory = null;
        return false;
    }

    internal IEnumerable<Tenant> RegisteredTenants() => _map.Keys;

    private void ThrowIfSealed()
    {
        if (_sealed) throw new InvalidOperationException("Builder sealed after AddTenantScoped invoked. Map/Default must be called during configuration.");
    }

    internal void Seal() => _sealed = true;
}