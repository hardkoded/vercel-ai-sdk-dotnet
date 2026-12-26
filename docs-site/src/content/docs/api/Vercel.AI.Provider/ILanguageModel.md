---
title: "ILanguageModel"
description: "Language model specification V4. doGenerate is DoGenerateAsync(LanguageModelCallOptions, CancellationToken) and doStream is DoStreamAsync(LanguageModelCallOp..."
editUrl: false
prev: false
next: false
sidebar:
  label: "ILanguageModel"
  hidden: true
---

<a id="Vercel_AI_Provider_ILanguageModel"></a>

Namespace: [Vercel.AI.Provider](/api/Vercel.AI.Provider/)


```csharp
public interface ILanguageModel
```


Language model specification V4. `doGenerate` is [DoGenerateAsync(LanguageModelCallOptions, CancellationToken)](#Vercel_AI_Provider_ILanguageModel_DoGenerateAsync_Vercel_AI_Provider_LanguageModelCallOptions_System_Threading_CancellationToken_) and
`doStream` is [DoStreamAsync(LanguageModelCallOptions, CancellationToken)](#Vercel_AI_Provider_ILanguageModel_DoStreamAsync_Vercel_AI_Provider_LanguageModelCallOptions_System_Threading_CancellationToken_).

**Derived:** [AlibabaChatLanguageModel](/api/Vercel.AI.Alibaba/AlibabaChatLanguageModel/), [AmazonBedrockAnthropicLanguageModel](/api/Vercel.AI.AmazonBedrock/AmazonBedrockAnthropicLanguageModel/), [AmazonBedrockLanguageModel](/api/Vercel.AI.AmazonBedrock/AmazonBedrockLanguageModel/), [BedrockMantleLanguageModel](/api/Vercel.AI.AmazonBedrock/BedrockMantleLanguageModel/), [AnthropicLanguageModel](/api/Vercel.AI.Anthropic/AnthropicLanguageModel/), [CohereLanguageModel](/api/Vercel.AI.Cohere/CohereLanguageModel/), [DeepSeekChatLanguageModel](/api/Vercel.AI.DeepSeek/DeepSeekChatLanguageModel/), [DeepSeekResponsesLanguageModel](/api/Vercel.AI.DeepSeek/DeepSeekResponsesLanguageModel/), [GatewayLanguageModel](/api/Vercel.AI.Gateway/GatewayLanguageModel/), [GoogleInteractionsModel](/api/Vercel.AI.Google/GoogleInteractionsModel/), [GoogleLanguageModel](/api/Vercel.AI.Google/GoogleLanguageModel/), [GroqChatLanguageModel](/api/Vercel.AI.Groq/GroqChatLanguageModel/), [HuggingFaceResponsesLanguageModel](/api/Vercel.AI.HuggingFace/HuggingFaceResponsesLanguageModel/), [MetaResponsesLanguageModel](/api/Vercel.AI.Meta/MetaResponsesLanguageModel/), [MiniMaxChatLanguageModel](/api/Vercel.AI.MiniMax/MiniMaxChatLanguageModel/), [MistralChatLanguageModel](/api/Vercel.AI.Mistral/MistralChatLanguageModel/), [MistralConversationLanguageModel](/api/Vercel.AI.Mistral/MistralConversationLanguageModel/), [OpenAIChatLanguageModel](/api/Vercel.AI.OpenAI/OpenAIChatLanguageModel/), [OpenAICompletionLanguageModel](/api/Vercel.AI.OpenAI/OpenAICompletionLanguageModel/), [OpenAIResponsesLanguageModel](/api/Vercel.AI.OpenAI/OpenAIResponsesLanguageModel/), [OpenAICompatibleCompletionLanguageModel](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleCompletionLanguageModel/), [OpenAICompatibleLanguageModel](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleLanguageModel/), [OpenResponsesLanguageModel](/api/Vercel.AI.OpenResponses/OpenResponsesLanguageModel/), [PerplexityLanguageModel](/api/Vercel.AI.Perplexity/PerplexityLanguageModel/), [ProdiaLanguageModel](/api/Vercel.AI.Prodia/ProdiaLanguageModel/), [QuiverAILanguageModel](/api/Vercel.AI.QuiverAI/QuiverAILanguageModel/), [SubquadraticChatLanguageModel](/api/Vercel.AI.Subquadratic/SubquadraticChatLanguageModel/), [TencentChatLanguageModel](/api/Vercel.AI.Tencent/TencentChatLanguageModel/), [TestLanguageModel](/api/Vercel.AI.Testing/TestLanguageModel/), [XaiResponsesLanguageModel](/api/Vercel.AI.Xai/XaiResponsesLanguageModel/), [ZaiChatLanguageModel](/api/Vercel.AI.Zai/ZaiChatLanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L4001)
