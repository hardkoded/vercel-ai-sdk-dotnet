// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Tests.MoreProviders;
using FalProviderType = Vercel.AI.Fal.FalProvider;
using FalSpeechModelType = Vercel.AI.Fal.FalSpeechModel;

namespace Vercel.AI.Tests.Upstream.Fal.FalSpeechModel;

/// <summary>Port of <c>fal-speech-model.test.ts</c> &gt; <c>FalSpeechModel.doGenerate</c>.</summary>
public sealed class FalSpeechModelDoGenerateTests
{
    private const string SpeechPrefix =
        "packages/fal/src/fal-speech-model.test.ts::FalSpeechModel.doGenerate::";
    private const string SpeechUrl = "https://fal.run/fal-ai/minimax/speech-02-hd";
    private const string AudioUrl = "https://fal.media/files/test.mp3";
    private const string Text = "Hello from the AI SDK!";
    private static readonly byte[] Audio = new byte[100];

    [Fact]
    [UpstreamTest(
        SpeechPrefix + "should pass text and default output_format",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_text_and_default_output_format()
    {
        var handler = Server();
        await CreateModel(handler).DoGenerateAsync(Call(), CancellationToken.None);
        Assert.Equal(SpeechUrl, handler.Calls[0].Uri.AbsoluteUri);
        JsonAssert.Equal(
            JsonNode.Parse(handler.Calls[0].Text),
            "{\"text\":\"Hello from the AI SDK!\",\"output_format\":\"url\"}"
        );
    }

    [Fact]
    [UpstreamTest(SpeechPrefix + "should pass headers", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_pass_headers()
    {
        var handler = Server();
        var options = new OpenAICompatibleOptions { ApiKey = "test-api-key" };
        options.Headers["Custom-Provider-Header"] = "provider-header-value";
        var model = FalProviderType
            .Create(options, handler)
            .SpeechModel("fal-ai/minimax/speech-02-hd");
        await ((FalSpeechModelType)model).DoGenerateAsync(
            Call(
                headers: new Dictionary<string, string>
                {
                    ["Custom-Request-Header"] = "request-header-value",
                }
            ),
            CancellationToken.None
        );
        var call = handler.Calls[0];
        Assert.Equal("Key test-api-key", call.Header("Authorization"));
        Assert.Equal("application/json", call.Header("Content-Type"));
        Assert.Equal("provider-header-value", call.Header("Custom-Provider-Header"));
        Assert.Equal("request-header-value", call.Header("Custom-Request-Header"));
    }

    [Fact]
    [UpstreamTest(SpeechPrefix + "should return audio data", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_return_audio_data()
    {
        var handler = Server();
        var result = await CreateModel(handler).DoGenerateAsync(Call(), CancellationToken.None);
        Assert.Equal(Audio, result.Audio);
        Assert.Equal(AudioUrl, handler.Calls[1].Uri.AbsoluteUri);
    }

    [Fact]
    [UpstreamTest(
        SpeechPrefix + "should include response data with timestamp, modelId and headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_response_data_with_timestamp_modelId_and_headers()
    {
        var date = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var result = await CreateModel(Server(("x-request-id", "test-request-id")), () => date)
            .DoGenerateAsync(Call(), CancellationToken.None);
        Assert.Equal(date, result.Response.Timestamp);
        Assert.Equal("fal-ai/minimax/speech-02-hd", result.Response.ModelId);
        Assert.Equal("test-request-id", result.Response.Headers!["x-request-id"]);
    }

    [Fact]
    [UpstreamTest(
        SpeechPrefix + "should include warnings for unsupported settings",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_warnings_for_unsupported_settings()
    {
        var handler = Server();
        var result = await CreateModel(handler)
            .DoGenerateAsync(Call(language: "en", outputFormat: "wav"), CancellationToken.None);
        Assert.Collection(
            result.Warnings,
            warning => Assert.Equal("language", warning.Feature),
            warning => Assert.Equal("outputFormat", warning.Feature)
        );
        Assert.Equal(
            "url",
            JsonNode.Parse(handler.Calls[0].Text)!["output_format"]!.GetValue<string>()
        );
    }

    private static ParityHandler Server(params (string Name, string Value)[] headers)
    {
        return new ParityHandler(call =>
            call.Uri.AbsoluteUri == AudioUrl
                ? ParityHandler.Bytes(Audio, "audio/mp3")
                : ParityHandler.Json(
                    "{\"audio\":{\"url\":\"https://fal.media/files/test.mp3\"},\"duration_ms\":1234}",
                    headers
                )
        );
    }

    private static FalSpeechModelType CreateModel(
        ParityHandler handler,
        Func<DateTime>? clock = null
    )
    {
        return new FalSpeechModelType(
            FalProviderType.Create(
                new OpenAICompatibleOptions { ApiKey = "test-api-key" },
                handler
            ),
            "fal-ai/minimax/speech-02-hd",
            clock
        );
    }

    private static SpeechModelCall Call(
        string? language = null,
        string? outputFormat = null,
        IReadOnlyDictionary<string, string>? headers = null
    )
    {
        return new SpeechModelCall(
            Text,
            null,
            outputFormat,
            null,
            null,
            language,
            OperationJson.ToDictionary(JsonValues.EmptyObject()),
            headers ?? new Dictionary<string, string>(),
            CancellationToken.None
        );
    }
}
