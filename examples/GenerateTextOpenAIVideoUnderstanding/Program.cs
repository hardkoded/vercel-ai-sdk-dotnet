// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI;
using Vercel.AI.OpenAI;
using Vercel.AI.Operations;
using Vercel.AI.Prompt;
using Vercel.AI.Provider;

// OpenAI Responses API video understanding with gpt-6.3-astra and the server-executed video_read tool.
var videoPath = args.Length > 0 ? args[0] : "data/prudence.mp4";
if (
    string.IsNullOrEmpty(Environment.GetEnvironmentVariable("OPENAI_API_KEY"))
    || !File.Exists(videoPath)
)
{
    Console.WriteLine(
        "Set OPENAI_API_KEY (with access to gpt-6.3-astra and video_read) and pass the path of a video file (default data/prudence.mp4) to run this example."
    );
    return;
}

var provider = OpenAIProvider.Create();
var files = (OpenAIFileStore)provider.FileStore();

// generate-text/openai/video-understanding.ts
var uploaded = await UploadFile.UploadFileAsync(
    new UploadFileRequest
    {
        Api = ApiOrProvider<Vercel.AI.Operations.IFileStore, IFileStoreProvider>.FromApi(files),
        Data = await File.ReadAllBytesAsync(videoPath),
        Filename = "prudence.mp4",
        MediaType = "video/mp4",
        ProviderOptions = JsonSerializer.SerializeToElement(
            new { openai = new { purpose = "user_data" } }
        ),
        ProviderOptionsSpecified = true,
    }
);

try
{
    var model = provider.ResponsesModel("gpt-6.3-astra");
    var tools = new[]
    {
        OpenAITools.VideoRead(new OpenAIVideoReadToolOptions { Execution = "server" }),
    };

    var firstTurn = await Ai.GenerateTextAsync(
        new GenerateTextOptions
        {
            Model = model,
            Tools = tools,
            Messages =
            [
                new UserModelMessage(
                    new UserContentPart[]
                    {
                        FileContentPart.FromProviderReference(
                            "video/mp4",
                            new Dictionary<string, string>
                            {
                                ["openai"] = uploaded.ProviderReference.Id,
                            }
                        ),
                        new TextContentPart(
                            "Describe what happens in this video, including approximate timestamps."
                        ),
                    }
                ),
            ],
        }
    );

    Console.WriteLine("Turn 1: " + firstTurn.Text);

    var followUp = await Ai.GenerateTextAsync(
        new GenerateTextOptions
        {
            Model = model,
            Tools = tools,
            Prompt = "Referring back to the same video, what stands out most near the end?",
            ProviderOptions = new Dictionary<string, JsonElement>
            {
                ["openai"] = JsonSerializer.SerializeToElement(
                    new { previousResponseId = firstTurn.FinalStep.Response.Id }
                ),
            },
        }
    );

    Console.WriteLine("Turn 2: " + followUp.Text);
}
finally
{
    await files.DeleteAsync(
        new OpenAIFileReference(uploaded.ProviderReference.Id),
        CancellationToken.None
    );
}
