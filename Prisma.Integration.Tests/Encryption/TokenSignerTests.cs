using Prisma.Infrastructure.Encryption.BunnyCdnTokenAuthentication;

namespace Prisma.Integration.Tests.Encryption;

/// <summary>
/// Golden-vector coverage for BunnyCDN URL token authentication. The expected URLs come from the
/// official bunny.net reference vectors, so any change to the signing algorithm fails here.
/// </summary>
public sealed class TokenSignerTests
{
    private const string SecurityKey = "SecurityKey";
    private const string FileUrl = "https://token-tester.b-cdn.net/300kb.jpg";
    private const string DirectoryUrl = "https://token-tester.b-cdn.net/abc/";

    private static readonly DateTimeOffset ExpiresAt = new(2020, 08, 21, 15, 43, 07, TimeSpan.Zero);

    [Fact]
    public void SignUrl_SignsFileUrl()
    {
        var url = TokenSigner.SignUrl(t =>
        {
            t.Url = FileUrl;
            t.SecurityKey = SecurityKey;
            t.ExpiresAt = ExpiresAt;
        });

        Assert.Equal(
            "https://token-tester.b-cdn.net/300kb.jpg?token=HS256-o10JRWlsAItyAsdKS6jJKjabHN4FrFsplDHPV1idcX4&expires=1598024587",
            url
        );
    }

    [Fact]
    public void SignUrl_SignsUrlWithExistingQuery()
    {
        var url = TokenSigner.SignUrl(t =>
        {
            t.Url = FileUrl + "?v=123";
            t.SecurityKey = SecurityKey;
            t.ExpiresAt = ExpiresAt;
        });

        Assert.Equal(
            "https://token-tester.b-cdn.net/300kb.jpg?token=HS256-q6oRQr-5ccQ-piO1HSEQu1DVMy9UMppRxGlIQwoeM5Y&v=123&expires=1598024587",
            url
        );
    }

    [Fact]
    public void SignUrl_EscapesQueryInUrlButSignsRawValue()
    {
        var url = TokenSigner.SignUrl(t =>
        {
            t.Url = FileUrl + "?name=a b&x=1,2";
            t.SecurityKey = SecurityKey;
            t.ExpiresAt = ExpiresAt;
        });

        Assert.Equal(
            "https://token-tester.b-cdn.net/300kb.jpg?token=HS256-vK2RgrcnEq_zra5nqN6cHSfDRrGKb3jOgfy99Rr20jU&name=a%20b&x=1%2C2&expires=1598024587",
            url
        );
    }

    [Fact]
    public void SignUrl_SignsTokenReferer()
    {
        var url = TokenSigner.SignUrl(t =>
        {
            t.Url = FileUrl;
            t.SecurityKey = SecurityKey;
            t.ExpiresAt = ExpiresAt;
            t.TokenReferer = "example.com";
        });

        Assert.Equal(
            "https://token-tester.b-cdn.net/300kb.jpg?token=HS256-NRqWm69a47xjl-B_mruvCrTKA3ZimqnKoc1MDobAoZs&token_referer=example.com&expires=1598024587",
            url
        );
    }

    [Fact]
    public void SignUrl_UppercasesAndJoinsCountryLists()
    {
        var url = TokenSigner.SignUrl(t =>
        {
            t.Url = FileUrl;
            t.SecurityKey = SecurityKey;
            t.ExpiresAt = ExpiresAt;
            t.CountriesAllowed = ["ca", "us"];
            t.CountriesBlocked = ["ru"];
        });

        Assert.Equal(
            "https://token-tester.b-cdn.net/300kb.jpg?token=HS256-UJssUfbCPzQ0DcJjZ3q91gr8hVrIdrvxUp5Xh0dj-LE&token_countries=CA%2CUS&token_countries_blocked=RU&expires=1598024587",
            url
        );
    }

    [Fact]
    public void SignUrl_SignsIpv4AtFullAddress()
    {
        var url = TokenSigner.SignUrl(t =>
        {
            t.Url = FileUrl;
            t.SecurityKey = SecurityKey;
            t.ExpiresAt = ExpiresAt;
            t.UserIp = "1.2.3.4";
        });

        Assert.Equal(
            "https://token-tester.b-cdn.net/300kb.jpg?token=HS256-1-L2rISTLcujMY9UFf2tbZ41d5i-Bme1g1oTK_Z2QMLJk&expires=1598024587",
            url
        );
    }

