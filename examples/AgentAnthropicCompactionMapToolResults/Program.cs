// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI;
using Vercel.AI.Anthropic;
using Vercel.AI.Provider;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY")))
{
    Console.WriteLine("Set ANTHROPIC_API_KEY to run this example.");
    return;
}

// agent/anthropic/compaction-map-tool-results.ts
const int MaxOldOutputChars = 200;

var agent = new Agent(
    new AgentOptions
    {
        Model = AnthropicProvider.Create().LanguageModel("claude-sonnet-5-5"),
        Instructions =
            "Read logs for service-a and service-b one at a time, then summarize the errors.",
        StopWhen = StopWhen.IsStepCount(6),
        Tools =
        [
            Tool.Function(
                "readLogs",
                "Read verbose logs for a service.",
                """{ "type": "object", "properties": { "service": { "type": "string" } }, "required": ["service"] }""",
                (arguments, cancellationToken) =>
                {
                    var service = arguments.GetProperty("service").GetString();
                    return Task.FromResult(
                        $"[{service}] ERROR: db connection timeout\n"
                            + string.Concat(
                                Enumerable.Repeat($"[{service}] DEBUG: heartbeat ok\n", 60)
                            )
                    );
                }
            ),
        ],

        // Truncate oversized tool outputs older than the latest tool exchange while
        // keeping the tool-call / tool-result structure intact:
        PrepareStep = context => new PrepareStepUpdate
        {
            Messages = Ai.MapToolResults(context.Messages, mapContext =>
                mapContext.ExchangesFromEnd > 0
                && mapContext.Output.OutputType == "text"
                && mapContext.Output.OutputJson.Length > MaxOldOutputChars
                    ? new ToolModelMessage(
                        mapContext.ToolCallId,
                        mapContext.ToolName,
                        mapContext.Output.OutputJson[..MaxOldOutputChars] + "\n...[truncated]",
                        false,
                        "text"
                    )
                    : null
            ),
        },
    }
);

var result = await agent.GenerateAsync(
    "Inspect service-a and service-b logs and report the errors."
);

Console.WriteLine("Final answer: " + result.Text);
