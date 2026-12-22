// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Examples.Lib;
using Vercel.AI;
using Vercel.AI.Anthropic;
using Vercel.AI.AspNetCore;
using Vercel.AI.Ui;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var agent = new Agent(
    new AgentOptions
    {
        Model = AnthropicProvider.Create().LanguageModel("claude-opus-5-5"),
        Tools = AnthropicAsyncTools.Create(),
    }
);

app.MapPost("/chat", async (ChatRequest request, CancellationToken cancellationToken) =>
{
    // The saved messages keep the running acknowledgements and the late results at their original steps.
    var tools = agent.Tools!.ToDictionary(tool => tool.Name);
    var messages = await Ai.ValidateUIMessagesAsync(
        new ValidateUIMessagesOptions { MessagesJson = request.Messages, Tools = tools }
    );
    var modelMessages = Ai.ConvertToModelMessages(
        messages,
        new ConvertToModelMessagesOptions { Tools = tools }
    );
    return agent.Stream(modelMessages, cancellationToken).ToUIMessageStreamResult();
});

app.Run("http://127.0.0.1:43124");

internal sealed record ChatRequest(JsonElement Messages);
