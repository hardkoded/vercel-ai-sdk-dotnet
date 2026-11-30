// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Prompt;
using Vercel.AI.Provider;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.AmazonBedrock.BedrockStreamSupport;

namespace Vercel.AI.Tests.Upstream.AmazonBedrock.AmazonBedrockUsageRaw;

public sealed class AmazonBedrockChatLanguageModelRawUsageTests
{
    private const string Suite =
        "packages/amazon-bedrock/src/amazon-bedrock-usage-raw.test.ts::AmazonBedrockChatLanguageModel raw usage::";

    private const string CompleteUsage =
        """{"inputTokens":13,"outputTokens":5,"totalTokens":18,"cacheReadInputTokens":3,"cacheWriteInputTokens":2,"cacheDetails":[{"inputTokens":2,"ttl":"T5M","providerCacheMetadata":{"source":"provider"}}],"providerUsageMetadata":{"serverToolUsage":{}}}""";

    private static readonly LanguageModelCallOptions Options = new()
    {
        Prompt = new ModelMessage[] { new UserModelMessage("Hello") },
    };

    private static BedrockRecordingHandler GenerateHandler(string usage) =>
        new(
            """{"output":{"message":{"role":"assistant","content":[]}},"stopReason":"end_turn","usage":"""
                + usage
                + "}"
        );

    private static BedrockEventStreamHandler StreamHandler(string usage) =>
        new(
            new[]
            {
                EventStreamFrames.Event("messageStop", """{"stopReason":"end_turn"}"""),
                EventStreamFrames.Event(
                    "metadata",
                    """{"metrics":{"latencyMs":1},"usage":""" + usage + "}"
                ),
            }
        );

    private static string WithUsage(string field, string value)
    {
        var usage = System.Text.Json.Nodes.JsonNode.Parse(CompleteUsage)!.AsObject();
        usage[field] = System.Text.Json.Nodes.JsonNode.Parse(value);
        return usage.ToJsonString();
    }

    private static void ExpectNormalizedUsage(LanguageModelUsage usage)
    {
        Assert.Equal(18, usage.InputTokens);
        Assert.Equal(13, usage.NoCacheInputTokens);
        Assert.Equal(3, usage.CacheReadTokens);
        Assert.Equal(2, usage.CacheWriteTokens);
        Assert.Equal(5, usage.OutputTokens);
        Assert.Equal(5, usage.TextTokens);
        Assert.Null(usage.ReasoningTokens);
    }

    private static bool SameJson(string expected, JsonElement actual)
    {
        using var document = JsonDocument.Parse(expected);
        return JsonSerializer.Serialize(document.RootElement) == JsonSerializer.Serialize(actual);
    }

    [Fact]
    [UpstreamTest(
        Suite + "preserves complete raw usage through doGenerate parsing",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Preserves_complete_raw_usage_through_doGenerate_parsing()
    {
        var result = await CreateModel(GenerateHandler(CompleteUsage))
            .DoGenerateAsync(Options, CancellationToken.None);

        Assert.True(SameJson(CompleteUsage, result.Usage.Raw!.Value));
        ExpectNormalizedUsage(result.Usage);
    }

    [Fact]
    [UpstreamTest(
        Suite + "preserves complete raw usage through the event-stream parser",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Preserves_complete_raw_usage_through_the_event_stream_parser()
    {
        var parts = await Stream(StreamHandler(CompleteUsage), Options);

        var finish = parts.OfType<FinishStreamPart>().Single();
        Assert.True(SameJson(CompleteUsage, finish.Usage.Raw!.Value));
        ExpectNormalizedUsage(finish.Usage);
    }

    [Fact]
    [UpstreamTest(
        Suite + "validates known cache detail fields during doGenerate parsing",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Validates_known_cache_detail_fields_during_doGenerate_parsing()
    {
        var handler = GenerateHandler(
            WithUsage("cacheDetails", """[{"inputTokens":"2","ttl":"T5M"}]""")
        );

        var error = await Assert.ThrowsAsync<ApiException>(() =>
            CreateModel(handler).DoGenerateAsync(Options, CancellationToken.None)
        );

        Assert.Equal("Invalid JSON response", error.Message);
        Assert.IsType<global::Vercel.AI.ProviderUtils.TypeValidationException>(
            error.InnerException
        );
        Assert.Contains("\"inputTokens\"", error.InnerException!.Message);
    }

    [Fact]
    [UpstreamTest(
        Suite + "validates totalTokens in streaming usage",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Validates_totalTokens_in_streaming_usage()
    {
        var parts = await Stream(StreamHandler(WithUsage("totalTokens", "\"18\"")), Options);

        Assert.Contains(parts.OfType<ErrorStreamPart>(), part =>
            part.Message.Contains("totalTokens")
        );
    }
}
