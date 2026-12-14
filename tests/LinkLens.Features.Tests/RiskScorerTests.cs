using LinkLens.Features;

namespace LinkLens.Features.Tests;

public class RiskScorerTests
{
    private readonly RiskScorer _scorer = new RiskScorer();

    [Fact]
    public void Scores_zero_when_there_are_no_signals()
    {
        RiskResult result = _scorer.Calculate(new UrlFeatures());

        Assert.Equal(0, result.Score);
        Assert.False(result.Reasons.Any());
    }

    [Fact]
    public void Adds_points_for_each_signal()
    {
        UrlFeatures features = new UrlFeatures();
        features.HostIsIpAddress = true;
        features.UsesPlainHttp = true;

        RiskResult result = _scorer.Calculate(features);

        Assert.Equal(45, result.Score);
        Assert.Equal(2, result.Reasons.Count);
    }

    [Fact]
    public void Caps_score_at_100()
    {
        UrlFeatures features = new UrlFeatures();
        features.HostIsIpAddress = true;
        features.HasAtSymbol = true;
        features.HasPunycode = true;
        features.SubdomainCount = 3;
        features.HasSuspiciousWord = true;

        RiskResult result = _scorer.Calculate(features);

        Assert.Equal(100, result.Score);
    }
}
