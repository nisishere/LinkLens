namespace LinkLens.Features;

public class UrlFeatures
{
    public int Length { get; set; }
    public int SubdomainCount { get; set; }
    public bool HostIsIpAddress { get; set; }
    public bool HasAtSymbol { get; set; }
    public bool HasPunycode { get; set; }
    public int HyphenCount { get; set; }
    public bool HasSuspiciousWord { get; set; }
    public bool UsesPlainHttp { get; set; }

    // Measured on the host only, for the ML model.
    public int HostLength { get; set; }
    public bool HasSuspiciousWordInHost { get; set; }
}
