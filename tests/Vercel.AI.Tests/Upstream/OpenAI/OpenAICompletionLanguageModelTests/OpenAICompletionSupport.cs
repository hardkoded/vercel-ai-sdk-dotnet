// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.OpenAICompletionLanguageModelTests;

/// <summary>Shared fixtures and assertions for <c>openai-completion-language-model.test.ts</c>.</summary>
internal static class OpenAICompletionSupport
{
    internal const string ModelId = "gpt-3.5-turbo-instruct";

    internal const string PromptAndStop =
        "\"prompt\":\"user:\\nHello\\n\\nassistant:\\n\",\"stop\":[\"\\nuser:\"]";

    internal const string TestLogprobs =
        "{\"tokens\":[\" ever\",\" after\",\".\\n\\n\",\"The\",\" end\",\".\"],\"token_logprobs\":[-0.0664508,-0.014520033,-1.3820221,-0.7890417,-0.5323165,-0.10247037],\"top_logprobs\":[{\" ever\":-0.0664508},{\" after\":-0.014520033},{\".\\n\\n\":-1.3820221},{\"The\":-0.7890417},{\" end\":-0.5323165},{\".\":-0.10247037}]}";

    internal static string Fixture(string name) =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", name));

    /// <summary>Port of <c>prepareChunksFixtureResponse</c>.</summary>
    internal static string ChunksFixture(string name) =>
        string.Concat(
            Fixture(name + ".chunks.txt")
                .Split('\n')
                .Where(line => line.Trim().Length > 0)
                .Select(line => "data: " + line + "\n\n")
        ) + "data: [DONE]\n\n";

    internal static OpenAIProvider StandardProvider(OpenAICapture capture) =>
        OpenAITestSupport.Provider(capture, options =>
        {
            options.Organization = "test-organization";
            options.Project = "test-project";
            options.Headers["Custom-Provider-Header"] = "provider-header-value";
        });

    internal static LanguageModelCallOptions CallWithRequestHeader()
    {
        var call = OpenAITestSupport.Hello();
        call.Headers = new Dictionary<string, string?>
        {
            ["Custom-Request-Header"] = "request-header-value",
        };
        return call;
    }

    internal static void AssertHeaders(OpenAICapture capture)
    {
        // Upstream reads the user agent separately, and HttpClient adds Content-Length at the transport.
        var headers = capture
            .Headers.Where(pair => pair.Key is not ("User-Agent" or "Content-Length"))
            .ToDictionary(pair => pair.Key.ToLowerInvariant(), pair => pair.Value);
        headers["content-type"] = headers["content-type"].Split(';')[0];
        Assert.Equal(
            new Dictionary<string, string>
            {
                ["authorization"] = "Bearer test-api-key",
                ["content-type"] = "application/json",
                ["custom-provider-header"] = "provider-header-value",
                ["custom-request-header"] = "request-header-value",
                ["openai-organization"] = "test-organization",
                ["openai-project"] = "test-project",
            },
            headers
        );
    }

    internal static async Task<LanguageModelGenerateResult> Generate(
        string responseJson,
        string modelId = ModelId,
        LanguageModelCallOptions? call = null
    )
    {
        var capture = new OpenAICapture { ResponseJson = responseJson };
        return await OpenAITestSupport
            .Provider(capture)
            .CompletionModel(modelId)
            .DoGenerateAsync(call ?? OpenAITestSupport.Hello(), CancellationToken.None);
    }

    internal static async Task<List<LanguageModelStreamPart>> Stream(string events)
    {
        var capture = new OpenAICapture { ServerSentEvents = events };
        return await OpenAITestSupport.Read(
            await OpenAITestSupport
                .Provider(capture)
                .CompletionModel(ModelId)
                .DoStreamAsync(OpenAITestSupport.Hello(), CancellationToken.None)
        );
    }

    internal static string UsageSnapshot(LanguageModelUsage usage) =>
        $"input(total={usage.InputTokens},noCache={usage.NoCacheInputTokens},cacheRead={usage.CacheReadTokens},cacheWrite={usage.CacheWriteTokens})"
        + $"|output(total={usage.OutputTokens},text={usage.TextTokens},reasoning={usage.ReasoningTokens})"
        + $"|raw={usage.Raw?.GetRawText()}";

    internal static void AssertErrorFinish(LanguageModelStreamPart part)
    {
        var finish = Assert.IsType<FinishStreamPart>(part);
        Assert.Equal(FinishReason.Error, finish.FinishReason);
        Assert.Null(finish.RawFinishReason);
        OpenAITestSupport.Equal(
            JsonNode.Parse(finish.ProviderMetadata!.Value.GetRawText()),
            "{\"openai\":{}}"
        );
        Assert.Equal(
            "input(total=,noCache=,cacheRead=,cacheWrite=)|output(total=,text=,reasoning=)|raw=",
            UsageSnapshot(finish.Usage)
        );
    }

    internal static string Timestamp(DateTimeOffset? value) =>
        value!.Value.UtcDateTime.ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture);
}
