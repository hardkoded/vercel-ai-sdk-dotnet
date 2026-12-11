// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using static Vercel.AI.Tests.Upstream.Cohere.CohereTestSupport;

namespace Vercel.AI.Tests.Upstream.Cohere.CohereChatLanguageModel;

/// <summary>Port of <c>cohere-chat-language-model.test.ts</c> &gt; <c>doGenerate</c> &gt; <c>logprobs</c>.</summary>
public sealed class DoGenerateLogprobsTests
{
    private const string Suite =
        "packages/cohere/src/cohere-chat-language-model.test.ts::doGenerate > logprobs::";

    [Fact]
    [UpstreamTest(
        Suite + "should request the log probabilities and return them as provider metadata",
        Coverage = UpstreamCoverage.Covered,
        Commit = "5c49190864c434db3220173a3d7139256de71e5e"
    )]
    public async Task Should_request_the_log_probabilities_and_return_them_as_provider_metadata()
    {
        var handler = JsonFixture("cohere-logprobs");
        var options = TestPrompt();
        options.ProviderOptions = new Dictionary<string, JsonElement>
        {
            ["cohere"] = Json("{\"logprobs\":true}"),
        };

        var result = await Model(handler).DoGenerateAsync(options, CancellationToken.None);

        Assert.True(Json(handler.Calls[0].Text).GetProperty("logprobs").GetBoolean());
        JsonAssert.Equal(
            result.ProviderMetadata!.Value,
            "{\"cohere\":{\"billedUnits\":{\"inputTokens\":3,\"outputTokens\":8},\"logprobs\":[{\"text\":\"Hello\",\"token_ids\":[28339],\"logprobs\":[-0.20925146]},{\"text\":\"!\",\"token_ids\":[8],\"logprobs\":[-0.76003593]},{\"text\":\" It\",\"token_ids\":[2332],\"logprobs\":[-0.35428324]},{\"text\":\"'s\",\"token_ids\":[1914],\"logprobs\":[-0.00050567713]},{\"text\":\" great\",\"token_ids\":[4153],\"logprobs\":[-0.26957017]},{\"text\":\" to\",\"token_ids\":[1726],\"logprobs\":[-5.9604633e-7]},{\"text\":\" connect\",\"token_ids\":[8671],\"logprobs\":[-0.70860577]},{\"text\":\" with\",\"token_ids\":[1865],\"logprobs\":[-0.0005252174]}]}}"
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should return only the billed units without log probabilities",
        Coverage = UpstreamCoverage.Covered,
        Commit = "05b402faca9ba7b1184a29b325c7783952f6ea61"
    )]
    public async Task Should_return_only_the_billed_units_without_log_probabilities()
    {
        var result = await Model(JsonFixture("cohere-text"))
            .DoGenerateAsync(TestPrompt(), CancellationToken.None);

        JsonAssert.Equal(
            result.ProviderMetadata!.Value,
            "{\"cohere\":{\"billedUnits\":{\"inputTokens\":12,\"outputTokens\":7}}}"
        );
    }
}
