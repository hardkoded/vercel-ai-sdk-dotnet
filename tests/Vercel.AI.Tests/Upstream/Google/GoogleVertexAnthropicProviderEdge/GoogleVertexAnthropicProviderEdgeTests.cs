// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.Google.GoogleVertexAnthropicProviderEdge;

public sealed class GoogleVertexAnthropicProviderEdgeTests
{
    private const string Prefix =
        "packages/google-vertex/src/anthropic/edge/google-vertex-anthropic-provider-edge.test.ts::google-vertex-anthropic-provider-edge::";
    private const string AnthropicResponse =
        "{\"type\":\"message\",\"id\":\"msg_1\",\"content\":[{\"type\":\"text\",\"text\":\"ok\"}],\"stop_reason\":\"end_turn\",\"usage\":{\"input_tokens\":1,\"output_tokens\":1}}";

    [Fact]
    [UpstreamTest(
        Prefix + "default headers function should return auth token",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Default_headers_function_should_return_auth_token()
    {
        var handler = Handler();

        await Generate(Model(Options(), handler, new FakeAuthToken())).ConfigureAwait(false);

        Assert.Equal("Bearer mock-auth-token", handler.RequestHeaders["Authorization"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use custom headers in addition to auth token when provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_custom_headers_in_addition_to_auth_token_when_provided()
    {
        var handler = Handler();
        var options = Options();
        options.Headers["Custom-Header"] = "custom-value";

        await Generate(Model(options, handler, new FakeAuthToken())).ConfigureAwait(false);

        Assert.Equal("Bearer mock-auth-token", handler.RequestHeaders["Authorization"]);
        Assert.Equal("custom-value", handler.RequestHeaders["Custom-Header"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use edge auth token generator",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_edge_auth_token_generator()
    {
        var auth = new FakeAuthToken();

        await Generate(Model(Options(), Handler(), auth)).ConfigureAwait(false);

        Assert.Single(auth.Calls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "passes googleCredentials to generateAuthToken",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Passes_googleCredentials_to_generateAuthToken()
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
        Prefix + "uses custom generateAuthToken when provided and skips the default",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Uses_custom_generateAuthToken_when_provided_and_skips_the_default()
    {
        var handler = Handler();
        var auth = new FakeAuthToken();
        var calls = 0;
        var options = Options();
        options.GenerateAuthToken = _ =>
        {
            calls++;
            return Task.FromResult<string?>("custom-token");
        };

        await Generate(Model(options, handler, auth)).ConfigureAwait(false);

        Assert.Equal("Bearer custom-token", handler.RequestHeaders["Authorization"]);
        Assert.Equal(1, calls);
        Assert.Empty(auth.Calls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "merges custom generateAuthToken with user-provided headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Merges_custom_generateAuthToken_with_user_provided_headers()
    {
        var handler = Handler();
        var options = Options();
        options.GenerateAuthToken = _ => Task.FromResult<string?>("custom-token");
        options.Headers["Custom-Header"] = "custom-value";

        await Generate(Model(options, handler, new FakeAuthToken())).ConfigureAwait(false);

        Assert.Equal("Bearer custom-token", handler.RequestHeaders["Authorization"]);
        Assert.Equal("custom-value", handler.RequestHeaders["Custom-Header"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "invokes custom generateAuthToken on each headers resolution",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Invokes_custom_generateAuthToken_on_each_headers_resolution()
    {
        var handler = Handler();
        var calls = 0;
        var options = Options();
        options.GenerateAuthToken = _ => Task.FromResult<string?>("token-" + ++calls);
        var model = Model(options, handler, new FakeAuthToken());

        await Generate(model).ConfigureAwait(false);
        Assert.Equal("Bearer token-1", handler.RequestHeaders["Authorization"]);
        await Generate(model).ConfigureAwait(false);
        Assert.Equal("Bearer token-2", handler.RequestHeaders["Authorization"]);
        Assert.Equal(2, calls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "propagates errors thrown from custom generateAuthToken",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Propagates_errors_thrown_from_custom_generateAuthToken()
    {
        var options = Options();
        options.GenerateAuthToken = _ => throw new InvalidOperationException("token mint failed");
        var model = Model(options, Handler(), new FakeAuthToken());

        var error = await Assert
            .ThrowsAsync<InvalidOperationException>(() => Generate(model))
            .ConfigureAwait(false);

        Assert.Equal("token mint failed", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "user-provided Authorization in headers overrides the generated token",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task User_provided_Authorization_in_headers_overrides_the_generated_token()
    {
        var handler = Handler();
        var options = Options();
        options.GenerateAuthToken = _ => Task.FromResult<string?>("custom-token");
        options.Headers["Authorization"] = "Bearer user-override";

        await Generate(Model(options, handler, new FakeAuthToken())).ConfigureAwait(false);

        Assert.Equal("Bearer user-override", handler.RequestHeaders["Authorization"]);
    }

    private static RecordingHandler Handler() => new() { ResponseText = AnthropicResponse };

    private static GoogleVertexAnthropicOptions Options() =>
        new() { Project = "test-project", Location = "global" };

    private static ILanguageModel Model(
        GoogleVertexAnthropicOptions options,
        RecordingHandler handler,
        FakeAuthToken auth
    ) =>
        GoogleVertexEdge
            .CreateGoogleVertexAnthropic(options, handler, auth.Generate)
            .LanguageModel("test-model-id");

    private static Task<LanguageModelGenerateResult> Generate(ILanguageModel model) =>
        model.DoGenerateAsync(GoogleTestSupport.Hello(), CancellationToken.None);
}
