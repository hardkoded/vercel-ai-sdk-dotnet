// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json;
using Vercel.AI.Inworld;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Tests.MoreProviders;
using Vercel.AI.Tests.Upstream;
using Vercel.AI.Util;
using static Vercel.AI.Tests.InworldSpeechModel.InworldSpeechModelTestSupport;
using InworldProviderType = Vercel.AI.Inworld.InworldProvider;
using InworldSpeechModelType = Vercel.AI.Inworld.InworldSpeechModel;

namespace Vercel.AI.Tests.InworldSpeechModel;

public sealed class DoGenerateTests
{
    private const string Prefix =
        "packages/inworld/src/inworld-speech-model.test.ts::InworldSpeechModel > doGenerate::";

    private static string Default => Fixture("tts-default.json");

    private static async Task<(SpeechModelResult Result, ParityHandler Handler)> Generate(
        SpeechModelCall call,
        string? response = null,
        string modelId = "inworld-tts-2"
    )
    {
        var (provider, handler) = CreateProvider(response ?? Default);
        var result = await provider
            .SpeechModel(modelId)
            .DoGenerateAsync(call, CancellationToken.None);
        return (result, handler);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send required parameters to /tts/v1/voice",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_required_parameters_to_tts_v1_voice()
    {
        var (_, handler) = await Generate(SpeechCall());
        Assert.Equal(HttpMethod.Post, handler.Calls[0].Method);
        Assert.Equal(Url, handler.Calls[0].Uri.AbsoluteUri);
        JsonAssert.Equal(
            Body(handler),
            "{\"text\":\"Hello, world!\",\"voiceId\":\"Ashley\",\"modelId\":\"inworld-tts-2\",\"audioConfig\":{\"audioEncoding\":\"MP3\"}}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass the Basic authorization credential unmodified and include user agent",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_the_Basic_authorization_credential_unmodified_and_include_user_agent()
    {
        var handler = new ParityHandler(_ => ParityHandler.Json(Default));
        var provider = InworldProviderType.Create(
            new OpenAICompatibleOptions
            {
                ApiKey = Base64ApiKey,
                Headers = { ["X-Custom-Provider"] = "provider-value" },
            },
            handler
        );

        await provider
            .SpeechModel("inworld-tts-2")
            .DoGenerateAsync(
                SpeechCall(
                    headers: new Dictionary<string, string>
                    {
                        ["X-Custom-Request"] = "request-value",
                    }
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
        Prefix + "should support a custom baseURL with trailing slash",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_support_a_custom_baseURL_with_trailing_slash()
    {
        var handler = new ParityHandler(_ => ParityHandler.Json(Default));
        var provider = InworldProviderType.Create(
            new OpenAICompatibleOptions
            {
                ApiKey = Base64ApiKey,
                BaseUrl = "https://custom.inworld.example/",
            },
            handler
        );

        await provider
            .SpeechModel("inworld-tts-2")
            .DoGenerateAsync(SpeechCall(), CancellationToken.None);

        Assert.Equal(
            "https://custom.inworld.example/tts/v1/voice",
            handler.Calls[0].Uri.AbsoluteUri
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should throw InvalidArgumentError before sending a request when voice is missing or blank",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_throw_InvalidArgumentError_before_sending_a_request_when_voice_is_missing_or_blank()
    {
        var (provider, handler) = CreateProvider(Default);
        var model = provider.SpeechModel("inworld-tts-2");

        var missing = await Assert.ThrowsAsync<InvalidArgumentError>(() =>
            model.DoGenerateAsync(SpeechCall(voice: null), CancellationToken.None)
        );
        Assert.Equal("voice", missing.Parameter);

        var whitespace = await Assert.ThrowsAsync<InvalidArgumentError>(() =>
            model.DoGenerateAsync(SpeechCall(voice: "   "), CancellationToken.None)
        );
        Assert.Equal("voice", whitespace.Parameter);

        Assert.Empty(handler.Calls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should map supported output formats to audioEncoding",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_map_supported_output_formats_to_audioEncoding()
    {
        var cases = new[]
        {
            ("mp3", "MP3"),
            ("wav", "WAV"),
            ("pcm", "PCM"),
            ("opus", "OGG_OPUS"),
            ("ogg", "OGG_OPUS"),
            ("flac", "FLAC"),
            ("mulaw", "MULAW"),
            ("alaw", "ALAW"),
            ("WAV", "WAV"),
        };

        foreach (var (outputFormat, expectedEncoding) in cases)
        {
            var (result, handler) = await Generate(SpeechCall(outputFormat: outputFormat));

            Assert.Equal(
                expectedEncoding,
                Body(handler).GetProperty("audioConfig").GetProperty("audioEncoding").GetString()
            );
            Assert.Empty(result.Warnings);
        }
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should warn and fall back to MP3 for an unknown output format",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_warn_and_fall_back_to_MP3_for_an_unknown_output_format()
    {
        var (result, handler) = await Generate(SpeechCall(outputFormat: "aac"));

        Assert.Equal(
            "MP3",
            Body(handler).GetProperty("audioConfig").GetProperty("audioEncoding").GetString()
        );
        AssertWarnings(
            result.Warnings,
            (
                "outputFormat",
                "Inworld does not support the output format \"aac\". Falling back to mp3. Supported formats are mp3, wav, pcm, opus, ogg, flac, mulaw, alaw."
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should map speed to audioConfig.speakingRate and pass language",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_map_speed_to_audioConfig_speakingRate_and_pass_language()
    {
        var (result, handler) = await Generate(
            SpeechCall(text: "Bonjour!", language: "fr-FR", speed: 1.25)
        );

        JsonAssert.Equal(
            Body(handler),
            "{\"text\":\"Bonjour!\",\"voiceId\":\"Ashley\",\"modelId\":\"inworld-tts-2\",\"language\":\"fr-FR\",\"audioConfig\":{\"audioEncoding\":\"MP3\",\"speakingRate\":1.25}}"
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should omit language when set to auto without warning",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_omit_language_when_set_to_auto_without_warning()
    {
        var (result, handler) = await Generate(SpeechCall(language: "auto"));

        Assert.False(Body(handler).TryGetProperty("language", out _));
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should warn for instructions without altering text",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_warn_for_instructions_without_altering_text()
    {
        var (result, handler) = await Generate(SpeechCall(instructions: "Speak excitedly"));

        Assert.Equal("Hello, world!", Body(handler).GetProperty("text").GetString());
        AssertWarnings(
            result.Warnings,
            (
                "instructions",
                "Inworld does not support the instructions parameter. For inworld-tts-2, write steering instructions inline in the text as [tags]. The instructions option was ignored."
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should map all inworld-tts-2 provider options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_map_all_inworld_tts_2_provider_options()
    {
        var (result, handler) = await Generate(
            SpeechCall(
                language: "en-US",
                outputFormat: "opus",
                speed: 1.1,
                providerOptions: """
                {"inworld":{"sampleRate":24000,"bitRate":128000,"deliveryMode":"CREATIVE","timestampType":"WORD","applyTextNormalization":"ON","enhanceGeneration":true,"synthesisContext":{"previousRequests":[{"text":"Earlier sentence."}],"reasoning":"REASONING_ON","reasoningContext":"Exciting narration scene."},"enableCustomPronunciation":true,"lipsyncConfig":{"visemeSet":"OPENXR"}}}
                """
            )
        );

        JsonAssert.Equal(
            Body(handler),
            """
            {"text":"Hello, world!","voiceId":"Ashley","modelId":"inworld-tts-2","language":"en-US","audioConfig":{"audioEncoding":"OGG_OPUS","speakingRate":1.1,"sampleRateHertz":24000,"bitRate":128000},"deliveryMode":"CREATIVE","timestampType":"WORD","applyTextNormalization":"ON","enhanceGeneration":true,"synthesisContext":{"previousRequests":[{"text":"Earlier sentence."}],"reasoning":"REASONING_ON","reasoningContext":"Exciting narration scene."},"enableCustomPronunciation":true,"lipsyncConfig":{"visemeSet":"OPENXR"}}
            """
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should map pronunciationDictionarySettings and empty lipsyncConfig",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_map_pronunciationDictionarySettings_and_empty_lipsyncConfig()
    {
        var (_, handler) = await Generate(
            SpeechCall(
                text: "Hello, Inworld!",
                language: "en-US",
                providerOptions: """
                {"inworld":{"pronunciationDictionarySettings":{"dictionaries":[{"dictionary":"workspaces/ws-123/pronunciationDictionaries/dict-456"}]},"lipsyncConfig":{}}}
                """
            )
        );

        var body = Body(handler);
        JsonAssert.Equal(
            body.GetProperty("pronunciationDictionarySettings"),
            """{"dictionaries":[{"dictionary":"workspaces/ws-123/pronunciationDictionaries/dict-456"}]}"""
        );
        JsonAssert.Equal(body.GetProperty("lipsyncConfig"), "{}");
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should warn and omit temperature on inworld-tts-2",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_warn_and_omit_temperature_on_inworld_tts_2()
    {
        var (result, handler) = await Generate(
            SpeechCall(providerOptions: """{"inworld":{"temperature":1.2}}""")
        );

        Assert.False(Body(handler).TryGetProperty("temperature", out _));
        AssertWarnings(
            result.Warnings,
            (
                "providerOptions.inworld.temperature",
                "Inworld ignores temperature on inworld-tts-2. Use deliveryMode instead."
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send temperature and warn/omit deliveryMode on inworld-tts-2-flash",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_temperature_and_warn_omit_deliveryMode_on_inworld_tts_2_flash()
    {
        var (result, handler) = await Generate(
            SpeechCall(
                providerOptions: """{"inworld":{"temperature":0.8,"deliveryMode":"STABLE"}}"""
            ),
            modelId: "inworld-tts-2-flash"
        );

        var body = Body(handler);
        Assert.Equal("inworld-tts-2-flash", body.GetProperty("modelId").GetString());
        Assert.Equal(0.8, body.GetProperty("temperature").GetDouble());
        Assert.False(body.TryGetProperty("deliveryMode", out _));
        AssertWarnings(
            result.Warnings,
            (
                "providerOptions.inworld.deliveryMode",
                "Inworld ignores deliveryMode on inworld-tts-2-flash. It is only supported by inworld-tts-2."
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should warn and omit reasoning and custom pronunciation options on inworld-tts-2-flash while keeping previousRequests",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_warn_and_omit_reasoning_and_custom_pronunciation_options_on_inworld_tts_2_flash_while_keeping_previousRequests()
    {
        var (result, handler) = await Generate(
            SpeechCall(
                language: "en",
                providerOptions: """
                {"inworld":{"synthesisContext":{"previousRequests":[{"text":"Earlier line."}],"reasoning":"REASONING_ON","reasoningContext":"A calm narrator."},"enableCustomPronunciation":true,"pronunciationDictionarySettings":{"dictionaries":[{"dictionary":"workspaces/w/pronunciationDictionaries/d"}]}}}
                """
            ),
            modelId: "inworld-tts-2-flash"
        );

        var body = Body(handler);
        JsonAssert.Equal(
            body.GetProperty("synthesisContext"),
            """{"previousRequests":[{"text":"Earlier line."}]}"""
        );
        Assert.False(body.TryGetProperty("enableCustomPronunciation", out _));
        Assert.False(body.TryGetProperty("pronunciationDictionarySettings", out _));
        AssertWarnings(
            result.Warnings,
            (
                "providerOptions.inworld.synthesisContext.reasoning",
                "synthesisContext.reasoning is only supported by inworld-tts-2 and was not sent for inworld-tts-2-flash."
            ),
            (
                "providerOptions.inworld.synthesisContext.reasoningContext",
                "synthesisContext.reasoningContext is only supported by inworld-tts-2 and was not sent for inworld-tts-2-flash."
            ),
            (
                "providerOptions.inworld.enableCustomPronunciation",
                "enableCustomPronunciation is only supported by inworld-tts-2 and was not sent for inworld-tts-2-flash."
            ),
            (
                "providerOptions.inworld.pronunciationDictionarySettings",
                "pronunciationDictionarySettings is only supported by inworld-tts-2 and was not sent for inworld-tts-2-flash."
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should omit synthesisContext on inworld-tts-2-flash when only reasoning options are set",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_omit_synthesisContext_on_inworld_tts_2_flash_when_only_reasoning_options_are_set()
    {
        var (result, handler) = await Generate(
            SpeechCall(
                providerOptions: """{"inworld":{"synthesisContext":{"reasoning":"REASONING_ON"}}}"""
            ),
            modelId: "inworld-tts-2-flash"
        );

        Assert.False(Body(handler).TryGetProperty("synthesisContext", out _));
        Assert.Single(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should pass through deliveryMode and temperature for unrecognized model IDs without warning",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_through_deliveryMode_and_temperature_for_unrecognized_model_IDs_without_warning()
    {
        var (result, handler) = await Generate(
            SpeechCall(
                providerOptions: """{"inworld":{"deliveryMode":"BALANCED","temperature":0.9}}"""
            ),
            modelId: "inworld-tts-future"
        );

        var body = Body(handler);
        Assert.Equal("inworld-tts-future", body.GetProperty("modelId").GetString());
        Assert.Equal("BALANCED", body.GetProperty("deliveryMode").GetString());
        Assert.Equal(0.9, body.GetProperty("temperature").GetDouble());
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should decode base64 audioContent and map usage, metadata, and response fields",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_decode_base64_audioContent_and_map_usage_metadata_and_response_fields()
    {
        var (provider, _) = CreateProvider(Default, ("x-request-id", "req-123"));
        var testDate = new DateTime(2026, 1, 1);
        var model = new InworldSpeechModelType(provider, "inworld-tts-2", () => testDate);

        var result = await model.DoGenerateAsync(
            SpeechCall(text: "Hello from the AI SDK!"),
            CancellationToken.None
        );

        var fixture = JsonFixture("tts-default.json");
        Assert.Equal(
            Convert.FromBase64String(fixture.GetProperty("audioContent").GetString()!),
            result.Audio
        );
        JsonAssert.Equal(result.Usage!.Value, """{"characters":22}""");
        JsonAssert.Equal(
            result.ProviderMetadata!.Value,
            """{"inworld":{"processedCharactersCount":22}}"""
        );
        Assert.Equal(
            "{\"text\":\"Hello from the AI SDK!\",\"voiceId\":\"Ashley\",\"modelId\":\"inworld-tts-2\",\"audioConfig\":{\"audioEncoding\":\"MP3\"}}",
            result.Request?.Body
        );
        Assert.Equal(testDate, result.Response.Timestamp);
        Assert.Equal("inworld-tts-2", result.Response.ModelId);
        Assert.Equal("req-123", result.Response.Headers!["x-request-id"]);
        JsonAssert.Equal(result.Response.Body!.Value, Default);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should include word alignment timestampInfo in providerMetadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_word_alignment_timestampInfo_in_providerMetadata()
    {
        var fixture = Fixture("tts-word-timestamps.json");
        var (result, _) = await Generate(
            SpeechCall(
                text: "Hello from the AI SDK!",
                providerOptions: """{"inworld":{"timestampType":"WORD"}}"""
            ),
            fixture
        );

        JsonAssert.Equal(result.Usage!.Value, """{"characters":22}""");
        var inworld = result.ProviderMetadata!.Value.GetProperty("inworld");
        Assert.Equal(22, inworld.GetProperty("processedCharactersCount").GetInt32());
        Assert.True(
            JsonElement.DeepEquals(
                inworld.GetProperty("timestampInfo"),
                Json(fixture).GetProperty("timestampInfo")
            )
        );
        Assert.Equal(2, inworld.EnumerateObject().Count());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should include character alignment timestampInfo in providerMetadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_character_alignment_timestampInfo_in_providerMetadata()
    {
        var fixture = Fixture("tts-character-timestamps.json");
        var (result, _) = await Generate(
            SpeechCall(
                text: "Hello!",
                providerOptions: """{"inworld":{"timestampType":"CHARACTER"}}"""
            ),
            fixture
        );

        JsonAssert.Equal(result.Usage!.Value, """{"characters":6}""");
        var inworld = result.ProviderMetadata!.Value.GetProperty("inworld");
        Assert.Equal(6, inworld.GetProperty("processedCharactersCount").GetInt32());
        Assert.True(
            JsonElement.DeepEquals(
                inworld.GetProperty("timestampInfo"),
                Json(fixture).GetProperty("timestampInfo")
            )
        );
        Assert.Equal(2, inworld.EnumerateObject().Count());
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should include lipsyncAlignment and reasoningInstruction in providerMetadata while ignoring undocumented keys",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_lipsyncAlignment_and_reasoningInstruction_in_providerMetadata_while_ignoring_undocumented_keys()
    {
        var fixture = Fixture("tts-lipsync-reasoning.json");
        var (result, _) = await Generate(
            SpeechCall(
                text: "We finally made it home after a long day.",
                providerOptions: """{"inworld":{"synthesisContext":{"reasoning":"REASONING_ON"},"lipsyncConfig":{"visemeSet":"OPENXR"}}}"""
            ),
            fixture
        );

        JsonAssert.Equal(result.Usage!.Value, """{"characters":41}""");
        var inworld = result.ProviderMetadata!.Value.GetProperty("inworld");
        Assert.Equal(41, inworld.GetProperty("processedCharactersCount").GetInt32());
        Assert.True(
            JsonElement.DeepEquals(
                inworld.GetProperty("timestampInfo"),
                Json(fixture).GetProperty("timestampInfo")
            )
        );
        Assert.Equal(
            "Exhausted but euphoric, like a traveler collapsing onto their own bed.",
            inworld.GetProperty("reasoningInstruction").GetString()
        );
        Assert.Equal(3, inworld.EnumerateObject().Count());
        Assert.False(inworld.TryGetProperty("autoSteerInstruction", out _));
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should return an empty Uint8Array with no usage or providerMetadata when text has nothing to speak",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_return_an_empty_Uint8Array_with_no_usage_or_providerMetadata_when_text_has_nothing_to_speak()
    {
        var (result, _) = await Generate(
            SpeechCall(text: "..."),
            Fixture("tts-no-speakable-text.json")
        );

        Assert.Empty(result.Audio);
        Assert.Null(result.Usage);
        Assert.Null(result.ProviderMetadata);
        Assert.Equal("inworld-tts-2", result.Response.ModelId);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should surface gRPC-style API errors",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_surface_gRPC_style_API_errors()
    {
        var handler = new ParityHandler(_ =>
            Error(HttpStatusCode.NotFound, Fixture("tts-error-unknown-voice.json"))
        );
        var provider = InworldProviderType.Create(
            new OpenAICompatibleOptions { ApiKey = Base64ApiKey },
            handler
        );

        var error = await Assert.ThrowsAsync<ApiException>(() =>
            provider
                .SpeechModel("inworld-tts-2")
                .DoGenerateAsync(SpeechCall(voice: "NoSuchVoiceXyz"), CancellationToken.None)
        );

        Assert.Equal(404, error.StatusCode);
        Assert.Equal("Unknown voice: NoSuchVoiceXyz not found!", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should restore endpoint and authorization across workflow serialization",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_restore_endpoint_and_authorization_across_workflow_serialization()
    {
        var handler = new ParityHandler(_ => ParityHandler.Json(Default));
        var original = (InworldSpeechModelType)
            InworldProviderType
                .Create(
                    new OpenAICompatibleOptions
                    {
                        ApiKey = Base64ApiKey,
                        BaseUrl = "https://custom.inworld.example",
                    }
                )
                .Speech("inworld-tts-2");

        var serialized = original.Serialize();
        var restored = InworldSpeechModelType.Deserialize(
            new SerializedModelOptions(
                serialized.ModelId,
                JsonSerializer.Deserialize<Dictionary<string, object?>>(
                    JsonSerializer.Serialize(serialized.Config)
                )!
            ),
            Base64ApiKey,
            handler
        );
        await restored.DoGenerateAsync(SpeechCall(), CancellationToken.None);

        Assert.Equal(
            "https://custom.inworld.example/tts/v1/voice",
            handler.Calls[0].Uri.AbsoluteUri
        );
        Assert.Equal("Basic " + Base64ApiKey, handler.Calls[0].Header("Authorization"));
    }
}
