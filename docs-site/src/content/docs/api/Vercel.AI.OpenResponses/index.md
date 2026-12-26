---
title: "Vercel.AI.OpenResponses"
description: "Public types in the `Vercel.AI.OpenResponses` namespace."
editUrl: false
sidebar:
  label: "Vercel.AI.OpenResponses"
---

[API reference](/api/)

Public types in the `Vercel.AI.OpenResponses` namespace.

## Classes

| Type | Summary |
| --- | --- |
| [OpenResponsesCustomToolFormat](/api/Vercel.AI.OpenResponses/OpenResponsesCustomToolFormat/) | The raw text format of a custom tool. Maps to the format member of OpenResponsesCustomToolOptions. |
| [OpenResponsesCustomToolOptions](/api/Vercel.AI.OpenResponses/OpenResponsesCustomToolOptions/) | Options of CustomTool(OpenResponsesCustomToolOptions). Maps to OpenResponsesCustomToolOptions. |
| [OpenResponsesDecodeEventContext](/api/Vercel.AI.OpenResponses/OpenResponsesDecodeEventContext/) | Input of DecodeEvent. |
| [OpenResponsesDecodeItemContext](/api/Vercel.AI.OpenResponses/OpenResponsesDecodeItemContext/) | Input of DecodeItem. |
| [OpenResponsesEncodeInputItemContext](/api/Vercel.AI.OpenResponses/OpenResponsesEncodeInputItemContext/) | Input of EncodeInputItem. |
| [OpenResponsesErrorMetadata](/api/Vercel.AI.OpenResponses/OpenResponsesErrorMetadata/) | Status and retry metadata read from an endpoint-specific response error. |
| [OpenResponsesExtension](/api/Vercel.AI.OpenResponses/OpenResponsesExtension/) | One Open Responses extension. Tool, item, and event capabilities are registered independently. |
| [OpenResponsesExtensionRegistry](/api/Vercel.AI.OpenResponses/OpenResponsesExtensionRegistry/) | Indexes extensions by id and by wire type. |
| [OpenResponsesExtensions](/api/Vercel.AI.OpenResponses/OpenResponsesExtensions/) | Builds an OpenResponsesExtensionRegistry. |
| [OpenResponsesLanguageModel](/api/Vercel.AI.OpenResponses/OpenResponsesLanguageModel/) | Posts to /responses. |
| [OpenResponsesLanguageModelOptions](/api/Vercel.AI.OpenResponses/OpenResponsesLanguageModelOptions/) | Open Responses options. Assign it to ProviderOptions as it is. Maps to OpenResponsesLanguageModelOptions of open-responses-language-model-options.ts. The options are sent under the name of the provider. |
| [OpenResponsesOptions](/api/Vercel.AI.OpenResponses/OpenResponsesOptions/) | Open Responses settings. The default origin is the AI Gateway Open Responses route. |
| [OpenResponsesProvider](/api/Vercel.AI.OpenResponses/OpenResponsesProvider/) | Open Responses provider. |
| [OpenResponsesProviderMetadata](/api/Vercel.AI.OpenResponses/OpenResponsesProviderMetadata/) | The provider's entry of the metadata of a result. Maps to OpenResponsesProviderMetadata. |
| [OpenResponsesReasoningProviderMetadata](/api/Vercel.AI.OpenResponses/OpenResponsesReasoningProviderMetadata/) | The provider's entry of the metadata of a reasoning part. Maps to OpenResponsesReasoningProviderMetadata. |
| [OpenResponsesReasoningText](/api/Vercel.AI.OpenResponses/OpenResponsesReasoningText/) | A part of a reasoning summary or of reasoning content. |
| [OpenResponsesServiceCollectionExtensions](/api/Vercel.AI.OpenResponses/OpenResponsesServiceCollectionExtensions/) | Registers Open Responses. |
| [OpenResponsesStreamOptions](/api/Vercel.AI.OpenResponses/OpenResponsesStreamOptions/) | Options that control streamed response behavior. Maps to streamOptions. |
| [OpenResponsesTextProviderMetadata](/api/Vercel.AI.OpenResponses/OpenResponsesTextProviderMetadata/) | The provider's entry of the metadata of a text part. Maps to OpenResponsesTextProviderMetadata. |
| [OpenResponsesToolCallProviderMetadata](/api/Vercel.AI.OpenResponses/OpenResponsesToolCallProviderMetadata/) | The provider's entry of the metadata of a tool call. Maps to OpenResponsesToolCallProviderMetadata. |
| [OpenResponsesToolContext](/api/Vercel.AI.OpenResponses/OpenResponsesToolContext/) | Input of EncodeTool and EncodeToolChoice. |
| [OpenResponsesTools](/api/Vercel.AI.OpenResponses/OpenResponsesTools/) | The provider tools of an Open Responses provider. Maps to createOpenResponsesTools. |
| [OpenResponsesTransformRequestBodyContext](/api/Vercel.AI.OpenResponses/OpenResponsesTransformRequestBodyContext/) | Input of OpenResponsesTransformRequestBody besides the body. |
| [OpenResponsesUrlCitationAnnotation](/api/Vercel.AI.OpenResponses/OpenResponsesUrlCitationAnnotation/) | A url_citation annotation of an output text. Maps to Annotation. |

## Enums

| Type | Summary |
| --- | --- |
| [OpenResponsesInclude](/api/Vercel.AI.OpenResponses/OpenResponsesInclude/) | Extra output to include in the response. Maps to the values of include. |
| [OpenResponsesItemMode](/api/Vercel.AI.OpenResponses/OpenResponsesItemMode/) | Whether an item is decoded from a generate response or from a stream. |
| [OpenResponsesReasoningSummary](/api/Vercel.AI.OpenResponses/OpenResponsesReasoningSummary/) | Reasoning summary output of the model. |
| [OpenResponsesServiceTier](/api/Vercel.AI.OpenResponses/OpenResponsesServiceTier/) | Service tier of a request. |
| [OpenResponsesSystemMessageMode](/api/Vercel.AI.OpenResponses/OpenResponsesSystemMessageMode/) | How system messages from the prompt are sent. Maps to systemMessageMode. |
| [OpenResponsesTextVerbosity](/api/Vercel.AI.OpenResponses/OpenResponsesTextVerbosity/) | Verbosity of the generated text. |
| [OpenResponsesTruncation](/api/Vercel.AI.OpenResponses/OpenResponsesTruncation/) | How input is truncated when it exceeds the context window. |

## Delegates

| Type | Summary |
| --- | --- |
| [OpenResponsesTransformRequestBody](/api/Vercel.AI.OpenResponses/OpenResponsesTransformRequestBody/) | Changes the request body before it is sent, for example to add vendor-specific fields. Maps to OpenResponsesTransformRequestBody of open-responses-config.ts. Return null to keep the body as it was. |
