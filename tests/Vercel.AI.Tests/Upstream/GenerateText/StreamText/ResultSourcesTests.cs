// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Gateway;
using Vercel.AI.Provider;
using Vercel.AI.Testing;
using Vercel.AI.Tests.StreamText;

namespace Vercel.AI.Tests.Upstream.GenerateText.StreamText;

/// <summary>Port of <c>stream-text.test.ts</c> &gt; <c>streamText &gt; result.sources</c>.</summary>
public sealed class ResultSourcesTests
{
    private const string Id =
        "packages/ai/src/generate-text/stream-text.test.ts::streamText > result.sources::";

    private static readonly LanguageModelUsage Usage = new(3, 10, 13);

    [Fact]
    [UpstreamTest(Id + "should contain sources", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_contain_sources()
    {
        var model = new TestLanguageModel
        {
            StreamParts = new LanguageModelStreamPart[]
            {
                new SourceStreamPart(
                    "123",
                    "https://example.com",
                    "Example",
                    Metadata("""{"provider":{"custom":"value"}}""")
                ),
                new TextStartStreamPart("1"),
                new TextDeltaStreamPart("1", "Hello!"),
                new TextEndStreamPart("1"),
                new SourceStreamPart(
                    "456",
                    "https://example.com/2",
                    "Example 2",
                    Metadata("""{"provider":{"custom":"value2"}}""")
                ),
                new FinishStreamPart(FinishReason.Stop, Usage, "stop"),
            },
        };

        var result = Client()
            .StreamTextAsync(new StreamTextOptions { Model = model, Prompt = "test-input" });

        Assert.Collection(
            await result.Sources,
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
        var responseCount = 0;
        var model = new StreamTextAbortSupport.ScriptedStreamModel(() =>
            responseCount++ == 0
                ? Parts(
                    new SourceStreamPart("source-0", "https://example.com/0", "Source 0"),
                    new ToolCallStreamPart("call-1", "tool1", "{}"),
                    new FinishStreamPart(FinishReason.ToolCalls, Usage)
                )
                : Parts(
                    new SourceStreamPart("source-1", "https://example.com/1", "Source 1"),
                    new FinishStreamPart(FinishReason.Stop, Usage, "stop")
                )
        );

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test-input",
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
            await result.Sources,
            source => AssertUrlSource(source, "source-0", "https://example.com/0", "Source 0"),
            source => AssertUrlSource(source, "source-1", "https://example.com/1", "Source 1")
        );
        AssertUrlSource(
            Assert.Single((await result.FinalStep).Sources),
            "source-1",
            "https://example.com/1",
            "Source 1"
        );
    }

    private static async IAsyncEnumerable<LanguageModelStreamPart> Parts(
        params LanguageModelStreamPart[] parts
    )
    {
        foreach (var part in parts)
        {
            yield return part;
            await Task.Yield();
        }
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