    [Fact]
    public void SignUrl_SignsIpv6At64Prefix()
    {
        var url = TokenSigner.SignUrl(t =>
        {
            t.Url = FileUrl;
            t.SecurityKey = SecurityKey;
            t.ExpiresAt = ExpiresAt;
            t.UserIp = "2001:0db8:85a3:0000:0000:8a2e:0370:7334";
        });

        Assert.Equal(
            "https://token-tester.b-cdn.net/300kb.jpg?token=HS256-1-Z1BaGdhTZdU4iANcyKpurFR2VgCNdqC6hlBv5x_TyaI&expires=1598024587",
            url
        );
    }

    [Theory]
    [InlineData("2001:db8:85a3:0::1")]
    [InlineData("2001:0db8:85a3:0000:ffff:ffff:ffff:ffff")]
    public void SignUrl_TreatsAddressesInSameIpv6PrefixAsEqual(string ipAddress)
    {
        var url = TokenSigner.SignUrl(t =>
        {
            t.Url = FileUrl;
            t.SecurityKey = SecurityKey;
            t.ExpiresAt = ExpiresAt;
            t.UserIp = ipAddress;
        });

        Assert.Equal(
            "https://token-tester.b-cdn.net/300kb.jpg?token=HS256-1-Z1BaGdhTZdU4iANcyKpurFR2VgCNdqC6hlBv5x_TyaI&expires=1598024587",
            url
        );
    }

    [Fact]
    public void SignUrl_SignsDirectoryToken()
    {
        var url = TokenSigner.SignUrl(t =>
        {
            t.Url = DirectoryUrl;
            t.SecurityKey = SecurityKey;
            t.ExpiresAt = ExpiresAt;
            t.IsDirectory = true;
        });

        Assert.Equal(
            "https://token-tester.b-cdn.net/bcdn_token=HS256-bTMv4RVOkjx2UXLfVDl-JIygaxfSIQP8UCnCy7CILuY&expires=1598024587/abc/",
            url
        );
    }

    [Fact]
    public void SignUrl_SignsDirectoryTokenWithTokenPath()
    {
        var url = TokenSigner.SignUrl(t =>
        {
            t.Url = DirectoryUrl;
            t.SecurityKey = SecurityKey;
            t.ExpiresAt = ExpiresAt;
            t.IsDirectory = true;
            t.TokenPath = "/abc";
        });

        Assert.Equal(
            "https://token-tester.b-cdn.net/bcdn_token=HS256-uVZvT3SbEoVKYJyDJgbcsDmSFf73cv-uNUVaJiKWpbQ&token_path=%2Fabc&expires=1598024587/abc/",
            url
        );
    }

    [Fact]
    public void SignUrl_CombinesIpCountryAndDirectoryToken()
    {
        var url = TokenSigner.SignUrl(t =>
        {
            t.Url = DirectoryUrl;
            t.SecurityKey = SecurityKey;
            t.ExpiresAt = ExpiresAt;
            t.IsDirectory = true;
            t.UserIp = "1.2.3.4";
            t.CountriesAllowed = ["CA", "US"];
        });

        Assert.Equal(
            "https://token-tester.b-cdn.net/bcdn_token=HS256-1-4lIDGI2_t3wiTmopXzB7z71wtZKTe1Ic0lDlL72iAJw&token_countries=CA%2CUS&expires=1598024587/abc/",
            url
        );
    }

    [Fact]
    public void SignUrl_SignsUrlWithIgnoredParams()
    {
        var url = TokenSigner.SignUrl(t =>
        {
            t.Url = FileUrl + "?v=123";
            t.SecurityKey = SecurityKey;
            t.ExpiresAt = ExpiresAt;
            t.IgnoreParams = true;
        });

        Assert.Equal(
            "https://token-tester.b-cdn.net/300kb.jpg?token=HS256-1lwWBD_c1IAGSj1UKPoxreu8ePDQ-Z9FoWLcRn_RRH0&token_ignore_params=true&expires=1598024587",
            url
        );
    }

