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

    [Fact]
    public void Counts_hyphens_in_host_only()
    {
        UrlFeatures? features = _extractor.Extract("https://pay-pal-help.example.com/a-b");

        Assert.NotNull(features);
        Assert.Equal(2, features.HyphenCount);
    }

    [Fact]
    public void Flags_suspicious_word()
    {
        UrlFeatures? features = _extractor.Extract("https://example.com/VERIFY");

        Assert.NotNull(features);
        Assert.True(features.HasSuspiciousWord);
    }

    [Fact]
    public void Flags_http_when_it_was_pasted()
    {
        UrlFeatures? features = _extractor.Extract("http://example.com");

        Assert.NotNull(features);
        Assert.True(features.UsesPlainHttp);
    }

    [Fact]
    public void Does_not_flag_http_when_no_scheme_was_pasted()
    {
        UrlFeatures? features = _extractor.Extract("example.com");

        Assert.NotNull(features);
        Assert.False(features.UsesPlainHttp);
    }

    [Fact]
    public void Rejects_single_word()
    {
        UrlFeatures? features = _extractor.Extract("hello");

        Assert.Null(features);
    }

    [Fact]
    public void Ignores_leading_www()
    {
        UrlFeatures? withWww = _extractor.Extract("https://www.google.com");
        UrlFeatures? without = _extractor.Extract("https://google.com");

        Assert.NotNull(withWww);
        Assert.NotNull(without);
        Assert.Equal(without.Length, withWww.Length);
        Assert.Equal(without.SubdomainCount, withWww.SubdomainCount);
    }

    [Fact]
    public void Host_length_ignores_scheme_www_and_path()
    {
        UrlFeatures? features = _extractor.Extract("https://www.google.com/search/maps");

        Assert.NotNull(features);
        Assert.Equal(10, features.HostLength);
    }

    [Fact]
    public void Suspicious_word_in_path_is_not_in_host()
    {
        UrlFeatures? features = _extractor.Extract("https://google.com/secure/account");

        Assert.NotNull(features);
        Assert.True(features.HasSuspiciousWord);
        Assert.False(features.HasSuspiciousWordInHost);
    }

    [Fact]
    public void Flags_brand_on_another_site()
    {
        UrlFeatures? features = _extractor.Extract("https://google.com.example.net");

        Assert.NotNull(features);
        Assert.True(features.HasBrandInWrongPlace);
        Assert.Equal("google", features.MisusedBrand);
    }

    [Fact]
    public void Allows_real_brand_subdomain()
    {
        UrlFeatures? features = _extractor.Extract("https://mail.google.com");

        Assert.NotNull(features);
        Assert.False(features.HasBrandInWrongPlace);
    }
}
