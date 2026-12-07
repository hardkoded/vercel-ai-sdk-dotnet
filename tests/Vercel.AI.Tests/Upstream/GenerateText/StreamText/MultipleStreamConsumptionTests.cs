// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.GenerateText.StreamText.ToolExecutionApprovalStreamSupport;

namespace Vercel.AI.Tests.Upstream.GenerateText.StreamText;

/// <summary>Port of <c>stream-text.test.ts</c> &gt; <c>streamText &gt; multiple stream consumption</c>.</summary>
public sealed class MultipleStreamConsumptionTests
{
    private const string Prefix =
        "packages/ai/src/generate-text/stream-text.test.ts::streamText > multiple stream consumption::";

    [Fact]
    [UpstreamTest(
        Prefix + "should support text stream, ai stream, full stream on single result object",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_support_text_stream_ai_stream_full_stream_on_single_result_object()
    {
        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = new ScriptedModel(_ =>
                        new LanguageModelStreamPart[]
                        {
                            new ResponseMetadataStreamPart(
                                "id-0",
                                "mock-model-id",
                                DateTimeOffset.FromUnixTimeMilliseconds(0)
                            ),
                            new TextStartStreamPart("1"),
                            new TextDeltaStreamPart("1", "Hello"),
                            new TextDeltaStreamPart("1", ", "),
                            new TextDeltaStreamPart("1", "world!"),
                            new TextEndStreamPart("1"),
                            new FinishStreamPart(
                                FinishReason.Stop,
                                ToolExecutionApprovalStreamSupport.Usage,
                                "stop"
                            ),
                        }
                    ),
                    Prompt = "test-input",
                    GenerateId = StreamMockId("id"),
                    GenerateCallId = () => "test-telemetry-call-id",
                    NowMs = () => 0,
                    CurrentDate = () => DateTimeOffset.FromUnixTimeMilliseconds(0),
                }
            );

        var textStream = new List<string>();
        await foreach (var delta in result.TextStream())
        {
            textStream.Add(delta);
        }

        var stream = await ReadAsync(result);
        var uiMessageStream = await UiChunksAsync(result);

        Assert.Equal(new[] { "Hello", ", ", "world!" }, textStream);

        Assert.Equal(
            new[]
            {
                "start",
                "start-step",
                "text-start",
                "text-delta",
                "text-delta",
                "text-delta",
                "text-end",
                "finish-step",
                "finish",
            },
            Types(stream)
        );
        AssertStartStep(stream[1]);
        Assert.Equal("1", Assert.IsType<TextStartPart>(stream[2]).Id);
        var deltas = stream.OfType<TextDeltaPart>().ToArray();
        Assert.Equal(new[] { "Hello", ", ", "world!" }, deltas.Select(part => part.Text));
        Assert.All(deltas, delta => Assert.Equal("1", delta.Id));
        Assert.All(deltas, delta => Assert.Null(delta.ProviderMetadata));
        Assert.Equal("1", Assert.IsType<TextEndPart>(stream[6]).Id);
        AssertStepAndFinish(
            stream,
            7,
            FinishReason.Stop,
            "stop",
            global::Vercel.AI.GenerateText.StoppedBy.Model
        );

        var expected = JsonNode.Parse(
            """
            [
              { "type": "start" },
              { "type": "start-step" },
              { "id": "1", "type": "text-start" },
              { "delta": "Hello", "id": "1", "type": "text-delta" },
              { "delta": ", ", "id": "1", "type": "text-delta" },
              { "delta": "world!", "id": "1", "type": "text-delta" },
              { "id": "1", "type": "text-end" },
              { "type": "finish-step" },
              { "finishReason": "stop", "type": "finish" }
            ]
            """
        );
        Assert.True(JsonNode.DeepEquals(expected, uiMessageStream), uiMessageStream.ToJsonString());
    }

    private static AiClient Client() =>
        new(
            Vercel.AI.Gateway.GatewayProvider.Create(
                new Vercel.AI.Gateway.GatewayOptions { ApiKey = "test" }
            )
        );
}
