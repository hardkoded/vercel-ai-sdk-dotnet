// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.Http;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.ProviderUtils.ApiFetchMock;

namespace Vercel.AI.Tests.Upstream.ProviderUtils.GetFromApi;

/// <summary>Port of <c>get-from-api.test.ts</c> &gt; <c>getFromApi</c> &gt; <c>validateUrl</c>.</summary>
[Collection("ApiCallGlobals")]
public sealed class GetFromApiValidateUrlTests
{
    private const string Prefix =
        "packages/provider-utils/src/get-from-api.test.ts::getFromApi > validateUrl::";

    private static readonly MockValue MockSuccessResponse = new("test", 123);

    private static Func<HttpResponseMessage> OkJson() => Json(MockSuccessResponse);

    private static Task<JsonResponseHandlerResult<MockValue>> Get(
        string url,
        FetchFunction fetch,
        bool? validateUrl = true,
        IReadOnlyDictionary<string, string?>? headers = null,
        string? credentialedOrigin = null,
        string? trustedOrigin = null
    )
    {
        return Vercel.AI.ProviderUtils.GetFromApi.GetFromApiAsync(
            url,
            ResponseHandlers.CreateJsonResponseHandler(ValidateMockValue),
            ResponseHandlers.CreateStatusCodeErrorResponseHandler(),
            headers,
            fetch: fetch,
            validateUrl: validateUrl,
            credentialedOrigin: credentialedOrigin,
            trustedOrigin: trustedOrigin
        );
    }

