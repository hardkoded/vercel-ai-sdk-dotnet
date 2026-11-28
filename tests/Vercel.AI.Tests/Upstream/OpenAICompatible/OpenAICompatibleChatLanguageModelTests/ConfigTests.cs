// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenAICompatible;
using static Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests.OpenAICompatibleChatTestSupport;

namespace Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests;

/// <summary>Port of <c>openai-compatible-chat-language-model.test.ts</c> &gt; <c>config</c>.</summary>
public sealed class ConfigTests
{
    private const string Prefix =
        "packages/openai-compatible/src/chat/openai-compatible-chat-language-model.test.ts::config::";

    [Fact]
    [UpstreamTest(
        Prefix + "should extract base name from provider string",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_extract_base_name_from_provider_string()
    {
        var provider = CreateProvider(new JsonValueHandler("{}"));

        var model = new OpenAICompatibleLanguageModel(provider, "gpt-5", "anthropic.beta");

        Assert.Equal("anthropic", model.ProviderOptionsName);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle provider without dot notation",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_provider_without_dot_notation()
    {
        var provider = CreateProvider(new JsonValueHandler("{}"));

        var model = new OpenAICompatibleLanguageModel(provider, "gpt-5", "openai");

        Assert.Equal("openai", model.ProviderOptionsName);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should return empty for empty provider",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_return_empty_for_empty_provider()
    {
        var provider = CreateProvider(new JsonValueHandler("{}"));

        var model = new OpenAICompatibleLanguageModel(provider, "gpt-5", "");

        Assert.Equal("", model.ProviderOptionsName);
    }
}
