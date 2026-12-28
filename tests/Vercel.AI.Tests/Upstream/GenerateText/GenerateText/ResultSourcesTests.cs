// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Gateway;
using Vercel.AI.Provider;
using Vercel.AI.Testing;

namespace Vercel.AI.Tests.Upstream.GenerateText.GenerateText;

/// <summary>Port of <c>generate-text.test.ts</c> &gt; <c>generateText &gt; result.sources</c>.</summary>
public sealed class ResultSourcesTests
{
    private const string Id =
        "packages/ai/src/generate-text/generate-text.test.ts::generateText > result.sources::";

    [Fact]
    [UpstreamTest(Id + "should contain sources", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_contain_sources()
    {
        var model = new TestLanguageModel
        {
            OnGenerate = _ => new LanguageModelGenerateResult(
                new GeneratedContent[]
                {
                    new GeneratedText("Hello, world!"),
                    new GeneratedSource(
                        "123",
                        "https://example.com",
                        "Example",
                        Metadata("""{"provider":{"custom":"value"}}""")
                    ),
                    new GeneratedSource(
                        "456",
                        "https://example.com/2",
                        "Example 2",
                        Metadata("""{"provider":{"custom":"value2"}}""")
                    ),
                },
                FinishReason.Stop,
                new LanguageModelUsage(3, 10, 13)
            ),
        };

        var result = await Client()
            .GenerateTextAsync(new GenerateTextOptions { Model = model, Prompt = "prompt" });

        Assert.Collection(
            result.Sources,
            source => AssertUrlSource(source, "123", "https://example.com", "Example", "value"),
            source => AssertUrlSource(source, "456", "https://example.com/2", "Example 2", "value2")
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should contain sources from all steps",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_contain_sources_from_all_steps()
    {
        var model = new TestLanguageModel();
        model.OnGenerate = _ =>
            model.Calls.Count == 1
                ? new LanguageModelGenerateResult(
                    new GeneratedContent[]
                    {
                        new GeneratedSource("source-0", "https://example.com/0", "Source 0"),
                        new GeneratedToolCall("call-1", "tool1", "{}"),
                    },
                    FinishReason.ToolCalls,
                    new LanguageModelUsage(3, 10, 13)
                )
                : new LanguageModelGenerateResult(
                    new GeneratedContent[]
                    {
                        new GeneratedSource("source-1", "https://example.com/1", "Source 1"),
                    },
                    FinishReason.Stop,
                    new LanguageModelUsage(3, 10, 13),
                    "stop"
                );

        var result = await Client()
            .GenerateTextAsync(
                new GenerateTextOptions
                {
                    Model = model,
                    Prompt = "prompt",
                    Tools = new[]
                    {
                        Tool.DynamicTool(
                            "tool1",
                            null,
                            """{"type":"object","properties":{}}""",
                            (_, _) => Task.FromResult("\"result1\"")
                        ),
                    },
                    StopWhen = StopWhen.IsStepCount(3),
                }
            );

        Assert.Collection(
            result.Sources,
            source => AssertUrlSource(source, "source-0", "https://example.com/0", "Source 0"),
            source => AssertUrlSource(source, "source-1", "https://example.com/1", "Source 1")
        );
        AssertUrlSource(
            Assert.Single(result.FinalStep.Sources),
            "source-1",
            "https://example.com/1",
            "Source 1"
        );
    }

    private static AiClient Client() =>
        new(GatewayProvider.Create(new GatewayOptions { ApiKey = "test" }));

    private static void AssertUrlSource(
        Source source,
        string id,
        string url,
        string title,
        string? custom = null
    )
    {
        var urlSource = Assert.IsType<GeneratedSource>(source);
        Assert.Equal("source", urlSource.Type);
        Assert.Equal(id, urlSource.Id);
        Assert.Equal(url, urlSource.Url);
        Assert.Equal(title, urlSource.Title);
        Assert.Equal(
            custom,
            urlSource.ProviderMetadata?.GetProperty("provider").GetProperty("custom").GetString()
        );
    }

    private static JsonElement Metadata(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }
}