    [Theory]
    [InlineData("loopback", "http://127.0.0.1/file")]
    [InlineData("link-local / metadata", "http://169.254.169.254/latest/meta-data/")]
    [InlineData("private RFC1918", "http://10.0.0.1/file")]
    [UpstreamTest(
        Prefix + "rejects a %s URL without fetching it",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rejects_a_URL_without_fetching_it(string label, string url)
    {
        Assert.NotEmpty(label);
        var mock = new ApiFetchMock();

        await Assert.ThrowsAsync<DownloadError>(() => Get(url, mock.Fetch));

        Assert.Empty(mock.Calls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "fetches and returns a public URL as before",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Fetches_and_returns_a_public_URL_as_before()
    {
        var mock = new ApiFetchMock(OkJson());

        var result = await Get("https://cdn.example.com/image.png", mock.Fetch);

        Assert.Equal(MockSuccessResponse, result.Value);
        var call = Assert.Single(mock.Calls);
        Assert.Equal("https://cdn.example.com/image.png", call.Url);
        Assert.Equal("manual", call.Init.Redirect);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects a redirect to an internal address without following it",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rejects_a_redirect_to_an_internal_address_without_following_it()
    {
        var mock = new ApiFetchMock(Redirect("https://169.254.169.254/"));

        await Assert.ThrowsAsync<DownloadError>(() =>
            Get("https://cdn.example.com/image.png", mock.Fetch)
        );

        Assert.Single(mock.Calls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "strips forwarding, metadata, and cookie headers from the request",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Strips_forwarding_metadata_and_cookie_headers_from_the_request()
    {
        var mock = new ApiFetchMock(OkJson());

        await Get(
            "https://cdn.example.com/image.png",
            mock.Fetch,
            headers: new Dictionary<string, string?>
            {
                ["authorization"] = "Bearer secret",
                ["x-key"] = "provider-secret",
                ["x-custom-metadata"] = "custom-value",
                ["metadata-flavor"] = "Google",
                ["x-forwarded-for"] = "10.0.0.1",
                ["cookie"] = "session=abc",
            }
        );

        var sent = Assert.Single(mock.Calls).Init.Headers;
        Assert.False(sent.ContainsKey("metadata-flavor"));
        Assert.False(sent.ContainsKey("x-forwarded-for"));
        Assert.False(sent.ContainsKey("cookie"));
        // Preserve the existing first-hop contract when no credentialedOrigin is provided.
        Assert.Equal("Bearer secret", sent["authorization"]);
        Assert.Equal("provider-secret", sent["x-key"]);
        Assert.Equal("custom-value", sent["x-custom-metadata"]);
        Assert.Contains("ai-sdk-provider-utils", sent["user-agent"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "drops all caller headers except user-agent when a redirect crosses origin",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Drops_all_caller_headers_except_user_agent_when_a_redirect_crosses_origin()
    {
        var mock = new ApiFetchMock(Redirect("https://other.example.net/asset"), OkJson());

        await Get(
            "https://cdn.example.com/image.png",
            mock.Fetch,
            headers: new Dictionary<string, string?>
            {
                ["authorization"] = "Bearer secret",
                ["x-key"] = "provider-api-key",
            }
        );

        var secondHopHeaders = mock.Calls[1].Init.Headers;
        Assert.False(secondHopHeaders.ContainsKey("authorization"));
        Assert.False(secondHopHeaders.ContainsKey("x-key"));
        // The user-agent suffix still identifies the SDK on the redirected hop.
        Assert.Contains("ai-sdk-provider-utils", secondHopHeaders["user-agent"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "fetches a private URL when it is same-origin with trustedOrigin (self-hosted deployments)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Fetches_a_private_URL_when_it_is_same_origin_with_trustedOrigin()
    {
        var mock = new ApiFetchMock(OkJson());

        var result = await Get(
            "http://localhost:5000/predictions/123",
            mock.Fetch,
            trustedOrigin: "http://localhost:5000"
        );

        Assert.Equal(MockSuccessResponse, result.Value);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "still rejects a private URL on a different origin than trustedOrigin",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Still_rejects_a_private_URL_on_a_different_origin_than_trustedOrigin()
    {
        var mock = new ApiFetchMock();

        await Assert.ThrowsAsync<DownloadError>(() =>
            Get(
                "http://169.254.169.254/latest/meta-data/",
                mock.Fetch,
                trustedOrigin: "http://localhost:5000"
            )
        );

        Assert.Empty(mock.Calls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "does not validate the URL when validateUrl is omitted (backwards compatibility)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_validate_the_URL_when_validateUrl_is_omitted()
    {
        var mock = new ApiFetchMock(OkJson());

        await Get("http://127.0.0.1/file", mock.Fetch, validateUrl: null);

        var call = Assert.Single(mock.Calls);
        Assert.Equal("http://127.0.0.1/file", call.Url);
        Assert.Equal("GET", call.Init.Method);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "does not validate the URL when validateUrl is false",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_validate_the_URL_when_validateUrl_is_false()
    {
        var mock = new ApiFetchMock(OkJson());

        await Get("http://127.0.0.1/file", mock.Fetch, validateUrl: false);

        var call = Assert.Single(mock.Calls);
        Assert.Equal("http://127.0.0.1/file", call.Url);
        Assert.Equal("GET", call.Init.Method);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "withholds headers when the URL is not same-origin with credentialedOrigin",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Withholds_headers_when_the_URL_is_not_same_origin_with_credentialedOrigin()
    {
        var mock = new ApiFetchMock(OkJson());

        await Get(
            "https://cdn.example.com/image.png",
            mock.Fetch,
            headers: new Dictionary<string, string?> { ["authorization"] = "Bearer secret" },
            credentialedOrigin: "https://api.example.com"
        );

        var sent = Assert.Single(mock.Calls).Init.Headers;
        Assert.False(sent.ContainsKey("authorization"));
        // The user-agent is still applied even when caller headers are withheld.
        Assert.Contains("ai-sdk-provider-utils", sent["user-agent"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "sends headers when the URL is same-origin with credentialedOrigin",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Sends_headers_when_the_URL_is_same_origin_with_credentialedOrigin()
    {
        var mock = new ApiFetchMock(OkJson());

        await Get(
            "https://api.example.com/poll/123",
            mock.Fetch,
            headers: new Dictionary<string, string?> { ["authorization"] = "Bearer secret" },
            credentialedOrigin: "https://api.example.com"
        );

        Assert.Equal("Bearer secret", Assert.Single(mock.Calls).Init.Headers["authorization"]);
    }
}
