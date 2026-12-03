// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.Google.GoogleBatch.GoogleBatchTests;

namespace Vercel.AI.Tests.Upstream.Google.GoogleBatch;

public sealed class GoogleBatchResultLifecycleTests
{
    [Fact]
    [UpstreamTest(
        "packages/google/src/google-batch.test.ts::GoogleBatch > batch result lifecycle::rejects result retrieval while the batch is pending",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rejects_result_retrieval_while_the_batch_is_pending()
    {
        var handler = new GoogleBatchRecorder().Json(
            GoogleBatchTests.Batch,
            Operation(
                new JsonObject { ["state"] = "BATCH_STATE_RUNNING" },
                new JsonObject { ["done"] = false }
            )
        );
        var batch = CreateBatch(handler);

        var error = await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            batch.DoGetResultsAsync(OperationCall(), CancellationToken.None)
        );

        Assert.Equal("batchId", error.Parameter);
        Assert.Contains("Google batch \"batches/batch-123\" is not complete.", error.Message);
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-batch.test.ts::GoogleBatch > batch result lifecycle::fails an invalid item and continues with later results",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Fails_an_invalid_item_and_continues_with_later_results()
    {
        var handler = PrepareOutput(
            new GoogleBatchRecorder(),
            JsonAssert.ParseObject(
                """
                {"key":"invalid-request","response":{"candidates":[{"content":{"role":"model","parts":[{"text":42}]}}]}}
                """
            ),
            new JsonObject
            {
                ["key"] = "valid-request",
                ["response"] = GoogleResponse("response-valid", "Paris"),
            }
        );
        var batch = CreateBatch(handler);

        var stream = await batch.DoGetResultsAsync(OperationCall(), CancellationToken.None);
        var results = await ReadAllAsync(stream);

        Assert.Equal(2, results.Count);
        Assert.Equal("invalid-request", results[0].Id);
        Assert.Equal("failed", results[0].Status);
        Assert.Equal(
            "Google returned an invalid GenerateContent batch result.",
            results[0].ErrorMessage
        );
        Assert.Equal("invalid_response", results[0].ErrorCode);
        Assert.Equal("valid-request", results[1].Id);
        Assert.Equal("succeeded", results[1].Status);
        Assert.Equal("text", results[1].Text!.Content[0].Type);
        Assert.Equal("Paris", results[1].Text!.Content[0].Text);
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-batch.test.ts::GoogleBatch > batch result lifecycle::rejects a completed batch without output",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rejects_a_completed_batch_without_output()
    {
        var handler = new GoogleBatchRecorder().Json(GoogleBatchTests.Batch, Operation());
        var batch = CreateBatch(handler);

        var error = await Assert.ThrowsAsync<InvalidResponseDataException>(() =>
            batch.DoGetResultsAsync(OperationCall(), CancellationToken.None)
        );

        Assert.Equal(
            "Google batch \"batches/batch-123\" completed without batch output.",
            error.Message
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-batch.test.ts::GoogleBatch > batch result lifecycle::fails unsupported items and continues with later results",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Fails_unsupported_items_and_continues_with_later_results()
    {
        var toolResponse = GoogleResponse("response-tool", string.Empty);
        toolResponse["candidates"] = JsonNode.Parse(
            """
            [{"content":{"role":"model","parts":[{"functionCall":{"id":"call-1","name":"weather","args":{"city":"Paris"}}}]},"finishReason":"STOP"}]
            """
        );
        var handler = PrepareOutput(
            new GoogleBatchRecorder(),
            JsonAssert.ParseObject(
                """
                {"key":"image-request","response":{"candidates":[{"content":{"role":"model","parts":[{"text":"Generated image:"},{"inlineData":{"mimeType":"image/png","data":"aW1hZ2U="}}]},"finishReason":"STOP"}]}}
                """
            ),
            new JsonObject
            {
                ["key"] = "text-request",
                ["response"] = GoogleResponse("response-text", "Paris"),
            },
            new JsonObject { ["key"] = "tool-request", ["response"] = toolResponse }
        );
        var batch = CreateBatch(handler);

        var stream = await batch.DoGetResultsAsync(OperationCall(), CancellationToken.None);
        var results = await ReadAllAsync(stream);

        Assert.Equal(3, results.Count);
        Assert.Equal("image", results[0].Type);
        Assert.Equal("image-request", results[0].Id);
        Assert.Equal("succeeded", results[0].Status);
        Assert.Equal("text-request", results[1].Id);
        Assert.Equal("succeeded", results[1].Status);
        Assert.Equal("Paris", results[1].Text!.Content[0].Text);
        Assert.Equal("tool-request", results[2].Id);
        Assert.Equal("succeeded", results[2].Status);
        var call = Assert.Single(results[2].Text!.Content);
        Assert.Equal("tool-call", call.Type);
        Assert.Equal("call-1", call.ToolCallId);
        Assert.Equal("weather", call.ToolName);
        Assert.Equal("""{"city":"Paris"}""", call.Text);
    }
}
