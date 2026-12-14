namespace LinkLens.Features;

public class FeatureExtractor
{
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

        UrlFeatures features = new UrlFeatures();
        features.Length = text.Length;
        features.HostIsIpAddress = isIpAddress;
        features.HasAtSymbol = uri.UserInfo.Length > 0;
        features.HasPunycode = labels.Any(label => label.StartsWith("xn--", StringComparison.OrdinalIgnoreCase));

        // Simple version: treats the last two labels as the domain, so "example.co.uk" counts 1.
        if (!isIpAddress)
        {
            features.SubdomainCount = Math.Max(0, labels.Length - 2);
        }

        return features;
    }
}
