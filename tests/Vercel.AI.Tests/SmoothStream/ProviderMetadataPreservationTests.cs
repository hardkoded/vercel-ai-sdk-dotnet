// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.RegularExpressions;
using Vercel.AI.GenerateText;
using Vercel.AI.Provider;
using Xunit;

namespace Vercel.AI.Tests.SmoothStream;

public sealed class ProviderMetadataPreservationTests : SmoothStreamTestBase
{
    private static readonly System.Text.Json.JsonElement s_metadataA = Meta("sig-a");

    private static readonly System.Text.Json.JsonElement s_metadataB = Meta("sig-b");

    private Task SmoothParts(params TextStreamPart[] parts) =>
        Run(parts, new SmoothStreamOptions { DelayInMs = null });

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/smooth-stream.test.ts::smoothStream > providerMetadata preservation::should preserve metadata from an empty delta when the buffer is empty",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldPreserveMetadataFromAnEmptyDeltaWhenTheBufferIsEmpty()
    {
        var metadata = Meta("sig_abc123");
        await Run(
            [
                new ReasoningStartPart("r1"),
                R("Let me think. ", "r1"),
                R(string.Empty, "r1", metadata),
                new ReasoningEndPart("r1"),
                new TextStartPart("t1"),
                D("Hello world", "t1"),
                new TextEndPart("t1"),
            ],
            new SmoothStreamOptions { DelayInMs = null }
        );
        ExpectOutput(
            new ReasoningStartPart("r1"),
            R("Let ", "r1"),
            R("me ", "r1"),
            R("think. ", "r1"),
            R(string.Empty, "r1", metadata),
            new ReasoningEndPart("r1"),
            new TextStartPart("t1"),
            D("Hello ", "t1"),
            D("world", "t1"),
            new TextEndPart("t1")
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/smooth-stream.test.ts::smoothStream > providerMetadata preservation::should preserve providerMetadata on reasoning-delta chunks (signature for Anthropic thinking)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldPreserveProviderMetadataOnReasoningDeltaChunksSignatureForAnthropicThinking()
    {
        var metadata = Meta("sig_abc123");
        await Run([
            new ReasoningStartPart("1"),
            R("I am"),
            R(" thinking..."),
            R(string.Empty, "1", metadata), // signature as an empty delta with providerMetadata
            new ReasoningEndPart("1"),
            new TextStartPart("2"),
            D("Hello!", "2"),
            new TextEndPart("2"),
        ]);

        var lastReasoningDelta = Parts.OfType<ReasoningDeltaPart>().Last();
        Assert.NotNull(lastReasoningDelta.ProviderMetadata);
        Assert.Equal(
            metadata.GetRawText(),
            lastReasoningDelta.ProviderMetadata!.Value.GetRawText()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/smooth-stream.test.ts::smoothStream > providerMetadata preservation::should preserve an empty metadata delta after an exact boundary",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldPreserveAnEmptyMetadataDeltaAfterAnExactBoundary()
    {
        await SmoothParts(R("Done "), R(string.Empty, "1", s_metadataA), new ReasoningEndPart("1"));
        ExpectOutput(R("Done "), R(string.Empty, "1", s_metadataA), new ReasoningEndPart("1"));
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/smooth-stream.test.ts::smoothStream > providerMetadata preservation::should not carry metadata to a metadata-free delta with the same id",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldNotCarryMetadataToAMetadataFreeDeltaWithTheSameId()
    {
        await SmoothParts(R("Signed", "1", s_metadataA), R(" plain "));
        ExpectOutput(R("Signed", "1", s_metadataA), R(" plain "));
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/smooth-stream.test.ts::smoothStream > providerMetadata preservation::should keep different metadata values with their source deltas",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldKeepDifferentMetadataValuesWithTheirSourceDeltas()
    {
        await SmoothParts(R("First", "1", s_metadataA), R(" second ", "1", s_metadataB));
        ExpectOutput(R("First", "1", s_metadataA), R(" second ", "1", s_metadataB));
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/smooth-stream.test.ts::smoothStream > providerMetadata preservation::should not carry word-chunk metadata to a subsequent delta type",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldNotCarryWordChunkMetadataToASubsequentDeltaType()
    {
        var metadata = Meta("sig_abc123");
        await SmoothParts(R("Signed ", "reasoning-1", metadata), D("Plain ", "text-1"));
        ExpectOutput(R("Signed ", "reasoning-1", metadata), D("Plain ", "text-1"));
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/smooth-stream.test.ts::smoothStream > providerMetadata preservation::should not carry line-chunk metadata to a subsequent delta id",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldNotCarryLineChunkMetadataToASubsequentDeltaId()
    {
        var metadata = Meta("sig_abc123");
        await Run(
            [D("Signed line\n", "text-1", metadata), D("Plain line\n", "text-2")],
            new SmoothStreamOptions { Chunking = SmoothStreamChunking.Line, DelayInMs = null }
        );
        ExpectOutput(D("Signed line\n", "text-1", metadata), D("Plain line\n", "text-2"));
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/smooth-stream.test.ts::smoothStream > providerMetadata preservation::should preserve providerMetadata on reasoning-start for redacted thinking",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldPreserveProviderMetadataOnReasoningStartForRedactedThinking()
    {
        var metadata = System.Text.Json.JsonSerializer.SerializeToElement(
            new Dictionary<string, object>
            {
                ["anthropic"] = new Dictionary<string, string>
                {
                    ["redactedData"] = "redacted-thinking-data",
                },
            }
        );
        await Run([new ReasoningStartPart("1", metadata), new ReasoningEndPart("1")]);

        // reasoning-start should pass through unchanged with providerMetadata
        var reasoningStart = Parts.OfType<ReasoningStartPart>().First();
        Assert.NotNull(reasoningStart.ProviderMetadata);
        Assert.Equal(metadata.GetRawText(), reasoningStart.ProviderMetadata!.Value.GetRawText());
    }

    [Theory]
    [UpstreamTest(
        "packages/ai/src/generate-text/smooth-stream.test.ts::smoothStream > providerMetadata preservation::should preserve providerMetadata on every $chunking-chunked $deltaType part",
        Coverage = UpstreamCoverage.Covered
    )]
    [InlineData(
        SmoothStreamChunking.Word,
        true,
        "First second final",
        new[] { "First ", "second ", "final" }
    )]
    [InlineData(
        SmoothStreamChunking.Line,
        false,
        "First line\nSecond line\nfinal line",
        new[] { "First line\n", "Second line\n", "final line" }
    )]
    public async Task ShouldPreserveProviderMetadataOnEveryChunkedPart(
        SmoothStreamChunking chunking,
        bool reasoning,
        string inputText,
        string[] expectedText
    )
    {
        var metadata = Meta("sig_abc123");
        TextStreamPart Delta(string text) =>
            reasoning ? R(text, "1", metadata) : D(text, "1", metadata);
        TextStreamPart[] input = reasoning
            ? [new ReasoningStartPart("1"), Delta(inputText), new ReasoningEndPart("1")]
            : [new TextStartPart("1"), Delta(inputText), new TextEndPart("1")];

        await Run(input, new SmoothStreamOptions { Chunking = chunking, DelayInMs = null });

        Assert.Equal(
            expectedText.Select(Delta).Select(Describe).ToArray(),
            Parts.Where(p => p is TextDeltaPart or ReasoningDeltaPart).Select(Describe).ToArray()
        );
    }
}
