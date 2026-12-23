// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using UIMessageStreamAnthropicAsyncToolCalling;
using UIMessageStreamAnthropicAsyncToolCalling.Components;
using Vercel.AI;
using Vercel.AI.AspNetCore;
using Vercel.AI.Ui;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseStaticWebAssets();

// A closed tab ends its circuit at once, which stops the response, as a closed tab stops it upstream.
builder
    .Services.AddRazorComponents()
    .AddInteractiveServerComponents(options => options.DisconnectedCircuitMaxRetained = 0);
var app = builder.Build();
var agent = AnthropicAsyncToolCallingAgent.Create();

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

// The chat page. It talks to the endpoint above.
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.Run("http://127.0.0.1:43124");

internal sealed record ChatRequest(JsonElement Messages);
