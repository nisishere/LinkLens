namespace LinkLens.Api.Ml;

// The names must match the columns the model was trained on.
public class ModelInput
{
    public float HostLength { get; set; }
    public float SubdomainCount { get; set; }
    public float HyphenCount { get; set; }
    public float HostIsIpAddress { get; set; }
    public float HasPunycode { get; set; }
    public float HasSuspiciousWordInHost { get; set; }
    public float HasBrandInWrongPlace { get; set; }
}
