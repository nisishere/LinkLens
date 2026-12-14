using Microsoft.ML.Data;

// One line of data/features.csv. The number is the column position, starting at 0.
public class LinkRow
{
    [LoadColumn(0)] public float HostLength { get; set; }
    [LoadColumn(1)] public float SubdomainCount { get; set; }
    [LoadColumn(2)] public float HyphenCount { get; set; }
    [LoadColumn(3)] public float HostIsIpAddress { get; set; }
    [LoadColumn(4)] public float HasPunycode { get; set; }
    [LoadColumn(5)] public float HasSuspiciousWordInHost { get; set; }
    [LoadColumn(6)] public float HasBrandInWrongPlace { get; set; }
    [LoadColumn(7)] public bool IsPhishing { get; set; }
    [LoadColumn(8)] public string Host { get; set; } = "";
}
