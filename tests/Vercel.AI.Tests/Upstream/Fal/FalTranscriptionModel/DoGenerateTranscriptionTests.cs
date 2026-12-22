// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Tests.MoreProviders;
using static Vercel.AI.Tests.Upstream.Fal.FalTranscriptionModel.FalTranscriptionModelSupport;
using FalProviderType = Vercel.AI.Fal.FalProvider;
using FalTranscriptionModelType = Vercel.AI.Fal.FalTranscriptionModel;

namespace Vercel.AI.Tests.Upstream.Fal.FalTranscriptionModel;

/// <summary>Port of <c>fal-transcription-model.test.ts</c> &gt; <c>doGenerate</c> &gt; <c>transcription</c>.</summary>
public sealed class DoGenerateTranscriptionTests
{
    private const string Prefix =
        "packages/fal/src/fal-transcription-model.test.ts::doGenerate > transcription::";

    [Fact]
    [UpstreamTest(
        Prefix + "should encode the request ID as a single URL path segment",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_encode_the_request_ID_as_a_single_URL_path_segment()
    {
        var requestId = "abc/../../internal";
        var queued =
            "{\"status\":\"IN_QUEUE\",\"request_id\":\""
            + requestId
            + "\",\"response_url\":\"https://queue.fal.run/fal-ai/wizper/requests/"
            + requestId
            + "/result\",\"status_url\":\"https://queue.fal.run/fal-ai/wizper/requests/"
            + requestId
            + "\",\"cancel_url\":\"https://queue.fal.run/fal-ai/wizper/requests/"
            + requestId
            + "/cancel\",\"logs\":null,\"metrics\":{},\"queue_position\":0}";
        var handler = new ParityHandler(call =>
            ParityHandler.Json(call.Method == HttpMethod.Post ? queued : Transcript)
        );
        var model = new FalTranscriptionModelType(
            FalProviderType.Create(
                new OpenAICompatibleOptions { ApiKey = "test-api-key" },
                handler
            ),
            "wizper",
            null
        );
        var call = new TranscriptionModelCall(
            new byte[] { 0x49, 0x44, 0x33, 0x04 },
            "audio/wav",
            OperationJson.ToDictionary(JsonValues.EmptyObject()),
            new Dictionary<string, string>(),
            CancellationToken.None
        );

        await model.DoGenerateAsync(call, CancellationToken.None);

        Assert.Equal(
            "https://queue.fal.run/fal-ai/wizper/requests/" + Uri.EscapeDataString(requestId),
            handler.Calls[1].Uri.AbsoluteUri
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "should pass the model", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_pass_the_model()
    {
        var handler = Server();
        await CreateModel(handler).DoGenerateAsync(Call(), CancellationToken.None);
        Assert.Equal(QueueUrl, handler.Calls[0].Uri.AbsoluteUri);
        var body = JsonNode.Parse(handler.Calls[0].Text)!.AsObject();
        Assert.StartsWith(
            "data:audio/",
            body["audio_url"]!.GetValue<string>(),
            StringComparison.Ordinal
        );
        Assert.Equal("transcribe", body["task"]!.GetValue<string>());
        Assert.True(body["diarize"]!.GetValue<bool>());
        Assert.Equal("word", body["chunk_level"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(Prefix + "should pass headers", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_pass_headers()
    {
        var handler = Server();
        var options = new OpenAICompatibleOptions { ApiKey = "test-api-key" };
        options.Headers["Custom-Provider-Header"] = "provider-header-value";
        var model = FalProviderType.Create(options, handler).TranscriptionModel("wizper");
        await ((FalTranscriptionModelType)model).DoGenerateAsync(
            Call(
                new Dictionary<string, string>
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
    [UpstreamTest(
        Prefix + "should extract the transcription text",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_extract_the_transcription_text()
    {
        var handler = Server();
        var result = await CreateModel(handler).DoGenerateAsync(Call(), CancellationToken.None);
        Assert.Equal("Hello from the Versal AISDK.", result.Text);
        Assert.Equal(StatusUrl, handler.Calls[1].Uri.AbsoluteUri);
    }
}
