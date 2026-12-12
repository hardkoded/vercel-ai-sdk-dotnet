// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Gateway;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.OpenTelemetry.OpenTelemetry.OpenTelemetrySupport;
using OtelIntegration = Vercel.AI.OpenTelemetry.OpenTelemetry;
using OtelOptions = Vercel.AI.OpenTelemetry.OpenTelemetryOptions;

namespace Vercel.AI.Tests.Upstream.OpenTelemetry.OpenTelemetry;

/// <summary>Port of <c>open-telemetry.test.ts</c> &gt; <c>OpenTelemetry integration with Anthropic compaction</c>.</summary>
public sealed class OpenTelemetryIntegrationWithAnthropicCompactionTests
{
    private const string UpstreamCommit = "bf24f7692b6b458e84ff295cf9dfd8940411e91c";
    private const string Test =
        "packages/otel/src/open-telemetry.test.ts::OpenTelemetry integration with Anthropic compaction::";

    private const string RecordedCompactionPart =
        """{"type":"text","content":"Summary of the earlier conversation.","providerMetadata":{"anthropic":{"type":"compaction"}}}""";

    private static readonly LanguageModelUsage s_usage = new(10, 5, 15);

    private static GeneratedText CompactionPart() =>
        new(
            "Summary of the earlier conversation.",
            providerMetadata: JsonDocument
                .Parse("""{"anthropic":{"type":"compaction","signature":"compaction-signature"}}""")
                .RootElement
        );

    private static Tool LookupTool() =>
        Tool.Function(
            "lookup",
            null,
            """{"type":"object","properties":{"id":{"type":"number"}},"required":["id"]}""",
            (_, _) => Task.FromResult("\"found\"")
        );

    // Mirrors what the Anthropic provider returns for a compaction block followed by a tool call, then an ordinary
    // reply in the next step.
    private static OpenAiChatMockModel CreateCompactionModel() =>
        new([
            new LanguageModelGenerateResult(
                [CompactionPart(), new GeneratedToolCall("call-1", "lookup", "{\"id\":7}")],
                FinishReason.ToolCalls,
                s_usage
            ),
            new LanguageModelGenerateResult(
                [new GeneratedText("Done.")],
                FinishReason.Stop,
                s_usage
            ),
        ]);

    private static AiClient Client() =>
        new(GatewayProvider.Create(new GatewayOptions { ApiKey = "test" }));

    [Fact]
    [UpstreamTest(
        Test + "records the compaction marker in the output and the following input",
        Coverage = UpstreamCoverage.Covered,
        Commit = UpstreamCommit
    )]
    public async Task Records_the_compaction_marker_in_the_output_and_the_following_input()
    {
        using var tracer = new MockTracer();
        var integration = new OtelIntegration(new OtelOptions { Tracer = tracer.Source });

        var result = await Client()
            .GenerateTextAsync(
                new GenerateTextOptions
                {
                    Model = CreateCompactionModel(),
                    Prompt = "Find 7",
                    Tools = [LookupTool()],
                    StopWhen = StopWhen.IsStepCount(2),
                    Telemetry = new TelemetryOptions { Integrations = [integration] },
                }
            );

        // The SDK response keeps the full provider options.
        var responsePart = Assert.IsType<AssistantTextPart>(
            Assert.IsType<AssistantModelMessage>(result.Steps[0].Response.Messages[0]).Parts[0]
        );
        Assert.Equal("Summary of the earlier conversation.", responsePart.Text);
        Assert.Equal(
            "compaction-signature",
            responsePart.ProviderOptions!["anthropic"].GetProperty("signature").GetString()
        );

        var chatSpans = tracer
            .FinishedSpans.Where(span => span.Name == "chat gpt-4")
            .ToList();
        Assert.Equal(2, chatSpans.Count);

        OtelJson.Equal(
            $$$"""
            [{"role":"assistant","parts":[{{{RecordedCompactionPart}}},{"type":"tool_call","id":"call-1","name":"lookup","arguments":{"id":7}}],"finish_reason":"tool_call"}]
            """,
            ParseJsonAttribute(chatSpans[0].Attributes, "gen_ai.output.messages")
        );

        OtelJson.Equal(
            $$$"""
            [{"role":"user","parts":[{"type":"text","content":"Find 7"}]},{"role":"assistant","parts":[{{{RecordedCompactionPart}}},{"type":"tool_call","id":"call-1","name":"lookup","arguments":{"id":7}}]},{"role":"tool","parts":[{"type":"tool_call_response","id":"call-1","response":"found"}]}]
            """,
            ParseJsonAttribute(chatSpans[1].Attributes, "gen_ai.input.messages")
        );
    }

    [Fact]
    [UpstreamTest(
        Test + "records the compaction marker for streamed text parts",
        Coverage = UpstreamCoverage.Covered,
        Commit = UpstreamCommit
    )]
    public async Task Records_the_compaction_marker_for_streamed_text_parts()
    {
        using var tracer = new MockTracer();
        var integration = new OtelIntegration(new OtelOptions { Tracer = tracer.Source });

        static async IAsyncEnumerable<LanguageModelStreamPart> Parts()
        {
            yield return new StreamStartStreamPart([]);
            yield return new TextStartStreamPart(
                "0",
                JsonDocument.Parse("""{"anthropic":{"type":"compaction"}}""").RootElement
            );
            yield return new TextDeltaStreamPart("0", "Summary of the earlier conversation.");
            yield return new TextEndStreamPart("0");
            yield return new FinishStreamPart(FinishReason.Stop, s_usage, "end_turn");
            await Task.CompletedTask;
        }

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = new OpenAiChatMockModel(doStream: _ => Parts()),
                    Prompt = "Find 7",
                    Telemetry = new TelemetryOptions { Integrations = [integration] },
                }
            );

        await result.ConsumeStreamAsync();

        var chatSpan = tracer.FinishedSpans.First(span => span.Name == "chat gpt-4");
        OtelJson.Equal(
            $$$"""
            [{"role":"assistant","parts":[{{{RecordedCompactionPart}}}],"finish_reason":"stop"}]
            """,
            ParseJsonAttribute(chatSpan.Attributes, "gen_ai.output.messages")
        );
    }

    [Fact]
    [UpstreamTest(
        Test + "does not record messages when input and output recording are disabled",
        Coverage = UpstreamCoverage.Covered,
        Commit = UpstreamCommit
    )]
    public async Task Does_not_record_messages_when_input_and_output_recording_are_disabled()
    {
        using var tracer = new MockTracer();
        var integration = new OtelIntegration(new OtelOptions { Tracer = tracer.Source });

        await Client()
            .GenerateTextAsync(
                new GenerateTextOptions
                {
                    Model = CreateCompactionModel(),
                    Prompt = "Find 7",
                    Tools = [LookupTool()],
                    StopWhen = StopWhen.IsStepCount(2),
                    Telemetry = new TelemetryOptions
                    {
                        Integrations = [integration],
                        RecordInputs = false,
                        RecordOutputs = false,
                    },
                }
            );

        var spans = tracer.FinishedSpans;
        Assert.NotEmpty(spans);
        foreach (var span in spans)
        {
            Assert.DoesNotContain("gen_ai.input.messages", span.Attributes.Keys);
            Assert.DoesNotContain("gen_ai.output.messages", span.Attributes.Keys);
        }
    }
}
