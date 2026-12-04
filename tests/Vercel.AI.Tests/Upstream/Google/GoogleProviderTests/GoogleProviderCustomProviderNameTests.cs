// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using static Vercel.AI.Tests.Upstream.Google.GoogleProviderTests.GoogleProviderTestSupport;

namespace Vercel.AI.Tests.Upstream.Google.GoogleProviderTests;

/// <summary>Port of <c>google-provider.test.ts</c> &gt; <c>google provider - custom provider name</c>.</summary>
public sealed class GoogleProviderCustomProviderNameTests
{
    private const string Prefix =
        "packages/google/src/google-provider.test.ts::google provider - custom provider name::";

    [Fact]
    [UpstreamTest(
        Prefix + "should use custom provider name when specified",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_use_custom_provider_name_when_specified()
    {
        var (provider, _) = Create(options => options.Name = "my-gemini-proxy");

        var model = provider.LanguageModel("gemini-pro");

        Assert.Equal("gemini-pro", model.ModelId);
        Assert.Equal("my-gemini-proxy", model.Provider);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should default to google.generative-ai when name not specified",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_default_to_google_generative_ai_when_name_not_specified()
    {
        var (provider, _) = Create();

        var model = provider.LanguageModel("gemini-pro");

        Assert.Equal("google.generative-ai", model.Provider);
    }
}
