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

// agent/anthropic/compaction-summary-message.ts
// Existing conversation that already contains a previous compaction summary:
var history = new List<ModelMessage>
{
    Ai.CreateSummaryMessage("User is migrating service-auth from Node 20 to 22."),
    new UserModelMessage("We also updated the Dockerfile base image."),
    new AssistantModelMessage("Noted — Dockerfile now targets node:22-alpine.", null, null),
    new UserModelMessage("What are the remaining migration tasks?"),
};

// Separate any previous summary so we fold it in place instead of stacking summaries:
var extracted = Ai.ExtractSummary(history);

Print("previousSummary:", extracted.Summary);
Print("conversation:", extracted.Messages);

var updated = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = AnthropicProvider.Create().LanguageModel("claude-haiku-4-5"),
        Instructions =
            "Update the running conversation summary concisely. Preserve concrete decisions and versions.",
        Messages =
        [
            .. extracted.Summary is null ? [] : new ModelMessage[] { extracted.Summary },
            .. extracted.Messages,
            new UserModelMessage("Produce the updated summary."),
        ],
    }
);

var nextSummary = Ai.CreateSummaryMessage(updated.Text);

Print("Updated summary message:", nextSummary);

static void Print(string label, object? value) =>
    Console.WriteLine(
        label
            + " "
            + JsonSerializer.Serialize(value, new JsonSerializerOptions { WriteIndented = true })
    );
