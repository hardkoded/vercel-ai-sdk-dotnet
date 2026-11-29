// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Perplexity;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.PerplexityLanguageModelTests.PerplexityAgentSupport;

namespace Vercel.AI.Tests.PerplexityLanguageModelTests;

/// <summary>Port of <c>perplexity-language-model.test.ts</c> &gt; <c>doStream</c>.</summary>
public sealed class DoStreamTests
{
    [Theory]
    [InlineData("response.completed")]
    [InlineData("response.incomplete")]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doStream::preserves an explicit %s event without response details",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Preserves_an_explicit_event_without_response_details(string type)
    {
        var capture = new RequestCaptureHandler
        {
            ResponseBody = ChatTestSupport.Sse("{\"type\":\"" + type + "\"}"),
            MediaType = "text/event-stream",
        };

        var parts = await Stream(capture);

        Assert.DoesNotContain(parts, part => part is ErrorStreamPart);
        var finish = Assert.IsType<FinishStreamPart>(
            Assert.Single(parts, part => part is FinishStreamPart)
        );
        Assert.Equal(FinishReason.Other, finish.FinishReason);
        Assert.Null(finish.RawFinishReason);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doStream::handles a truncated stream (with error: %s)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Handles_a_truncated_stream(bool withError)
    {
        var events = File.ReadAllLines(
                Path.Combine(
                    AppContext.BaseDirectory,
                    "Fixtures",
                    "perplexity-agent-web-search.sse"
                )
            )
            .Where(line => line.StartsWith("data: ", StringComparison.Ordinal))
            .Select(line => line.Substring("data: ".Length))
            .ToList();
        var firstText = events.FindIndex(line =>
            JsonNode.Parse(line)!["type"]!.GetValue<string>() == "response.output_text.delta"
        );
        Assert.True(firstText >= 0);

        var body =
            string.Concat(events.Take(firstText + 1).Select(line => "data: " + line + "\n\n"))
            + (withError ? "data: {invalid-json}\n\n" : string.Empty);
        var capture = new RequestCaptureHandler
        {
            ResponseBody = body,
            MediaType = "text/event-stream",
        };

        var parts = await Stream(capture);

        Assert.Contains(parts, part => part is TextDeltaStreamPart);
        Assert.Equal(withError ? 1 : 0, parts.Count(part => part is ErrorStreamPart));
        var finish = Assert.IsType<FinishStreamPart>(
            Assert.Single(parts, part => part is FinishStreamPart)
        );
        Assert.Equal(
            withError ? FinishReason.Error : FinishReason.Interrupted,
            finish.FinishReason
        );
        Assert.Null(finish.RawFinishReason);
    }

    private static async Task<List<LanguageModelStreamPart>> Stream(RequestCaptureHandler capture)
    {
        var model = PerplexityProvider
            .Create(new OpenAICompatibleOptions { ApiKey = "secret" }, capture)
            .LanguageModel("low");
        return await ChatTestSupport.Read(
            await model.DoStreamAsync(ChatTestSupport.Prompt(), CancellationToken.None)
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doStream::parses captured Agent API web search events",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Parses_captured_Agent_API_web_search_events()
    {
        var sse = File.ReadAllText(Fixture("perplexity-agent-web-search.sse"));
        var handler = new AgentHandler(sse, sse: true);
        var parts = await Read(
            (
                await Create(handler)
                    .LanguageModel("fast")
                    .DoStreamAsync(PromptOf("Find TypeScript"), CancellationToken.None)
            )
        );

        Assert.DoesNotContain(parts, part => part is ErrorStreamPart);
        var text = string.Concat(parts.OfType<TextDeltaStreamPart>().Select(part => part.Delta));
        Assert.Equal(
            "The official TypeScript website is **typescriptlang.org**; TypeScript is a strongly typed programming language that builds on JavaScript and adds syntax for types.[7]",
            text
        );
        var sources = parts.OfType<SourceStreamPart>().ToList();
        Assert.NotEmpty(sources);
        Assert.Equal(sources.Count, sources.Select(source => source.Url).Distinct().Count());
        var finish = Assert.Single(parts.OfType<FinishStreamPart>());
        Assert.Equal(FinishReason.Stop, finish.FinishReason);
        Assert.Equal("completed", finish.RawFinishReason);
        Assert.Equal(3007, finish.Usage.InputTokens);
        Assert.True(Body(handler).GetProperty("stream").GetBoolean());
    }

    [Fact]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doStream::preserves native tool traces in raw chunks without rejecting the response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Preserves_native_tool_traces_in_raw_chunks_without_rejecting_the_response()
    {
        var finance =
            "{\"type\":\"finance_results\",\"categories\":[\"quote\"],\"tickers\":[\"AAPL\"],\"results\":[{\"category\":\"quote\",\"content\":\"AAPL: $230.00\"}]}";
        var first =
            "{\"type\":\"response.output_item.done\",\"output_index\":0,\"item\":" + finance + "}";
        var events = Event(first) + CreateStreamEvents(financePrefix: finance);
        var options = PromptOf("Hello");
        options.IncludeRawChunks = true;
        var parts = await Read(
            (
                await Create(new AgentHandler(events, sse: true))
                    .LanguageModel("low")
                    .DoStreamAsync(options, CancellationToken.None)
            )
        );

        Assert.DoesNotContain(parts, part => part is ErrorStreamPart);
        Assert.Contains(parts.OfType<RawStreamPart>(), part => part.RawJson == first);
        Assert.Equal(FinishReason.Stop, parts.OfType<FinishStreamPart>().Last().FinishReason);
    }

    [Fact]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doStream::streams typed Agent API events as text, sources, usage, and metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Streams_typed_Agent_API_events_as_text_sources_usage_and_metadata()
    {
        var parts = await Read(
            (
                await Create(new AgentHandler(CreateStreamEvents(), sse: true))
                    .LanguageModel("low")
                    .DoStreamAsync(PromptOf("Hello"), CancellationToken.None)
            )
        );
        var deltas = parts.OfType<TextDeltaStreamPart>().ToList();

        Assert.Contains(parts, part => part is StreamStartStreamPart);
        var metadata = Assert.Single(parts.OfType<ResponseMetadataStreamPart>());
        Assert.Equal("resp-123", metadata.Id);
        Assert.Equal("openai/gpt-5.1", metadata.ModelId);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1784292159), metadata.Timestamp);
        Assert.Contains(parts.OfType<SourceStreamPart>(), source =>
            source.Url == "https://example.com/source"
        );
        Assert.Equal(new[] { "Hello ", "from Perplexity." }, deltas.Select(part => part.Delta));
        Assert.All(deltas, part => Assert.Equal("msg-123", part.Id));
        var finish = Assert.Single(parts.OfType<FinishStreamPart>());
        Assert.Equal(FinishReason.Stop, finish.FinishReason);
        Assert.Equal("completed", finish.RawFinishReason);
        Assert.Equal(120, finish.Usage.InputTokens);
        Assert.Equal(45, finish.Usage.OutputTokens);
    }

    [Fact]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doStream::sends the Agent API streaming request body",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Sends_the_Agent_API_streaming_request_body()
    {
        var handler = new AgentHandler(CreateStreamEvents(), sse: true);
        await Read(
            (
                await Create(handler)
                    .LanguageModel("low")
                    .DoStreamAsync(PromptOf("Hello"), CancellationToken.None)
            )
        );
        var body = Body(handler);

        Assert.Equal("low", body.GetProperty("preset").GetString());
        Assert.Equal("Hello", body.GetProperty("input")[0].GetProperty("content").GetString());
        Assert.True(body.GetProperty("stream").GetBoolean());
    }

    [Fact]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doStream::streams raw Agent API events when requested",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Streams_raw_Agent_API_events_when_requested()
    {
        var created =
            "{\"type\":\"response.created\",\"sequence_number\":0,\"response\":"
            + SampleResponse("{\"output\":[],\"usage\":null}")
            + "}";
        var options = PromptOf("Hello");
        options.IncludeRawChunks = true;
        var parts = await Read(
            (
                await Create(new AgentHandler(CreateStreamEvents(), sse: true))
                    .LanguageModel("low")
                    .DoStreamAsync(options, CancellationToken.None)
            )
        );
        var raw = parts.OfType<RawStreamPart>().ToList();

        Assert.Equal(6, raw.Count);
        Assert.Equal(created, raw[0].RawJson);
    }

    [Fact]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doStream::streams function calls from output items",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Streams_function_calls_from_output_items()
    {
        var call =
            "{\"id\":\"fc-123\",\"type\":\"function_call\",\"status\":\"completed\",\"call_id\":\"call-123\",\"name\":\"weather\",\"arguments\":\"{\\\"city\\\":\\\"San Francisco\\\"}\"}";
        var events =
            Event("{\"type\":\"response.output_item.done\",\"item\":" + call + "}")
            + Event(
                "{\"type\":\"response.completed\",\"response\":"
                    + SampleResponse("{\"status\":\"requires_action\",\"output\":[" + call + "]}")
                    + "}"
            );
        var parts = await Read(
            (
                await Create(new AgentHandler(events, sse: true))
                    .LanguageModel("low")
                    .DoStreamAsync(PromptOf("Hello"), CancellationToken.None)
            )
        );
        var tool = Assert.Single(parts.OfType<ToolCallStreamPart>());

        Assert.Equal("call-123", tool.ToolCallId);
        Assert.Equal("weather", tool.ToolName);
        Assert.Equal("{\"city\":\"San Francisco\"}", tool.ArgumentsJson);
        Assert.Equal(
            FinishReason.ToolCalls,
            Assert.Single(parts.OfType<FinishStreamPart>()).FinishReason
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doStream::streams sources from fetch URL reasoning events",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Streams_sources_from_fetch_URL_reasoning_events()
    {
        var events = Event(
            "{\"type\":\"response.reasoning.fetch_url_results\",\"sequence_number\":0,\"contents\":[{\"title\":\"Fetched page\",\"url\":\"https://example.com/fetched\",\"snippet\":\"Fetched content.\"}]}"
        );
        var parts = await Read(
            (
                await Create(new AgentHandler(events, sse: true))
                    .LanguageModel("low")
                    .DoStreamAsync(PromptOf("Hello"), CancellationToken.None)
            )
        );
        var source = Assert.Single(parts.OfType<SourceStreamPart>());

        Assert.Equal("https://example.com/fetched", source.Url);
        Assert.Equal("Fetched page", source.Title);
    }

    [Fact]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doStream::accepts null fields in stream events",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Accepts_null_fields_in_stream_events()
    {
        var sse = File.ReadAllText(Fixture("perplexity-agent-null-events.sse"));
        var parts = await Read(
            (
                await Create(new AgentHandler(sse, sse: true))
                    .LanguageModel("low")
                    .DoStreamAsync(PromptOf("Hello"), CancellationToken.None)
            )
        );

        Assert.DoesNotContain(parts, part => part is ErrorStreamPart);
        Assert.Equal(
            FinishReason.Interrupted,
            Assert.Single(parts.OfType<FinishStreamPart>()).FinishReason
        );
        Assert.Equal(
            "Fetched content from 0 URLs",
            string.Concat(parts.OfType<ReasoningDeltaStreamPart>().Select(part => part.Delta))
        );
        Assert.Contains(parts, part =>
            part is ReasoningStartStreamPart start && start.Id == "reasoning-0"
        );
        Assert.Contains(parts, part =>
            part is ReasoningEndStreamPart end && end.Id == "reasoning-0"
        );
        Assert.Equal(
            new[] { "text-start", "text-delta", "text-end" },
            parts
                .Where(part => part.Type.StartsWith("text-", StringComparison.Ordinal))
                .Select(part => part.Type)
        );
        Assert.Equal(
            "Hello",
            string.Concat(parts.OfType<TextDeltaStreamPart>().Select(part => part.Delta))
        );
        Assert.Equal("msg-1", Assert.Single(parts.OfType<TextStartStreamPart>()).Id);
        Assert.Equal("msg-1", Assert.Single(parts.OfType<TextDeltaStreamPart>()).Id);
        Assert.Equal("msg-1", Assert.Single(parts.OfType<TextEndStreamPart>()).Id);
        Assert.Empty(parts.OfType<SourceStreamPart>());
    }

    [Fact]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doStream::emits a fetched URL only once with its later search result ID",
        Coverage = UpstreamCoverage.Covered
    )]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doStream::deduplicates a URL across annotations, search results, and fetched contents",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Emits_a_fetched_URL_only_once_and_deduplicates_a_URL_across_sources()
    {
        var search =
            "{\"id\":7,\"title\":\"Search result\",\"url\":\"https://example.com/source\",\"snippet\":\"Search result content.\"}";
        var message =
            "{\"type\":\"message\",\"content\":[{\"type\":\"output_text\",\"text\":\"Answer\",\"annotations\":[{\"type\":\"url_citation\",\"url\":\"https://example.com/source\"}]}]}";
        var events = string.Join(
            string.Empty,
            new[]
            {
                Event(
                    "{\"type\":\"response.reasoning.fetch_url_results\",\"contents\":[{\"title\":\"Fetched page\",\"url\":\"https://example.com/source\",\"snippet\":\"Fetched content.\"}]}"
                ),
                Event(
                    "{\"type\":\"response.reasoning.search_results\",\"results\":[" + search + "]}"
                ),
                Event("{\"type\":\"response.output_item.done\",\"item\":" + message + "}"),
                Event(
                    "{\"type\":\"response.completed\",\"response\":"
                        + SampleResponse(
                            "{\"output\":[{\"type\":\"search_results\",\"results\":["
                                + search
                                + "]},"
                                + message
                                + "]}"
                        )
                        + "}"
                ),
            }
        );
        var parts = await Read(
            (
                await Create(new AgentHandler(events, sse: true))
                    .LanguageModel("low")
                    .DoStreamAsync(PromptOf("Hello"), CancellationToken.None)
            )
        );
        var source = Assert.Single(parts.OfType<SourceStreamPart>());

        Assert.Equal("7", source.Id);
        Assert.Equal("https://example.com/source", source.Url);
        Assert.Equal(
            7,
            source
                .ProviderMetadata!.Value.GetProperty("perplexity")
                .GetProperty("resultId")
                .GetInt32()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doStream::streams Agent API reasoning thoughts",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Streams_Agent_API_reasoning_thoughts()
    {
        var events = string.Join(
            string.Empty,
            new[]
            {
                Event(
                    "{\"type\":\"response.reasoning.started\",\"sequence_number\":0,\"thought\":\"Planning. \"}"
                ),
                Event(
                    "{\"type\":\"response.reasoning.search_queries\",\"sequence_number\":1,\"queries\":[\"latest AI news\"],\"thought\":\"Searching. \"}"
                ),
                Event(
                    "{\"type\":\"response.reasoning.search_results\",\"sequence_number\":2,\"results\":[],\"thought\":\"Reviewing results. \"}"
                ),
                Event(
                    "{\"type\":\"response.reasoning.fetch_url_queries\",\"sequence_number\":3,\"urls\":[\"https://example.com/source\"],\"thought\":\"Fetching details. \"}"
                ),
                Event(
                    "{\"type\":\"response.reasoning.fetch_url_results\",\"sequence_number\":4,\"contents\":[],\"thought\":\"Checking details. \"}"
                ),
                Event(
                    "{\"type\":\"response.reasoning.stopped\",\"sequence_number\":5,\"thought\":\"Done.\"}"
                ),
            }
        );
        var parts = await Read(
            (
                await Create(new AgentHandler(events, sse: true))
                    .LanguageModel("low")
                    .DoStreamAsync(PromptOf("Hello"), CancellationToken.None)
            )
        );
        var thoughts = parts.OfType<ReasoningDeltaStreamPart>().Select(part => part.Delta).ToList();

        Assert.Equal(
            new[]
            {
                "Planning. ",
                "Searching. ",
                "Reviewing results. ",
                "Fetching details. ",
                "Checking details. ",
                "Done.",
            },
            thoughts
        );
        Assert.All(thoughts, _ =>
            Assert.Contains(parts, part =>
                part is ReasoningStartStreamPart start && start.Id == "reasoning-0"
            )
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doStream::handles incomplete terminal events and preserves usage",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Handles_incomplete_terminal_events_and_preserves_usage()
    {
        var events = Event(
            "{\"type\":\"response.incomplete\",\"response\":"
                + SampleResponse(
                    "{\"status\":\"incomplete\",\"incomplete_details\":{\"reason\":\"max_output_tokens\"}}"
                )
                + "}"
        );
        var parts = await Read(
            (
                await Create(new AgentHandler(events, sse: true))
                    .LanguageModel("low")
                    .DoStreamAsync(PromptOf("Hello"), CancellationToken.None)
            )
        );
        var text = Assert.Single(parts.OfType<TextDeltaStreamPart>());
        var finish = Assert.Single(parts.OfType<FinishStreamPart>());

        Assert.Equal("msg-123", text.Id);
        Assert.Equal("Hello from Perplexity.", text.Delta);
        Assert.Equal(FinishReason.Length, finish.FinishReason);
        Assert.Equal(45, finish.Usage.OutputTokens);
        Assert.Equal(120, finish.Usage.InputTokens);
    }

    [Fact]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doStream::appends only missing text and does not repeat completed content parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Appends_only_missing_text_and_does_not_repeat_completed_content_parts()
    {
        var message =
            "{\"type\":\"message\",\"id\":\"msg-123\",\"content\":[{\"type\":\"output_text\",\"text\":\"Hello world.\"},{\"type\":\"output_text\",\"text\":\"Second part.\"}]}";
        var events = string.Join(
            string.Empty,
            new[]
            {
                Event(
                    "{\"type\":\"response.output_text.delta\",\"item_id\":\"msg-123\",\"content_index\":0,\"delta\":\"Hello \"}"
                ),
                Event(
                    "{\"type\":\"response.output_text.done\",\"item_id\":\"msg-123\",\"content_index\":0,\"text\":\"Hello world.\"}"
                ),
                Event(
                    "{\"type\":\"response.output_text.delta\",\"item_id\":\"msg-123\",\"content_index\":1,\"delta\":\"Second \"}"
                ),
                Event(
                    "{\"type\":\"response.output_item.done\",\"output_index\":0,\"item\":"
                        + message
                        + "}"
                ),
                Event(
                    "{\"type\":\"response.completed\",\"response\":"
                        + SampleResponse("{\"output\":[" + message + "]}")
                        + "}"
                ),
            }
        );
        var parts = await Read(
            (
                await Create(new AgentHandler(events, sse: true))
                    .LanguageModel("low")
                    .DoStreamAsync(PromptOf("Hello"), CancellationToken.None)
            )
        );
        var deltas = parts.OfType<TextDeltaStreamPart>().ToList();

        Assert.Equal(
            new[] { "Hello ", "world.", "Second ", "part." },
            deltas.Select(part => part.Delta)
        );
        Assert.Equal(
            new[] { "msg-123", "msg-123", "msg-123:1", "msg-123:1" },
            deltas.Select(part => part.Id)
        );
    }

    [Theory]
    [InlineData("response.completed", "completed")]
    [InlineData("response.incomplete", "incomplete")]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doStream::preserves citation annotations from output items and %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Preserves_citation_annotations_from_output_items_and_terminal_event(
        string terminalType,
        string status
    )
    {
        await AssertCitationAnnotations(terminalType, status);
    }

    [Theory]
    [InlineData("response.output_item.done")]
    [InlineData("response.completed")]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doStream::recovers text from %s without deltas",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Recovers_text_without_deltas(string type)
    {
        await AssertRecoveredText(type);
    }

    [Fact]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doStream::emits stream failures as errors",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Emits_stream_failures_as_errors()
    {
        var failed = Event(
            "{\"type\":\"response.failed\",\"sequence_number\":0,\"error\":{\"message\":\"Agent run failed\",\"type\":\"server_error\"}}"
        );
        var parts = await Read(
            await Create(new AgentHandler(failed, sse: true))
                .LanguageModel("low")
                .DoStreamAsync(PromptOf("Hello"), CancellationToken.None)
        );

        Assert.IsType<StreamStartStreamPart>(parts[0]);
        Assert.Equal("Agent run failed", Assert.IsType<ErrorStreamPart>(parts[1]).Message);
        var finish = Assert.IsType<FinishStreamPart>(parts[2]);
        Assert.Equal(FinishReason.Error, finish.FinishReason);
        Assert.Equal("failed", finish.RawFinishReason);
        Assert.Equal(3, parts.Count);
    }
}
