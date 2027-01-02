// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;

namespace Vercel.AI.Tests.Upstream.Google.GoogleVertexMaasProviderNode;

/// <summary>Port of <c>google-vertex-maas-provider-node.test.ts</c> &gt; <c>google-vertex-maas-provider-node</c>.</summary>
public sealed class GoogleVertexMaasProviderNodeTests
{
    private const string Prefix =
        "packages/google-vertex/src/maas/google-vertex-maas-provider-node.test.ts::google-vertex-maas-provider-node::";
    private const string ChatResponse =
        "{\"id\":\"chatcmpl-1\",\"choices\":[{\"index\":0,\"message\":{\"role\":\"assistant\",\"content\":\"ok\"},\"finish_reason\":\"stop\"}],\"usage\":{\"prompt_tokens\":1,\"completion_tokens\":1}}";
    private const string Endpoint =
        "https://aiplatform.googleapis.com/v1/projects/test-project/locations/global/endpoints/openapi/chat/completions";

    private readonly List<GoogleAuthOptions?> _calls = [];
    private int _tokenCalls;

    private GoogleVertexMaasProvider Create(
        GoogleVertexPartnerOptions options,
        RecordingHandler? handler = null
    ) => GoogleVertexNode.CreateGoogleVertexMaas(options, handler, authOptions =>
        {
            _calls.Add(authOptions);
            return _ => Task.FromResult<string?>("mock-auth-token-" + ++_tokenCalls);
        });

    private static Task<Vercel.AI.Provider.LanguageModelGenerateResult> Generate(
        GoogleVertexMaasProvider provider
    ) =>
        provider
            .LanguageModel("meta/llama-4-maverick-17b-128e-instruct-maas")
            .DoGenerateAsync(GoogleTestSupport.Hello(), CancellationToken.None);

    [Fact]
    [UpstreamTest(
        Prefix + "should create provider with auth wrapper",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_create_provider_with_auth_wrapper()
    {
        var handler = new RecordingHandler { ResponseText = ChatResponse };

        var provider = Create(new GoogleVertexPartnerOptions { Project = "test-project" }, handler);

        Assert.NotNull(provider);
        Assert.Equal(0, handler.Calls);
        await Generate(provider).ConfigureAwait(false);
        Assert.Equal(Endpoint, handler.Uris.Single());
        Assert.Equal("Bearer mock-auth-token-1", handler.RequestHeaders["Authorization"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should generate auth token and add to request headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_generate_auth_token_and_add_to_request_headers()
    {
        var handler = new RecordingHandler { ResponseText = ChatResponse };
        var provider = Create(new GoogleVertexPartnerOptions { Project = "test-project" }, handler);

        await Generate(provider).ConfigureAwait(false);

        var call = Assert.Single(_calls);
        Assert.Null(call);
        Assert.Equal(1, _tokenCalls);
        Assert.Equal("Bearer mock-auth-token-1", handler.RequestHeaders["Authorization"]);
        Assert.StartsWith("application/json", handler.RequestHeaders["Content-Type"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass googleAuthOptions to createAuthTokenGenerator",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_googleAuthOptions_to_createAuthTokenGenerator()
    {
        var handler = new RecordingHandler { ResponseText = ChatResponse };
        var googleAuthOptions = new GoogleAuthOptions { Scopes = ["test-scope"] };
        var provider = Create(
            new GoogleVertexPartnerOptions
            {
                Project = "test-project",
                GoogleAuthOptions = googleAuthOptions,
            },
            handler
        );

        await Generate(provider).ConfigureAwait(false);

        Assert.Same(googleAuthOptions, Assert.Single(_calls));
        Assert.Equal(1, _tokenCalls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should merge custom headers with auth header",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_merge_custom_headers_with_auth_header()
    {
        var handler = new RecordingHandler { ResponseText = ChatResponse };
        var options = new GoogleVertexPartnerOptions { Project = "test-project" };
        options.Headers["X-Custom"] = "header-value";
        var provider = Create(options, handler);

        await Generate(provider).ConfigureAwait(false);

        Assert.Equal("header-value", handler.RequestHeaders["X-Custom"]);
        Assert.Equal("Bearer mock-auth-token-1", handler.RequestHeaders["Authorization"]);
        Assert.StartsWith("application/json", handler.RequestHeaders["Content-Type"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use custom fetch when provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_custom_fetch_when_provided()
    {
        var handler = new RecordingHandler { ResponseText = ChatResponse };
        var provider = Create(new GoogleVertexPartnerOptions { Project = "test-project" }, handler);

        var result = await Generate(provider).ConfigureAwait(false);

        Assert.Equal(1, handler.Calls);
        Assert.Equal("Bearer mock-auth-token-1", handler.RequestHeaders["Authorization"]);
        Assert.NotEmpty(result.Content);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "creates the auth token generator once per provider instance",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Creates_the_auth_token_generator_once_per_provider_instance()
    {
        var handler = new RecordingHandler { ResponseText = ChatResponse };
        var provider = Create(new GoogleVertexPartnerOptions { Project = "test-project" }, handler);

        Assert.Single(_calls);

        await Generate(provider).ConfigureAwait(false);
        await Generate(provider).ConfigureAwait(false);

        Assert.Single(_calls);
        Assert.Equal(2, _tokenCalls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should preserve headers from init parameter",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_preserve_headers_from_init_parameter()
    {
        var handler = new RecordingHandler { ResponseText = ChatResponse };
        var provider = Create(new GoogleVertexPartnerOptions { Project = "test-project" }, handler);
        var call = GoogleTestSupport.Hello();
        call.Headers = new Dictionary<string, string?>
        {
            ["User-Agent"] = "test-agent",
            ["X-Request-ID"] = "test-id",
        };

        await provider
            .LanguageModel("meta/llama-4-maverick-17b-128e-instruct-maas")
            .DoGenerateAsync(call, CancellationToken.None)
            .ConfigureAwait(false);

        // Upstream calls the provider's fetch. Here the request goes through the model, which appends its suffixes.
        Assert.StartsWith("test-agent", handler.RequestHeaders["User-Agent"]);
        Assert.Equal("test-id", handler.RequestHeaders["X-Request-ID"]);
        Assert.Equal("Bearer mock-auth-token-1", handler.RequestHeaders["Authorization"]);
    }
}
