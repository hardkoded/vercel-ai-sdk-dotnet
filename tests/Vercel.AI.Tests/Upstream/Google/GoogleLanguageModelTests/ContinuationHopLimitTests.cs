// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Google;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.GoogleLanguageModelTests;

/// <summary>.NET-only: the continuation hop limit of <see cref="GoogleLanguageModel"/>. Upstream has no such limit.</summary>
public sealed class ContinuationHopLimitTests
{
    private const string StopResponse =
        "{\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"test response\"}],\"role\":\"model\"},\"finishReason\":\"STOP\",\"index\":0}]}";

    private const string ContinuationResponse =
        "{\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"Hello\"}],\"role\":\"model\"},\"finishReason\":\"CONTINUATION\",\"index\":0,\"continuationToken\":\"token-1\"}],\"usageMetadata\":{\"promptTokenCount\":10,\"candidatesTokenCount\":5,\"thoughtsTokenCount\":20,\"totalTokenCount\":35}}";

    [Fact]
    public async Task Should_throw_when_the_model_keeps_answering_with_CONTINUATION()
    {
        // The handler repeats its last response, so the model never stops continuing.
        var handler = new SequencedHandler().Json(ContinuationResponse);

        var error = await Assert.ThrowsAsync<AiSdkException>(() =>
            Model(handler).DoGenerateAsync(GoogleTestSupport.Hello(), CancellationToken.None)
        );

        Assert.Contains("CONTINUATION", error.Message);
        Assert.Equal(GoogleLanguageModel.MaxContinuationHops + 1, handler.Bodies.Count);
    }

    [Fact]
    public async Task Should_succeed_when_the_last_allowed_continuation_finishes()
    {
        var handler = new SequencedHandler();
        for (var i = 0; i < GoogleLanguageModel.MaxContinuationHops; i++)
        {
            handler.Json(ContinuationResponse);
        }

        handler.Json(StopResponse);

        var result = await Model(handler)
            .DoGenerateAsync(GoogleTestSupport.Hello(), CancellationToken.None);

        Assert.Equal(FinishReason.Stop, result.FinishReason);
        Assert.Equal(GoogleLanguageModel.MaxContinuationHops + 1, handler.Bodies.Count);
    }

    [Fact]
    public async Task Should_stop_with_an_error_when_the_model_keeps_answering_with_CONTINUATION()
    {
        // The handler repeats its last response, so the model never stops continuing.
        var handler = new SequencedHandler().Sse(
            Sse(
                "{\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"Hello\"}],\"role\":\"model\"},\"finishReason\":\"CONTINUATION\",\"index\":0,\"continuationToken\":\"token-1\"}]}"
            )
        );

        var events = await Stream(handler, GoogleTestSupport.Hello());

        Assert.Contains(events.OfType<ErrorStreamPart>(), part =>
            part.Message.Contains("CONTINUATION")
        );
        Assert.Equal(GoogleLanguageModel.MaxContinuationHops + 1, handler.Bodies.Count);
        var finish = events.OfType<FinishStreamPart>().First();
        Assert.Equal(FinishReason.Error, finish.FinishReason);
        Assert.Equal("CONTINUATION", finish.RawFinishReason);
        Assert.Equal(
            "token-1",
            finish
                .ProviderMetadata!.Value.GetProperty("google")
                .GetProperty("continuationToken")
                .GetString()
        );
    }

    private static ILanguageModel Model(SequencedHandler handler)
    {
        var provider = GoogleProvider.Create(
            new GoogleOptions { ApiKey = "test-api-key" },
            handler
        );
        return provider.LanguageModel("gemini-pro");
    }

    private static string Sse(string json)
    {
        return "data: " + json + "\n\n";
    }

    private static async Task<List<LanguageModelStreamPart>> Stream(
        SequencedHandler handler,
        LanguageModelCallOptions options
    )
    {
        var provider = GoogleProvider.Create(
            new GoogleOptions { ApiKey = "test-api-key" },
            handler
        );
        return await GoogleTestSupport
            .Collect(
                (
                    await provider
                        .LanguageModel("gemini-pro")
                        .DoStreamAsync(options, CancellationToken.None)
                )
            )
            .ConfigureAwait(false);
    }
}
