// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.Google.GoogleVertexXaiProviderEdge;

public sealed class GoogleVertexXaiProviderEdgeTests
{
    private const string Prefix =
        "packages/google-vertex/src/xai/edge/google-vertex-xai-provider-edge.test.ts::google-vertex-xai-provider-edge::";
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

        var provider = GoogleVertexEdge.CreateGoogleVertexXai(Options(), handler, auth.Generate);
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

    private const string ModelId = "xai/grok-4.1-fast-reasoning";

    private static RecordingHandler Handler() => new() { ResponseText = ChatResponse };

    private static GoogleVertexPartnerOptions Options() => new() { Project = "test-project" };

    private static ILanguageModel Model(
        GoogleVertexPartnerOptions options,
        RecordingHandler handler,
        FakeAuthToken auth
    ) =>
        GoogleVertexEdge
            .CreateGoogleVertexXai(options, handler, auth.Generate)
            .LanguageModel(ModelId);

    private static Task<LanguageModelGenerateResult> Generate(ILanguageModel model) =>
        model.DoGenerateAsync(GoogleTestSupport.Hello(), CancellationToken.None);
}
