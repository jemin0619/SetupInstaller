namespace SetupInstaller.Domain.Entities;

public class NetworkSession
{
    public string SessionName { get; set; } = string.Empty;
    public string IPv4Address { get; set; } = string.Empty;
    public string MacAddress { get; set; } = string.Empty;
}
