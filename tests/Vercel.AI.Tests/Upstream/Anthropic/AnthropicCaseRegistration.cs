// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Tests;

/// <summary>Binds each upstream id to an assertion.</summary>
internal static class AnthropicCaseRegistration
{
    public static void Register()
    {
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should bypass signing for non-POST requests",
            AnthropicAssertions.FetchBypassGet
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should bypass signing if POST request has no body",
            AnthropicAssertions.FetchBypassEmptyPost
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should handle a POST request with a string body and merge signed headers including user-agent",
            AnthropicAssertions.FetchStringBody
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::shold handle a POST request with a Request object",
            AnthropicAssertions.FetchRequestMerge
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should sign when input is a POST Request with body and no init",
            AnthropicAssertions.FetchRequestOnly
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should handle non-string body by stringifying it",
            AnthropicAssertions.FetchObjectBody
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should handle Uint8Array body",
            AnthropicAssertions.FetchBytes
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should handle ArrayBuffer body",
            AnthropicAssertions.FetchBuffer
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should extract headers from a Headers instance",
            AnthropicAssertions.FetchHeaderMap
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should handle headers provided as an array",
            AnthropicAssertions.FetchHeaderList
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should call original fetch if init is undefined",
            AnthropicAssertions.FetchUndefinedInit
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should correctly handle async credential providers",
            AnthropicAssertions.FetchAsyncProvider
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createSigV4FetchFunction::should handle async credential providers that reject",
            AnthropicAssertions.FetchAsyncReject
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should add x-api-key header with user-agent",
            AnthropicAssertions.ApiKeyUserAgent
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should merge x-api-key header with existing headers",
            AnthropicAssertions.ApiKeyMerge
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should work with Headers instance",
            AnthropicAssertions.ApiKeyHeadersInstance
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should work with headers as array",
            AnthropicAssertions.ApiKeyHeaderArray
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should work with GET requests",
            AnthropicAssertions.ApiKeyGet
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should work when no headers are provided",
            AnthropicAssertions.ApiKeyNoHeaders
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should work when init is undefined",
            AnthropicAssertions.ApiKeyInitUndefined
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should override existing x-api-key header",
            AnthropicAssertions.ApiKeyOverride
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should use default fetch when no custom fetch provided",
            AnthropicAssertions.ApiKeyDefaultFetch
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should resolve default fetch lazily when no custom fetch provided",
            AnthropicAssertions.ApiKeyLazyFetch
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should handle empty string API key",
            AnthropicAssertions.ApiKeyEmpty
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-fetch.test.ts::createApiKeyFetchFunction::should preserve request body and other properties",
            AnthropicAssertions.ApiKeyPreserveBody
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::createAnthropicAws > baseURL configuration::uses the default Claude Platform on AWS base URL with region templating",
            AnthropicAssertions.AwsRegionTemplate
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::createAnthropicAws > baseURL configuration::reads AWS_REGION from the environment when region option is omitted",
            AnthropicAssertions.AwsRegionEnv
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::createAnthropicAws > baseURL configuration::prefers the baseURL option over the default template",
            AnthropicAssertions.AwsBaseUrlWins
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - authentication > apiKey option::sends x-api-key header when apiKey is provided",
            AnthropicAssertions.AwsApiKey
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - authentication > apiKey option::reads apiKey from ANTHROPIC_AWS_API_KEY when option is omitted",
            AnthropicAssertions.AwsApiKeyEnv
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - authentication > SigV4 path::signs requests with SigV4 when apiKey is not provided",
            AnthropicAssertions.AwsSigns
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - authentication > SigV4 path::honors a credentialProvider for dynamic SigV4 credentials",
            AnthropicAssertions.AwsCredentialProvider
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - authentication > SigV4 path::throws a guided error when SigV4 credentials are missing",
            AnthropicAssertions.AwsMissingCredentials
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - authentication > SigV4 path::wraps credentialProvider rejections with a guided message",
            AnthropicAssertions.AwsCredentialFailure
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - workspaceId::sends the anthropic-version header on every request",
            AnthropicAssertions.AwsVersion
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - workspaceId::sends the anthropic-workspace-id header on every request",
            AnthropicAssertions.AwsWorkspace
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - workspaceId::reads workspaceId from ANTHROPIC_AWS_WORKSPACE_ID when option is omitted",
            AnthropicAssertions.AwsWorkspaceEnv
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - workspaceId::throws when workspaceId is not resolvable at request time",
            AnthropicAssertions.AwsWorkspaceMissing
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - region::throws when region is not resolvable at model creation time",
            AnthropicAssertions.AwsRegionMissing
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - headers::merges custom headers with the workspace-id header",
            AnthropicAssertions.AwsCustomHeaders
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - supportedUrls::should support image/* URLs",
            AnthropicAssertions.AwsSupportedImage
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - supportedUrls::should support application/pdf URLs",
            AnthropicAssertions.AwsSupportedPdf
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - model identity::sets the provider name to anthropic-aws.messages on the model",
            AnthropicAssertions.AwsProviderName
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - model identity::throws NoSuchModelError when embeddingModel is invoked",
            AnthropicAssertions.AwsNoEmbedding
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - model identity::throws NoSuchModelError when imageModel is invoked",
            AnthropicAssertions.AwsNoImage
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - model identity::exposes files() returning an AnthropicFiles instance",
            AnthropicAssertions.AwsFiles
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - model identity::exposes skills() returning an AnthropicSkills instance",
            AnthropicAssertions.AwsSkills
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - model identity::throws if the provider function is called with new",
            AnthropicAssertions.AwsNewKeyword
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - auth precedence::prefers the API-key path when both apiKey and AWS SigV4 creds are present",
            AnthropicAssertions.AwsApiKeyBeatsSigV4
        );
        AnthropicCases.Add(
            "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - streaming::forwards doStream through the SigV4 / api-key fetch wrapper and yields stream events",
            AnthropicAssertions.AwsStream
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-error.test.ts::anthropicError > anthropicErrorDataSchema::should parse overloaded error",
            AnthropicAssertions.ErrorOverloaded
        );

        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate > reasoning (thinking enabled)::should pass thinking config; add budget tokens; clear out temperature, top_p, top_k; and return warnings",
            AnthropicAssertions.ThinkingBudgetRequest
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate > reasoning (thinking enabled)::should extract reasoning response",
            AnthropicAssertions.ReasoningResponse
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate > reasoning (thinking enabled)::should preserve container upload response blocks as custom content",
            AnthropicAssertions.ContainerUploadResponse
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate > reasoning (thinking enabled)::should use default budget when thinking type is enabled without budgetTokens",
            AnthropicAssertions.DefaultThinkingBudget
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate > reasoning (thinking disabled)::should forward thinking { type: \"disabled\" } to the API instead of stripping it",
            AnthropicAssertions.ForwardDisabledThinking
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate > reasoning (thinking disabled)::should not strip temperature / topP / topK when thinking is disabled",
            AnthropicAssertions.DisabledThinkingKeepsSampling
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate > top-level reasoning (newer models with adaptive thinking)::should map reasoning \"none\" to thinking disabled",
            AnthropicAssertions.ReasoningNoneAdaptive
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate > top-level reasoning (newer models with adaptive thinking)::should map reasoning \"low\" to adaptive thinking with effort \"low\"",
            AnthropicAssertions.ReasoningLowAdaptive
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate > top-level reasoning (newer models with adaptive thinking)::should map reasoning \"medium\" to adaptive thinking with effort \"medium\"",
            AnthropicAssertions.ReasoningMediumAdaptive
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate > top-level reasoning (newer models with adaptive thinking)::should map reasoning \"high\" to adaptive thinking with effort \"high\"",
            AnthropicAssertions.ReasoningHighAdaptive
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate > top-level reasoning (newer models with adaptive thinking)::should map reasoning \"xhigh\" to adaptive thinking with effort \"high\"",
            AnthropicAssertions.ReasoningXhighMapsToHigh
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate > top-level reasoning (newer models with adaptive thinking)::should map reasoning \"minimal\" to adaptive thinking with effort \"low\" and emit compatibility warning",
            AnthropicAssertions.ReasoningMinimalWarning
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate > top-level reasoning (older models with budget-based thinking)::should map reasoning \"none\" to thinking disabled",
            static () =>
            {
                var options = AnthropicParity.Hello();
                options.Reasoning = "none";
                var prepared = AnthropicParity.Prepare("claude-3-haiku-20240307", options);
                Assert.Equal("disabled", prepared.Body["thinking"]!["type"]!.GetValue<string>());
            }
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate > top-level reasoning (older models with budget-based thinking)::should map reasoning \"minimal\" to enabled thinking with ~2% budget",
            static () => AnthropicAssertions.ReasoningBudget("claude-sonnet-4-5", "minimal", 1280)
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate > top-level reasoning (older models with budget-based thinking)::should map reasoning \"low\" to enabled thinking with ~10% budget",
            static () => AnthropicAssertions.ReasoningBudget("claude-sonnet-4-5", "low", 6400)
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate > top-level reasoning (older models with budget-based thinking)::should map reasoning \"medium\" to enabled thinking with ~30% budget",
            static () => AnthropicAssertions.ReasoningBudget("claude-sonnet-4-5", "medium", 19200)
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate > top-level reasoning (older models with budget-based thinking)::should map reasoning \"high\" to enabled thinking with ~60% budget",
            static () => AnthropicAssertions.ReasoningBudget("claude-sonnet-4-5", "high", 38400)
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate > top-level reasoning (older models with budget-based thinking)::should map reasoning \"xhigh\" to enabled thinking with ~90% budget",
            static () => AnthropicAssertions.ReasoningBudget("claude-sonnet-4-5", "xhigh", 57600)
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate > top-level reasoning (older models with budget-based thinking)::should clamp budget to minimum 1024 tokens",
            static () =>
                AnthropicAssertions.ReasoningBudget("claude-3-haiku-20240307", "minimal", 1024)
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate::should extract text response",
            AnthropicAssertions.ExtractTextAndUsage
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate::should extract usage",
            AnthropicAssertions.ExtractTextAndUsage
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate::should send additional response information",
            AnthropicAssertions.ExtractTextAndUsage
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate::should include stop_sequence in provider metadata",
            AnthropicAssertions.ExtractTextAndUsage
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate::should limit max output tokens to the model max and warn",
            AnthropicAssertions.ClampKnownMax
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate::should not limit max output tokens for unknown models",
            AnthropicAssertions.UnknownMaxExplicit
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate::should pass tools and toolChoice",
            AnthropicAssertions.ToolChoiceAndCache
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate::should support cache control",
            AnthropicAssertions.ToolChoiceAndCache
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doGenerate::should throw an api error when the server is returning a 529 overloaded error",
            AnthropicAssertions.Overloaded
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doStream::should throw an api error when the server is returning a 529 overloaded error",
            AnthropicAssertions.Overloaded
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should return correct capabilities for claude-opus-4-8",
            AnthropicAssertions.Opus48
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should return correct capabilities for claude-fable-5",
            AnthropicAssertions.Fable5
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should return correct capabilities for claude-fable-5-1",
            AnthropicAssertions.Fable51
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should return correct capabilities for claude-fable-5-2",
            AnthropicAssertions.Fable52
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should return correct capabilities for claude-opus-4-7",
            AnthropicAssertions.Opus47
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should return correct capabilities for claude-sonnet-5",
            AnthropicAssertions.Sonnet5
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should return correct capabilities for claude-opus-4-6",
            AnthropicAssertions.Opus46
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should return correct capabilities for claude-sonnet-4-6",
            AnthropicAssertions.Sonnet46
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should return correct capabilities for claude-opus-5",
            AnthropicAssertions.Opus5
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should return current-generation capabilities for an unknown Claude model",
            AnthropicAssertions.UnknownClaude
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should recognize an unknown platform-prefixed Claude model",
            AnthropicAssertions.PrefixedUnknown
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should retain conservative capabilities for legacy Claude model %s",
            AnthropicAssertions.LegacyClaude
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should match a known model before the forward-compatible fallback",
            AnthropicAssertions.KnownBeforeFallback
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should recognize the Vertex model ID %s",
            AnthropicAssertions.VertexIds
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should return conservative capabilities for an unknown non-Claude model",
            AnthropicAssertions.NonClaude
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-message-lifecycle.test.ts::Anthropic message lifecycle::fails when a different message starts while the previous message is open",
            AnthropicAssertions.MessageLifecycle
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-message-lifecycle.test.ts::Anthropic message lifecycle::ignores a duplicate message_start for the already-open message",
            AnthropicAssertions.MessageLifecycle
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-prepare-tools.test.ts::prepareTools > strict mode for function tools::should include strict and structured-outputs beta when supportsStructuredOutput is true and strict is true",
            AnthropicAssertions.StrictAndProviderTools
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-prepare-tools.test.ts::prepareTools > provider-defined tools > computer_20251124::should correctly prepare computer_20251124 tool with enableZoom",
            AnthropicAssertions.StrictAndProviderTools
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-prepare-tools.test.ts::prepareTools > provider-defined tools::should reject advisor_20260301 maxTokens below 1024",
            AnthropicAssertions.StrictAndProviderTools
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-prepare-tools.test.ts::prepareTools::should handle tool choice \"auto\"",
            AnthropicAssertions.ToolChoiceAndCache
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-prepare-tools.test.ts::prepareTools::should handle tool choice \"required\"",
            AnthropicAssertions.ToolChoiceAndCache
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-prepare-tools.test.ts::prepareTools::should handle tool choice \"tool\"",
            AnthropicAssertions.ToolChoiceAndCache
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-prepare-tools.test.ts::prepareTools::should set cache control",
            AnthropicAssertions.ToolChoiceAndCache
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-provider.test.ts::createAnthropic > baseURL configuration::uses the default Anthropic base URL when not provided",
            AnthropicAssertions.DefaultBaseUrl
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-provider.test.ts::createAnthropic > baseURL configuration::uses ANTHROPIC_BASE_URL when set",
            AnthropicAssertions.EnvBaseUrl
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-provider.test.ts::createAnthropic > baseURL configuration::normalizes a bare Anthropic API URL from ANTHROPIC_BASE_URL",
            AnthropicAssertions.NormalizeEnvOfficial
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-provider.test.ts::createAnthropic > baseURL configuration::normalizes a bare Anthropic API URL from the baseURL option",
            AnthropicAssertions.NormalizeOptionOfficial
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-provider.test.ts::createAnthropic > baseURL configuration::prefers the baseURL option over ANTHROPIC_BASE_URL",
            AnthropicAssertions.OptionBeatsEnv
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-provider.test.ts::createAnthropic > baseURL configuration::rejects an empty baseURL option during provider creation",
            AnthropicAssertions.EmptyBaseUrl
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - authentication > authToken option::preserves static bearer authentication without enabling OAuth betas",
            AnthropicAssertions.AuthToken
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - authentication > authToken option::accepts a %s token supplier without an API key",
            AnthropicAssertions.AuthTokenSupplier
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - authentication > authToken option::accepts a token promise",
            AnthropicAssertions.AuthTokenPromise
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - authentication > authToken option::gets a fresh token for each generation with the same model",
            AnthropicAssertions.AuthTokenFreshPerGeneration
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - authentication > authToken option::gets a fresh token for each stream with the same model",
            AnthropicAssertions.AuthTokenFreshPerStream
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - authentication > authToken option::propagates token supplier errors without sending an API request",
            AnthropicAssertions.AuthTokenSupplierErrors
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - authentication > authToken option::merges the OAuth beta with provider, request, and feature betas",
            AnthropicAssertions.AuthTokenMergesOAuthBeta
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - authentication > authToken option::prefers the auth token over an API key from the environment",
            AnthropicAssertions.AuthTokenBeatsEnvApiKey
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - authentication > apiKey and authToken conflict::throws error when both apiKey and authToken options are provided",
            AnthropicAssertions.AuthConflict
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - custom provider name::should use custom provider name when specified",
            AnthropicAssertions.CustomName
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - custom provider name::should default to anthropic.messages when name not specified",
            AnthropicAssertions.DefaultName
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - supportedUrls::should support image/* URLs",
            AnthropicAssertions.SupportedImage
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-provider.test.ts::anthropic provider - supportedUrls::should support application/pdf URLs",
            AnthropicAssertions.SupportedPdf
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-unknown-model-max-output-tokens.test.ts::unknown model max output tokens::should warn when using the default max output token limit",
            AnthropicAssertions.UnknownMaxDefault
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-unknown-model-max-output-tokens.test.ts::unknown model max output tokens::should not warn when max output tokens are provided",
            AnthropicAssertions.UnknownMaxExplicit
        );
        AnthropicCases.Add(
            "packages/anthropic/src/anthropic-unknown-model-max-output-tokens.test.ts::unknown model max output tokens::should use the current-generation default and warn for an unknown Claude model",
            AnthropicAssertions.UnknownClaudeDefault
        );
        AnthropicCases.Add(
            "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage::should use usage as raw when rawUsage is not provided",
            AnthropicAssertions.UsageRawIsUsage
        );
        AnthropicCases.Add(
            "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage::should use rawUsage as raw when provided",
            AnthropicAssertions.UsageRawProvided
        );
        AnthropicCases.Add(
            "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage::should compute token totals correctly with cache tokens",
            AnthropicAssertions.UsageCacheTotals
        );
        AnthropicCases.Add(
            "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage::should handle null cache tokens",
            AnthropicAssertions.UsageNullCache
        );
        AnthropicCases.Add(
            "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage > compaction usage with iterations::should sum across all iterations when iterations array is present",
            AnthropicAssertions.UsageIterationsSum
        );
        AnthropicCases.Add(
            "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage > compaction usage with iterations::should handle single iteration (message only, no compaction triggered)",
            AnthropicAssertions.UsageSingleIteration
        );
        AnthropicCases.Add(
            "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage > compaction usage with iterations::should handle multiple compaction iterations (long-running task)",
            AnthropicAssertions.UsageManyIterations
        );
        AnthropicCases.Add(
            "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage > compaction usage with iterations::should combine iterations with cache tokens",
            AnthropicAssertions.UsageIterationsAndCache
        );
        AnthropicCases.Add(
            "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage > compaction usage with iterations::should use rawUsage as raw even when iterations are present",
            AnthropicAssertions.UsageRawWithIterations
        );
        AnthropicCases.Add(
            "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage > edge cases::should use top-level values when iterations is null",
            static () =>
                AnthropicAssertions.UsageTopLevel(
                    "{\"input_tokens\":100,\"output_tokens\":50,\"iterations\":null}"
                )
        );
        AnthropicCases.Add(
            "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage > edge cases::should use top-level values when iterations is undefined",
            static () =>
                AnthropicAssertions.UsageTopLevel("{\"input_tokens\":100,\"output_tokens\":50}")
        );
        AnthropicCases.Add(
            "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage > edge cases::should use top-level values when iterations array is empty",
            static () =>
                AnthropicAssertions.UsageTopLevel(
                    "{\"input_tokens\":100,\"output_tokens\":50,\"iterations\":[]}"
                )
        );
        AnthropicCases.Add(
            "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage > edge cases::should handle zero tokens in iterations",
            AnthropicAssertions.UsageZeroIterations
        );
        AnthropicCases.Add(
            "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage > real-world scenarios from documentation::should match documentation example exactly",
            AnthropicAssertions.UsageDocumentation
        );
        AnthropicCases.Add(
            "packages/anthropic/src/convert-anthropic-usage.test.ts::convertAnthropicUsage > real-world scenarios from documentation::should handle re-applying previous compaction block (no new compaction)",
            AnthropicAssertions.UsageReapplied
        );
        AnthropicCases.Add(
            "packages/anthropic/src/convert-to-anthropic-prompt.test.ts::user messages::should add image parts for URL images",
            AnthropicAssertions.PromptUrlImage
        );
        AnthropicCases.Add(
            "packages/anthropic/src/convert-to-anthropic-prompt.test.ts::tool messages::should combine user and tool messages",
            AnthropicAssertions.PromptMore
        );
        AnthropicCases.Add(
            "packages/anthropic/src/convert-to-anthropic-prompt.test.ts::assistant messages::should omit empty compaction blocks",
            AnthropicAssertions.PromptMore
        );
        AnthropicCases.Add(
            "packages/anthropic/src/convert-to-anthropic-prompt.test.ts::assistant messages::should preserve non-empty compaction blocks",
            AnthropicAssertions.PromptMore
        );
        AnthropicCases.Add(
            "packages/anthropic/src/convert-to-anthropic-prompt.test.ts::assistant messages::should remove trailing whitespace from last assistant message when there is no further user message",
            AnthropicAssertions.PromptSystemAndTrim
        );
        AnthropicCases.Add(
            "packages/anthropic/src/sanitize-json-schema.test.ts::sanitizeJsonSchema::strips unsupported number constraints and adds readable descriptions",
            AnthropicAssertions.SchemaNumbers
        );
        AnthropicCases.Add(
            "packages/anthropic/src/sanitize-json-schema.test.ts::sanitizeJsonSchema::strips unsupported string constraints and unsupported formats",
            AnthropicAssertions.SchemaStrings
        );
        AnthropicCases.Add(
            "packages/anthropic/src/sanitize-json-schema.test.ts::sanitizeJsonSchema::recursively sanitizes arrays, definitions, and composition schemas",
            AnthropicAssertions.SchemaRecursive
        );
        AnthropicCases.Add(
            "packages/anthropic/src/sanitize-json-schema.test.ts::sanitizeJsonSchema::converts oneOf to anyOf",
            AnthropicAssertions.SchemaOneOf
        );
        AnthropicCases.Add(
            "packages/anthropic/src/sanitize-json-schema.test.ts::sanitizeJsonSchema::does not mutate the input schema",
            AnthropicAssertions.SchemaDoesNotMutate
        );
        AnthropicCases.Add(
            "packages/anthropic/src/skills/anthropic-skills.test.ts::AnthropicSkills > uploadSkill::should preserve skill $skillId and version $version as URL path segments",
            AnthropicAssertions.SkillSegments
        );
        AnthropicCases.Add(
            "packages/anthropic/src/skills/anthropic-skills.test.ts::AnthropicSkills > uploadSkill::should send files as multipart form data",
            static () => AnthropicAssertions.SkillMultipart(false).GetAwaiter().GetResult()
        );
        AnthropicCases.Add(
            "packages/anthropic/src/skills/anthropic-skills.test.ts::AnthropicSkills > uploadSkill::should include anthropic-beta header",
            static () => AnthropicAssertions.SkillMultipart(false).GetAwaiter().GetResult()
        );
        AnthropicCases.Add(
            "packages/anthropic/src/skills/anthropic-skills.test.ts::AnthropicSkills > uploadSkill::should map response to providerReference",
            AnthropicAssertions.SkillReference
        );
        AnthropicCases.Add(
            "packages/anthropic/src/skills/anthropic-skills.test.ts::AnthropicSkills > uploadSkill::should send display_title in form data when displayTitle is provided",
            static () => AnthropicAssertions.SkillMultipart(true).GetAwaiter().GetResult()
        );
        AnthropicCases.Add(
            "packages/anthropic/src/skills/anthropic-skills.test.ts::AnthropicSkills > uploadSkill::should not send display_title when displayTitle is not provided",
            static () => AnthropicAssertions.SkillMultipart(false).GetAwaiter().GetResult()
        );
        AnthropicCases.Add(
            "packages/anthropic/src/skills/anthropic-skills.test.ts::AnthropicSkills > uploadSkill::should return no warnings",
            AnthropicAssertions.SkillReference
        );
        AnthropicCases.Add(
            "packages/anthropic/src/tool/bash_20241022.test.ts::bash_20241022 tool::passes abort signal to sandbox command execution",
            static () => AnthropicAssertions.BashAbort("ls").GetAwaiter().GetResult()
        );
        AnthropicCases.Add(
            "packages/anthropic/src/tool/bash_20250124.test.ts::bash_20250124 tool::passes abort signal to sandbox command execution",
            static () => AnthropicAssertions.BashAbort("ls").GetAwaiter().GetResult()
        );
    }
}
