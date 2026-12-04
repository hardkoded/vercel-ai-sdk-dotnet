// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Net.Http;
using Vercel.AI.Mcp;
using Vercel.AI.Tests.Upstream.Mcp.Oauth;
using Vercel.AI.Util;

namespace Vercel.AI.Tests.Upstream.Mcp.OauthDiscoveryRuntime;

/// <summary>
/// Port of <c>oauth-discovery-runtime.test.ts</c> &gt; <c>OAuth discovery on $name</c>. Upstream runs the suite once per JavaScript runtime
/// (Node.js, Bun, Deno, Workers, edge) by stubbing <c>process</c> globals. .NET has one runtime, so the suite runs once. The global
/// <c>fetch</c> of upstream is <see cref="Download.Fetch"/>, the default fetch that does not validate resolved addresses.
/// </summary>
[Collection("DownloadFetch")]
public sealed class OAuthDiscoveryOnRuntimeTests : IDisposable
{
    private const string Id =
        "packages/mcp/src/tool/oauth-discovery-runtime.test.ts::OAuth discovery on $name::";
    private const string RuntimeNote =
        "Upstream repeats the case on five JavaScript runtimes. .NET has one runtime, so it runs once.";
    private const string Resource = "https://mcp.example.com";
    private const string Issuer = "https://auth.example.com";
    private const string RequiresCustomFetch =
        "requires a custom fetch with connect-time DNS validation";

    private readonly DownloadFetch? _previousFetch = Download.Fetch;
    private readonly bool _previousIsBrowser = Download.IsBrowser;
    private readonly MockFetch _fetchMock = new MockFetch();

    public OAuthDiscoveryOnRuntimeTests()
    {
        Download.Fetch = _fetchMock.Fetch;
        Download.IsBrowser = false;
    }

    public static TheoryData<bool> ForwardedGlobal => [false, true];

    public static TheoryData<string> Transports => ["http", "sse"];

    public static TheoryData<string> Discoveries => ["resource", "authorization server"];

    public static TheoryData<string> Operations => ["registration", "code exchange", "refresh"];

    public void Dispose()
    {
        Download.Fetch = _previousFetch;
        Download.IsBrowser = _previousIsBrowser;
    }

    private static object ResourceMetadata =>
        new { resource = Resource, authorization_servers = new[] { Issuer } };

    private static object AuthorizationMetadata =>
        new
        {
            issuer = Issuer,
            authorization_endpoint = Issuer + "/authorize",
            token_endpoint = Issuer + "/token",
            response_types_supported = new[] { "code" },
            code_challenge_methods_supported = new[] { "S256" },
        };

    private static AuthorizationServerMetadata Metadata()
    {
        var node = System
            .Text.Json.JsonSerializer.SerializeToNode(AuthorizationMetadata)!
            .AsObject();
        node["registration_endpoint"] = Issuer + "/register";
        using var document = System.Text.Json.JsonDocument.Parse(node.ToJsonString());
        return OAuthMetadata.FromJson(document.RootElement);
    }

    private static Task<object> Request(string operation, string? trustedOrigin)
    {
        var metadata = Metadata();
        var clientInformation = new OAuthClientInformation { ClientId = "example-client" };
        return operation switch
        {
            "registration" => Await(
                OAuth.RegisterClientAsync(
                    Issuer,
                    new OAuthClientMetadata { RedirectUris = ["https://app.example.com/callback"] },
                    metadata,
                    trustedOrigin: trustedOrigin
                )
            ),
            "code exchange" => Await(
                OAuth.ExchangeAuthorizationAsync(
                    Issuer,
                    clientInformation,
                    "unused",
                    "unused",
                    "https://app.example.com/callback",
                    metadata,
                    trustedOrigin: trustedOrigin
                )
            ),
            _ => Await(
                OAuth.RefreshAuthorizationAsync(
                    Issuer,
                    clientInformation,
                    "unused",
                    metadata,
                    trustedOrigin: trustedOrigin
                )
            ),
        };
    }

    private static async Task<object> Await<T>(Task<T> task) => (await task)!;

    [Theory]
    [MemberData(nameof(ForwardedGlobal))]
    [UpstreamTest(
        Id + "blocks an untrusted discovery host before native fetch (forwarded global: %s)",
        Coverage = UpstreamCoverage.Partial,
        Note = RuntimeNote
    )]
    public async Task BlocksAnUntrustedDiscoveryHostBeforeNativeFetch(bool forwardGlobal)
    {
        var error = await Assert.ThrowsAsync<DownloadError>(() =>
            OAuth.DiscoverAuthorizationServerMetadataAsync(
                Issuer,
                fetchFn: forwardGlobal ? Download.Fetch : null
            )
        );
        Assert.Contains(RequiresCustomFetch, error.Message);
        Assert.Empty(_fetchMock.Calls);
    }

