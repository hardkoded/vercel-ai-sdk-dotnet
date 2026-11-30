// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Tests.Upstream.ProviderUtils.ParseJsonEventStream;

/// <summary>Port of <c>parse-json-event-stream.test.ts</c> &gt; <c>parseJsonEventStream</c>.</summary>
public sealed class ParseJsonEventStreamTests
{
    private const string Prefix =
        "packages/provider-utils/src/parse-json-event-stream.test.ts::parseJsonEventStream::";
    private const string Commit = "aa7cb79b9c92ca548fc703261b467af7b1cbb980";
    private const int MiB = 1024 * 1024;
    private const int MaxEventSize = 64 * MiB;

    private static readonly JsonNode ValueSchema = JsonSchemas.Object(
        new[] { new KeyValuePair<string, JsonNode>("value", JsonSchemas.String()) },
        new[] { "value" }
    );

    [Fact]
    [UpstreamTest(
        Prefix + "should parse events and ignore the [DONE] event",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Should_parse_events_and_ignore_the_DONE_event()
    {
        using var stream = new ChunkedStream(
            Encoding.UTF8.GetBytes(
                "data: {\"value\":\"a\"}\n\ndata: {\"value\":\"b\"}\n\ndata: [DONE]\n\n"
            ),
            20
        );

        var results = new List<JsonParseResult>();
        await foreach (var result in JsonStreams.ReadJsonEventsAsync(stream, ValueSchema))
        {
            results.Add(result);
        }

        Assert.Equal(2, results.Count);
        Assert.True(results[0].Success);
        Assert.Equal("a", results[0].Value!.Value.GetProperty("value").GetString());
        Assert.True(results[1].Success);
        Assert.Equal("b", results[1].Value!.Value.GetProperty("value").GetString());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should parse an event that is close to the maximum event size",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Should_parse_an_event_that_is_close_to_the_maximum_event_size()
    {
        using var content = new RepeatingContent("data: \"", new string('a', MiB), 63, "\"\n\n");
        using var stream = await content.ReadAsStreamAsync();

        var results = new List<JsonParseResult>();
        await foreach (var result in JsonStreams.ReadJsonEventsAsync(stream, JsonSchemas.String()))
        {
            results.Add(result);
        }

        var single = Assert.Single(results);
        Assert.True(single.Success);
        Assert.Equal(63 * MiB, single.Value!.Value.GetString()!.Length);
    }

    [Theory]
    [InlineData(15, "parse the event")]
    [InlineData(14, "fail")]
    [UpstreamTest(
        Prefix
            + "should $expected when the maximum event size is $maxEventSize and 15 characters are buffered",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Should_expected_when_the_maximum_event_size_is_and_15_characters_are_buffered(
        int maxEventSize,
        string expected
    )
    {
        Assert.Equal(maxEventSize == 15 ? "parse the event" : "fail", expected);

        // the first chunk is an incomplete event with 15 characters:
        using var content = new RepeatingContent("data: {\"value\":", "\"a\"}\n\n", 1);
        using var stream = await content.ReadAsStreamAsync();

        var results = new List<JsonParseResult>();
        var read = async () =>
        {
            await foreach (
                var result in JsonStreams.ReadJsonEventsAsync(
                    stream,
                    ValueSchema,
                    maxEventSize: maxEventSize
                )
            )
            {
                results.Add(result);
            }
        };

        if (maxEventSize == 15)
        {
            await read();
            var single = Assert.Single(results);
            Assert.True(single.Success);
            Assert.Equal("a", single.Value!.Value.GetProperty("value").GetString());
        }
        else
        {
            var error = await Assert.ThrowsAsync<ParseError>(read);
            Assert.Equal("max-buffer-size-exceeded", error.Type);
        }
    }

    [Theory]
    [InlineData("a line that never ends", "data: ", "")]
    [InlineData("an event that never ends", "data: {\n", "data: ")]
    [UpstreamTest(
        Prefix + "should fail and cancel the stream when $name exceeds the maximum event size",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Should_fail_and_cancel_the_stream_when_name_exceeds_the_maximum_event_size(
        string name,
        string first,
        string repeatedPrefix
    )
    {
        Assert.NotEmpty(name);
        var repeated = repeatedPrefix + new string(' ', MiB) + (repeatedPrefix == "" ? "" : "\n");
        using var content = new RepeatingContent(first, repeated, 80);
        using var response = RepeatingContent.Response(content);

        // The response handler owns the body, so it releases it when the stream fails.
        var result = await ResponseHandlers.CreateEventSourceResponseAsync(
            response,
            "test-url",
            null,
            null
        );
        var error = await Assert.ThrowsAsync<ParseError>(async () =>
        {
            await foreach (var _ in result.Value) { }
        });
        Assert.Equal("max-buffer-size-exceeded", error.Type);
        Assert.True(content.Cancelled);

        // reading stops shortly after the limit is exceeded, before the stream ends:
        Assert.True(content.SentBytes > MaxEventSize);
        Assert.True(content.SentBytes < MaxEventSize + 8L * MiB);
    }
}
