// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ElevenLabs;
using Vercel.AI.Operations;
using Vercel.AI.Tests.MoreProviders;

namespace Vercel.AI.Tests.ElevenLabsTranscriptionModel;

/// <summary>Port of <c>elevenlabs-transcription-model.test.ts</c> &gt; <c>doGenerate</c>.</summary>
public sealed class DoGenerateTests
{
    private const string Prefix =
        "packages/elevenlabs/src/elevenlabs-transcription-model.test.ts::doGenerate::";

    [Theory]
    [InlineData("scribe_v2_realtime")]
    [InlineData("scribe_v3_live")]
    [UpstreamTest(
        Prefix + "should reject %s for non-streaming transcription",
        Coverage = UpstreamCoverage.Covered,
        Commit = "fd3d9336bdb71544a61ba35c8a4596bcc4379774"
    )]
    public async Task Should_reject_for_non_streaming_transcription(string modelId)
    {
        var model = (ITranscriptionCaller)
            ElevenLabsProvider
                .Create(new ElevenLabsOptions { ApiKey = "test-api-key" })
                .TranscriptionModel(modelId);

        await Assert.ThrowsAsync<UnsupportedFunctionalityException>(() =>
            model.DoGenerateAsync(Call(null), CancellationToken.None)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "warns when streaming options are passed to batch transcription",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Warns_when_streaming_options_are_passed_to_batch_transcription()
    {
        var handler = new ParityHandler(_ =>
            ParityHandler.Json(
                """{"language_code":"eng","language_probability":1,"text":"Hello"}"""
            )
        );
        var model = (ITranscriptionCaller)
            ElevenLabsProvider
                .Create(new ElevenLabsOptions { ApiKey = "test-api-key" }, handler)
                .TranscriptionModel("scribe_v1");

        var result = await model.DoGenerateAsync(
            Call("""{"elevenlabs":{"streaming":{"includeTimestamps":true}}}"""),
            CancellationToken.None
        );

        var warning = Assert.Single(result.Warnings);
        Assert.Equal("unsupported", warning.Type);
        Assert.Equal("providerOptions.elevenlabs.streaming", warning.Feature);
        Assert.Equal(
            "ElevenLabs batch transcription does not support streaming options.",
            warning.Details
        );
    }

    private static TranscriptionModelCall Call(string? providerOptions) =>
        new(
            new byte[] { 1, 2, 3 },
            "audio/wav",
            providerOptions is null
                ? null
                : OperationJson.ToDictionary(
                    System.Text.Json.JsonDocument.Parse(providerOptions).RootElement.Clone()
                ),
            new Dictionary<string, string>(),
            CancellationToken.None
        );
}
