---
title: "Vercel.AI.AmazonBedrock"
description: "Amazon Bedrock provider."
editUrl: false
sidebar:
  label: "Vercel.AI.AmazonBedrock"
---

[API reference](/api/)

Amazon Bedrock provider.

## Classes

| Type | Summary |
| --- | --- |
| [AmazonBedrockAnthropicFetch](/api/Vercel.AI.AmazonBedrock/AmazonBedrockAnthropicFetch/) | Wraps a handler so the Anthropic Messages model can read Bedrock responses. Failed responses become Anthropic error bodies, and application/vnd.amazon.eventstream bodies become server-sent events. Maps to createAmazonBedrockAnthropicFetch. |
| [AmazonBedrockAnthropicLanguageModel](/api/Vercel.AI.AmazonBedrock/AmazonBedrockAnthropicLanguageModel/) | Anthropic language model invoked through Bedrock. Delegates to AnthropicLanguageModel. |
| [AmazonBedrockAnthropicOptions](/api/Vercel.AI.AmazonBedrock/AmazonBedrockAnthropicOptions/) | Settings for Anthropic Messages on Amazon Bedrock InvokeModel. |
| [AmazonBedrockAnthropicProvider](/api/Vercel.AI.AmazonBedrock/AmazonBedrockAnthropicProvider/) | Anthropic Messages provider hosted on Amazon Bedrock. |
| [AmazonBedrockAnthropicRequests](/api/Vercel.AI.AmazonBedrock/AmazonBedrockAnthropicRequests/) | Builds InvokeModel URLs and the Bedrock Anthropic request body. |
| [AmazonBedrockApiKeyFetch](/api/Vercel.AI.AmazonBedrock/AmazonBedrockApiKeyFetch/) | API-key fetch wrapper. The transport is read when the call is sent, not when the wrapper is created. |
| [AmazonBedrockApiTypes](/api/Vercel.AI.AmazonBedrock/AmazonBedrockApiTypes/) | Port of amazon-bedrock-api-types.ts. |
| [AmazonBedrockChatModelSettings](/api/Vercel.AI.AmazonBedrock/AmazonBedrockChatModelSettings/) | Settings for AmazonBedrockLanguageModel. Maps to AmazonBedrockChatModelSettings. |
| [AmazonBedrockCitationsOptions](/api/Vercel.AI.AmazonBedrock/AmazonBedrockCitationsOptions/) | Citation settings of a document. Maps to citations. |
| [AmazonBedrockCredentials](/api/Vercel.AI.AmazonBedrock/AmazonBedrockCredentials/) | AWS credentials used to sign Amazon Bedrock requests. |
| [AmazonBedrockEmbeddingModel](/api/Vercel.AI.AmazonBedrock/AmazonBedrockEmbeddingModel/) | Amazon Bedrock InvokeModel embedding model for Titan, Cohere, and Nova. |
| [AmazonBedrockEmbeddingModelOptions](/api/Vercel.AI.AmazonBedrock/AmazonBedrockEmbeddingModelOptions/) | Amazon Bedrock embedding options. Assign it to ProviderOptions as it is. Maps to AmazonBedrockEmbeddingModelOptions. |
| [AmazonBedrockEmbeddingModelSettings](/api/Vercel.AI.AmazonBedrock/AmazonBedrockEmbeddingModelSettings/) | Settings for AmazonBedrockEmbeddingModel. |
| [AmazonBedrockEndpoints](/api/Vercel.AI.AmazonBedrock/AmazonBedrockEndpoints/) | Builds Bedrock service hosts. Partition prefixes select the DNS suffix. |
| [AmazonBedrockErrors](/api/Vercel.AI.AmazonBedrock/AmazonBedrockErrors/) | Maps a Bedrock JSON error body onto the SDK exception hierarchy. |
| [AmazonBedrockFetch](/api/Vercel.AI.AmazonBedrock/AmazonBedrockFetch/) | Amazon Bedrock fetch behavior. GET requests and POST requests without a body skip signing. POST bodies are signed with SigV4. Caller headers are signed, except values with non-ASCII characters. |
| [AmazonBedrockFilePartProviderOptions](/api/Vercel.AI.AmazonBedrock/AmazonBedrockFilePartProviderOptions/) | Options of a file part. Assign it to ProviderOptions of a file part as it is. Maps to AmazonBedrockFilePartProviderOptions. |
| [AmazonBedrockImageModel](/api/Vercel.AI.AmazonBedrock/AmazonBedrockImageModel/) | Amazon Bedrock InvokeModel image model, such as Nova Canvas. Maps to AmazonBedrockImageModel. |
| [AmazonBedrockImageModelOptions](/api/Vercel.AI.AmazonBedrock/AmazonBedrockImageModelOptions/) | The amazonBedrock provider options of an image call. Assign it to ProviderOptions as it is. Maps to amazonBedrockImageModelOptionsSchema. |
| [AmazonBedrockImagePartProviderOptions](/api/Vercel.AI.AmazonBedrock/AmazonBedrockImagePartProviderOptions/) | Options of an image part. Assign it to ProviderOptions of an image file part as it is. Maps to AmazonBedrockImagePartProviderOptions. |
| [AmazonBedrockLanguageModel](/api/Vercel.AI.AmazonBedrock/AmazonBedrockLanguageModel/) | Bedrock Converse language model. |
| [AmazonBedrockLanguageModelChatOptions](/api/Vercel.AI.AmazonBedrock/AmazonBedrockLanguageModelChatOptions/) | Amazon Bedrock language model options. Assign it to ProviderOptions as it is. Maps to AmazonBedrockLanguageModelChatOptions. |
| [AmazonBedrockMessages](/api/Vercel.AI.AmazonBedrock/AmazonBedrockMessages/) | Converts V4 prompt messages into Converse system and messages arrays. |
| [AmazonBedrockModelIds](/api/Vercel.AI.AmazonBedrock/AmazonBedrockModelIds/) | Known Amazon Bedrock model IDs, derived from the matrices used to build the catalog. Maps to AmazonBedrockModelIds. |
| [AmazonBedrockOptions](/api/Vercel.AI.AmazonBedrock/AmazonBedrockOptions/) | Amazon Bedrock settings. |
| [AmazonBedrockPreparedCall](/api/Vercel.AI.AmazonBedrock/AmazonBedrockPreparedCall/) | A request after the Bedrock fetch wrapper has applied user-agent and authentication. |
| [AmazonBedrockProvider](/api/Vercel.AI.AmazonBedrock/AmazonBedrockProvider/) | Amazon Bedrock Converse provider. |
| [AmazonBedrockReasoningConfig](/api/Vercel.AI.AmazonBedrock/AmazonBedrockReasoningConfig/) | Reasoning settings. Maps to reasoningConfig. |
| [AmazonBedrockRerankingModel](/api/Vercel.AI.AmazonBedrock/AmazonBedrockRerankingModel/) | Amazon Bedrock Agent Runtime rerank model. |
| [AmazonBedrockRerankingModelOptions](/api/Vercel.AI.AmazonBedrock/AmazonBedrockRerankingModelOptions/) | Amazon Bedrock reranking options. Assign it to ProviderOptions as it is. Maps to AmazonBedrockRerankingModelOptions. |
| [AmazonBedrockServiceCollectionExtensions](/api/Vercel.AI.AmazonBedrock/AmazonBedrockServiceCollectionExtensions/) | Registers Bedrock. |
| [AmazonBedrockSigV4Fetch](/api/Vercel.AI.AmazonBedrock/AmazonBedrockSigV4Fetch/) | SigV4 fetch wrapper. The credentials are read when each call is sent. |
| [AmazonBedrockTextPartProviderOptions](/api/Vercel.AI.AmazonBedrock/AmazonBedrockTextPartProviderOptions/) | Options of a text part. Assign it to ProviderOptions of a text part as it is. Maps to AmazonBedrockTextPartProviderOptions. |
| [AmazonBedrockToolIds](/api/Vercel.AI.AmazonBedrock/AmazonBedrockToolIds/) | Mistral tool-call ids on Bedrock must be exactly nine alphanumeric characters. |
| [AmazonBedrockTools](/api/Vercel.AI.AmazonBedrock/AmazonBedrockTools/) | Builds a Converse toolConfig from V4 function tools. |
| [AmazonBedrockUsage](/api/Vercel.AI.AmazonBedrock/AmazonBedrockUsage/) | Converts a Converse usage object. Bedrock inputTokens excludes cache tokens; the V4 input total adds cache read and cache write. |
| [AwsSigV4](/api/Vercel.AI.AmazonBedrock/AwsSigV4/) | Signs an HTTP request with AWS Signature Version 4. |
| [BedrockMantleLanguageModel](/api/Vercel.AI.AmazonBedrock/BedrockMantleLanguageModel/) | Mantle language model. Delegates to the OpenAI Chat Completions or Responses model, with the request signed for bedrock-mantle. |
| [BedrockMantleOptions](/api/Vercel.AI.AmazonBedrock/BedrockMantleOptions/) | Settings for the OpenAI-compatible Bedrock Mantle endpoint. |
| [BedrockMantleProvider](/api/Vercel.AI.AmazonBedrock/BedrockMantleProvider/) | Bedrock Mantle provider. Chat calls use /chat/completions and are signed for bedrock-mantle. |
| [BedrockMantleRoutes](/api/Vercel.AI.AmazonBedrock/BedrockMantleRoutes/) | Mantle URL rules. Some model ids are served under /openai/v1. |
| [InjectFetchHeaders](/api/Vercel.AI.AmazonBedrock/InjectFetchHeaders/) | Injects custom headers and the ai-sdk-amazon-bedrock user agent into a fetch request. Maps to injectFetchHeaders in inject-fetch-headers.ts. |

