---
title: "IErrorMarkers"
description: "Reads error markers used to recognize AI SDK errors across assembly copies. Mirrors Symbol.for markers in the TypeScript SDK."
editUrl: false
prev: false
next: false
sidebar:
  label: "IErrorMarkers"
  hidden: true
---

<a id="Vercel_AI_Util_IErrorMarkers"></a>

Namespace: [Vercel.AI.Util](/api/Vercel.AI.Util/)


```csharp
public interface IErrorMarkers
```


Reads error markers used to recognize AI SDK errors across assembly copies.
Mirrors `Symbol.for` markers in the TypeScript SDK.

**Derived:** [NoObjectGeneratedException](/api/Vercel.AI.GenerateObject/NoObjectGeneratedException/), [DecisionUnsupportedQuestionTypeException](/api/Vercel.AI.Operations/DecisionUnsupportedQuestionTypeException/), [EvaluationUnsupportedQuestionTypeException](/api/Vercel.AI.Operations/EvaluationUnsupportedQuestionTypeException/), [NoSuchProviderReferenceError](/api/Vercel.AI.ProviderUtils/NoSuchProviderReferenceError/), [SerializationError](/api/Vercel.AI.ProviderUtils/SerializationError/), [AiSdkError](/api/Vercel.AI.Util/AiSdkError/), [DecisionRefusalError](/api/Vercel.AI.Util/DecisionRefusalError/), [DecisionUnsupportedQuestionTypeError](/api/Vercel.AI.Util/DecisionUnsupportedQuestionTypeError/), [DownloadError](/api/Vercel.AI.Util/DownloadError/), [EmptyResponseBodyError](/api/Vercel.AI.Util/EmptyResponseBodyError/), [ErrorMarkerBag](/api/Vercel.AI.Util/ErrorMarkerBag/), [EvaluationUnsupportedQuestionTypeError](/api/Vercel.AI.Util/EvaluationUnsupportedQuestionTypeError/), [ExtractionRefusalError](/api/Vercel.AI.Util/ExtractionRefusalError/), [ExtractionUnsupportedFieldTypeError](/api/Vercel.AI.Util/ExtractionUnsupportedFieldTypeError/), [InvalidArgumentError](/api/Vercel.AI.Util/InvalidArgumentError/), [InvalidMessageRoleError](/api/Vercel.AI.Util/InvalidMessageRoleError/), [InvalidStreamPartError](/api/Vercel.AI.Util/InvalidStreamPartError/), [InvalidToolApprovalSignatureError](/api/Vercel.AI.Util/InvalidToolApprovalSignatureError/), [InvalidToolInputError](/api/Vercel.AI.Util/InvalidToolInputError/), [LoadAPIKeyError](/api/Vercel.AI.Util/LoadAPIKeyError/), [LoadSettingError](/api/Vercel.AI.Util/LoadSettingError/), [MissingToolResultsError](/api/Vercel.AI.Util/MissingToolResultsError/), [NoContentGeneratedError](/api/Vercel.AI.Util/NoContentGeneratedError/), [NoSuchModelError](/api/Vercel.AI.Util/NoSuchModelError/), [NoSuchProviderError](/api/Vercel.AI.Util/NoSuchProviderError/), [NoSuchToolError](/api/Vercel.AI.Util/NoSuchToolError/), [RetryError](/api/Vercel.AI.Util/RetryError/), [StreamProviderError](/api/Vercel.AI.Util/StreamProviderError/), [ToolCallRepairError](/api/Vercel.AI.Util/ToolCallRepairError/), [UIMessageStreamError](/api/Vercel.AI.Util/UIMessageStreamError/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/AiSdkError.cs#L11)
