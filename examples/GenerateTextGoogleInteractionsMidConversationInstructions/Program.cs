// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI;
using Vercel.AI.Google;
using Vercel.AI.Provider;

var apiKey = Environment.GetEnvironmentVariable("GOOGLE_GENERATIVE_AI_API_KEY");
if (string.IsNullOrEmpty(apiKey))
{
    Console.WriteLine("Set GOOGLE_GENERATIVE_AI_API_KEY to run this example.");
    return;
}

// generate-text/google/interactions-mid-conversation-instructions.ts
#region google-interactions-mid-conversation-instructions
var google = GoogleProvider.Create(new GoogleOptions { ApiKey = apiKey });
var model = google.Interactions("gemini-4-hydrogen");
var instructions = "Help customers with their orders. Answer briefly.";

// Gemini 4 needs at least 4,096 input tokens for implicit caching. Put the long context in the
// first user turn so changing system_instruction on main invalidates it. A fresh session ID
// prevents reuse across separate runs.
var handbook = string.Join(
    "\n",
    Enumerable
        .Range(1, 350)
        .Select(i =>
            $"Policy {i}: Standard orders have a 30-day return window. Verify the order ID before refunds. Escalate billing disputes to the finance team."
        )
);

const string OrderSchema =
    """{ "type": "object", "properties": { "orderId": { "type": "string" } }, "required": ["orderId"] }""";

// Register every tool with the SDK. Only the original refund tool is sent in the top-level tools
// list; escalation is introduced by system_input later.
var escalate = Tool.Function(
    "escalate",
    "Escalate an order for billing review.",
    OrderSchema,
    (arguments, cancellationToken) =>
        Task.FromResult(
            $$"""{ "orderId": "{{arguments.GetProperty("orderId").GetString()}}", "status": "escalated" }"""
        )
);
escalate.ProviderOptions = new GoogleInteractionsToolOptions
{
    OmitFromRequestTools = true,
}.ToProviderOptions();

var tools = new[]
{
    Tool.Function("refund", "Refund an order.", OrderSchema, (arguments, cancellationToken) =>
        Task.FromResult(
            $$"""{ "orderId": "{{arguments.GetProperty("orderId").GetString()}}", "status": "refunded" }"""
        )
    ),
    escalate,
};

var first = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Instructions = instructions,
        Tools = tools,
        Prompt =
            $"Session: {Guid.NewGuid()}\n\n{handbook}\n\nHello, I have a question about order 12345.",
    }
);
Console.WriteLine("First turn: " + first.Text);

var interactionId = first
    .Steps[^1]
    .ProviderMetadata?.GetProperty("google")
    .GetProperty("interactionId")
    .GetString();
if (interactionId == null)
{
    throw new InvalidOperationException("The first turn did not return an interaction ID.");
}

var second = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Instructions = instructions,
        Tools = tools,
        StopWhen = StopWhen.IsStepCount(2),
        AllowSystemInMessages = true,
        Messages = new ModelMessage[]
        {
            new SystemModelMessage(
                "Refunds are paused while this account is under billing review. Escalate refund requests instead.",
                new GoogleInteractionsSystemMessageOptions
                {
                    SystemInput = true,
                    RemovedTools = ["refund"],
                    AddedTools = ["escalate"],
                }.ToProviderOptions()
            ),
            new UserModelMessage("Please refund order 12345."),
        },
        ProviderOptions = new Dictionary<string, JsonElement>
        {
            ["google"] = JsonSerializer.SerializeToElement(
                new { previousInteractionId = interactionId }
            ),
        },
    }
);

Console.WriteLine("Second turn: " + second.Text);
Console.WriteLine("Tool results: " + second.Steps.Sum(step => step.ToolResults.Count));
#endregion
