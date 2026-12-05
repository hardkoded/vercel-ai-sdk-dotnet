// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;

namespace Vercel.AI.Tests.Upstream.Google.GoogleVertexAnthropicProviderNode;

/// <summary>Port of <c>google-vertex-anthropic-provider-node.test.ts</c> &gt; <c>google-vertex-anthropic-provider-node</c>.</summary>
public sealed class GoogleVertexAnthropicProviderNodeTests
{
    private const string Prefix =
        "packages/google-vertex/src/anthropic/google-vertex-anthropic-provider-node.test.ts::google-vertex-anthropic-provider-node::";

    private readonly List<GoogleAuthOptions?> _calls = [];

    private GoogleVertexAnthropicProvider Create(GoogleVertexAnthropicOptions options) =>
        GoogleVertexNode.CreateGoogleVertexAnthropic(options, null, authOptions =>
        {
            _calls.Add(authOptions);
            return _ => Task.FromResult<string?>("mock-auth-token");
        });

    private static Task<Dictionary<string, string?>> Headers(GoogleVertexAnthropicProvider p) =>
        p.CreateHeadersAsync([], null, null, CancellationToken.None);

    [Fact]
    [UpstreamTest(
        Prefix + "default headers function should return auth token",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Default_headers_function_should_return_auth_token()
    {
        var headers = await Headers(
                Create(
                    new GoogleVertexAnthropicOptions
                    {
                        Project = "test-project",
                        Location = "global",
                    }
                )
            )
            .ConfigureAwait(false);

        Assert.Equal("Bearer mock-auth-token", headers["Authorization"]);
        Assert.Single(headers);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use custom headers in addition to auth token when provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_custom_headers_in_addition_to_auth_token_when_provided()
    {
        var options = new GoogleVertexAnthropicOptions
        {
            Project = "test-project",
            Location = "global",
        };
        options.Headers["Custom-Header"] = "custom-value";

        var headers = await Headers(Create(options)).ConfigureAwait(false);

        Assert.Equal("Bearer mock-auth-token", headers["Authorization"]);
        Assert.Equal("custom-value", headers["Custom-Header"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "passes googleAuthOptions to createAuthTokenGenerator",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Passes_googleAuthOptions_to_createAuthTokenGenerator()
    {
        var options = new GoogleVertexAnthropicOptions
        {
            Location = "global",
            GoogleAuthOptions = new GoogleAuthOptions
            {
                Scopes = ["https://www.googleapis.com/auth/cloud-platform"],
                KeyFile = "path/to/key.json",
            },
        };

        await Headers(Create(options)).ConfigureAwait(false);

        var call = Assert.Single(_calls)!;
        Assert.Equal(["https://www.googleapis.com/auth/cloud-platform"], call.Scopes);
        Assert.Equal("path/to/key.json", call.KeyFile);
        Assert.Null(call.ProjectId);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "uses custom generateAuthToken when provided and skips the default",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Uses_custom_generateAuthToken_when_provided_and_skips_the_default()
    {
        var calls = 0;
        var options = new GoogleVertexAnthropicOptions
        {
            Project = "test-project",
            Location = "global",
            GenerateAuthToken = _ => Task.FromResult<string?>("custom-token" + ++calls),
        };

        var headers = await Headers(Create(options)).ConfigureAwait(false);

        Assert.Equal("Bearer custom-token1", headers["Authorization"]);
        Assert.Equal(1, calls);
        Assert.Empty(_calls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "merges custom generateAuthToken with user-provided headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Merges_custom_generateAuthToken_with_user_provided_headers()
    {
        var options = new GoogleVertexAnthropicOptions
        {
            Project = "test-project",
            Location = "global",
            GenerateAuthToken = _ => Task.FromResult<string?>("custom-token"),
        };
        options.Headers["Custom-Header"] = "custom-value";

        var headers = await Headers(Create(options)).ConfigureAwait(false);

        Assert.Equal("Bearer custom-token", headers["Authorization"]);
        Assert.Equal("custom-value", headers["Custom-Header"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "invokes custom generateAuthToken on each headers resolution",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Invokes_custom_generateAuthToken_on_each_headers_resolution()
    {
        var calls = 0;
        var options = new GoogleVertexAnthropicOptions
        {
            Project = "test-project",
            Location = "global",
            GenerateAuthToken = _ => Task.FromResult<string?>("token-" + ++calls),
        };
        var provider = Create(options);

        var first = await Headers(provider).ConfigureAwait(false);
        var second = await Headers(provider).ConfigureAwait(false);

        Assert.Equal("Bearer token-1", first["Authorization"]);
        Assert.Equal("Bearer token-2", second["Authorization"]);
        Assert.Equal(2, calls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "propagates errors thrown from custom generateAuthToken",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Propagates_errors_thrown_from_custom_generateAuthToken()
    {
        var options = new GoogleVertexAnthropicOptions
        {
            Project = "test-project",
            Location = "global",
            GenerateAuthToken = _ => throw new InvalidOperationException("token mint failed"),
        };

        var error = await Assert
            .ThrowsAsync<InvalidOperationException>(() => Headers(Create(options)))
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
        var options = new GoogleVertexAnthropicOptions
        {
            Project = "test-project",
            Location = "global",
            GenerateAuthToken = _ => Task.FromResult<string?>("custom-token"),
        };
        options.Headers["Authorization"] = "Bearer user-override";

        var headers = await Headers(Create(options)).ConfigureAwait(false);

        Assert.Equal("Bearer user-override", headers["Authorization"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "accepts a generateAuthToken that returns null (matches default signature)",
        Coverage = UpstreamCoverage.Partial,
        Note = "Upstream accepts the null return and sends 'Bearer null'. The port accepts the null-returning signature but throws InvalidOperationException when the token is null, like the Application Default Credentials default. Decided in #2315; see COMPATIBILITY.md."
    )]
    public async Task Accepts_a_generateAuthToken_that_returns_null_matches_default_signature()
    {
        var options = new GoogleVertexAnthropicOptions
        {
            Project = "test-project",
            Location = "global",
            GenerateAuthToken = _ => Task.FromResult<string?>(null),
        };

        var error = await Assert
            .ThrowsAsync<InvalidOperationException>(() => Headers(Create(options)))
            .ConfigureAwait(false);

        Assert.Equal("GenerateAuthToken returned no access token.", error.Message);

        // An explicit Authorization header wins over the generated token, so it satisfies the request without a token.
        options.Headers["Authorization"] = "Bearer user-override";
        var headers = await Headers(Create(options)).ConfigureAwait(false);
        Assert.Equal("Bearer user-override", headers["Authorization"]);

        // A present null Authorization header suppresses the generated token (and does not throw).
        options.Headers["Authorization"] = null;
        var suppressed = await Headers(Create(options)).ConfigureAwait(false);
        Assert.Null(suppressed["Authorization"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "creates the auth token generator once per provider instance",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Creates_the_auth_token_generator_once_per_provider_instance()
    {
        var provider = Create(
            new GoogleVertexAnthropicOptions { Project = "test-project", Location = "global" }
        );

        Assert.Single(_calls);

        await Headers(provider).ConfigureAwait(false);
        await Headers(provider).ConfigureAwait(false);

        Assert.Single(_calls);
    }
}
