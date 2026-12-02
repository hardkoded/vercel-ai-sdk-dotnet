// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Cerebras;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests;

/// <summary>Helpers shared by the tests ported from the split <c>Cerebras</c> classes.</summary>
internal static class CerebrasTestSupport
{
    internal const string SecondStepReasoning =
        "The function returned 2026 as the magic number. Now I need to return this as a JSON object matching the specified schema. The schema requires a \"result\" property of type string. So I should wrap the magic number in a string.";

    internal static LanguageModelCallOptions JsonMode()
    {
        var options = ChatTestSupport.Prompt();
        options.ProviderOptions = ChatTestSupport.Bag("cerebras", "{\"responseFormat\":\"json\"}");
        return options;
    }

    internal static void AssertToolCall(GeneratedContent part, string id)
    {
        var call = Assert.IsType<GeneratedToolCall>(part);
        Assert.Equal(id, call.ToolCallId);
        Assert.Equal("nonUsefulTool", call.ToolName);
        Assert.Equal("{}", call.ArgumentsJson);
    }

    internal static RequestCaptureHandler FixtureCapture(string name)
    {
        return new RequestCaptureHandler { ResponseBody = File.ReadAllText(Fixture(name)) };
    }

    internal static RequestCaptureHandler StreamFixtureCapture()
    {
        var chunks = File.ReadAllLines(Fixture("cerebras-structured-output-tools.1.chunks.txt"))
            .Where(line => line.Trim().Length > 0)
            .ToArray();
        return new RequestCaptureHandler
        {
            MediaType = "text/event-stream",
            ResponseBody = ChatTestSupport.Sse(chunks),
        };
    }

    internal static string Fixture(string name)
    {
        return Path.Combine(AppContext.BaseDirectory, "Fixtures", name);
    }

    internal static OpenAICompatibleLanguageModel Chat(RequestCaptureHandler capture)
    {
        return (OpenAICompatibleLanguageModel)
            CerebrasProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" }, capture)
                .LanguageModel("gpt-oss-120b");
    }
}
