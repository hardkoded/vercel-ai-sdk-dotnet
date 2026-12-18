// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("OPENAI_API_KEY")))
{
    Console.WriteLine("Set OPENAI_API_KEY to run this example.");
    return;
}

using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
await using var session = await ConnectRealtime.ConnectAsync(
    new ConnectRealtimeOptions(
        OpenAIProvider
            .Create()
            .RealtimeModel("gpt-realtime-2.1", new OpenAIRealtimeOptions { Api = "realtime" })
    )
    {
        SessionConfig = new RealtimeModelV4SessionConfig
        {
            OutputModalities = ["text"],
            Instructions = "Reply with OK only.",
        },
        AbortSignal = timeout.Token,
    }
);

await foreach (var serverEvent in session.Events)
{
    switch (serverEvent.Type)
    {
        case "session-updated":
            await session.SendAsync(
                new RealtimeModelV4ClientEvent("conversation-item-create")
                {
                    Item = new RealtimeModelV4ConversationItem("text-message")
                    {
                        Role = "user",
                        Text = "Reply with OK only.",
                    },
                }
            );
            await session.SendAsync(
                new RealtimeModelV4ClientEvent("response-create")
                {
                    Options = new RealtimeModelV4ResponseOptions { Modalities = ["text"] },
                }
            );
            break;
        case "text-delta":
            Console.Write(serverEvent.Delta);
            break;
        case "response-done":
            Console.WriteLine();
            Console.WriteLine(
                $"Usage: input {serverEvent.Usage?.InputTokens}, output {serverEvent.Usage?.OutputTokens}"
            );
            return;
        case "error":
            throw new InvalidOperationException(serverEvent.Message);
    }
}

throw new InvalidOperationException("Socket closed before completion");
