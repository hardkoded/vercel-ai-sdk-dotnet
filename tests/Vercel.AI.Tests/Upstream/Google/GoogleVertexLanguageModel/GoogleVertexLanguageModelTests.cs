// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.GoogleVertexLanguageModel;

/// <summary>Port of <c>google-vertex-language-model.test.ts</c>.</summary>
public sealed class GoogleVertexLanguageModelTests
{
    [Theory]
    [InlineData("gemini-4.0-flash")]
    [InlineData("gemini-future-latest")]
    [InlineData("models/gemini-4.0-flash")]
    [UpstreamTest(
        "packages/google-vertex/src/google-vertex-language-model.test.ts::should send current tools and thinking config for %s through Vertex",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_current_tools_and_thinking_config_for_model_through_Vertex(
        string modelId
    )
    {
        var options = new LanguageModelCallOptions
        {
            Prompt = new ModelMessage[] { new UserModelMessage("Hello") },
            Reasoning = "high",
            Tools = new[]
            {
                GoogleTestSupport.Function(
                    "lookup",
                    "{\"type\":\"object\",\"properties\":{}}",
                    "Lookup"
                ),
            },
            ProviderOptions = GoogleTestSupport.ProviderOptions(
                "{\"googleVertex\":{\"providerTools\":["
                    + "{\"id\":\"google.google_search\",\"args\":{}},"
                    + "{\"id\":\"google.enterprise_web_search\",\"args\":{}},"
                    + "{\"id\":\"google.url_context\",\"args\":{}},"
                    + "{\"id\":\"google.code_execution\",\"args\":{}},"
                    + "{\"id\":\"google.file_search\",\"args\":{\"fileSearchStoreNames\":[\"fileSearchStores/example-store\"]}},"
                    + "{\"id\":\"google.vertex_rag_store\",\"args\":{\"ragCorpus\":\"projects/p/locations/l/ragCorpora/c\"}}]}}"
            ),
        };

        var prepared = GoogleRequest.Prepare(modelId, "google.vertex.chat", options, false);

        GoogleTestSupport.JsonEqual(
            prepared.Body["generationConfig"]!["thinkingConfig"]!,
            "{\"thinkingLevel\":\"high\"}"
        );
        GoogleTestSupport.JsonEqual(
            prepared.Body["tools"]!,
            "[{\"googleSearch\":{}},{\"enterpriseWebSearch\":{}},{\"urlContext\":{}},{\"codeExecution\":{}},{\"fileSearch\":{\"fileSearchStoreNames\":[\"fileSearchStores/example-store\"]}},{\"retrieval\":{\"vertex_rag_store\":{\"rag_resources\":{\"rag_corpus\":\"projects/p/locations/l/ragCorpora/c\"}}}},{\"functionDeclarations\":[{\"name\":\"lookup\",\"description\":\"Lookup\",\"parametersJsonSchema\":{\"type\":\"object\",\"properties\":{}}}]}]"
        );
        Assert.Equal(
            "VALIDATED",
            prepared.Body["toolConfig"]!["functionCallingConfig"]!["mode"]!.GetValue<string>()
        );
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        "packages/google-vertex/src/google-vertex-language-model.test.ts::should preserve local JSON Schema references in tool requests",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_preserve_local_JSON_Schema_references_in_tool_requests()
    {
        var handler = new RecordingHandler
        {
            ResponseText =
                "{\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"Done\"}],\"role\":\"model\"},\"finishReason\":\"STOP\",\"index\":0}],\"usageMetadata\":{\"promptTokenCount\":1,\"candidatesTokenCount\":1,\"totalTokenCount\":2}}",
        };
        var provider = GoogleVertexProvider.Create(
            new VertexOptions { ApiKey = "test-api-key", UpstreamRoutes = true },
            handler
        );

        await provider
            .LanguageModel("gemini-2.5-flash")
            .DoGenerateAsync(
                new LanguageModelCallOptions
                {
                    Tools = new[]
                    {
                        GoogleTestSupport.Function(
                            "format-date",
                            "{\"type\":\"object\",\"properties\":{\"locale\":{\"$ref\":\"#/$defs/Locale\",\"description\":\"Locale for formatting\"}},\"required\":[\"locale\"],\"additionalProperties\":false,\"$defs\":{\"Locale\":{\"type\":\"string\",\"enum\":[\"de\",\"en\"]}}}",
                            "Format a date"
                        ),
                    },
                    Prompt = new ModelMessage[] { new UserModelMessage("Hello") },
                },
                CancellationToken.None
            );

        Assert.Equal(
            "https://aiplatform.googleapis.com/v1/publishers/google/models/gemini-2.5-flash:generateContent",
            handler.Uris[0]
        );
        GoogleTestSupport.JsonEqual(
            System.Text.Json.Nodes.JsonNode.Parse(handler.Body)!["tools"]![0]![
                "functionDeclarations"
            ]![0]!["parametersJsonSchema"],
            "{\"type\":\"object\",\"properties\":{\"locale\":{\"$ref\":\"#/$defs/Locale\",\"description\":\"Locale for formatting\"}},\"required\":[\"locale\"],\"additionalProperties\":false,\"$defs\":{\"Locale\":{\"type\":\"string\",\"enum\":[\"de\",\"en\"]}}}"
        );
    }

    [Theory]
    [InlineData("googleVertex")]
    [InlineData("vertex")]
    [InlineData("google")]
    [UpstreamTest(
        "packages/google-vertex/src/google-vertex-language-model.test.ts::should send cacheControl through Vertex using %s providerOptions",
        Coverage = UpstreamCoverage.Covered,
        Commit = "ac1553b1505c4c6aa160f855adb5030cb6cd29f3"
    )]
    public async Task Should_send_cacheControl_through_Vertex_using_namespace_providerOptions(
        string ns
    )
    {
        var handler = new RecordingHandler
        {
            ResponseText =
                "{\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"Done\"}],\"role\":\"model\"},\"finishReason\":\"STOP\",\"index\":0}]}",
        };
        var provider = GoogleVertexProvider.Create(
            new VertexOptions { ApiKey = "test-api-key" },
            handler
        );

        await provider
            .LanguageModel("gemini-2.5-flash")
            .DoGenerateAsync(
                new LanguageModelCallOptions
                {
                    Prompt = new ModelMessage[] { new UserModelMessage("Hello") },
                    ProviderOptions = GoogleTestSupport.ProviderOptions(
                        "{\"" + ns + "\":{\"cacheControl\":{\"mode\":\"OFF\"}}}"
                    ),
                },
                CancellationToken.None
            );

        GoogleTestSupport.JsonEqual(
            System.Text.Json.Nodes.JsonNode.Parse(handler.Body)!["cacheControl"],
            "{\"mode\":\"OFF\"}"
        );
    }

    [Theory]
    [InlineData("HARM_CATEGORY_IMAGE_HATE")]
    [InlineData("HARM_CATEGORY_IMAGE_DANGEROUS_CONTENT")]
    [InlineData("HARM_CATEGORY_IMAGE_HARASSMENT")]
    [InlineData("HARM_CATEGORY_IMAGE_SEXUALLY_EXPLICIT")]
    [InlineData("HARM_CATEGORY_JAILBREAK")]
    [UpstreamTest(
        "packages/google-vertex/src/google-vertex-language-model.test.ts::should pass the %s safety category through Vertex",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_the_category_safety_category_through_Vertex(string category)
    {
        var handler = new RecordingHandler
        {
            ResponseText =
                "{\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"Done\"}],\"role\":\"model\"},\"finishReason\":\"STOP\",\"index\":0}]}",
        };
        var provider = GoogleVertexProvider.Create(
            new VertexOptions { ApiKey = "test-api-key" },
            handler
        );

        await provider
            .LanguageModel("gemini-2.5-flash")
            .DoGenerateAsync(
                new LanguageModelCallOptions
                {
                    Prompt = new ModelMessage[] { new UserModelMessage("Hello") },
                    ProviderOptions = GoogleTestSupport.ProviderOptions(
                        "{\"googleVertex\":{\"safetySettings\":[{\"category\":\""
                            + category
                            + "\",\"threshold\":\"BLOCK_ONLY_HIGH\"}]}}"
                    ),
                },
                CancellationToken.None
            );

        GoogleTestSupport.JsonEqual(
            System.Text.Json.Nodes.JsonNode.Parse(handler.Body)!["safetySettings"],
            "[{\"category\":\"" + category + "\",\"threshold\":\"BLOCK_ONLY_HIGH\"}]"
        );
    }
}
