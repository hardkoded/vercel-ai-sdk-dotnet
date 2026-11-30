// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Tests.Upstream.ProviderUtils.ResponseHandler;

/// <summary>Port of <c>response-handler.test.ts</c> &gt; <c>createEventSourceResponseHandler &gt; maxEventSize</c>.</summary>
public sealed class CreateEventSourceResponseHandlerMaxEventSizeTests
{
    private const string Prefix =
        "packages/provider-utils/src/response-handler.test.ts::createEventSourceResponseHandler > maxEventSize::";
    private const string Commit = "80d778a6d509a1932dffb5063c9a8ba1a26caaba";

    private static readonly string Event = "data: {\"value\":\"" + new string('x', 100) + "\"}\n\n";

    [Fact]
    [UpstreamTest(
        Prefix + "should fail the stream when an event is larger than maxEventSize",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Should_fail_the_stream_when_an_event_is_larger_than_maxEventSize()
    {
        var error = await Assert.ThrowsAsync<ParseError>(() => Read(50));

        Assert.Equal("max-buffer-size-exceeded", error.Type);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should parse an event within maxEventSize",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Should_parse_an_event_within_maxEventSize()
    {
        var result = await Read(1000);

        Assert.True(result.Success);
        Assert.Equal(new string('x', 100), result.Value!.Value.GetProperty("value").GetString());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should parse without the option",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Should_parse_without_the_option()
    {
        var result = await Read(null);

        Assert.True(result.Success);
    }

    // The limit applies to data that is buffered across chunks.
    private static async Task<JsonParseResult> Read(int? maxEventSize)
    {
        var bytes = Encoding.UTF8.GetBytes(Event);
        using var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StreamContent(new ChunkedStream(bytes, 60)),
        };
        var schema = JsonSchemas.Object(
            new[] { new KeyValuePair<string, JsonNode>("value", JsonSchemas.String()) },
            new[] { "value" }
        );

        var result = await ResponseHandlers.CreateEventSourceResponseAsync(
            response,
            "test-url",
            null,
            schema,
            maxEventSize: maxEventSize ?? JsonStreams.DefaultMaxEventSize
        );
        await using var enumerator = result.Value.GetAsyncEnumerator();
        Assert.True(await enumerator.MoveNextAsync());
        return enumerator.Current;
    }
}
