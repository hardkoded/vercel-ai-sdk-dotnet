// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Google;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.GoogleLanguageModelTests;

/// <summary>Port of <c>google-language-model.test.ts</c> &gt; <c>doGenerate</c> &gt; <c>search tool selection</c>.</summary>
public sealed class DoGenerateSearchToolSelectionTests
{
    private const string Prefix =
        "packages/google/src/google-language-model.test.ts::doGenerate > search tool selection::";

    private const string TextResponse =
        """{"candidates":[{"content":{"parts":[{"text":"There are 3 r's in strawberry."}],"role":"model"},"finishReason":"STOP","index":0}],"usageMetadata":{"promptTokenCount":9,"candidatesTokenCount":28,"totalTokenCount":37}}""";

    private static async Task<(
        LanguageModelGenerateResult Result,
        SequencedHandler Handler
    )> RunAsync(string modelId, string toolJson, string response = TextResponse)
    {
        var handler = new SequencedHandler().Json(response);
        var provider = GoogleProvider.Create(
            new GoogleOptions { ApiKey = "test-api-key", GenerateId = () => "test-id" },
            handler
        );
        var options = GoogleTestSupport.Hello();
        options.ProviderOptions = GoogleTestSupport.ProviderOptions(
            "{\"google\":{\"providerTools\":[" + toolJson + "]}}"
        );
        var result = await provider
            .LanguageModel(modelId)
            .DoGenerateAsync(options, CancellationToken.None);
        return (result, handler);
    }

    private static JsonNode? Tools(SequencedHandler handler) =>
        JsonNode.Parse(handler.Bodies[0])!["tools"];

    [Fact]
    [UpstreamTest(
        Prefix + "should use googleSearch for gemini-2.0-pro",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_googleSearch_for_gemini_2_0_pro()
    {
        var (_, handler) = await RunAsync(
            "gemini-2.0-pro",
            """{"id":"google.google_search","name":"google_search","args":{}}"""
        );
        GoogleTestSupport.JsonEqual(Tools(handler), """[{"googleSearch":{}}]""");
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use googleSearch for gemini-2.0-flash-exp",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_googleSearch_for_gemini_2_0_flash_exp()
    {
        var (_, handler) = await RunAsync(
            "gemini-2.0-flash-exp",
            """{"id":"google.google_search","name":"google_search","args":{}}"""
        );
        GoogleTestSupport.JsonEqual(Tools(handler), """[{"googleSearch":{}}]""");
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should warn for google search on non-gemini-2 models",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_warn_for_google_search_on_non_gemini_2_models()
    {
        var (result, _) = await RunAsync(
            "gemini-1.0-pro",
            """{"id":"google.google_search","name":"google_search","args":{}}"""
        );
        var warning = Assert.Single(result.Warnings);
        Assert.Equal("unsupported", warning.Type);
        Assert.Equal("provider-defined tool google.google_search", warning.Feature);
        Assert.Contains("Google Search requires Gemini 2.0 or newer.", warning.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use urlContextTool for gemini-2.0-pro",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_urlContextTool_for_gemini_2_0_pro()
    {
        var (_, handler) = await RunAsync(
            "gemini-2.0-pro",
            """{"id":"google.url_context","name":"url_context","args":{}}"""
        );
        GoogleTestSupport.JsonEqual(Tools(handler), """[{"urlContext":{}}]""");
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should parse urlContextMetadata when urlRetrievalStatus is omitted",
        Coverage = UpstreamCoverage.Covered,
        Commit = "36df944722a5b86cdc866b724e9560d63fa736c3"
    )]
    public async Task Should_parse_urlContextMetadata_when_urlRetrievalStatus_is_omitted()
    {
        var (result, _) = await RunAsync(
            "gemini-2.0-pro",
            """{"id":"google.url_context","name":"url_context","args":{}}""",
            """{"candidates":[{"content":{"role":"model","parts":[{"text":"Unable to retrieve the page."}]},"finishReason":"STOP","urlContextMetadata":{"urlMetadata":[{"retrievedUrl":"https://example.com/weather"}]}}],"usageMetadata":{"promptTokenCount":10,"candidatesTokenCount":5,"totalTokenCount":15}}"""
        );

        var text = Assert.IsAssignableFrom<GeneratedText>(Assert.Single(result.Content));
        Assert.Equal("Unable to retrieve the page.", text.Text);
        GoogleTestSupport.JsonEqual(
            result.ProviderMetadata!.Value.GetProperty("google").GetProperty("urlContextMetadata"),
            """{"urlMetadata":[{"retrievedUrl":"https://example.com/weather"}]}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use vertexRagStore for gemini-2.0-pro",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_vertexRagStore_for_gemini_2_0_pro()
    {
        var (_, handler) = await RunAsync(
            "gemini-2.0-pro",
            """{"id":"google.vertex_rag_store","name":"vertex_rag_store","args":{"ragCorpus":"projects/my-project/locations/us-central1/ragCorpora/my-rag-corpus","topK":5}}"""
        );
        GoogleTestSupport.JsonEqual(
            Tools(handler),
            """[{"retrieval":{"vertex_rag_store":{"rag_resources":{"rag_corpus":"projects/my-project/locations/us-central1/ragCorpora/my-rag-corpus"},"similarity_top_k":5}}}]"""
        );
    }
}
