// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.AspNetCore;
using Vercel.AI.Subquadratic;
using Vercel.AI.Ui;

namespace Vercel.AI.Tests.E2e.Subquadratic.SubquadraticTools;

/// <summary>
/// Port of the testbed page examples/ai-e2e-next/app/chat/subquadratic-tools/page.tsx, its route
/// app/api/chat/subquadratic-tools/route.ts, and the agent examples/ai-e2e-next/agent/subquadratic/tools-agent.ts.
/// The route streams the agent with <c>createAgentUIStreamResponse</c>. The page renders the text parts and the
/// <c>tool-weather</c> parts of each message, and the user asks the follow-up questions of its hint text.
/// </summary>
[Trait("Category", "RealModel")]
public sealed class SubquadraticToolsAgentTests
{
    [SkippableFact]
    public async Task Should_answer_weather_questions_with_the_weather_tool_and_use_the_history_for_follow_ups()
    {
        Skip.If(string.IsNullOrEmpty(Environment.GetEnvironmentVariable("SUBQUADRATIC_API_KEY")));

        // agent/subquadratic/tools-agent.ts
        var subquadraticToolsAgent = new Agent(
            new AgentOptions
            {
                Model = SubquadraticProvider.Create().LanguageModel("subq-savant-1.4"),
                Reasoning = "low",
                Instructions =
                    "Use the weather tool for weather questions. Use the conversation history to answer follow-up questions.",
                Tools =
                [
                    Tool.Function(
                        "weather",
                        "Get the weather in a location",
                        """{ "type": "object", "properties": { "city": { "type": "string" } }, "required": ["city"] }""",
                        (_, _) =>
                            Task.FromResult(
                                JsonSerializer.Serialize(
                                    new
                                    {
                                        state = "ready",
                                        temperature = 72,
                                        weather = "sunny",
                                    }
                                )
                            )
                    ),
                ],
            }
        );
        var messages = new List<UIMessage>();

        // POST /api/chat/subquadratic-tools
        async Task<UIMessage> Turn(string text)
        {
            messages.Add(
                new UIMessage(UIMessageRole.User, [new TextUIPart(text)])
                {
                    Id = $"user-{messages.Count}",
                }
            );
            var stream = await UIMessageStreamConverter.CreateAgentUIStreamAsync(
                new CreateAgentUIStreamOptions
                {
                    Agent = subquadraticToolsAgent,
                    UIMessages = messages.ToArray(),
                }
            );
            UIMessage? reply = null;
            await foreach (
                var message in UIMessageStreamConverter.ReadUIMessageStream(
                    new ReadUIMessageStreamOptions(stream)
                )
            )
            {
                reply = message;
            }

            Assert.NotNull(reply);
            Assert.Equal(UIMessageRole.Assistant, reply!.Role);
            messages.Add(reply);
            return reply;
        }

        // "Ask for the weather in San Francisco"
        var first = await Turn("What is the weather in San Francisco?");
        var tool = Assert.Single(first.Parts.OfType<ToolUIPart>(), part =>
            part.ToolName == "weather"
        );
        Assert.Equal(ToolUIPartState.OutputAvailable, tool.State);
        Assert.Contains(first.Parts.OfType<TextUIPart>(), part =>
            !string.IsNullOrWhiteSpace(part.Text)
        );

        // "then ask What about Boston?"
        var second = await Turn("What about Boston?");
        Assert.Contains(second.Parts.OfType<ToolUIPart>(), part => part.ToolName == "weather");

        // "and Compare the two." is answered from the history
        var third = await Turn("Compare the two.");
        Assert.Contains(third.Parts.OfType<TextUIPart>(), part =>
            !string.IsNullOrWhiteSpace(part.Text)
        );
    }
}
