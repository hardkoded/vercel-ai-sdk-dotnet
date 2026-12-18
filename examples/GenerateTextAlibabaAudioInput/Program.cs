// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.Alibaba;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable(AlibabaProvider.ApiKeyVariable)))
{
    Console.WriteLine("Set ALIBABA_API_KEY to run this example.");
    return;
}

var model = AlibabaProvider.Create().LanguageModel("qwen3.8-omni-flash");

// generate-text/alibaba/audio-input.ts
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Messages =
        [
            new UserModelMessage([
                new TextContentPart("What is this audio about?"),
                new FileContentPart(
                    "audio/wav",
                    "https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20250211/tixcef/cherry.wav",
                    null,
                    null
                ),
            ]),
        ],
    }
);

Console.WriteLine("Text:");
Console.WriteLine(result.Text);
Console.WriteLine();
Console.WriteLine($"Token usage: {result.Usage.InputTokens} in, {result.Usage.OutputTokens} out");
