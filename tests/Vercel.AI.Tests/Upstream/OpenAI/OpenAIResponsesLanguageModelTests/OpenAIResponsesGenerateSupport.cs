// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>Runs <c>doGenerate</c> against a scripted Responses body, like the <c>createModel</c> and <c>prepareJsonFixtureResponse</c> helpers of <c>openai-responses-language-model.test.ts</c>.</summary>
internal static class OpenAIResponsesGenerateSupport
{
    /// <summary>The <c>describe</c> prefix of the doGenerate tests.</summary>
    internal const string DoGenerate =
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doGenerate";

    internal static async Task<(LanguageModelGenerateResult Result, OpenAICapture Capture)> Run(
        string modelId,
        string responseJson,
        IReadOnlyList<LanguageModelTool>? tools = null,
        string? openai = null,
        IReadOnlyList<ModelMessage>? prompt = null
    )
    {
        var capture = new OpenAICapture { ResponseJson = responseJson };
        var counter = 0;
        var model = OpenAITestSupport.Provider(capture).ResponsesModel(modelId);

        // Upstream's mockId numbers generated ids id-0, id-1, and so on.
        model.GenerateId = () => "id-" + counter++;
        var options = new LanguageModelCallOptions
        {
            Prompt = prompt ?? OpenAITestSupport.Hello().Prompt,
            Tools = tools,
        };
        if (openai != null)
        {
            options.ProviderOptions = OpenAITestSupport.OpenAIOptionsJson(openai);
        }

        var result = await model.DoGenerateAsync(options, CancellationToken.None);
        return (result, capture);
    }

    internal static Task<(LanguageModelGenerateResult Result, OpenAICapture Capture)> RunFixture(
        string modelId,
        string fixture,
        IReadOnlyList<LanguageModelTool>? tools = null,
        string? openai = null,
        IReadOnlyList<ModelMessage>? prompt = null
    ) => Run(modelId, OpenAIResponsesSupport.Fixture(fixture + ".json"), tools, openai, prompt);

    internal static LanguageModelTool ProviderTool(string id, string name, string argsJson) =>
        LanguageModelTool.ProviderDefined(id, name, OpenAITestSupport.Json(argsJson));

    /// <summary>Asserts the request body the model sent, like <c>expect(await server.calls[0].requestBodyJson)</c>.</summary>
    internal static void AssertRequestBody(OpenAICapture capture, string expected) =>
        JsonAssert.Equal(JsonNode.Parse(capture.Body), expected);

    internal static string HelloInput =>
        """[{"content":[{"text":"Hello","type":"input_text"}],"role":"user"}]""";

    /// <summary>A function tool for the tool search tests: strict, with <c>deferLoading</c> set.</summary>
    internal static LanguageModelTool DeferredFunctionTool(
        string name,
        string description,
        string schemaJson
    ) =>
        new(name, description, OpenAITestSupport.Json(schemaJson), true)
        {
            ProviderOptions = Vercel.AI.Operations.OperationJson.ToDictionary(
                OpenAITestSupport.Json("""{"openai":{"deferLoading":true}}""")
            ),
        };

    internal static readonly LanguageModelTool GetWeatherTool = DeferredFunctionTool(
        "get_weather",
        "Get the current weather at a specific location",
        """{"type":"object","properties":{"location":{"type":"string"},"unit":{"type":"string","enum":["celsius","fahrenheit"]}},"required":["location","unit"],"additionalProperties":false}"""
    );

    internal static readonly LanguageModelTool SearchFilesTool = DeferredFunctionTool(
        "search_files",
        "Search through files in the workspace",
        """{"type":"object","properties":{"query":{"type":"string"},"file_types":{"type":"array","items":{"type":"string"}}},"required":["query","file_types"],"additionalProperties":false}"""
    );
}
