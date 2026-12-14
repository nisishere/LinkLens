namespace LinkLens.Features;

public class UrlFeatures
{
    public int Length { get; set; }
    public int SubdomainCount { get; set; }
    public bool HostIsIpAddress { get; set; }
    public bool HasAtSymbol { get; set; }
    public bool HasPunycode { get; set; }
}
