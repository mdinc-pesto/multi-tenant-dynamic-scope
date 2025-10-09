using Microsoft.Extensions.DependencyInjection.Extensions;
using SuperApp;
using SuperApp.Constants;
using SuperApp.Extensions;
using SuperApp.TenantResolvers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

#region Tenant Resolver
//Configuration Tenant Resolver
//builder.Services.TryAddSingleton<ITenantResolver, DefaultConfigurationTenantResolver>();

//HTTP Header Tenant Resolver
builder.Services.TryAddSingleton<ITenantResolver, HttpHeaderTenantResolver>();
builder.Services.TryAddSingleton<IHttpContextAccessor, HttpContextAccessor>();
#endregion

// Service Injection
builder.Services
    .AddTenantScoped<IDeviceVersionService>()
    .Map<DeviceVersionServiceSlayz>(Tenant.Slayz)
    //.Map<DeviceVersionServiceMergen>(Tenant.Mergen)
    .Map<DeviceVersionServiceTfCapital>(Tenant.TfCapital);
    //.Default<DeviceVersionServiceSlayz>();

#region Test Senaryo
//builder.Services
//    .AddTenantScoped<IDeviceVersionService>()
//    .Map<DeviceVersionServiceSlayz>(Tenant.Slayz)
//    .Map<DeviceVersionServiceTfCapital>(Tenant.TfCapital);

//builder.Services
//    .AddTenantScoped<IDeviceVersionService>()
//    .Map<DeviceVersionServiceTfCapital>(Tenant.TfCapital)
//    .Default<DeviceVersionServiceSlayz>();

//builder.Services
//    .AddTenantScoped<IDeviceVersionService>()
//    .Default<DeviceVersionServiceSlayz>();

//builder.Services
//    .AddTenantScoped<IDeviceVersionService>()
//    .Map<DeviceVersionServiceSlayz>(Tenant.Slayz, ServiceLifetime.Singleton)
//    .Map<DeviceVersionServiceMergen>(Tenant.Mergen, ServiceLifetime.Scoped)
//    .Map<DeviceVersionServiceTfCapital>(Tenant.TfCapital, ServiceLifetime.Transient)
//    .Default<DeviceVersionServiceSlayz>();
#endregion

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
