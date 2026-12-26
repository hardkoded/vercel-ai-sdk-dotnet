// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;

namespace Vercel.AI.Tests.Upstream.Google.GoogleVertexProviderEdge;

[Collection(GoogleVertexEdgeEnvironment.Name)]
public sealed class GoogleVertexProviderEdgeTests : IDisposable
{
    private const string Prefix =
        "packages/google-vertex/src/edge/google-vertex-provider-edge.test.ts::google-vertex-provider-edge::";

    private readonly string? _apiKey = Environment.GetEnvironmentVariable("GOOGLE_VERTEX_API_KEY");

    public GoogleVertexProviderEdgeTests() =>
        Environment.SetEnvironmentVariable("GOOGLE_VERTEX_API_KEY", null);

    public void Dispose() => Environment.SetEnvironmentVariable("GOOGLE_VERTEX_API_KEY", _apiKey);

    [Fact]
    [UpstreamTest(
        Prefix + "default headers function should return auth token",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Default_headers_function_should_return_auth_token()
    {
        var handler = await Generate(Options(), new FakeAuthToken()).ConfigureAwait(false);

        Assert.Equal("Bearer mock-auth-token", handler.RequestHeaders["Authorization"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use custom headers in addition to auth token when provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_custom_headers_in_addition_to_auth_token_when_provided()
    {
        var options = Options();
        options.Headers["Custom-Header"] = "custom-value";

        var handler = await Generate(options, new FakeAuthToken()).ConfigureAwait(false);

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

        await Generate(Options(), auth).ConfigureAwait(false);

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

        await Generate(options, auth).ConfigureAwait(false);

        var credentials = Assert.Single(auth.Calls);
        Assert.Equal("test@example.com", credentials!.ClientEmail);
        Assert.Equal("test-key", credentials.PrivateKey);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass options through to base provider when apiKey is provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_options_through_to_base_provider_when_apiKey_is_provided()
    {
        var auth = new FakeAuthToken();

        var handler = await Generate(
                new VertexOptions { ApiKey = "test-api-key", UpstreamRoutes = true },
                auth
            )
            .ConfigureAwait(false);

        Assert.Equal("test-api-key", handler.RequestHeaders["x-goog-api-key"]);
        Assert.False(handler.RequestHeaders.ContainsKey("Authorization"));
        Assert.Empty(auth.Calls);
    }

    private static VertexOptions Options() => new() { Project = "test-project" };

    private static async Task<RecordingHandler> Generate(VertexOptions options, FakeAuthToken auth)
    {
        var handler = new RecordingHandler();
        await GoogleVertexEdge
            .CreateGoogleVertex(options, handler, auth.Generate)
            .LanguageModel("gemini-2.5-flash")
            .DoGenerateAsync(GoogleTestSupport.Hello(), CancellationToken.None)
            .ConfigureAwait(false);
        return handler;
    }
}
