using LinkLens.Features;

namespace LinkLens.Features.Tests;

public class FeatureExtractorTests
{
    private readonly FeatureExtractor _extractor = new FeatureExtractor();

    [Fact]
    public void Flags_ip_address_host()
    {
        UrlFeatures? features = _extractor.Extract("http://192.168.10.5/login");

        Assert.NotNull(features);
        Assert.True(features.HostIsIpAddress);
    }

    [Fact]
    public void Flags_at_symbol_before_host()
    {
        UrlFeatures? features = _extractor.Extract("https://paypal.com@evil.example/");

        Assert.NotNull(features);
        Assert.True(features.HasAtSymbol);
    }

    [Fact]
    public void Flags_lookalike_unicode_host()
    {
        // а is the Cyrillic letter that looks like "a".
        UrlFeatures? features = _extractor.Extract("https://pаypal.com");

        Assert.NotNull(features);
        Assert.True(features.HasPunycode);
    }

    [Fact]
    public void Counts_subdomains()
    {
        UrlFeatures? features = _extractor.Extract("https://login.secure.example.com");

        Assert.NotNull(features);
        Assert.Equal(2, features.SubdomainCount);
    }

    [Fact]
    public void Rejects_non_web_links()
    {
        UrlFeatures? features = _extractor.Extract("javascript:alert(1)");

        Assert.Null(features);
    }
}
