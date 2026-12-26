// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.Anthropic;
using Vercel.AI.Provider;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY")))
{
    Console.WriteLine("Set ANTHROPIC_API_KEY to run this example.");
    return;
}

var model = AnthropicProvider.Create().LanguageModel("claude-sonnet-5-5");
var providerOptions = new AnthropicLanguageModelOptions
{
    AnthropicBeta = ["mcp-client-2026-11-21"],
    McpServers =
    [
        new AnthropicMcpServer
        {
            Name = "wiki",
            Url = "https://mcp.deepwiki.com/mcp",
            ToolConfiguration = new AnthropicMcpToolConfiguration
            {
                AllowedTools = ["read_wiki_structure"],
            },
        },
    ],
};

const string Prompt = "Which tool lists the wiki pages? Give its name without calling it.";
var first = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        ProviderOptions = providerOptions,
        Prompt = Prompt,
    }
);
foreach (var part in first.Content.OfType<GeneratedCustom>())
{
    if (part.Kind == "anthropic.mcp_tool_listing")
    {
        Console.WriteLine($"MCP tool listing {part.ProviderMetadata}");
    }
}

// Keep the same beta and pass the entire assistant message back so
// Anthropic can reuse the tool listing on the next turn.
var followUp = Ai.StreamTextAsync(
    new StreamTextOptions
    {
        Model = model,
        ProviderOptions = providerOptions,
        Messages =
        [
            new UserModelMessage(Prompt),
            .. first.Response.Messages,
            new UserModelMessage("Use it on vercel/ai and give the first heading."),
        ],
    }
);
Console.WriteLine(await followUp.Text);
