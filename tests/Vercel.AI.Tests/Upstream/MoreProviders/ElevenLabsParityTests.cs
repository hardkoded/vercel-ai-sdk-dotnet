// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.ElevenLabs;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.MoreProviders;
using Vercel.AI.Util;

namespace Vercel.AI.Tests;

public sealed class ElevenLabsParityTests
{
    private const string Speech =
        "packages/elevenlabs/src/elevenlabs-speech-model.test.ts::ElevenLabsSpeechModel > doGenerate::";

    [Fact]
    [UpstreamTest(
        Speech + "should generate speech with required parameters",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Speech_sends_text_model_and_default_output_format()
    {
        var handler = SpeechHandler();
        await SpeechModel(handler)
            .GenerateAsync(
                new ElevenLabsSpeechRequest("Hello, world!") { Voice = "test-voice-id" },
                CancellationToken.None
            );
        var body = JsonNode.Parse(handler.Calls[0].Text)!;
        Assert.Equal("Hello, world!", body["text"]!.GetValue<string>());
        Assert.Equal("eleven_multilingual_v2", body["model_id"]!.GetValue<string>());
        Assert.Equal(
            "https://api.elevenlabs.io/v1/text-to-speech/test-voice-id?output_format=mp3_44100_128",
            handler.Calls[0].Uri.AbsoluteUri
        );
    }

    [Fact]
    [UpstreamTest(
        Speech + "should handle custom output format",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Speech_sends_a_custom_output_format()
    {
        var handler = SpeechHandler();
        await SpeechModel(handler)
            .GenerateAsync(
                new ElevenLabsSpeechRequest("Hello, world!")
                {
                    Voice = "test-voice-id",
                    OutputFormat = "pcm_44100",
                },
                CancellationToken.None
            );
        var body = JsonNode.Parse(handler.Calls[0].Text)!;
        Assert.Equal("Hello, world!", body["text"]!.GetValue<string>());
        Assert.Equal("eleven_multilingual_v2", body["model_id"]!.GetValue<string>());
        Assert.Contains(
            "output_format=pcm_44100",
            handler.Calls[0].Uri.Query,
            StringComparison.Ordinal
        );
    }

    [Fact]
    [UpstreamTest(Speech + "should handle language parameter", Coverage = UpstreamCoverage.Covered)]
    public async Task Speech_sends_the_language_code()
    {
        var handler = SpeechHandler();
        await SpeechModel(handler)
            .GenerateAsync(
                new ElevenLabsSpeechRequest("Hola, mundo!")
                {
                    Voice = "test-voice-id",
                    Language = "es",
                },
                CancellationToken.None
            );
        var body = JsonNode.Parse(handler.Calls[0].Text)!;
        Assert.Equal("Hola, mundo!", body["text"]!.GetValue<string>());
        Assert.Equal("eleven_multilingual_v2", body["model_id"]!.GetValue<string>());
        Assert.Equal("es", body["language_code"]!.GetValue<string>());
        Assert.Contains(
            "output_format=mp3_44100_128",
            handler.Calls[0].Uri.Query,
            StringComparison.Ordinal
        );
    }

    [Fact]
    [UpstreamTest(
        Speech + "should handle speed parameter in voice settings",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Speech_sends_speed_in_voice_settings()
    {
        var handler = SpeechHandler();
        await SpeechModel(handler)
            .GenerateAsync(
                new ElevenLabsSpeechRequest("Hello, world!")
                {
                    Voice = "test-voice-id",
                    Speed = 1.5,
                },
                CancellationToken.None
            );
        var body = JsonNode.Parse(handler.Calls[0].Text)!;
        Assert.Equal("Hello, world!", body["text"]!.GetValue<string>());
        Assert.Equal(1.5, body["voice_settings"]!["speed"]!.GetValue<double>());
    }

    [Fact]
    [UpstreamTest(
        Speech + "should warn about unsupported instructions parameter",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Speech_warns_about_instructions()
    {
        var result = await SpeechModel(SpeechHandler())
            .GenerateAsync(
                new ElevenLabsSpeechRequest("Hello, world!")
                {
                    Voice = "test-voice-id",
                    Instructions = "Speak slowly",
                },
                CancellationToken.None
            );
        var warning = Assert.IsType<UnsupportedWarning>(Assert.Single(result.Warnings));
        Assert.Equal("unsupported", warning.Type);
        Assert.Equal("instructions", warning.Feature);
        Assert.Equal(
            "ElevenLabs speech models do not support instructions. Instructions parameter was ignored.",
            warning.Details
        );
    }

    [Fact]
    [UpstreamTest(
        Speech + "should pass provider-specific options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Speech_maps_provider_options_to_snake_case()
    {
        var handler = SpeechHandler();
        var request = new ElevenLabsSpeechRequest("Hello, world!")
        {
            Voice = "test-voice-id",
            ProviderOptions = OperationJson.ToDictionary(
                Options(
                    "{\"voiceSettings\":{\"stability\":0.5,\"similarityBoost\":0.75},\"seed\":123}"
                )
            ),
        };
        await SpeechModel(handler).GenerateAsync(request, CancellationToken.None);
        var body = JsonNode.Parse(handler.Calls[0].Text)!;
        Assert.Equal("Hello, world!", body["text"]!.GetValue<string>());
        Assert.Equal("eleven_multilingual_v2", body["model_id"]!.GetValue<string>());
        Assert.Equal(0.5, body["voice_settings"]!["stability"]!.GetValue<double>());
        Assert.Equal(0.75, body["voice_settings"]!["similarity_boost"]!.GetValue<double>());
        Assert.Equal(123, body["seed"]!.GetValue<int>());
        Assert.Contains(
            "output_format=mp3_44100_128",
            handler.Calls[0].Uri.Query,
            StringComparison.Ordinal
        );
    }

    [Fact]
    [UpstreamTest(Speech + "should include user-agent header", Coverage = UpstreamCoverage.Covered)]
    public async Task Speech_sends_the_user_agent()
    {
        var handler = SpeechHandler();
        await SpeechModel(handler)
            .GenerateAsync(
                new ElevenLabsSpeechRequest("Hello, world!") { Voice = "test-voice-id" },
                CancellationToken.None
            );
        Assert.Contains(
            "ai-sdk/elevenlabs/" + AiSdkVersion.Version,
            handler.Calls[0].Header("User-Agent"),
            StringComparison.Ordinal
        );
    }

    private static ElevenLabsProvider.ElevenLabsSpeechModel SpeechModel(ParityHandler handler)
    {
        return (ElevenLabsProvider.ElevenLabsSpeechModel)
            ElevenLabsProvider
                .Create(new ElevenLabsOptions { ApiKey = "test-api-key" }, handler)
                .SpeechModel("eleven_multilingual_v2");
    }

    private static ParityHandler SpeechHandler()
    {
        return new ParityHandler(_ => ParityHandler.Bytes(new byte[100], "audio/mp3"));
    }

    private static JsonElement Options(string elevenlabs)
    {
        return JsonDocument.Parse("{\"elevenlabs\":" + elevenlabs + "}").RootElement.Clone();
    }
}
