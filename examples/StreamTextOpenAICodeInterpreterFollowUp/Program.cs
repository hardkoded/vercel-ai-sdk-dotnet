// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("OPENAI_API_KEY")))
{
    Console.WriteLine("Set OPENAI_API_KEY to run this example.");
    return;
}

// stream-text/openai/code-interpreter-follow-up.ts
var definition = OpenAITools.CodeInterpreter();
var codeInterpreter = Tool.ProviderDefined(
    definition.ProviderToolId!,
    definition.Name,
    definition.Args
);
codeInterpreter.IsProviderExecuted = true;

var result = Ai.StreamTextAsync(
    new StreamTextOptions
    {
        Model = OpenAIProvider.Create().ResponsesModel("gpt-4.1-mini"),
        ProviderOptions = new Dictionary<string, JsonElement>
        {
            ["openai"] = JsonSerializer.SerializeToElement(new { store = false }),
        },
        Prompt = """
        Use Code Interpreter to run:
        import random; print(random.randint(10000000, 99999999))
        Then call checkpoint without revealing the number.
        After checkpoint, return only the number from the Python logs,
        or UNKNOWN if the logs are missing.
        """,
        Tools =
        [
            codeInterpreter,
            // Trigger a second request without passing the number to the model.
            Tool.Function(
                "checkpoint",
                "Records a checkpoint.",
                (CheckpointInput _, CancellationToken _) => Task.FromResult("ok")
            ),
        ],
        PrepareStep = context => new PrepareStepUpdate
        {
            ToolChoice =
                context.StepNumber == 0 ? ToolChoice.Tool("code_interpreter") : ToolChoice.None,
        },
        StopWhen = StopWhen.IsStepCount(2),
    }
);

// Without replay, the follow-up can return UNKNOWN or guess a different number.
await foreach (var part in result.Stream())
{
    if (part is ToolResultPart { Result.ToolName: "code_interpreter" } toolResult)
    {
        Console.WriteLine("Python output: " + toolResult.Result.OutputJson);
    }
}

Console.WriteLine("Follow-up: " + await result.Text);

internal sealed record CheckpointInput;