    [Fact]
    public void SignUrl_SignsSpeedLimit()
    {
        var url = TokenSigner.SignUrl(t =>
        {
            t.Url = FileUrl;
            t.SecurityKey = SecurityKey;
            t.ExpiresAt = ExpiresAt;
            t.SpeedLimit = 1000;
        });

        Assert.Equal(
            "https://token-tester.b-cdn.net/300kb.jpg?token=HS256-DAVapqNNED3Z7JkjRTYX0UOIHNtbHEuuhRNEc4A7mMQ&limit=1000&expires=1598024587",
            url
        );
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SignUrl_StripsSignerParametersSuppliedInUrl(bool ignoreParams)
    {
        const string suppliedUrl =
            FileUrl
            + "?v=123&token=old&expires=1&token_path=%2Fabc&token_countries=ZZ&token_countries_blocked=US&token_referer=wrong.example&token_ignore_params=true&limit=1";

        var expected = SignWith(ignoreParams);

        Assert.Equal(expected, SignWith(ignoreParams, suppliedUrl));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SignUrl_PrefersConfiguredValuesOverUrlSuppliedOnes(bool ignoreParams)
    {
        const string suppliedUrl = FileUrl + "?v=123&token_path=%2Fwrong&limit=1";

        var expected = SignWith(ignoreParams);

        Assert.Equal(expected, SignWith(ignoreParams, suppliedUrl));
    }

    [Fact]
    public void SignUrl_RejectsMultiValuedQueryParameter()
    {
        var exception = Assert.Throws<ArgumentException>(() =>
            TokenSigner.SignUrl(t =>
            {
                t.Url = FileUrl + "?v=1&v=2";
                t.SecurityKey = SecurityKey;
                t.ExpiresAt = ExpiresAt;
            })
        );

        Assert.Contains(
            "Multi-valued query parameter 'v'",
            exception.Message,
            StringComparison.Ordinal
        );
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SignUrl_RejectsDirectoryTokenWithQuery(bool ignoreParams)
    {
        Assert.Throws<ArgumentException>(() =>
            TokenSigner.SignUrl(t =>
            {
                t.Url = FileUrl + "?v=123";
                t.SecurityKey = SecurityKey;
                t.ExpiresAt = ExpiresAt;
                t.IsDirectory = true;
                t.IgnoreParams = ignoreParams;
            })
        );
    }

    [Theory]
    [InlineData("not-an-ip")]
    [InlineData("999.1.1.1")]
    [InlineData("::1::")]
    public void SignUrl_RejectsInvalidIpAddress(string ipAddress)
    {
        Assert.Throws<ArgumentException>(() =>
            TokenSigner.SignUrl(t =>
            {
                t.Url = FileUrl;
                t.SecurityKey = SecurityKey;
                t.ExpiresAt = ExpiresAt;
                t.UserIp = ipAddress;
            })
        );
    }

    [Fact]
    public void SignUrl_RejectsRelativeUrl()
    {
        Assert.Throws<ArgumentException>(() =>
            TokenSigner.SignUrl(t =>
            {
                t.Url = "/300kb.jpg";
                t.SecurityKey = SecurityKey;
                t.ExpiresAt = ExpiresAt;
            })
        );
    }

    [Fact]
    public void SignUrl_RejectsMissingSecurityKey()
    {
        Assert.Throws<ArgumentNullException>(() =>
            TokenSigner.SignUrl(t =>
            {
                t.Url = FileUrl;
                t.ExpiresAt = ExpiresAt;
            })
        );
    }

    [Fact]
    public void SignUrl_RejectsMissingExpiry()
    {
        Assert.Throws<ArgumentNullException>(() =>
            TokenSigner.SignUrl(t =>
            {
                t.Url = FileUrl;
                t.SecurityKey = SecurityKey;
            })
        );
    }

    private static string SignWith(bool ignoreParams, string url = FileUrl + "?v=123") =>
        TokenSigner.SignUrl(t =>
        {
            t.Url = url;
            t.SecurityKey = SecurityKey;
            t.ExpiresAt = ExpiresAt;
            t.IgnoreParams = ignoreParams;
            t.TokenPath = "/abc";
            t.CountriesAllowed = ["CA"];
            t.CountriesBlocked = ["RU"];
            t.TokenReferer = "example.com";
            t.SpeedLimit = 1000;
        });
}
