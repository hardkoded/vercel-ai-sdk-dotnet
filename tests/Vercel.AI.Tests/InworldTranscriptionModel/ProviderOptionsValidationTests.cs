// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.Util;
using static Vercel.AI.Tests.InworldTranscriptionModel.InworldTranscriptionModelTestSupport;
using InworldTranscriptionModelType = Vercel.AI.Inworld.InworldTranscriptionModel;

namespace Vercel.AI.Tests.InworldTranscriptionModel;

// .NET-only: upstream validates with zod (inworldTranscriptionModelOptionsSchema) but has no `it` for the rejection.
// Issue #2666.
public sealed class ProviderOptionsValidationTests
{
    [Theory]
    [InlineData("""{"inworld":{"audioEncoding":"WAV"}}""")]
    [InlineData("""{"inworld":{"sampleRate":9007199254740992}}""")]
    [InlineData("""{"inworld":"bad"}""")]
    [InlineData("""{"inworld":{"language":1}}""")]
    [InlineData("""{"inworld":{"sampleRate":0}}""")]
    [InlineData("""{"inworld":{"sampleRate":16000.5}}""")]
    [InlineData("""{"inworld":{"numberOfChannels":-1}}""")]
    [InlineData("""{"inworld":{"prompts":["a",2]}}""")]
    [InlineData("""{"inworld":{"includeWordTimestamps":"true"}}""")]
    [InlineData("""{"inworld":{"voiceProfile":{"topN":0}}}""")]
    [InlineData("""{"inworld":{"voiceProfile":{"allowedLabels":{"age":"young"}}}}""")]
    public async Task Invalid_provider_options_throw_InvalidArgumentError_before_the_request(
        string providerOptions
    )
    {
        var (provider, handler) = CreateProvider(Fixture("stt-word-timestamps.json"));
        var error = await Assert.ThrowsAsync<InvalidArgumentError>(() =>
            (
                (InworldTranscriptionModelType)provider.TranscriptionModel("inworld/inworld-stt-1")
            ).DoGenerateAsync(
                TranscriptionCall(providerOptions: providerOptions),
                CancellationToken.None
            )
        );
        Assert.Equal("providerOptions", error.Parameter);
        Assert.Empty(handler.Calls);
    }

    [Fact]
    public async Task Valid_provider_options_are_accepted()
    {
        var (provider, handler) = CreateProvider(Fixture("stt-word-timestamps.json"));
        await (
            (InworldTranscriptionModelType)provider.TranscriptionModel("inworld/inworld-stt-1")
        ).DoGenerateAsync(
            TranscriptionCall(
                providerOptions: """{"inworld":{"audioEncoding":"FLAC","sampleRate":16000,"prompts":["x"],"voiceProfile":{"topN":2,"allowedLabels":{"age":["a"]}}}}"""
            ),
            CancellationToken.None
        );
        Assert.Single(handler.Calls);
    }
}
