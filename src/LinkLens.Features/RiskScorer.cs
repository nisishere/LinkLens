namespace LinkLens.Features;

public class RiskScorer
{
    // These weights are starting guesses. The ML model replaces them later.
    public RiskResult Calculate(UrlFeatures features)
    {
        RiskResult result = new RiskResult();

        if (features.HostIsIpAddress)
        {
            Add(result, 35, "The link uses an IP address instead of a domain name.");
        }

        if (features.HasAtSymbol)
        {
            Add(result, 30, "Text before an @ can hide where the link really goes.");
        }

        if (features.HasBrandInWrongPlace)
        {
            Add(result, 35, $"The link mentions {features.MisusedBrand}, but {features.Host} is not its official website.");
        }

        if (features.HasPunycode)
        {
            Add(result, 25, "The domain uses characters that can imitate other letters.");
        }

        if (features.SubdomainCount >= 3)
        {
            Add(result, 15, "The link has an unusually high number of subdomains.");
        }

        // Low weights: genuine links often show these signals too.
        if (features.HasSuspiciousWord)
        {
            Add(result, 10, "The link contains a word often used in phishing, such as \"login\" or \"verify\".");
        }

        if (features.UsesPlainHttp)
        {
            Add(result, 10, "The link does not use HTTPS.");
        }

        if (features.HyphenCount >= 3)
        {
            Add(result, 10, "The domain has many hyphens.");
        }

        if (features.Length > 75)
        {
            Add(result, 10, "The link is very long.");
        }

        result.Score = Math.Min(result.Score, 100);
        return result;
    }

    private static void Add(RiskResult result, int points, string reason)
    {
        result.Score += points;
        result.Reasons.Add(reason);
    }
}
