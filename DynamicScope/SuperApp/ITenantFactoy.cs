namespace SuperApp;

public interface ITenantFactory
{
}

public interface IDeviceVersionService : ITenantFactory
{
    string GetDeviceVersion();
}

internal class DeviceVersionServiceSlayz : IDeviceVersionService
{
    public string GetDeviceVersion() => "Slayz Device v3.8";
}

internal class DeviceVersionServiceMergen : IDeviceVersionService
{
    public string GetDeviceVersion() => "Mergen Device v1.1";
}

internal class DeviceVersionServiceTfCapital : IDeviceVersionService
{
    public string GetDeviceVersion() => "TF-Capital Device v1.3";
}