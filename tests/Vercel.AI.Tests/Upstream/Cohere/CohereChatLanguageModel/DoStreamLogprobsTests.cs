// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.Cohere.CohereTestSupport;

namespace Vercel.AI.Tests.Upstream.Cohere.CohereChatLanguageModel;

/// <summary>Port of <c>cohere-chat-language-model.test.ts</c> &gt; <c>doStream</c> &gt; <c>logprobs</c>.</summary>
public sealed class DoStreamLogprobsTests
{
    private const string Suite =
        "packages/cohere/src/cohere-chat-language-model.test.ts::doStream > logprobs::";

    private static LanguageModelCallOptions LogprobsOptions()
    {
        var options = TestPrompt();
        options.IncludeRawChunks = false;
        options.ProviderOptions = new Dictionary<string, JsonElement>
        {
            ["cohere"] = Json("{\"logprobs\":true}"),
        };
        return options;
    }

    [Fact]
    [UpstreamTest(
        Suite + "should request the log probabilities and return them with the finish part",
        Coverage = UpstreamCoverage.Covered,
        Commit = "5c49190864c434db3220173a3d7139256de71e5e"
    )]
    public async Task Should_request_the_log_probabilities_and_return_them_with_the_finish_part()
    {
        var handler = ChunksFixture("cohere-logprobs");

        var parts = await Stream(Model(handler), LogprobsOptions());

        Assert.True(Json(handler.Calls[0].Text).GetProperty("logprobs").GetBoolean());
        Assert.Equal(
            "Hello there! It's great to connect",
            string.Concat(parts.OfType<TextDeltaStreamPart>().Select(part => part.Delta))
        );
        var finish = Assert.IsType<FinishStreamPart>(parts[^1]);
        Assert.Equal(FinishReason.Length, finish.FinishReason);
        Assert.Equal("MAX_TOKENS", finish.RawFinishReason);
        JsonAssert.Equal(
            finish.ProviderMetadata!.Value,
            "{\"cohere\":{\"billedUnits\":{\"inputTokens\":3,\"outputTokens\":8},\"logprobs\":[{\"text\":\"Hello\",\"token_ids\":[28339],\"logprobs\":[-0.35610703]},{\"text\":\" there\",\"token_ids\":[2782],\"logprobs\":[-0.28278017]},{\"text\":\"!\",\"token_ids\":[8],\"logprobs\":[-0.00025888908]},{\"text\":\" It\",\"token_ids\":[2332],\"logprobs\":[-0.19623011]},{\"text\":\"'s\",\"token_ids\":[1914],\"logprobs\":[-0.00006437094]},{\"text\":\" great\",\"token_ids\":[4153],\"logprobs\":[-0.30644256]},{\"text\":\" to\",\"token_ids\":[1726],\"logprobs\":[-2.3841855e-7]},{\"text\":\" connect\",\"token_ids\":[8671],\"logprobs\":[-0.85927266]}]}}"
        );
        Assert.Equal(203, finish.Usage.InputTokens);
        Assert.Equal(192, finish.Usage.CacheReadTokens);
        Assert.Equal(11, finish.Usage.NoCacheInputTokens);
        Assert.Equal(8, finish.Usage.OutputTokens);
        Assert.Equal(8, finish.Usage.TextTokens);
        Assert.Null(finish.Usage.ReasoningTokens);
        JsonAssert.Equal(
            finish.Usage.Raw!.Value,
            "{\"billed_units\":{\"input_tokens\":3,\"output_tokens\":8},\"cached_tokens\":192,\"tokens\":{\"input_tokens\":203,\"output_tokens\":8}}"
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should return the log probabilities of reasoning and text",
        Coverage = UpstreamCoverage.Covered,
        Commit = "5c49190864c434db3220173a3d7139256de71e5e"
    )]
    public async Task Should_return_the_log_probabilities_of_reasoning_and_text()
    {
        var parts = await Stream(
            Model(ChunksFixture("cohere-logprobs-reasoning")),
            LogprobsOptions()
        );

        var finish = Assert.IsType<FinishStreamPart>(parts[^1]);
        var logprobs = finish
            .ProviderMetadata!.Value.GetProperty("cohere")
            .GetProperty("logprobs")
            .EnumerateArray()
            .Select(item => item.GetProperty("text").GetString())
            .ToList();

        string Deltas<T>(Func<T, string> delta) => string.Concat(parts.OfType<T>().Select(delta));
        var text = Deltas<TextDeltaStreamPart>(part => part.Delta);
        var reasoning = Deltas<ReasoningDeltaStreamPart>(part => part.Delta);

        Assert.Equal("4", text);
        Assert.Equal(reasoning + text, string.Concat(logprobs));
    }

    [Fact]
    [UpstreamTest(
        Suite + "should return only the billed units without log probabilities",
        Coverage = UpstreamCoverage.Covered,
        Commit = "05b402faca9ba7b1184a29b325c7783952f6ea61"
    )]
    public async Task Should_return_only_the_billed_units_without_log_probabilities()
    {
        var options = TestPrompt();
        options.IncludeRawChunks = false;

        var parts = await Stream(Model(ChunksFixture("cohere-text")), options);

        JsonAssert.Equal(
            Assert.IsType<FinishStreamPart>(parts[^1]).ProviderMetadata!.Value,
            "{\"cohere\":{\"billedUnits\":{\"inputTokens\":12,\"outputTokens\":7}}}"
        );
    }
}
