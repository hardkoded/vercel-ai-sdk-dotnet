// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;

namespace Vercel.AI.Tests.Upstream.Google.GoogleVertexAuthGoogleAuthLibrary;

/// <summary>Port of <c>google-vertex-auth-google-auth-library.test.ts</c> &gt; <c>createAuthTokenGenerator</c>.</summary>
public sealed class CreateAuthTokenGeneratorTests
{
    private const string Scope = "https://www.googleapis.com/auth/cloud-platform";

    [Fact]
    [UpstreamTest(
        "packages/google-vertex/src/google-vertex-auth-google-auth-library.test.ts::createAuthTokenGenerator::should generate a valid auth token",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_generate_a_valid_auth_token()
    {
        var mock = new MockGoogleAuth("mocked-token");
        var generate = GoogleAuthLibrary.CreateAuthTokenGenerator(null, mock.Create);

        Assert.Equal("mocked-token", await generate(default));
    }

    [Fact]
    [UpstreamTest(
        "packages/google-vertex/src/google-vertex-auth-google-auth-library.test.ts::createAuthTokenGenerator::should return null if no token is received",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_return_null_if_no_token_is_received()
    {
        var mock = new MockGoogleAuth(null);
        var generate = GoogleAuthLibrary.CreateAuthTokenGenerator(null, mock.Create);

        Assert.Null(await generate(default));
    }

    [Fact]
    [UpstreamTest(
        "packages/google-vertex/src/google-vertex-auth-google-auth-library.test.ts::createAuthTokenGenerator::should create a new auth instance with provided options",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_create_a_new_auth_instance_with_provided_options()
    {
        var mock = new MockGoogleAuth("t");
        GoogleAuthLibrary.CreateAuthTokenGenerator(
            new GoogleAuthOptions { KeyFile = "test-key.json" },
            mock.Create
        );

        var options = Assert.Single(mock.Options);
        Assert.Equal([Scope], options.Scopes);
        Assert.Equal("test-key.json", options.KeyFile);
    }

    [Fact]
    [UpstreamTest(
        "packages/google-vertex/src/google-vertex-auth-google-auth-library.test.ts::createAuthTokenGenerator::should create only one GoogleAuth instance for repeated calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_create_only_one_GoogleAuth_instance_for_repeated_calls()
    {
        var mock = new MockGoogleAuth("t");
        var generate = GoogleAuthLibrary.CreateAuthTokenGenerator(null, mock.Create);

        await generate(default);
        await generate(default);

        Assert.Single(mock.Options);
    }

    [Fact]
    [UpstreamTest(
        "packages/google-vertex/src/google-vertex-auth-google-auth-library.test.ts::createAuthTokenGenerator::should create independent generators for separate option sets",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_create_independent_generators_for_separate_option_sets()
    {
        var mock = new MockGoogleAuth("t");
        var first = GoogleAuthLibrary.CreateAuthTokenGenerator(
            new GoogleAuthOptions { KeyFile = "first-key.json" },
            mock.Create
        );
        var second = GoogleAuthLibrary.CreateAuthTokenGenerator(
            new GoogleAuthOptions { KeyFile = "second-key.json" },
            mock.Create
        );

        await first(default);
        await second(default);

        Assert.Equal(2, mock.Options.Count);
        Assert.Equal("first-key.json", mock.Options[0].KeyFile);
        Assert.Equal([Scope], mock.Options[0].Scopes);
        Assert.Equal("second-key.json", mock.Options[1].KeyFile);
        Assert.Equal([Scope], mock.Options[1].Scopes);
    }

    private sealed class MockGoogleAuth(string? token) : IGoogleAuth
    {
        public List<GoogleAuthOptions> Options { get; } = [];

        public IGoogleAuth Create(GoogleAuthOptions options)
        {
            Options.Add(options);
            return this;
        }

        public Task<string?> GetAccessTokenAsync(CancellationToken cancellationToken) =>
            Task.FromResult(token);
    }
}