## Enums

| Type | Summary |
| --- | --- |
| [AmazonBedrockChatModelFamily](/api/Vercel.AI.AmazonBedrock/AmazonBedrockChatModelFamily/) | Amazon Bedrock chat model family. Maps to the modelFamily chat model setting. |
| [AmazonBedrockEmbeddingInputType](/api/Vercel.AI.AmazonBedrock/AmazonBedrockEmbeddingInputType/) | Input type of a Cohere embedding. Maps to the inputType enum. |
| [AmazonBedrockEmbeddingModelFamily](/api/Vercel.AI.AmazonBedrock/AmazonBedrockEmbeddingModelFamily/) | Amazon Bedrock embedding model family. It selects the request format and the batch size. |
| [AmazonBedrockEmbeddingPurpose](/api/Vercel.AI.AmazonBedrock/AmazonBedrockEmbeddingPurpose/) | Purpose of a Nova embedding. Maps to the embeddingPurpose enum. |
| [AmazonBedrockEmbeddingTruncate](/api/Vercel.AI.AmazonBedrock/AmazonBedrockEmbeddingTruncate/) | Truncation of an input that is too long. Maps to the truncate enum. |
| [AmazonBedrockGuardContentQualifier](/api/Vercel.AI.AmazonBedrock/AmazonBedrockGuardContentQualifier/) | How guardrails treat a text. Maps to the guardContentQualifiers enum. |
| [AmazonBedrockReasoningDisplay](/api/Vercel.AI.AmazonBedrock/AmazonBedrockReasoningDisplay/) | Whether reasoning is shown. Maps to the reasoningConfig.display enum. |
| [AmazonBedrockReasoningEffort](/api/Vercel.AI.AmazonBedrock/AmazonBedrockReasoningEffort/) | Reasoning effort. Maps to the reasoningConfig.maxReasoningEffort enum. |
| [AmazonBedrockReasoningType](/api/Vercel.AI.AmazonBedrock/AmazonBedrockReasoningType/) | Reasoning mode. Maps to the reasoningConfig.type enum. |
| [AmazonBedrockServiceTier](/api/Vercel.AI.AmazonBedrock/AmazonBedrockServiceTier/) | Service tier of a request. Maps to the serviceTier enum. |
| [AmazonBedrockStructuredOutputMode](/api/Vercel.AI.AmazonBedrock/AmazonBedrockStructuredOutputMode/) | How structured outputs are generated for Anthropic models. Maps to the structuredOutputMode enum. |
