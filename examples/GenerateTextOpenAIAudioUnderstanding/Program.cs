// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.OpenAI;
using Vercel.AI.Prompt;
using Vercel.AI.Provider;

// OpenAI Responses API audio understanding with gpt-6.3-astra.
var audioPath = args.Length > 0 ? args[0] : "data/galileo.mp3";
if (
    string.IsNullOrEmpty(Environment.GetEnvironmentVariable("OPENAI_API_KEY"))
    || !File.Exists(audioPath)
)
{
    Console.WriteLine(
        "Set OPENAI_API_KEY (with access to gpt-6.3-astra) and pass the path of an audio file (default data/galileo.mp3) to run this example."
    );
    return;
}

var model = OpenAIProvider.Create().ResponsesModel("gpt-6.3-astra");
var audioData = await File.ReadAllBytesAsync(audioPath);

// generate-text/openai/audio-understanding.ts
var initialMessages = new List<ModelMessage>
{
    new UserModelMessage(
        new UserContentPart[]
        {
            new FileContentPart("audio/mpeg", null, audioData, null),
            new TextContentPart("What is the speaker talking about in this recording?"),
        }
    ),
};

var firstTurn = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Messages = initialMessages,
        Timeout = new TimeoutConfiguration { TotalMs = 120_000 },
    }
);

Console.WriteLine("Turn 1: " + firstTurn.Text);

var followUp = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Timeout = new TimeoutConfiguration { TotalMs = 120_000 },
        Messages =
        [
            .. initialMessages,
            .. firstTurn.ResponseMessages,
            new UserModelMessage(
                "Referring back to the same recording, quote one specific detail or phrase the speaker used."
            ),
        ],
    }
);

Console.WriteLine("Turn 2: " + followUp.Text);
