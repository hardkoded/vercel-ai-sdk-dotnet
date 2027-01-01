// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Google;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.GoogleTranscriptionModel;

/// <summary>Port of <c>google-transcription-model.test.ts</c> &gt; <c>doGenerate</c>.</summary>
public sealed class DoGenerateTests
{
    private const string Prefix =
        "packages/google/src/transcription/google-transcription-model.test.ts::doGenerate::";
    private const string Usage =
        "{\"total_tokens\":10,\"total_input_tokens\":10,\"total_output_tokens\":0}";

    [Fact]
    [UpstreamTest(
        Prefix + "transcribes audio via the Interactions API with transcription_config",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task transcribes_audio_via_the_Interactions_API_with_transcription_config()
    {
        var handler = Server();
        var result = await DoGenerateAsync(
            handler,
            "{\"google\":{\"customVocabulary\":[\"Gemini\",\"Kubernetes\"],\"languageCodes\":[\"es-ES\"],\"mode\":\"SMART\"}}"
        );

        Assert.Equal("Hello world.", result.Text);
        JsonAssert.Equal(
            JsonNode.Parse(handler.Body),
            "{\"model\":\"gemini-3.5-transcribe\",\"input\":[{\"type\":\"audio\",\"data\":\"AQIDBA==\",\"mime_type\":\"audio/wav\"}],\"generation_config\":{\"transcription_config\":{\"language_codes\":[\"es-ES\"],\"custom_vocabulary\":[\"Gemini\",\"Kubernetes\"],\"mode\":{\"type\":\"smart\"}}}}"
        );
        Assert.Equal("test-api-key", handler.RequestHeaders["x-goog-api-key"]);
        GoogleTestSupport.JsonEqual(
            result.ProviderMetadata!.Value,
            "{\"google\":{\"usage\":" + Usage + "}}"
        );
        GoogleTestSupport.JsonEqual(result.Usage!.Value, Usage);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "maps diarization and word timestamps into the mode object",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task maps_diarization_and_word_timestamps_into_the_mode_object()
    {
        var handler = Server();
        await DoGenerateAsync(
            handler,
            "{\"google\":{\"diarization\":true,\"wordTimestamp\":true}}"
        );

        JsonAssert.Equal(
            JsonNode.Parse(handler.Body)!["generation_config"]!["transcription_config"],
            "{\"mode\":{\"type\":\"verbatim\",\"diarization_mode\":\"speaker\",\"timestamp_granularities\":[\"word\"]}}"
        );
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [UpstreamTest(
        Prefix + "passes store: %s through",
        Coverage = UpstreamCoverage.Covered,
        Commit = "b5c5004a43013fc212c9f8a8589b33d18e0db4e5"
    )]
    public async Task passes_store_through(bool store)
    {
        var handler = Server();
        await DoGenerateAsync(
            handler,
            new GoogleTranscriptionModelOptions { Store = store }.ToProviderOptions()
        );

        JsonAssert.Equal(
            JsonNode.Parse(handler.Body),
            "{\"model\":\"gemini-3.5-transcribe\",\"input\":[{\"type\":\"audio\",\"data\":\"AQIDBA==\",\"mime_type\":\"audio/wav\"}],\"store\":"
                + (store ? "true" : "false")
                + "}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "omits store when it is not set",
        Coverage = UpstreamCoverage.Covered,
        Commit = "b5c5004a43013fc212c9f8a8589b33d18e0db4e5"
    )]
    public async Task omits_store_when_it_is_not_set()
    {
        var handler = Server();
        await DoGenerateAsync(handler, "{\"google\":{\"languageCodes\":[\"en-US\"]}}");

        Assert.False(JsonNode.Parse(handler.Body)!.AsObject().ContainsKey("store"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "omits generation_config when no transcription options are set",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task omits_generation_config_when_no_transcription_options_are_set()
    {
        var handler = Server();
        await DoGenerateAsync(handler, "{}");

        Assert.False(JsonNode.Parse(handler.Body)!.AsObject().ContainsKey("generation_config"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "extracts word segments from word_info annotations",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task extracts_word_segments_from_word_info_annotations()
    {
        var handler = new RecordingHandler
        {
            ResponseText =
                "{\"id\":\"interactions/test\",\"status\":\"completed\",\"steps\":[{\"type\":\"model_output\",\"content\":[{\"type\":\"text\",\"text\":\"The quick brown fox.\",\"annotations\":["
                + "{\"type\":\"word_info\",\"text\":\"The\",\"speaker\":\"spk:0\",\"start_offset\":\"0.100s\",\"end_offset\":\"0.100s\"},"
                + "{\"type\":\"word_info\",\"text\":\"quick\",\"speaker\":\"spk:0\",\"start_offset\":\"0.100s\",\"end_offset\":\"0.400s\"},"
                + "{\"type\":\"word_info\",\"text\":\"brown\",\"speaker\":\"spk:0\",\"start_offset\":\"0.400s\",\"end_offset\":\"0.700s\"},"
                + "{\"type\":\"word_info\",\"text\":\"fox.\",\"speaker\":\"spk:0\",\"start_offset\":\"0.700s\",\"end_offset\":\"1s\"}]}]}],\"usage\":{\"total_input_tokens\":64}}",
        };
        var result = await DoGenerateAsync(handler, "{}");

        Assert.Equal("The quick brown fox.", result.Text);
        Assert.Equal(
            new[]
            {
                ("The", 0.1, 0.1),
                ("quick", 0.1, 0.4),
                ("brown", 0.4, 0.7),
                ("fox.", 0.7, 1.0),
            },
            result.Segments.Select(segment =>
                (segment.Text, segment.StartSecond, segment.EndSecond)
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects unary transcription on live model ids",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task rejects_unary_transcription_on_live_model_ids()
    {
        var handler = Server();
        var error = await Assert.ThrowsAsync<ArgumentException>(() =>
            DoGenerateAsync(handler, "{}", "gemini-3.5-transcribe-live")
        );

        Assert.Contains("only supports streaming transcription", error.Message);
        Assert.Equal(0, handler.Calls);
    }

    private static RecordingHandler Server() =>
        new()
        {
            ResponseText =
                "{\"id\":\"interactions/test\",\"status\":\"completed\",\"steps\":[{\"type\":\"model_output\",\"content\":[{\"type\":\"text\",\"text\":\"Hello world.\"}]}],\"usage\":"
                + Usage
                + "}",
        };

    private static Task<TranscriptionModelResult> DoGenerateAsync(
        RecordingHandler handler,
        string providerOptions,
        string modelId = "gemini-3.5-transcribe"
    ) =>
        DoGenerateAsync(
            handler,
            OperationJson.ToDictionary(GoogleTestSupport.Element(providerOptions)),
            modelId
        );

    private static Task<TranscriptionModelResult> DoGenerateAsync(
        RecordingHandler handler,
        IReadOnlyDictionary<string, System.Text.Json.JsonElement>? providerOptions,
        string modelId = "gemini-3.5-transcribe"
    )
    {
        var model = (Vercel.AI.Google.GoogleTranscriptionModel)
            GoogleProvider
                .Create(new GoogleOptions { ApiKey = "test-api-key" }, handler)
                .TranscriptionModel(modelId);
        var call = new TranscriptionModelCall(
            new byte[] { 1, 2, 3, 4 },
            "audio/wav",
            providerOptions,
            new Dictionary<string, string>(),
            CancellationToken.None
        );
        return model.DoGenerateAsync(call, CancellationToken.None);
    }
}
