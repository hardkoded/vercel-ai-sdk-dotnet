// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using static Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests.OpenAICompatibleChatTestSupport;

namespace Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests;

/// <summary>Port of <c>openai-compatible-chat-language-model.test.ts</c> &gt; <c>doGenerate &gt; camelCase provider options</c>.</summary>
public sealed class DoGenerateCamelCaseProviderOptionsTests
{
    private const string Prefix =
        "packages/openai-compatible/src/chat/openai-compatible-chat-language-model.test.ts::doGenerate > camelCase provider options::";

    private const string AcceptedPredictionUsage =
        "{\"prompt_tokens\":20,\"completion_tokens\":30,\"total_tokens\":50,\"completion_tokens_details\":{\"accepted_prediction_tokens\":15}}";

    private const string SignatureToolCall =
        "[{\"id\":\"call-1\",\"type\":\"function\",\"function\":{\"name\":\"test_tool\",\"arguments\":\"{\\\"arg\\\":\\\"value\\\"}\"},\"extra_content\":{\"google\":{\"thought_signature\":\"<Sig>\"}}}]";

    [Fact]
    [UpstreamTest(
        Prefix + "should accept camelCase provider options key for hyphenated provider name",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_accept_camelCase_provider_options_key_for_hyphenated_provider_name()
    {
        var handler = JsonResponse(content: "\"Hello!\"");
        var options = TestPrompt();
        options.ProviderOptions = ProviderOptions(
            "testProvider",
            "{\"someCustomOption\":\"test-value\"}"
        );

        await Model(handler).DoGenerateAsync(options, CancellationToken.None);

        AssertMatchObject("""{"someCustomOption":"test-value"}""", Body(handler.Body));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should prefer camelCase options over raw-name options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_prefer_camelCase_options_over_raw_name_options()
    {
        var handler = JsonResponse(content: "\"Hello!\"");
        var options = TestPrompt();
        options.ProviderOptions = new Dictionary<string, System.Text.Json.JsonElement>
        {
            ["test-provider"] = ChatTestSupport.Json("{\"someCustomOption\":\"raw-value\"}"),
            ["testProvider"] = ChatTestSupport.Json("{\"someCustomOption\":\"camel-value\"}"),
        };

        await Model(handler).DoGenerateAsync(options, CancellationToken.None);

        AssertMatchObject("""{"someCustomOption":"camel-value"}""", Body(handler.Body));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use camelCase metadata key when camelCase provider options are used",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_camelCase_metadata_key_when_camelCase_provider_options_are_used()
    {
        var handler = JsonResponse(content: "\"Hello!\"", usage: AcceptedPredictionUsage);
        var options = TestPrompt();
        options.ProviderOptions = ProviderOptions("testProvider", "{\"reasoningEffort\":\"high\"}");

        var result = await Model(handler).DoGenerateAsync(options, CancellationToken.None);

        var metadata = Node(result.ProviderMetadata)!.AsObject();
        Assert.True(metadata.ContainsKey("testProvider"));
        Assert.False(metadata.ContainsKey("test-provider"));
        AssertMatchObject("""{"acceptedPredictionTokens":15}""", metadata["testProvider"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use raw metadata key when raw provider options are used",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_raw_metadata_key_when_raw_provider_options_are_used()
    {
        var handler = JsonResponse(content: "\"Hello!\"", usage: AcceptedPredictionUsage);
        var options = TestPrompt();
        options.ProviderOptions = ProviderOptions(
            "test-provider",
            "{\"reasoningEffort\":\"high\"}"
        );

        var result = await Model(handler).DoGenerateAsync(options, CancellationToken.None);

        var metadata = Node(result.ProviderMetadata)!.AsObject();
        Assert.True(metadata.ContainsKey("test-provider"));
        AssertMatchObject("""{"acceptedPredictionTokens":15}""", metadata["test-provider"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should emit deprecated warning when raw provider options key is used",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_emit_deprecated_warning_when_raw_provider_options_key_is_used()
    {
        var handler = JsonResponse(content: "\"Hello!\"");
        var options = TestPrompt();
        options.ProviderOptions = ProviderOptions(
            "test-provider",
            "{\"reasoningEffort\":\"high\"}"
        );

        var result = await Model(handler).DoGenerateAsync(options, CancellationToken.None);

        AssertJson(
            """
            [
              {
                "message": "Use 'testProvider' instead.",
                "setting": "providerOptions key 'test-provider'",
                "type": "deprecated"
              }
            ]
            """,
            WarningsJson(result.Warnings)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not emit deprecated warning when camelCase provider options key is used",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_emit_deprecated_warning_when_camelCase_provider_options_key_is_used()
    {
        var handler = JsonResponse(content: "\"Hello!\"");
        var options = TestPrompt();
        options.ProviderOptions = ProviderOptions("testProvider", "{\"reasoningEffort\":\"high\"}");

        var result = await Model(handler).DoGenerateAsync(options, CancellationToken.None);

        AssertJson("[]", WarningsJson(result.Warnings));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use raw metadata key when no provider options are passed",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_raw_metadata_key_when_no_provider_options_are_passed()
    {
        var handler = JsonResponse(content: "\"Hello!\"");

        var result = await Model(handler).DoGenerateAsync(TestPrompt(), CancellationToken.None);

        Assert.True(Node(result.ProviderMetadata)!.AsObject().ContainsKey("test-provider"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should include thought signature in providerMetadata with camelCase key",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_thought_signature_in_providerMetadata_with_camelCase_key()
    {
        var handler = JsonResponse(toolCalls: SignatureToolCall);
        var options = TestPrompt();
        options.ProviderOptions = ProviderOptions("testProvider", "{}");

        var result = await Model(handler).DoGenerateAsync(options, CancellationToken.None);

        AssertMatchObject(
            """
            [{"type":"tool-call","providerMetadata":{"testProvider":{"thoughtSignature":"<Sig>"}}}]
            """,
            ContentJson(result.Content)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should include thought signature in providerMetadata with raw key",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_thought_signature_in_providerMetadata_with_raw_key()
    {
        var handler = JsonResponse(toolCalls: SignatureToolCall);
        var options = TestPrompt();
        options.ProviderOptions = ProviderOptions("test-provider", "{}");

        var result = await Model(handler).DoGenerateAsync(options, CancellationToken.None);

        AssertMatchObject(
            """
            [{"type":"tool-call","providerMetadata":{"test-provider":{"thoughtSignature":"<Sig>"}}}]
            """,
            ContentJson(result.Content)
        );
    }
}
