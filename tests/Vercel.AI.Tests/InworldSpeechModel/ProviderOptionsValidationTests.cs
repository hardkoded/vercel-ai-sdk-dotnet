// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.Util;
using static Vercel.AI.Tests.InworldSpeechModel.InworldSpeechModelTestSupport;

namespace Vercel.AI.Tests.InworldSpeechModel;

// .NET-only: upstream validates with zod (inworldSpeechModelOptionsSchema) but has no `it` for the rejection.
// Issue #2666.
public sealed class ProviderOptionsValidationTests
{
    [Theory]
    [InlineData("""{"inworld":{"sampleRate":7999}}""")]
    [InlineData("""{"inworld":{"bitRate":9007199254740992}}""")]
    [InlineData("""{"inworld":"bad"}""")]
    [InlineData("""{"inworld":[]}""")]
    [InlineData("""{"inworld":{"sampleRate":16000.5}}""")]
    [InlineData("""{"inworld":{"sampleRate":"16000"}}""")]
    [InlineData("""{"inworld":{"bitRate":0}}""")]
    [InlineData("""{"inworld":{"temperature":2.5}}""")]
    [InlineData("""{"inworld":{"deliveryMode":"FAST"}}""")]
    [InlineData("""{"inworld":{"timestampType":"LINE"}}""")]
    [InlineData("""{"inworld":{"applyTextNormalization":"MAYBE"}}""")]
    [InlineData("""{"inworld":{"enhanceGeneration":"yes"}}""")]
    [InlineData("""{"inworld":{"synthesisContext":{"previousRequests":[{"text":1}]}}}""")]
    [InlineData("""{"inworld":{"lipsyncConfig":{"visemeSet":"OTHER"}}}""")]
    [InlineData("""{"inworld":{"pronunciationDictionarySettings":{}}}""")]
    public async Task Invalid_provider_options_throw_InvalidArgumentError_before_the_request(
        string providerOptions
    )
    {
        var (provider, handler) = CreateProvider(Fixture("tts-default.json"));
        var error = await Assert.ThrowsAsync<InvalidArgumentError>(() =>
            provider
                .SpeechModel("inworld-tts-2")
                .DoGenerateAsync(
                    SpeechCall(providerOptions: providerOptions),
                    CancellationToken.None
                )
        );
        Assert.Equal("providerOptions", error.Parameter);
        Assert.Empty(handler.Calls);
    }

    [Fact]
    public async Task Valid_provider_options_are_accepted()
    {
        var (provider, handler) = CreateProvider(Fixture("tts-default.json"));
        await provider
            .SpeechModel("inworld-tts-2")
            .DoGenerateAsync(
                SpeechCall(
                    providerOptions: """{"inworld":{"sampleRate":48000,"temperature":0,"deliveryMode":"STABLE","lipsyncConfig":{}}}"""
                ),
                CancellationToken.None
            );
        Assert.Single(handler.Calls);
    }
}
