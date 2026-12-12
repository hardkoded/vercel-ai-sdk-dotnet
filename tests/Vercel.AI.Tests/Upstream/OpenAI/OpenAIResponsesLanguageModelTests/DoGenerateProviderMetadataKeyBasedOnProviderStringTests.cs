// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Azure;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>Port of <c>openai-responses-language-model.test.ts</c> &gt; <c>OpenAIResponsesLanguageModel &gt; doGenerate &gt; providerMetadata key based on provider string</c>.</summary>
public sealed class DoGenerateProviderMetadataKeyBasedOnProviderStringTests
{
    private const string Prefix =
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doGenerate > providerMetadata key based on provider string::";

    [Fact]
    [UpstreamTest(
        Prefix + "should use \"azure\" as providerMetadata key when provider includes \"azure\"",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_azure_as_providerMetadata_key_when_provider_includes_azure()
    {
        var result = await Generate(
            AzureModel,
            "resp_provider_metadata_azure",
            Message("msg_azure_text", "Hello from Azure!")
        );

        var metadata = result.ProviderMetadata!.Value;
        Assert.True(metadata.TryGetProperty("azure", out var azure));
        Assert.False(metadata.TryGetProperty("openai", out _));
        Assert.Equal("resp_provider_metadata_azure", azure.GetProperty("responseId").GetString());
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should use \"openai\" as providerMetadata key when provider does not include \"azure\"",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_openai_as_providerMetadata_key_when_provider_does_not_include_azure()
    {
        var result = await Generate(
            OpenAIModel,
            "resp_provider_metadata_openai",
            Message("msg_openai_text", "Hello from OpenAI!")
        );

        var metadata = result.ProviderMetadata!.Value;
        Assert.True(metadata.TryGetProperty("openai", out var openai));
        Assert.False(metadata.TryGetProperty("azure", out _));
        Assert.Equal("resp_provider_metadata_openai", openai.GetProperty("responseId").GetString());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use the configured providerOptionsName for provider options and metadata",
        Coverage = UpstreamCoverage.Covered,
        Commit = "d3ac4a7ada6e3f30ba7f3305a05507e2b12914c1"
    )]
    public async Task Should_use_the_configured_providerOptionsName_for_provider_options_and_metadata()
    {
        var capture = new OpenAICapture();

        var result = await Generate(
            model: _ =>
                OpenAIResponsesTestSupport.CustomModel(
                    capture,
                    "custom-model",
                    "custom.responses",
                    "custom"
                ),
            id: "resp_provider_metadata_custom",
            outputItem: Message("msg_custom_text", "Hello from a custom provider!"),
            call: new LanguageModelCallOptions
            {
                Prompt =
                [
                    new UserModelMessage("Hello"),
                    new AssistantModelMessage([
                        new AssistantTextPart(
                            "Checking.",
                            Options("""{"custom":{"phase":"commentary"}}""")
                        ),
                    ]),
                ],
                ProviderOptions = Options("""{"custom":{"user":"custom-user"}}"""),
            },
            capture: capture
        );

        var requestBody = JsonNode.Parse(capture.Body)!.AsObject();
        Assert.Equal("custom-user", requestBody["user"]!.GetValue<string>());
        var assistant = requestBody["input"]![1]!.AsObject();
        Assert.Equal("assistant", assistant["role"]!.GetValue<string>());
        Assert.Equal("commentary", assistant["phase"]!.GetValue<string>());

        var metadata = result.ProviderMetadata!.Value;
        Assert.True(metadata.TryGetProperty("custom", out var custom));
        Assert.False(metadata.TryGetProperty("openai", out _));
        Assert.Equal("resp_provider_metadata_custom", custom.GetProperty("responseId").GetString());
        var text = Assert.IsAssignableFrom<GeneratedText>(result.Content[0]);
        OpenAITestSupport.Equal(
            JsonNode.Parse(
                (
                    (text as OpenAIText)?.ProviderMetadata ?? text.ProviderMetadata
                )!.Value.GetRawText()
            ),
            """{"custom":{"itemId":"msg_custom_text"}}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should use \"azure\" as providerMetadata key in tool call content when provider includes \"azure\"",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_azure_as_providerMetadata_key_in_tool_call_content_when_provider_includes_azure()
    {
        var result = await Generate(
            AzureModel,
            "resp_provider_metadata_tool_call",
            """{"id":"fc_azure","type":"function_call","status":"completed","call_id":"call_azure","name":"weather","arguments":"{\"location\":\"Seattle\"}"}""",
            OpenAIResponsesSupport.TestTools
        );

        var toolCall = result.Content.OfType<GeneratedToolCall>().First();
        var metadata = toolCall.ProviderMetadata!.Value;
        Assert.True(metadata.TryGetProperty("azure", out _));
        Assert.False(metadata.TryGetProperty("openai", out _));
    }

    private static Dictionary<string, JsonElement> Options(string json) =>
        OpenAITestSupport
            .Json(json)
            .EnumerateObject()
            .ToDictionary(property => property.Name, property => property.Value.Clone());

    private static string Message(string id, string text) =>
        JsonSerializer.Serialize(
            new
            {
                id,
                type = "message",
                status = "completed",
                role = "assistant",
                content = new[]
                {
                    new
                    {
                        type = "output_text",
                        text,
                        annotations = Array.Empty<object>(),
                    },
                },
            }
        );

    private static ILanguageModel AzureModel(OpenAICapture capture) =>
        AzureOpenAIProvider
            .Create(
                new AzureOpenAIOptions { ResourceName = "test-resource", ApiKey = "test-api-key" },
                capture
            )
            .ResponsesModel("gpt-4o");

    private static ILanguageModel OpenAIModel(OpenAICapture capture) =>
        OpenAITestSupport.Provider(capture).ResponsesModel("gpt-4o");

    private static async Task<LanguageModelGenerateResult> Generate(
        Func<OpenAICapture, ILanguageModel> model,
        string id,
        string outputItem,
        IReadOnlyList<LanguageModelTool>? tools = null,
        LanguageModelCallOptions? call = null,
        OpenAICapture? capture = null
    )
    {
        capture ??= new OpenAICapture();
        capture.ResponseJson = $$$"""
            {"id":"{{{id}}}","object":"response","created_at":1234567890,"status":"completed","error":null,"incomplete_details":null,"input":[],"instructions":null,"max_output_tokens":null,"model":"gpt-4o","output":[{{{outputItem}}}],"parallel_tool_calls":true,"previous_response_id":null,"reasoning":{"effort":null,"summary":null},"store":true,"temperature":0,"text":{"format":{"type":"text"}},"tool_choice":"auto","tools":[],"top_p":1,"truncation":"disabled","usage":{"input_tokens":10,"input_tokens_details":{"cached_tokens":0},"output_tokens":5,"output_tokens_details":{"reasoning_tokens":0},"total_tokens":15},"user":null,"metadata":{}}
            """;
        var options = call ?? OpenAITestSupport.Hello();
        options.Tools = tools;
        return await model(capture).DoGenerateAsync(options, CancellationToken.None);
    }
}
