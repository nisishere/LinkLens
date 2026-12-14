namespace LinkLens.Features;

public class FeatureExtractor
{
    private static readonly string[] SuspiciousWords =
        { "login", "signin", "verify", "secure", "account", "update" };

    // Brand names and the domains that really belong to them.
    private static readonly Dictionary<string, string[]> Brands = new()
    {
        { "google", new[] { "google.com", "google.co.uk", "google.co.in" } },
        { "paypal", new[] { "paypal.com", "paypal.co.uk" } },
        { "amazon", new[] { "amazon.com", "amazon.co.uk", "amazon.in" } },
        { "apple", new[] { "apple.com" } },
        { "microsoft", new[] { "microsoft.com" } },
        { "facebook", new[] { "facebook.com" } },
        { "netflix", new[] { "netflix.com" } }
    };

    // Returns null if the text is not a usable http or https link.
    public UrlFeatures? Extract(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return null;
        }

        string text = input.Trim();
        if (!text.Contains("://"))
        {
            text = "http://" + text;
        }

        if (!Uri.TryCreate(text, UriKind.Absolute, out Uri? uri))
        {
            return null;
        }

        if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
        {
            return null;
        }

        bool isIpAddress = uri.HostNameType == UriHostNameType.IPv4
            || uri.HostNameType == UriHostNameType.IPv6;
        string[] labels = uri.IdnHost.Split('.', StringSplitOptions.RemoveEmptyEntries);
        int length = text.Length;

        // "www." says nothing about risk, so drop it from the start of the host.
        if (labels.Length > 0 && labels[0].Equals("www", StringComparison.OrdinalIgnoreCase))
        {
            labels = labels.Skip(1).ToArray();
            length -= "www.".Length;
        }

        // A real web address has a dot, so a single word such as "hello" is rejected.
        if (!isIpAddress && labels.Length < 2)
        {
            return null;
        }

        UrlFeatures features = new UrlFeatures();
        features.Length = length;
        features.HostIsIpAddress = isIpAddress;
        features.HasAtSymbol = uri.UserInfo.Length > 0;
        features.HasPunycode = labels.Any(label => label.StartsWith("xn--", StringComparison.OrdinalIgnoreCase));

        // Punycode labels start with "xn--", so those hyphens are not counted.
        features.HyphenCount = uri.Host.Split('.')
            .Where(label => !label.StartsWith("xn--", StringComparison.OrdinalIgnoreCase))
            .Sum(label => label.Count(c => c == '-'));

        features.HasSuspiciousWord = SuspiciousWords.Any(
            word => text.Contains(word, StringComparison.OrdinalIgnoreCase));

        // The host without "www." or the path.
        string host = string.Join('.', labels);
        features.Host = host.ToLowerInvariant();
        features.HostLength = host.Length;
        features.HasSuspiciousWordInHost = SuspiciousWords.Any(
            word => host.Contains(word, StringComparison.OrdinalIgnoreCase));

        // A brand name on a site that does not belong to any listed brand.
        bool isBrandSite = Brands.Values.SelectMany(domains => domains)
            .Any(domain => features.Host == domain || features.Host.EndsWith("." + domain));

        if (!isBrandSite)
        {
            string? brand = Brands.Keys.FirstOrDefault(name => features.Host.Contains(name));
            if (brand != null)
            {
                features.HasBrandInWrongPlace = true;
                features.MisusedBrand = brand;
            }
        }

        // Check what was actually pasted, not the "http://" added above.
        features.UsesPlainHttp = input.Trim().StartsWith("http://", StringComparison.OrdinalIgnoreCase);

        // Simple version: treats the last two labels as the domain, so "example.co.uk" counts 1.
        if (!isIpAddress)
        {
            features.SubdomainCount = Math.Max(0, labels.Length - 2);
        }

        return features;
    }
}