    [Theory]
    [MemberData(nameof(Transports))]
    [UpstreamTest(
        Id + "preserves the native default distinction through the %s transport",
        Coverage = UpstreamCoverage.Partial,
        Note = RuntimeNote
            + " The transports take an HttpClient. A plain one is the native default fetch of upstream and the pinned client of a GuardedFetch is a custom fetch."
    )]
    public async Task PreservesTheNativeDefaultDistinctionThroughTheTransport(string type)
    {
        var requests = new List<Uri>();
        using var handler = new StubHandler(request =>
        {
            requests.Add(request.RequestUri!);
            var url = request.RequestUri!.AbsoluteUri;
            if (url.Contains("/.well-known/oauth-protected-resource"))
            {
                return JsonResponse(ResourceMetadata);
            }

            return request.RequestUri.GetLeftPart(UriPartial.Authority) == Issuer
                ? JsonResponse(AuthorizationMetadata)
                : new HttpResponseMessage(HttpStatusCode.Unauthorized);
        });
        using var httpClient = new HttpClient(handler);
        var provider = new TestOAuthProvider
        {
            RedirectUrl = "https://app.example.com/callback",
            ClientMetadata = new OAuthClientMetadata
            {
                RedirectUris = ["https://app.example.com/callback"],
            },
            OnClientInformation = () =>
                Task.FromResult<OAuthClientInformation?>(
                    new OAuthClientInformation { ClientId = "example-client" }
                ),
        };
        IMcpTransport transport =
            type == "http"
                ? new HttpMcpTransport(httpClient, new Uri(Resource), authProvider: provider)
                : new SseMcpTransport(httpClient, new Uri(Resource), authProvider: provider);

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            Vercel.AI.Mcp.McpClient.CreateAsync(transport)
        );

