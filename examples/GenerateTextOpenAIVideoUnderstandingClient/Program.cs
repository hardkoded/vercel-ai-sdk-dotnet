// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;

// OpenAI Responses API video understanding with gpt-6.3-astra and the client-executed video_read tool.
if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("OPENAI_API_KEY")))
{
    Console.WriteLine(
        "Set OPENAI_API_KEY (with access to gpt-6.3-astra and video_read) to run this example."
    );
    return;
}

// generate-text/openai/video-understanding-client.ts
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = OpenAIProvider.Create().ResponsesModel("gpt-6.3-astra"),
        Messages = [OpenAIVideoSlideshow.SlideshowMessage],
        Tools =
        [
            OpenAITools.VideoRead(
                new OpenAIVideoReadToolOptions
                {
                    Execution = "client",
                    Execute = OpenAIVideoSlideshow.ReadSlideshowAsync,
                }
            ),
        ],
        StopWhen = StopWhen.IsStepCount(5),
    }
);

Console.WriteLine(result.Text);
