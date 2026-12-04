// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI;
using Vercel.AI.Google;
using Vercel.AI.Provider;

if (
    string.IsNullOrEmpty(Environment.GetEnvironmentVariable("GOOGLE_VERTEX_PROJECT"))
    || string.IsNullOrEmpty(Environment.GetEnvironmentVariable("GOOGLE_VERTEX_ACCESS_TOKEN"))
)
{
    Console.WriteLine(
        "Set GOOGLE_VERTEX_PROJECT and GOOGLE_VERTEX_ACCESS_TOKEN to run this example."
    );
    return;
}

// examples/ai-functions/src/stream-text/google/vertex-stream-function-call-args-object.ts
#region stream-vertex-function-call-args-object
var vertex = GoogleVertexProvider.Create(
    new VertexOptions
    {
        Project = Environment.GetEnvironmentVariable("GOOGLE_VERTEX_PROJECT")!,
        Region = "global",
        GenerateAuthToken = _ =>
            Task.FromResult(Environment.GetEnvironmentVariable("GOOGLE_VERTEX_ACCESS_TOKEN")!),
    }
);

var result = Ai.StreamTextAsync(
    new StreamTextOptions
    {
        Model = vertex.LanguageModel("gemini-3.1-pro-preview"),
        Prompt =
            "Create a task titled \"Draw a fox\" for the \"board\" destination, with empty options and one item named \"sketch\".",
        Tools = new[]
        {
            Tool.Function(
                "createTask",
                "Create a task with destination, options, and items",
                """
                {
                  "type": "object",
                  "properties": {
                    "title": { "type": "string", "description": "Task title" },
                    "destination": {
                      "type": "object",
                      "properties": {
                        "to": { "type": "string", "enum": ["board", "chat"], "description": "Where to post the task" }
                      },
                      "required": ["to"]
                    },
                    "options": {
                      "type": "object",
                      "properties": { "priority": { "type": "string", "enum": ["low", "high"] } },
                      "description": "Task options; pass an empty object for defaults"
                    },
                    "items": {
                      "type": "array",
                      "items": {
                        "type": "object",
                        "properties": { "name": { "type": "string", "description": "Item name" } },
                        "required": ["name"]
                      },
                      "description": "Checklist items"
                    }
                  },
                  "required": ["title", "destination", "options", "items"]
                }
                """,
                (arguments, cancellationToken) =>
                    Task.FromResult($$"""{ "created": true, "input": {{arguments}} }""")
            ),
        },
        ToolChoice = ToolChoice.Required,
        StopWhen = StopWhen.IsStepCount(1),
        ProviderOptions = new Dictionary<string, JsonElement>
        {
            ["vertex"] = JsonDocument
                .Parse("""{ "streamFunctionCallArguments": true }""")
                .RootElement.Clone(),
        },
    }
);

await foreach (var part in result.Stream())
{
    switch (part)
    {
        case ToolInputStartPart start:
            Console.WriteLine($"\n[tool-input-start] {start.ToolName} ({start.Id})");
            break;
        case ToolInputDeltaPart delta:
            Console.Write(delta.Delta);
            break;
        case ToolInputEndPart end:
            Console.WriteLine($"\n[tool-input-end] ({end.Id})");
            break;
        case ToolCallPart call:
            Console.WriteLine(
                $"\n[tool-call] {call.ToolCall.ToolName}: {call.ToolCall.ArgumentsJson}"
            );
            break;
        case ToolResultPart toolResult:
            Console.WriteLine($"\n[tool-result] {toolResult.Result.ToolName}");
            break;
        case ToolErrorPart toolError:
            Console.Error.WriteLine($"\n[tool-error] {toolError.Result.ToolName}");
            break;
        case TextDeltaPart text:
            Console.Write(text.Text);
            break;
        case FinishPart finish:
            Console.WriteLine($"\nFinish reason: {finish.FinishReason}");
            break;
        case ErrorPart error:
            Console.Error.WriteLine($"Error: {error.Message}");
            break;
    }
}
#endregion
