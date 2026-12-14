namespace LinkLens.Api.Models;

public class CheckResult
{
    public string Url { get; set; } = "";
    public int Score { get; set; }
    public int ModelPercent { get; set; }
    public List<string> Reasons { get; set; } = new();
}
