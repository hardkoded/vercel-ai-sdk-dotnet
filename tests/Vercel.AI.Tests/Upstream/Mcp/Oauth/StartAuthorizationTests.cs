// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.RegularExpressions;
using Vercel.AI.Mcp;

namespace Vercel.AI.Tests.Upstream.Mcp.Oauth;

public sealed class StartAuthorizationTests
{
    private const string P = "packages/mcp/src/tool/oauth.test.ts::startAuthorization::";

    private static readonly OAuthMetadata ValidMetadata = new OAuthMetadata
    {
        Issuer = "https://auth.example.com",
        AuthorizationEndpoint = "https://auth.example.com/auth",
        TokenEndpoint = "https://auth.example.com/tkn",
        ResponseTypesSupported = ["code"],
        CodeChallengeMethodsSupported = ["S256"],
    };

    private static readonly OAuthClientInformation ValidClientInfo = new OAuthClientInformation
    {
        ClientId = "client123",
        ClientSecret = "secret123",
    };

    private static OAuthMetadata MetadataWith(
        IReadOnlyList<string> responseTypes,
        IReadOnlyList<string> challengeMethods
    ) =>
        new OAuthMetadata
        {
            Issuer = ValidMetadata.Issuer,
            AuthorizationEndpoint = ValidMetadata.AuthorizationEndpoint,
            TokenEndpoint = ValidMetadata.TokenEndpoint,
            ResponseTypesSupported = responseTypes,
            CodeChallengeMethodsSupported = challengeMethods,
        };

    private static async Task<(Uri AuthorizationUrl, string CodeVerifier)> Start(
        AuthorizationServerMetadata? metadata = null,
        string? scope = null,
        string? state = null,
        Uri? resource = null
    )
    {
        using var pkce = OAuthTestHelpers.MockPkce();
        return await OAuth.StartAuthorizationAsync(
            "https://auth.example.com",
            ValidClientInfo,
            "http://localhost:3000/callback",
            metadata,
            scope,
            state,
            resource
        );
    }

    [Fact]
    [UpstreamTest(
        P + "generates authorization URL with PKCE challenge",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task GeneratesAuthorizationUrlWithPkceChallenge()
    {
        var (authorizationUrl, codeVerifier) = await Start(
            resource: new Uri("https://api.example.com/mcp-server")
        );

        Assert.Matches(
            new Regex("^https://auth\\.example\\.com/authorize\\?"),
            authorizationUrl.ToString()
        );
        var query = UrlSearchParams.Parse(authorizationUrl.Query);
        Assert.Equal("code", query.Get("response_type"));
        Assert.Equal("test_challenge", query.Get("code_challenge"));
        Assert.Equal("S256", query.Get("code_challenge_method"));
        Assert.Equal("http://localhost:3000/callback", query.Get("redirect_uri"));
        Assert.Equal("https://api.example.com/mcp-server", query.Get("resource"));
        Assert.Equal("test_verifier", codeVerifier);
    }

    [Fact]
    [UpstreamTest(
        P + "includes scope parameter when provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task IncludesScopeParameterWhenProvided()
    {
        var (authorizationUrl, _) = await Start(scope: "read write profile");

        Assert.Equal(
            "read write profile",
            UrlSearchParams.Parse(authorizationUrl.Query).Get("scope")
        );
    }

    [Fact]
    [UpstreamTest(
        P + "excludes scope parameter when not provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ExcludesScopeParameterWhenNotProvided()
    {
        var (authorizationUrl, _) = await Start();

        Assert.False(UrlSearchParams.Parse(authorizationUrl.Query).Has("scope"));
    }

    [Fact]
    [UpstreamTest(
        P + "includes state parameter when provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task IncludesStateParameterWhenProvided()
    {
        var (authorizationUrl, _) = await Start(state: "foobar");

        Assert.Equal("foobar", UrlSearchParams.Parse(authorizationUrl.Query).Get("state"));
    }

    [Fact]
    [UpstreamTest(
        P + "excludes state parameter when not provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ExcludesStateParameterWhenNotProvided()
    {
        var (authorizationUrl, _) = await Start();

        Assert.False(UrlSearchParams.Parse(authorizationUrl.Query).Has("state"));
    }

    // OpenID Connect requires that the user is prompted for consent if the scope includes 'offline_access'
    [Fact]
    [UpstreamTest(
        P + "includes consent prompt parameter if scope includes 'offline_access'",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task IncludesConsentPromptParameterIfScopeIncludesOfflineAccess()
    {
        var (authorizationUrl, _) = await Start(scope: "read write profile offline_access");

        Assert.Equal("consent", UrlSearchParams.Parse(authorizationUrl.Query).Get("prompt"));
    }

    [Fact]
    [UpstreamTest(
        P + "uses metadata authorization_endpoint when provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task UsesMetadataAuthorizationEndpointWhenProvided()
    {
        var (authorizationUrl, _) = await Start(metadata: ValidMetadata);

        Assert.Matches(
            new Regex("^https://auth\\.example\\.com/auth\\?"),
            authorizationUrl.ToString()
        );
    }

    [Fact]
    [UpstreamTest(P + "validates response type support", Coverage = UpstreamCoverage.Covered)]
    public async Task ValidatesResponseTypeSupport()
    {
        // Does not support 'code'
        var metadata = MetadataWith(["token"], ["S256"]);

        var error = await Assert.ThrowsAnyAsync<Exception>(() => Start(metadata: metadata));
        Assert.Contains("does not support response type", error.Message);
    }

    [Fact]
    [UpstreamTest(P + "validates PKCE support", Coverage = UpstreamCoverage.Covered)]
    public async Task ValidatesPkceSupport()
    {
        // Does not support 'S256'
        var metadata = MetadataWith(["code"], ["plain"]);

        var error = await Assert.ThrowsAnyAsync<Exception>(() => Start(metadata: metadata));
        Assert.Contains("does not support code challenge method", error.Message);
    }

    [Fact]
    [UpstreamTest(
        P + "does not add trailing slash to pathless resource URL",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task DoesNotAddTrailingSlashToPathlessResourceUrl()
    {
        var (authorizationUrl, _) = await Start(resource: new Uri("https://mcp.example.com"));

        Assert.Equal(
            "https://mcp.example.com",
            UrlSearchParams.Parse(authorizationUrl.Query).Get("resource")
        );
    }
}
