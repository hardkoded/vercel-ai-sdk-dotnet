// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Web;
using Vercel.AI.Deepgram;
using Vercel.AI.Tests.MoreProviders;
using Vercel.AI.Util;

namespace Vercel.AI.Tests.Upstream.Deepgram.DeepgramSpeechModel;

/// <summary>Port of <c>deepgram-speech-model.test.ts</c> &gt; <c>doGenerate with Flux TTS</c>.</summary>
public sealed class DoGenerateWithFluxTtsTests
{
    private const string Prefix =
        "packages/deepgram/src/deepgram-speech-model.test.ts::doGenerate with Flux TTS::";

    private const string Commit = "743e15b5f5ae46b2365b56a66efc94fd0ce35d93";

    [Fact]
    [UpstreamTest(
        Prefix + "should compose the Flux voice model ID and call the /v2/speak endpoint",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Should_compose_the_Flux_voice_model_ID_and_call_the_v2_speak_endpoint()
    {
        var handler = AudioResponse();
        var result = await Model(handler, "flux")
            .GenerateAsync(
                new DeepgramSpeechRequest("Hello there.") { Voice = "haley" },
                CancellationToken.None
            );

        Assert.Equal("/v2/speak", handler.Calls[0].Uri.AbsolutePath);
        Assert.Equal(
            new Dictionary<string, string?> { ["model"] = "flux-haley-en", ["encoding"] = "mp3" },
            QueryOf(handler, 0)
        );
        Assert.Equal(
            "Hello there.",
            JsonDocument.Parse(handler.Calls[0].Text).RootElement.GetProperty("text").GetString()
        );
        Assert.Empty(result.Warnings);
        Assert.Equal(12, result.Usage!.Characters);
        var metadata = result.ProviderMetadata.GetProperty("deepgram");
        Assert.Equal("haley", metadata.GetProperty("modelName").GetString());
        Assert.Equal(12, metadata.GetProperty("charCount").GetDouble());
        Assert.Equal("request-id", metadata.GetProperty("requestId").GetString());
        Assert.Equal(3, metadata.EnumerateObject().Count());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should compose the language into the Flux voice model ID",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Should_compose_the_language_into_the_Flux_voice_model_ID()
    {
        var handler = AudioResponse();
        await Model(handler, "flux")
            .GenerateAsync(
                new DeepgramSpeechRequest("Hola desde Deepgram!")
                {
                    Voice = "carmen",
                    Language = "es",
                },
                CancellationToken.None
            );

        Assert.Equal("flux-carmen-es", QueryOf(handler, 0)["model"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should route full Flux voice model IDs to the /v2/speak endpoint",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Should_route_full_Flux_voice_model_IDs_to_the_v2_speak_endpoint()
    {
        var handler = AudioResponse();
        await Model(handler, "flux-kit-en")
            .GenerateAsync(new DeepgramSpeechRequest("Hello there."), CancellationToken.None);

        Assert.Equal("/v2/speak", handler.Calls[0].Uri.AbsolutePath);
        Assert.Equal("flux-kit-en", QueryOf(handler, 0)["model"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should throw when no voice is provided",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Should_throw_when_no_voice_is_provided()
    {
        var exception = await Assert.ThrowsAnyAsync<Exception>(() =>
            Model(AudioResponse(), "flux")
                .GenerateAsync(new DeepgramSpeechRequest("Hello there."), CancellationToken.None)
        );
        Assert.Contains("requires a `voice` to be set", exception.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass speed, expressivity, and the Flux-only output settings",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Should_pass_speed_expressivity_and_the_Flux_only_output_settings()
    {
        var handler = AudioResponse();
        var model = Model(handler, "flux");
        var mp3 = await model.GenerateAsync(
            new DeepgramSpeechRequest("Hello there.")
            {
                Voice = "haley",
                Speed = 1.25,
                ProviderOptions = Vercel.AI.Operations.OperationJson.ToDictionary(
                    Options("{\"expressivity\":-1,\"encoding\":\"mp3\",\"bitRate\":24000}")
                ),
            },
            CancellationToken.None
        );
        var wav = await model.GenerateAsync(
            new DeepgramSpeechRequest("Hello there.")
            {
                Voice = "haley",
                OutputFormat = "linear16_44100",
            },
            CancellationToken.None
        );

        Assert.Empty(mp3.Warnings);
        Assert.Equal(
            new Dictionary<string, string?>
            {
                ["model"] = "flux-haley-en",
                ["encoding"] = "mp3",
                ["bit_rate"] = "24000",
                ["speed"] = "1.25",
                ["expressivity"] = "-1",
            },
            QueryOf(handler, 0)
        );
        Assert.Empty(wav.Warnings);
        Assert.Equal("44100", QueryOf(handler, 1)["sample_rate"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should keep the Aura output limits and ignore expressivity for Aura models",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Should_keep_the_Aura_output_limits_and_ignore_expressivity_for_Aura_models()
    {
        var handler = AudioResponse();
        var result = await Model(handler, "aura-2")
            .GenerateAsync(
                new DeepgramSpeechRequest("Hello there.")
                {
                    Voice = "helena",
                    ProviderOptions = Vercel.AI.Operations.OperationJson.ToDictionary(
                        Options("{\"expressivity\":1,\"encoding\":\"mp3\",\"bitRate\":24000}")
                    ),
                },
                CancellationToken.None
            );

        Assert.Equal("/v1/speak", handler.Calls[0].Uri.AbsolutePath);
        var query = HttpUtility.ParseQueryString(handler.Calls[0].Uri.Query);
        Assert.Null(query["expressivity"]);
        Assert.Null(query["bit_rate"]);
        Assert.Collection(
            result.Warnings,
            warning =>
            {
                var unsupported = Assert.IsType<UnsupportedWarning>(warning);
                Assert.Equal("providerOptions", unsupported.Feature);
                Assert.Equal(
                    "Encoding \"mp3\" only supports bit rates: 32000, 48000. Bit rate 24000 was ignored.",
                    unsupported.Details
                );
            },
            warning =>
            {
                var unsupported = Assert.IsType<UnsupportedWarning>(warning);
                Assert.Equal("providerOptions.deepgram.expressivity", unsupported.Feature);
                Assert.Equal(
                    "Expressivity is only supported by Flux TTS models and was ignored for \"aura-2\".",
                    unsupported.Details
                );
            }
        );
    }

    private static ParityHandler AudioResponse() =>
        new(_ =>
            ParityHandler.Bytes(
                new byte[100],
                "audio/mpeg",
                [
                    ("dg-char-count", "12"),
                    ("dg-model-name", "haley"),
                    ("dg-request-id", "request-id"),
                ]
            )
        );

    private static DeepgramProvider.DeepgramSpeechModel Model(ParityHandler handler, string modelId)
    {
        var options = new DeepgramOptions
        {
            ApiKey = "test-api-key",
            Clock = () => DateTimeOffset.UnixEpoch,
        };
        return (DeepgramProvider.DeepgramSpeechModel)
            DeepgramProvider.Create(options, handler).SpeechModel(modelId);
    }

    private static JsonElement Options(string deepgram) =>
        JsonDocument.Parse("{\"deepgram\":" + deepgram + "}").RootElement.Clone();

    private static Dictionary<string, string?> QueryOf(ParityHandler handler, int index)
    {
        var query = HttpUtility.ParseQueryString(handler.Calls[index].Uri.Query);
        return query.AllKeys.ToDictionary(key => key!, key => query[key]);
    }
}
