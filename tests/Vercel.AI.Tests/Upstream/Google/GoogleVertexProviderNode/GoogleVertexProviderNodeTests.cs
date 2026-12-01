// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;

namespace Vercel.AI.Tests.Upstream.Google.GoogleVertexProviderNode;

/// <summary>Port of <c>google-vertex-provider.test.ts</c> &gt; <c>google-vertex-provider</c>.</summary>
public sealed class GoogleVertexProviderNodeTests : IDisposable
{
    private readonly List<GoogleAuthOptions?> _calls = [];

    public GoogleVertexProviderNodeTests()
    {
        Environment.SetEnvironmentVariable("GOOGLE_VERTEX_API_KEY", null);
    }

    public void Dispose() => Environment.SetEnvironmentVariable("GOOGLE_VERTEX_API_KEY", null);

    [Fact]
    [UpstreamTest(
        "packages/google-vertex/src/google-vertex-provider.test.ts::google-vertex-provider::default headers function should return auth token",
        Coverage = UpstreamCoverage.Partial
    )]
    public async Task Partial_Default_headers_function_should_return_auth_token()
    {
        var provider = Create(new VertexOptions { Project = "test-project" });

        var headers = await provider.HeadersAsync(default);

        Assert.Equal("Bearer mock-auth-token", headers["Authorization"]);
    }

    [Fact]
    [UpstreamTest(
        "packages/google-vertex/src/google-vertex-provider.test.ts::google-vertex-provider::should use custom headers in addition to auth token when provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_custom_headers_in_addition_to_auth_token_when_provided()
    {
        var options = new VertexOptions { Project = "test-project" };
        options.Headers["Custom-Header"] = "custom-value";
        var provider = Create(options);

        var headers = await provider.HeadersAsync(default);

        Assert.Equal("Bearer mock-auth-token", headers["Authorization"]);
        Assert.Equal("custom-value", headers["Custom-Header"]);
    }

    [Fact]
    [UpstreamTest(
        "packages/google-vertex/src/google-vertex-provider.test.ts::google-vertex-provider::passes googleAuthOptions to createAuthTokenGenerator",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Passes_googleAuthOptions_to_createAuthTokenGenerator()
    {
        var provider = Create(
            new VertexOptions
            {
                GoogleAuthOptions = new GoogleAuthOptions
                {
                    Scopes = ["https://www.googleapis.com/auth/cloud-platform"],
                    KeyFile = "path/to/key.json",
                },
            }
        );
        await provider.HeadersAsync(default);

        var call = Assert.Single(_calls)!;
        Assert.Equal(["https://www.googleapis.com/auth/cloud-platform"], call.Scopes);
        Assert.Equal("path/to/key.json", call.KeyFile);
        Assert.Null(call.ProjectId);
    }

    [Fact]
    [UpstreamTest(
        "packages/google-vertex/src/google-vertex-provider.test.ts::google-vertex-provider::passes project to createAuthTokenGenerator as projectId",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Passes_project_to_createAuthTokenGenerator_as_projectId()
    {
        var provider = Create(new VertexOptions { Project = "test-project" });
        await provider.HeadersAsync(default);

        var call = Assert.Single(_calls)!;
        Assert.Equal("test-project", call.ProjectId);
        Assert.Null(call.KeyFile);
        Assert.Null(call.Scopes);
    }

    [Fact]
    [UpstreamTest(
        "packages/google-vertex/src/google-vertex-provider.test.ts::google-vertex-provider::does not override explicit googleAuthOptions projectId",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_override_explicit_googleAuthOptions_projectId()
    {
        var provider = Create(
            new VertexOptions
            {
                Project = "provider-project",
                GoogleAuthOptions = new GoogleAuthOptions
                {
                    ProjectId = "auth-project",
                    KeyFile = "path/to/key.json",
                },
            }
        );
        await provider.HeadersAsync(default);

        var call = Assert.Single(_calls)!;
        Assert.Equal("auth-project", call.ProjectId);
        Assert.Equal("path/to/key.json", call.KeyFile);
    }

    [Fact]
    [UpstreamTest(
        "packages/google-vertex/src/google-vertex-provider.test.ts::google-vertex-provider::should pass options through to base provider when apiKey is provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_options_through_to_base_provider_when_apiKey_is_provided()
    {
        var provider = Create(new VertexOptions { ApiKey = "test-api-key" });

        Assert.Equal("test-api-key", await provider.Options.ApiKey!.ResolveAsync());
        Assert.Null(provider.Vertex.GenerateAuthToken);
        Assert.Empty(_calls);
    }

    [Fact]
    [UpstreamTest(
        "packages/google-vertex/src/google-vertex-provider.test.ts::google-vertex-provider::creates the auth token generator once per provider instance",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Creates_the_auth_token_generator_once_per_provider_instance()
    {
        var provider = Create(new VertexOptions { Project = "test-project" });

        Assert.Single(_calls);
        await provider.HeadersAsync(default);
        await provider.HeadersAsync(default);
        Assert.Single(_calls);
    }

    private GoogleVertexProvider Create(VertexOptions options) =>
        GoogleVertexNode.CreateGoogleVertex(
            options,
            null,
            authOptions =>
            {
                _calls.Add(authOptions);
                return _ => Task.FromResult<string?>("mock-auth-token");
            }
        );
}
