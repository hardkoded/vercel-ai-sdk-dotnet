// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Gateway;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.GenerateText.StoppedBy;

// The helpers of stopped-by.test.ts: usage, text, toolCall, toStream, createModel, and weather.
internal static class StoppedBySupport
{
    public static readonly LanguageModelUsage Usage = new(3, 10, 13);

    public const string WeatherSchema =
        "{\"type\":\"object\",\"properties\":{\"city\":{\"type\":\"string\"}},\"required\":[\"city\"]}";

    public static Response Text(string value, FinishReason finishReason = FinishReason.Stop) =>
        new([new GeneratedText(value)], finishReason);

    public static Response ToolCall(FinishReason finishReason = FinishReason.ToolCalls) =>
        new(
            [new GeneratedToolCall("call-1", "weather", "{ \"city\": \"Paris\" }")],
            finishReason
        );

    public static Tool Weather(bool execute = true, bool needsApproval = false) =>
        new(
            "weather",
            null,
            JsonDocument.Parse(WeatherSchema).RootElement.Clone(),
            execute ? (_, _) => Task.FromResult("\"sunny\"") : null
        )
        {
            NeedsApproval = needsApproval,
        };

    public static AiClient Client() =>
        new(GatewayProvider.Create(new GatewayOptions { ApiKey = "test" }));

    public static SequenceModel CreateModel(IReadOnlyList<Response> responses) => new(responses);

    public sealed record Response(IReadOnlyList<GeneratedContent> Content, FinishReason FinishReason);

    // Maps to createModel: doGenerate and doStream both answer with the next response.
    public sealed class SequenceModel(IReadOnlyList<Response> responses) : ILanguageModel
    {
        private int _call;

        public string SpecificationVersion => "V4";

        public string Provider => "test";

        public string ModelId => "mock-model-id";

        public IReadOnlyDictionary<string, string> SupportedUrls { get; } =
            new Dictionary<string, string>();

        public Task<LanguageModelGenerateResult> DoGenerateAsync(
            LanguageModelCallOptions options,
            CancellationToken cancellationToken
        )
        {
            var response = responses[Interlocked.Increment(ref _call) - 1];
            return Task.FromResult(
                new LanguageModelGenerateResult(
                    response.Content,
                    response.FinishReason,
                    Usage,
                    warnings: []
                )
            );
        }

        public Task<LanguageModelStreamResult> DoStreamAsync(
            LanguageModelCallOptions options,
            CancellationToken cancellationToken
        )
        {
            var response = responses[Interlocked.Increment(ref _call) - 1];
            return Task.FromResult(new LanguageModelStreamResult(ToStream(response), null, null));
        }

        // Maps to toStream.
        private static async IAsyncEnumerable<LanguageModelStreamPart> ToStream(Response response)
        {
            yield return new StreamStartStreamPart([]);
            foreach (var part in response.Content)
            {
                switch (part)
                {
                    case GeneratedText text:
                        yield return new TextStartStreamPart("1");
                        yield return new TextDeltaStreamPart("1", text.Text);
                        yield return new TextEndStreamPart("1");
                        break;
                    case GeneratedToolCall call:
                        yield return new ToolCallStreamPart(
                            call.ToolCallId,
                            call.ToolName,
                            call.ArgumentsJson
                        )
                        {
                            ProviderExecuted = call.ProviderExecuted,
                        };
                        break;
                    case GeneratedToolApprovalRequest request:
                        yield return new ToolApprovalRequestStreamPart(
                            request.ApprovalId,
                            request.ToolCallId
                        );
                        break;
                }
            }

            yield return new FinishStreamPart(response.FinishReason, Usage);
            await Task.CompletedTask;
        }
    }
}
