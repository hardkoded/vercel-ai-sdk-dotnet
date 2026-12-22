// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Tests.MoreProviders;
using Vercel.AI.Tests.Upstream;
using Vercel.AI.Util;
using static Vercel.AI.Tests.InworldTranscriptionModel.InworldTranscriptionModelTestSupport;
using InworldProviderType = Vercel.AI.Inworld.InworldProvider;
using InworldTranscriptionModelType = Vercel.AI.Inworld.InworldTranscriptionModel;

namespace Vercel.AI.Tests.InworldTranscriptionModel;

public sealed class DoGenerateTests
{
    private const string Prefix =
        "packages/inworld/src/inworld-transcription-model.test.ts::InworldTranscriptionModel > doGenerate::";

    private const string Transcript = "Hello from the AISDK. This is a transcription test.";

    private static async Task<(TranscriptionModelResult Result, ParityHandler Handler)> Generate(
        TranscriptionModelCall call,
        string? response = null
    )
    {
        var (provider, handler) = CreateProvider(response ?? Fixture("stt-word-timestamps.json"));
        var model = (InworldTranscriptionModelType)
            provider.TranscriptionModel("inworld/inworld-stt-1");
        var result = await model.DoGenerateAsync(call, CancellationToken.None);
        return (result, handler);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should send JSON request with base64 audio, AUTO_DETECT, and includeWordTimestamps true by default",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_JSON_request_with_base64_audio_AUTO_DETECT_and_includeWordTimestamps_true_by_default()
    {
        var (_, handler) = await Generate(TranscriptionCall());

        Assert.Equal(HttpMethod.Post, handler.Calls[0].Method);
        Assert.Equal(Url, handler.Calls[0].Uri.AbsoluteUri);
        JsonAssert.Equal(
            Body(handler),
            "{\"transcribeConfig\":{\"modelId\":\"inworld/inworld-stt-1\",\"audioEncoding\":\"AUTO_DETECT\",\"includeWordTimestamps\":true},\"audioData\":{\"content\":\""
                + AudioBase64
                + "\"}}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should produce the identical request for Uint8Array and base64 string audio",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_produce_the_identical_request_for_Uint8Array_and_base64_string_audio()
    {
        var (provider, handler) = CreateProvider(Fixture("stt-word-timestamps.json"));
        var model = provider.TranscriptionModel("inworld/inworld-stt-1");
        var transcription = (InworldTranscriptionModelType)model;

        await transcription.DoGenerateAsync(TranscriptionCall("audio/wav"), CancellationToken.None);
        await transcription.DoGenerateAsync(
            new TranscriptionModelCall(
                AudioBase64,
                "audio/wav",
                OperationJson.ToDictionary(Json("{}")),
                new Dictionary<string, string>(),
                CancellationToken.None
            ),
            CancellationToken.None
        );

        JsonAssert.Equal(Body(handler, 0), handler.Calls[1].Text);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass the Basic authorization credential unmodified and include user agent",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_the_Basic_authorization_credential_unmodified_and_include_user_agent()
    {
        var handler = new ParityHandler(_ =>
            ParityHandler.Json(Fixture("stt-word-timestamps.json"))
        );
        var provider = InworldProviderType.Create(
            new OpenAICompatibleOptions
            {
                ApiKey = Base64ApiKey,
                Headers = { ["X-Custom-Provider"] = "provider-value" },
            },
            handler
        );

        await (
            (InworldTranscriptionModelType)provider.TranscriptionModel("inworld/inworld-stt-1")
        ).DoGenerateAsync(
            TranscriptionCall(
                headers: new Dictionary<string, string> { ["X-Custom-Request"] = "request-value" }
            ),
            CancellationToken.None
        );

        var call = handler.Calls[0];
        Assert.Equal("Basic " + Base64ApiKey, call.Header("Authorization"));
        Assert.Equal("provider-value", call.Header("X-Custom-Provider"));
        Assert.Equal("request-value", call.Header("X-Custom-Request"));
        Assert.Contains(
            "ai-sdk/inworld/" + AiSdkVersion.Version,
            call.Header("User-Agent"),
            StringComparison.Ordinal
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should still send AUTO_DETECT for audio/pcm unless audioEncoding is overridden",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_still_send_AUTO_DETECT_for_audio_pcm_unless_audioEncoding_is_overridden()
    {
        var (_, handler) = await Generate(TranscriptionCall("audio/pcm"));

        Assert.Equal(
            "AUTO_DETECT",
            Body(handler).GetProperty("transcribeConfig").GetProperty("audioEncoding").GetString()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should allow providerOptions.inworld.audioEncoding to override the default",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_allow_providerOptions_inworld_audioEncoding_to_override_the_default()
    {
        var (_, handler) = await Generate(
            TranscriptionCall(providerOptions: """{"inworld":{"audioEncoding":"MP3"}}""")
        );

        Assert.Equal(
            "MP3",
            Body(handler).GetProperty("transcribeConfig").GetProperty("audioEncoding").GetString()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should map all transcription provider options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_map_all_transcription_provider_options()
    {
        var (_, handler) = await Generate(
            TranscriptionCall(
                "audio/wav",
                """
                {"inworld":{"audioEncoding":"LINEAR16","language":"en-US","sampleRate":16000,"numberOfChannels":1,"prompts":["Inworld","Kubernetes"],"includeWordTimestamps":false,"voiceProfile":{"enableVoiceProfile":true,"topN":5,"allowedLabels":{"age":["adult"],"gender":["female","male"],"emotion":["happy","neutral"],"vocalStyle":["conversational"],"accent":["en-US"]}}}}
                """
            )
        );

        JsonAssert.Equal(
            Body(handler),
            "{\"transcribeConfig\":{\"modelId\":\"inworld/inworld-stt-1\",\"audioEncoding\":\"LINEAR16\",\"language\":\"en-US\",\"sampleRateHertz\":16000,\"numberOfChannels\":1,\"prompts\":[\"Inworld\",\"Kubernetes\"],\"includeWordTimestamps\":false,\"voiceProfileConfig\":{\"enableVoiceProfile\":true,\"topN\":5,\"allowedLabels\":{\"age\":[\"adult\"],\"gender\":[\"female\",\"male\"],\"emotion\":[\"happy\",\"neutral\"],\"vocalStyle\":[\"conversational\"],\"accent\":[\"en-US\"]}}},\"audioData\":{\"content\":\""
                + AudioBase64
                + "\"}}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should map transcript, word timestamp segments, duration, usage, and response metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_map_transcript_word_timestamp_segments_duration_usage_and_response_metadata()
    {
        var fixture = Fixture("stt-word-timestamps.json");
        var (provider, _) = CreateProvider(fixture, ("x-request-id", "req-456"));
        var testDate = new DateTime(2026, 1, 1);
        var model = new InworldTranscriptionModelType(provider, "inworld/inworld-stt-1", () =>
            testDate
        );

        var result = await model.DoGenerateAsync(TranscriptionCall(), CancellationToken.None);

        Assert.Equal(Transcript, result.Text);
        (string Text, double Start, double End)[] expected =
        [
            ("Hello", 0, 0.33),
            ("from", 0.33, 0.53),
            ("the", 0.53, 0.63),
            ("AISDK", 0.63, 1.37),
            ("This", 1.82, 2.06),
            ("is", 2.06, 2.18),
            ("a", 2.18, 2.22),
            ("transcription", 2.22, 2.95),
            ("test", 2.95, 3.43),
        ];
        Assert.Equal(expected.Length, result.Segments.Count);
        for (var i = 0; i < expected.Length; i++)
        {
            Assert.Equal(expected[i].Text, result.Segments[i].Text);
            Assert.Equal(expected[i].Start, result.Segments[i].StartSecond);
            Assert.Equal(expected[i].End, result.Segments[i].EndSecond);
        }

        Assert.Null(result.Language);
        Assert.Equal(3.447, result.DurationInSeconds);
        JsonAssert.Equal(result.Usage!.Value, """{"seconds":3.447}""");
        Assert.Empty(result.Warnings);
        Assert.Null(result.ProviderMetadata);
        Assert.Equal(testDate, result.Response.Timestamp);
        Assert.Equal("inworld/inworld-stt-1", result.Response.ModelId);
        Assert.Equal("req-456", result.Response.Headers!["x-request-id"]);
        JsonAssert.Equal(result.Response.Body!.Value, fixture);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should return empty segments when word timestamps are disabled",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_return_empty_segments_when_word_timestamps_are_disabled()
    {
        var (result, _) = await Generate(
            TranscriptionCall("audio/wav", """{"inworld":{"includeWordTimestamps":false}}"""),
            Fixture("stt-no-word-timestamps.json")
        );

        Assert.Equal(Transcript, result.Text);
        Assert.Empty(result.Segments);
        Assert.Equal(3.447, result.DurationInSeconds);
        JsonAssert.Equal(result.Usage!.Value, """{"seconds":3.447}""");
        Assert.Null(result.ProviderMetadata);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should expose voiceProfile in providerMetadata when enabled",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_expose_voiceProfile_in_providerMetadata_when_enabled()
    {
        var fixture = Fixture("stt-voice-profile.json");
        var (result, _) = await Generate(
            TranscriptionCall(
                "audio/wav",
                """{"inworld":{"voiceProfile":{"enableVoiceProfile":true,"topN":2}}}"""
            ),
            fixture
        );

        Assert.Equal(Transcript, result.Text);
        Assert.Equal(9, result.Segments.Count);
        Assert.Equal(3.447, result.DurationInSeconds);
        JsonAssert.Equal(result.Usage!.Value, """{"seconds":3.447}""");
        var inworld = result.ProviderMetadata!.Value.GetProperty("inworld");
        Assert.Single(inworld.EnumerateObject());
        Assert.True(
            JsonElement.DeepEquals(
                inworld.GetProperty("voiceProfile"),
                Json(fixture).GetProperty("transcription").GetProperty("voiceProfile")
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle silence audio with an empty transcript and populated duration",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_silence_audio_with_an_empty_transcript_and_populated_duration()
    {
        var (result, _) = await Generate(
            TranscriptionCall("audio/wav"),
            Fixture("stt-silence.json")
        );

        Assert.Equal(string.Empty, result.Text);
        Assert.Empty(result.Segments);
        Assert.Null(result.Language);
        Assert.Equal(1, result.DurationInSeconds);
        JsonAssert.Equal(result.Usage!.Value, """{"seconds":1}""");
        Assert.Null(result.ProviderMetadata);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should tolerate usage: null without throwing",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_tolerate_usage_null_without_throwing()
    {
        var (result, _) = await Generate(
            TranscriptionCall("audio/wav"),
            """{"transcription":{"transcript":"Hello, world!","isFinal":true,"wordTimestamps":[]},"usage":null}"""
        );

        Assert.Equal("Hello, world!", result.Text);
        Assert.Empty(result.Segments);
        Assert.Null(result.Language);
        Assert.Null(result.DurationInSeconds);
        Assert.Null(result.Usage);
        Assert.Null(result.ProviderMetadata);
        Assert.Equal("inworld/inworld-stt-1", result.Response.ModelId);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle a missing transcription object without throwing",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_a_missing_transcription_object_without_throwing()
    {
        var (result, _) = await Generate(TranscriptionCall("audio/wav"), "{}");

        Assert.Equal(string.Empty, result.Text);
        Assert.Empty(result.Segments);
        Assert.Null(result.Language);
        Assert.Null(result.DurationInSeconds);
        Assert.Null(result.Usage);
        Assert.Null(result.ProviderMetadata);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should surface gRPC-style API errors",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_surface_gRPC_style_API_errors()
    {
        var handler = new ParityHandler(_ =>
            Error(HttpStatusCode.BadRequest, Fixture("stt-error-unsupported-format.json"))
        );
        var provider = InworldProviderType.Create(
            new OpenAICompatibleOptions { ApiKey = Base64ApiKey },
            handler
        );

        var error = await Assert.ThrowsAsync<ApiException>(() =>
            ((InworldTranscriptionModelType)provider.Transcription()).DoGenerateAsync(
                TranscriptionCall("audio/pcm"),
                CancellationToken.None
            )
        );

        Assert.Equal(400, error.StatusCode);
        Assert.Equal(
            "unsupported audio format - only WAV, MP3, OGG, FLAC, M4A, and WebM are supported",
            error.Message
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should restore endpoint and authorization across workflow serialization",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_restore_endpoint_and_authorization_across_workflow_serialization()
    {
        var handler = new ParityHandler(_ =>
            ParityHandler.Json(Fixture("stt-word-timestamps.json"))
        );
        var original = (InworldTranscriptionModelType)
            InworldProviderType
                .Create(
                    new OpenAICompatibleOptions
                    {
                        ApiKey = Base64ApiKey,
                        BaseUrl = "https://custom.inworld.example",
                    }
                )
                .Transcription();

        var serialized = original.Serialize();
        var restored = InworldTranscriptionModelType.Deserialize(
            new SerializedModelOptions(
                serialized.ModelId,
                JsonSerializer.Deserialize<Dictionary<string, object?>>(
                    JsonSerializer.Serialize(serialized.Config)
                )!
            ),
            Base64ApiKey,
            handler
        );
        await restored.DoGenerateAsync(TranscriptionCall("audio/wav"), CancellationToken.None);

        Assert.Equal(
            "https://custom.inworld.example/stt/v1/transcribe",
            handler.Calls[0].Uri.AbsoluteUri
        );
        Assert.Equal("Basic " + Base64ApiKey, handler.Calls[0].Header("Authorization"));
    }
}
