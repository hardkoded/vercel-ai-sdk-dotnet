// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text.Json;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.OpenAIChatLanguageModelTests;

/// <summary>Turns stream parts into one comparable line each, like the upstream inline snapshots.</summary>
internal static class OpenAIChatStreamSnapshot
{
    internal const string TextHead =
        "{\"id\":\"chatcmpl-96aZqmeDpA9IPD6tACY8djkMsJCMP\",\"object\":\"chat.completion.chunk\",\"created\":1702657020,\"model\":\"gpt-3.5-turbo-0613\",\"system_fingerprint\":null,";

    internal static async Task<(List<LanguageModelStreamPart> Parts, OpenAICapture Capture)> Run(
        IEnumerable<string> chunks,
        string modelId = "gpt-3.5-turbo",
        Action<LanguageModelCallOptions>? configure = null
    )
    {
        var capture = new OpenAICapture
        {
            ServerSentEvents =
                string.Concat(chunks.Select(chunk => "data: " + chunk + "\n\n"))
                + "data: [DONE]\n\n",
        };
        var call = OpenAITestSupport.Hello();
        configure?.Invoke(call);
        var result = await OpenAITestSupport
            .Provider(capture)
            .ChatModel(modelId)
            .DoStreamAsync(call, CancellationToken.None);
        return (await OpenAITestSupport.Read(result), capture);
    }

    internal static string[] Describe(IEnumerable<LanguageModelStreamPart> parts) =>
        parts.Select(Describe).ToArray();

    internal static string Describe(LanguageModelStreamPart part)
    {
        switch (part)
        {
            case StreamStartStreamPart start:
                return "stream-start:warnings=" + start.Warnings.Count;
            case ResponseMetadataStreamPart metadata:
                return "response-metadata:"
                    + metadata.Id
                    + "|"
                    + metadata.ModelId
                    + "|"
                    + metadata.Timestamp!.Value.UtcDateTime.ToString(
                        "yyyy-MM-ddTHH:mm:ss.fffZ",
                        CultureInfo.InvariantCulture
                    );
            case TextStartStreamPart textStart:
                return "text-start:" + textStart.Id;
            case TextDeltaStreamPart delta:
                return "text-delta:" + delta.Id + ":" + delta.Delta;
            case TextEndStreamPart textEnd:
                return "text-end:" + textEnd.Id;
            case ToolInputStartStreamPart inputStart:
                return "tool-input-start:" + inputStart.Id + ":" + inputStart.ToolName;
            case ToolInputDeltaStreamPart inputDelta:
                return "tool-input-delta:" + inputDelta.Id + ":" + inputDelta.Delta;
            case ToolInputEndStreamPart inputEnd:
                return "tool-input-end:" + inputEnd.Id;
            case ToolCallStreamPart call:
                return "tool-call:"
                    + call.ToolCallId
                    + ":"
                    + call.ToolName
                    + ":"
                    + call.ArgumentsJson;
            case SourceStreamPart source:
                return "source:url:" + source.Url + ":" + source.Title;
            case RawStreamPart raw:
                return "raw:" + raw.RawJson;
            case ErrorStreamPart error when error.Error != null:
                return "error:"
                    + error.Error.Message
                    + "|type="
                    + error.Error.Type
                    + "|code="
                    + error.Error.Code
                    + "|status="
                    + error.Error.StatusCode
                    + "|retryable="
                    + error.Error.IsRetryable
                    + "|data="
                    + JsonSerializer.Serialize(error.Error.Data);
            case ErrorStreamPart error:
                return "error:" + error.Exception?.GetType().Name + ":" + error.Message;
            case FinishStreamPart finish:
                var usage = finish.Usage;
                return "finish:"
                    + finish.FinishReason
                    + "|raw="
                    + finish.RawFinishReason
                    + "|metadata="
                    + finish.ProviderMetadata?.GetRawText()
                    + "|input(total="
                    + usage.InputTokens
                    + ",noCache="
                    + usage.NoCacheInputTokens
                    + ",cacheRead="
                    + usage.CacheReadTokens
                    + ",cacheWrite="
                    + usage.CacheWriteTokens
                    + ")|output(total="
                    + usage.OutputTokens
                    + ",text="
                    + usage.TextTokens
                    + ",reasoning="
                    + usage.ReasoningTokens
                    + ")|raw="
                    + usage.Raw?.GetRawText();
            default:
                return part.GetType().Name;
        }
    }
}