        Assert.Contains(RequiresCustomFetch, error.ToString());
        Assert.All(requests, uri => Assert.Equal(Resource, uri.GetLeftPart(UriPartial.Authority)));
        Assert.Empty(provider.RedirectedTo);
    }

    private static HttpResponseMessage JsonResponse(object body) =>
        new(HttpStatusCode.OK)
        {
            Content = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(body),
                System.Text.Encoding.UTF8,
                "application/json"
            ),
        };

    private sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> respond)
        : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        ) => Task.FromResult(respond(request));
    }

    [Theory]
    [MemberData(nameof(Operations))]
    [UpstreamTest(
        "packages/mcp/src/tool/oauth-discovery-runtime.test.ts::OAuth discovery on $name > %s endpoints::blocks the untrusted endpoint before native fetch",
        Coverage = UpstreamCoverage.Partial,
        Note = RuntimeNote
    )]
    public async Task BlocksTheUntrustedEndpointBeforeNativeFetch(string operation)
    {
        var error = await Assert.ThrowsAsync<DownloadError>(() => Request(operation, null));
        Assert.Contains(RequiresCustomFetch, error.Message);
        Assert.Empty(_fetchMock.Calls);
    }

    [Theory]
    [MemberData(nameof(Operations))]
    [UpstreamTest(
        "packages/mcp/src/tool/oauth-discovery-runtime.test.ts::OAuth discovery on $name > %s endpoints::preserves an explicitly configured origin",
        Coverage = UpstreamCoverage.Partial,
        Note = RuntimeNote
    )]
    public async Task PreservesAnExplicitlyConfiguredOrigin(string operation)
    {
        _fetchMock.ResolveOnce(
            MockFetch.Json(
                new
                {
                    client_id = "example-client",
                    redirect_uris = new[] { "https://app.example.com/callback" },
                    access_token = "example-token",
                    token_type = "Bearer",
                }
            )
        );

        Assert.NotNull(await Request(operation, Issuer));
        Assert.Single(_fetchMock.Calls);
    }

    [Fact]
    [UpstreamTest(
        Id + "allows the configured resource origin",
        Coverage = UpstreamCoverage.Partial,
        Note = RuntimeNote
    )]
    public async Task AllowsTheConfiguredResourceOrigin()
    {
        _fetchMock.ResolveOnce(MockFetch.Json(ResourceMetadata));

        var metadata = await OAuth.DiscoverOAuthProtectedResourceMetadataAsync(Resource);

        Assert.Equal(Resource, metadata.Resource);
        Assert.Equal([Issuer], metadata.AuthorizationServers);
        Assert.Single(_fetchMock.Calls);
    }

    [Fact]
    [UpstreamTest(
        Id + "allows a configured authorization-server origin",
        Coverage = UpstreamCoverage.Partial,
        Note = RuntimeNote
    )]
    public async Task AllowsAConfiguredAuthorizationServerOrigin()
    {
        _fetchMock.ResolveOnce(MockFetch.Json(AuthorizationMetadata));

        var metadata = await OAuth.DiscoverAuthorizationServerMetadataAsync(
            Issuer,
            trustedOrigin: Issuer
        );

        Assert.Equal(Issuer, metadata!.Issuer);
        Assert.Equal(Issuer + "/token", metadata.TokenEndpoint);
        Assert.Single(_fetchMock.Calls);
    }

    [Theory]
    [MemberData(nameof(Discoveries))]
    [UpstreamTest(
        Id + "blocks an untrusted redirect from a configured %s origin",
        Coverage = UpstreamCoverage.Partial,
        Note = RuntimeNote
    )]
    public async Task BlocksAnUntrustedRedirectFromAConfiguredOrigin(string discovery)
    {
        _fetchMock.ResolveOnce(
            MockFetch.Status(302, [new("location", "https://discovery.example.com/metadata")])
        );

        var error = await Assert.ThrowsAsync<DownloadError>(() =>
            discovery == "resource"
                ? OAuth.DiscoverOAuthProtectedResourceMetadataAsync(Resource)
                : OAuth.DiscoverAuthorizationServerMetadataAsync(Issuer, trustedOrigin: Issuer)
        );

        Assert.Contains(RequiresCustomFetch, error.Message);
        Assert.Single(_fetchMock.Calls);
    }

    [Fact]
    [UpstreamTest(
        Id + "allows same-origin discovery redirects",
        Coverage = UpstreamCoverage.Partial,
        Note = RuntimeNote
    )]
    public async Task AllowsSameOriginDiscoveryRedirects()
    {
        _fetchMock
            .ResolveOnce(MockFetch.Status(302, [new("location", Issuer + "/metadata")]))
            .ResolveOnce(MockFetch.Json(AuthorizationMetadata));

        var metadata = await OAuth.DiscoverAuthorizationServerMetadataAsync(
            Issuer,
            trustedOrigin: Issuer
        );

        Assert.Equal(Issuer, metadata!.Issuer);
        Assert.Equal(2, _fetchMock.Calls.Count);
    }

    [Fact]
    [UpstreamTest(
        Id + "accepts an explicitly injected transport for untrusted discovery",
        Coverage = UpstreamCoverage.Partial,
        Note = RuntimeNote
    )]
    public async Task AcceptsAnExplicitlyInjectedTransportForUntrustedDiscovery()
    {
        var customFetch = new MockFetch().ResolveOnce(MockFetch.Json(AuthorizationMetadata));

        var metadata = await OAuth.DiscoverAuthorizationServerMetadataAsync(
            Issuer,
            fetchFn: customFetch
        );

        Assert.Equal(Issuer, metadata!.Issuer);
        Assert.Single(customFetch.Calls);
        Assert.Empty(_fetchMock.Calls);
    }

    [Fact]
    [UpstreamTest(
        Id + "does not infer browser trust from worker globals",
        Coverage = UpstreamCoverage.Partial,
        Note = "JavaScript worker globals have no .NET counterpart. Checks that discovery without a browser flag is blocked."
    )]
    public async Task DoesNotInferBrowserTrustFromWorkerGlobals()
    {
        var error = await Assert.ThrowsAsync<DownloadError>(() =>
            OAuth.DiscoverAuthorizationServerMetadataAsync(Issuer)
        );

        Assert.Contains(RequiresCustomFetch, error.Message);
        Assert.Empty(_fetchMock.Calls);
    }

    [Fact]
    [UpstreamTest(
        Id + "does not treat a window alias without a document as a browser",
        Coverage = UpstreamCoverage.Partial,
        Note = "A JavaScript window alias has no .NET counterpart. Checks that discovery without a browser flag is blocked."
    )]
    public async Task DoesNotTreatAWindowAliasWithoutADocumentAsABrowser()
    {
        var error = await Assert.ThrowsAsync<DownloadError>(() =>
            OAuth.DiscoverAuthorizationServerMetadataAsync(Issuer)
        );

        Assert.Contains(RequiresCustomFetch, error.Message);
        Assert.Empty(_fetchMock.Calls);
    }
}
