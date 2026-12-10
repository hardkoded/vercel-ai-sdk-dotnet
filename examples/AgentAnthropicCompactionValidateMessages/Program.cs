// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI;
using Vercel.AI.Compaction;
using Vercel.AI.Provider;

// agent/anthropic/compaction-validate-messages.ts
var before = new List<ModelMessage>
{
    new UserModelMessage("Check service status"),
    new AssistantModelMessage(
        null,
        [new GeneratedToolCall("call-1", "checkStatus", """{ "service": "api" }""")],
        null
    ),
    new ToolModelMessage("call-1", "checkStatus", "healthy", false, "text"),
};

// Example of a broken rewrite that accidentally sliced away the assistant tool-call
// and left an orphaned tool-result behind:
var brokenRewrite = before.Skip(2).ToList();

var invalid = Ai.ValidateModelMessages(
    new ValidateModelMessagesOptions { Messages = brokenRewrite, PreviousMessages = before }
);

Print(
    "Broken rewrite validation:",
    new
    {
        invalid.Valid,
        Issues = invalid.Issues.Select(issue => new
        {
            Code = issue.Code.ToString(),
            issue.Message,
        }),
    }
);

// Valid history passes structural and pairing checks:
var valid = Ai.ValidateModelMessages(
    new ValidateModelMessagesOptions { Messages = before, PreviousMessages = before }
);

Print("Valid history validation:", new { valid.Valid, IssueCount = valid.Issues.Count });

static void Print(string label, object? value) =>
    Console.WriteLine(
        label
            + " "
            + JsonSerializer.Serialize(value, new JsonSerializerOptions { WriteIndented = true })
    );
