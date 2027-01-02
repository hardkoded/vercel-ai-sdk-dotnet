// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.Google.GoogleVertexMaasProviderEdge;

public sealed class GoogleVertexMaasProviderEdgeTests
{
    private const string Prefix =
        "packages/google-vertex/src/maas/edge/google-vertex-maas-provider-edge.test.ts::google-vertex-maas-provider-edge::";
    private const string ChatResponse =
        "{\"id\":\"chatcmpl-1\",\"choices\":[{\"index\":0,\"message\":{\"role\":\"assistant\",\"content\":\"ok\"},\"finish_reason\":\"stop\"}],\"usage\":{\"prompt_tokens\":1,\"completion_tokens\":1}}";
    private const string Endpoint =
        "https://aiplatform.googleapis.com/v1/projects/test-project/locations/global/endpoints/openapi/chat/completions";

    [Fact]
    [UpstreamTest(
        Prefix + "should create provider with auth wrapper",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_create_provider_with_auth_wrapper()
    {
        var handler = Handler();
        var auth = new FakeAuthToken();

        var provider = GoogleVertexEdge.CreateGoogleVertexMaas(Options(), handler, auth.Generate);
        Assert.NotNull(provider);
        Assert.Equal(0, handler.Calls);
        Assert.Empty(auth.Calls);

        await Generate(provider.LanguageModel(ModelId)).ConfigureAwait(false);

        Assert.Equal(Endpoint, handler.Uris.Single());
        Assert.Single(auth.Calls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should generate auth token and add to request headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_generate_auth_token_and_add_to_request_headers()
    {
        var handler = Handler();
        var auth = new FakeAuthToken();

        await Generate(Model(Options(), handler, auth)).ConfigureAwait(false);

        Assert.Null(Assert.Single(auth.Calls));
        Assert.Equal(Endpoint, handler.Uris.Single());
        Assert.Equal("POST", handler.Method);
        Assert.Equal("Bearer mock-auth-token", handler.RequestHeaders["Authorization"]);
        Assert.StartsWith("application/json", handler.RequestHeaders["Content-Type"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass googleCredentials to generateAuthToken",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_googleCredentials_to_generateAuthToken()
    {
        var auth = new FakeAuthToken();
        var options = Options();
        options.GoogleCredentials = new GoogleCredentials("test@example.com", "test-key");

        await Generate(Model(options, Handler(), auth)).ConfigureAwait(false);

        var credentials = Assert.Single(auth.Calls);
        Assert.Equal("test@example.com", credentials!.ClientEmail);
        Assert.Equal("test-key", credentials.PrivateKey);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should merge custom headers with auth header",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_merge_custom_headers_with_auth_header()
    {
        var handler = Handler();
        var options = Options();
        options.Headers["X-Custom"] = "header-value";

        await Generate(Model(options, handler, new FakeAuthToken())).ConfigureAwait(false);

        Assert.Equal("header-value", handler.RequestHeaders["X-Custom"]);
        Assert.Equal("Bearer mock-auth-token", handler.RequestHeaders["Authorization"]);
        Assert.StartsWith("application/json", handler.RequestHeaders["Content-Type"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use custom fetch when provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_custom_fetch_when_provided()
    {
        var handler = Handler();

        await Generate(Model(Options(), handler, new FakeAuthToken())).ConfigureAwait(false);

        Assert.Equal(1, handler.Calls);
        Assert.Equal("Bearer mock-auth-token", handler.RequestHeaders["Authorization"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should preserve headers from init parameter",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_preserve_headers_from_init_parameter()
    {
        var handler = Handler();
        var call = GoogleTestSupport.Hello();
        call.Headers = new Dictionary<string, string?>
        {
            ["User-Agent"] = "test-agent",
            ["X-Request-ID"] = "test-id",
        };

        await Model(Options(), handler, new FakeAuthToken())
            .DoGenerateAsync(call, CancellationToken.None)
            .ConfigureAwait(false);

        // Upstream calls the provider's fetch. Here the request goes through the model, which appends its suffixes.
        Assert.StartsWith("test-agent", handler.RequestHeaders["User-Agent"]);
        Assert.Equal("test-id", handler.RequestHeaders["X-Request-ID"]);
        Assert.Equal("Bearer mock-auth-token", handler.RequestHeaders["Authorization"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not send credentials or custom headers to other origins",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_send_credentials_or_custom_headers_to_other_origins()
    {
        var api = new RecordingHandler
        {
            ResponseText = "{\"data\":[{\"url\":\"https://other.example/image.png\"}]}",
        };
        var downloads = new RecordingHandler { MediaType = "image/png", ResponseText = "png" };
        var auth = new FakeAuthToken();
        var options = Options();
        options.Headers["X-Custom-Header"] = "custom-value";
        using var downloadClient = new HttpClient(downloads);
        options.DownloadHttpClient = downloadClient;

        await GoogleVertexEdge
            .CreateGoogleVertexMaas(options, api, auth.Generate)
            .ImageModel("test-model")
            .DoGenerateAsync(
                new ImageCallOptions("A small blue square") { Count = 1 },
                CancellationToken.None
            )
            .ConfigureAwait(false);

        Assert.Equal("https://other.example/image.png", downloads.Uris.Single());
        Assert.False(downloads.RequestHeaders.ContainsKey("Authorization"));
        Assert.False(downloads.RequestHeaders.ContainsKey("X-Custom-Header"));
        Assert.Single(auth.Calls);
    }

    private const string ModelId = "meta/llama-3.1-8b-instruct-maas";

    private static RecordingHandler Handler() => new() { ResponseText = ChatResponse };

    private static GoogleVertexPartnerOptions Options() => new() { Project = "test-project" };

    private static ILanguageModel Model(
        GoogleVertexPartnerOptions options,
        RecordingHandler handler,
        FakeAuthToken auth
    ) =>
        GoogleVertexEdge
            .CreateGoogleVertexMaas(options, handler, auth.Generate)
            .LanguageModel(ModelId);

    private static Task<LanguageModelGenerateResult> Generate(ILanguageModel model) =>
        model.DoGenerateAsync(GoogleTestSupport.Hello(), CancellationToken.None);
}
