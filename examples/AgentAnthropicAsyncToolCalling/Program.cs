// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Examples.Lib;
using Vercel.AI;
using Vercel.AI.Anthropic;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY")))
{
    Console.WriteLine("Set ANTHROPIC_API_KEY to run this example.");
    return;
}

var agent = new Agent(
    new AgentOptions
    {
        Model = AnthropicProvider.Create().LanguageModel("claude-opus-5-5"),
        Tools = AnthropicAsyncTools.Create(),
    }
);

var result = await agent.GenerateAsync(AnthropicAsyncTools.Prompt);
Console.WriteLine(result.Text);
