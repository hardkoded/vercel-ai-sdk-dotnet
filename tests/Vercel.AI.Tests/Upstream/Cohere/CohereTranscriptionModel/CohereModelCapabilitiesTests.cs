// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Cohere;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.Cohere.CohereTranscriptionModel;

/// <summary>Port of <c>cohere-transcription-model.test.ts</c> &gt; <c>cohereModelCapabilities</c>.</summary>
public sealed class CohereModelCapabilitiesTests
{
    private const string Suite =
        "packages/cohere/src/transcription/cohere-transcription-model.test.ts::cohereModelCapabilities::";

    private const string LanguageDescription =
        "Input audio language in ISO-639-1 format, or 'auto' to detect it.";
    private const string TemperatureDescription = "Sampling temperature, between zero and one.";
    private const string TranscriptModeDescription =
        "Verbatim transcript, or a clean one without disfluencies.";

    [Fact]
    [UpstreamTest(
        Suite + "should describe a model with every transcription feature",
        Coverage = UpstreamCoverage.Covered,
        Commit = "6ea5863234503c0258bcb99eda4619ed3ee27a80"
    )]
    public void Should_describe_a_model_with_every_transcription_feature()
    {
        var result = CohereModelCapabilitiesLookup.Get("cohere-transcribe-2.0")!;

        Assert.Equal("cohere", result.Provider);
        Assert.Equal("cohere-transcribe-2.0", result.ModelId);
        Assert.Equal(new[] { "transcription" }, result.Endpoints.Keys);
        var endpoint = result.Endpoints["transcription"];
        Assert.Equal("transcription", endpoint.Operation);
        var capabilities = (CohereTranscriptionCapabilities)endpoint.Capabilities.Transcription!;
        Assert.True(capabilities.CleanTranscripts.IsSupported);
        Assert.True(capabilities.Duration.IsSupported);
        Assert.Equal(
            "Returned when a language code is requested. A language detected with 'auto' is not reported.",
            capabilities.Language.Condition
        );
        Assert.True(capabilities.LanguageDetection.IsSupported);
        AssertUnsupported(capabilities.Segments);
        AssertUnsupported(capabilities.Streaming);
        Assert.True(capabilities.Transcription.IsSupported);
        Assert.True(capabilities.WordTimestamps.IsSupported);

        var options = endpoint.ProviderOptions!;
        Assert.Equal(3, options.Count);
        Assert.Equal(LanguageDescription, options["language"].Description);
        Assert.True(options["language"].Support.IsSupported);
        Assert.Equal(TemperatureDescription, options["temperature"].Description);
        Assert.True(options["temperature"].Support.IsSupported);
        Assert.Equal(TranscriptModeDescription, options["transcriptMode"].Description);
        Assert.True(options["transcriptMode"].Support.IsSupported);
    }

    [Fact]
    [UpstreamTest(
        Suite
            + "should describe a model without language detection and the verbose response format",
        Coverage = UpstreamCoverage.Covered,
        Commit = "6ea5863234503c0258bcb99eda4619ed3ee27a80"
    )]
    public void Should_describe_a_model_without_language_detection_and_the_verbose_response_format()
    {
        var result = CohereModelCapabilitiesLookup.Get("cohere-transcribe-03-2026")!;

        Assert.Equal("cohere", result.Provider);
        Assert.Equal("cohere-transcribe-03-2026", result.ModelId);
        Assert.Equal(new[] { "transcription" }, result.Endpoints.Keys);
        var endpoint = result.Endpoints["transcription"];
        Assert.Equal("transcription", endpoint.Operation);
        var capabilities = (CohereTranscriptionCapabilities)endpoint.Capabilities.Transcription!;
        AssertUnsupported(capabilities.CleanTranscripts);
        AssertUnsupported(capabilities.Duration);
        AssertUnsupported(capabilities.Language);
        AssertUnsupported(capabilities.LanguageDetection);
        AssertUnsupported(capabilities.Segments);
        AssertUnsupported(capabilities.Streaming);
        Assert.True(capabilities.Transcription.IsSupported);
        AssertUnsupported(capabilities.WordTimestamps);

        var options = endpoint.ProviderOptions!;
        Assert.Equal(3, options.Count);
        Assert.Equal(LanguageDescription, options["language"].Description);
        Assert.Equal(
            "Required: the model does not detect the language automatically.",
            options["language"].Support.Condition
        );
        Assert.Equal(TemperatureDescription, options["temperature"].Description);
        Assert.True(options["temperature"].Support.IsSupported);
        Assert.Equal(TranscriptModeDescription, options["transcriptMode"].Description);
        Assert.Equal("Only 'verbatim' is supported.", options["transcriptMode"].Support.Condition);
    }

    private static void AssertUnsupported(ModelCapability capability)
    {
        Assert.False(capability.IsSupported);
        Assert.False(capability.IsUnknown);
        Assert.Null(capability.Condition);
    }
}
