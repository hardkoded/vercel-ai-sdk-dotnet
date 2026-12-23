// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.ComponentModel;
using System.Text.Json.Serialization;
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
                (TaskInput input, CancellationToken cancellationToken) =>
                    Task.FromResult(new { created = true, input })
            ),
        },
        ToolChoice = ToolChoice.Required,
        StopWhen = StopWhen.IsStepCount(1),
        ProviderOptions = new GoogleLanguageModelOptions { StreamFunctionCallArguments = true },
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

sealed record TaskInput(
    [Description("Task title")] string Title,
    TaskDestination Destination,
    [Description("Task options; pass an empty object for defaults")] TaskOptions Options,
    [Description("Checklist items")] IReadOnlyList<TaskItem> Items
);

sealed record TaskDestination([Description("Where to post the task")] TaskTarget To);

enum TaskTarget
{
    [JsonStringEnumMemberName("board")]
    Board,

    [JsonStringEnumMemberName("chat")]
    Chat,
}

sealed class TaskOptions
{
    public TaskPriority Priority { get; init; }
}

enum TaskPriority
{
    [JsonStringEnumMemberName("low")]
    Low,

    [JsonStringEnumMemberName("high")]
    High,
}

sealed record TaskItem([Description("Item name")] string Name);
#endregion
