// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Mcp;

namespace Vercel.AI.Tests.Upstream.Mcp.Oauth;

public sealed class AuthFunctionResourceSelectionTests
{
    private const string Prefix =
        "packages/mcp/src/tool/oauth.test.ts::auth function > resource selection::";

    private static TestOAuthProvider MockProvider() =>
        new TestOAuthProvider
        {
            ClientMetadata = new OAuthClientMetadata
            {
                RedirectUris = ["http://localhost:3000/callback"],
                ClientName = "Test Client",
            },
            SaveAuthorizationServerInformation = _ => Task.CompletedTask,
        };

    [Theory]
    [InlineData("https://api.example.com", "https://api.example.com/")]
    [InlineData(
        "https://api.example.com/mcp-server?tenant=1#fragment",
        "https://api.example.com/mcp-server?tenant=1"
    )]
    [UpstreamTest(Prefix + "uses $resource without metadata", Coverage = UpstreamCoverage.Covered)]
    public async Task UsesResourceWithoutMetadata(string serverUrl, string resource)
    {
        var selected = await OAuth.SelectResourceURLAsync(serverUrl, MockProvider());

        Assert.Equal(new Uri(resource), selected);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("https://api.example.com")]
    [UpstreamTest(
        Prefix
            + "uses the canonical resource when custom validation returns undefined (metadata: %j)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task UsesTheCanonicalResourceWhenCustomValidationReturnsUndefined(
        string? metadataResource
    )
    {
        var resourceMetadata =
            metadataResource == null
                ? null
                : new OAuthProtectedResourceMetadata { Resource = metadataResource };
        var calls = new List<(string, string?)>();
        var provider = MockProvider();
        provider.ValidateResourceURL = (resourceUrl, advertised) =>
        {
            calls.Add((resourceUrl, advertised));
            return Task.FromResult<Uri?>(null);
        };
        var resource = new Uri("https://api.example.com/mcp-server?tenant=1");

        var selected = await OAuth.SelectResourceURLAsync(
            resource.AbsoluteUri + "#fragment",
            provider,
            resourceMetadata
        );

        Assert.Equal(resource, selected);
        var call = Assert.Single(calls);
        Assert.Equal((resource.AbsoluteUri, resourceMetadata?.Resource), call);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "uses a resource returned by custom validation",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task UsesAResourceReturnedByCustomValidation()
    {
        var resource = new Uri("https://custom-resource.example.com/mcp");
        var provider = MockProvider();
        provider.ValidateResourceURL = (_, _) => Task.FromResult<Uri?>(resource);

        var selected = await OAuth.SelectResourceURLAsync(
            "https://api.example.com/mcp-server",
            provider
        );

        Assert.Equal(resource, selected);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "propagates custom resource validation errors",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PropagatesCustomResourceValidationErrors()
    {
        var error = new Exception("Resource rejected");
        var provider = MockProvider();
        provider.ValidateResourceURL = (_, _) => Task.FromException<Uri?>(error);

        var thrown = await Assert.ThrowsAnyAsync<Exception>(() =>
            OAuth.SelectResourceURLAsync("https://api.example.com/mcp-server", provider)
        );

        Assert.Same(error, thrown);
    }
}
