---
title: "Vercel.AI.Provider"
description: "Language model, embedding, image, and other model contracts."
editUrl: false
sidebar:
  label: "Vercel.AI.Provider"
---

[API reference](/api/)

Language model, embedding, image, and other model contracts.

## Classes

| Type | Summary |
| --- | --- |
| [AiSdkException](/api/Vercel.AI.Provider/AiSdkException/) | Base exception for the community .NET port of the Vercel AI SDK. |
| [ApiConnectionException](/api/Vercel.AI.Provider/ApiConnectionException/) | The connection to the provider failed. |
| [ApiException](/api/Vercel.AI.Provider/ApiException/) | The provider returned a non-success HTTP status after retries. This is the port's single API-call error type: upstream's APICallError (the former Util.ApiException was unified into it in #2366, so catch (ApiException) and IsInstance(object) agree). |
| [ApiTimeoutException](/api/Vercel.AI.Provider/ApiTimeoutException/) | The provider call timed out. |
| [ApiUserAbortException](/api/Vercel.AI.Provider/ApiUserAbortException/) | The call was cancelled through a CancellationToken. It derives from OperationCanceledException, so catch (OperationCanceledException) handles every caller cancel. It is not an AiSdkException. |
| [AssistantContentPart](/api/Vercel.AI.Provider/AssistantContentPart/) | One part of an assistant message, kept in the order the model produced it. |
| [AssistantCustomPart](/api/Vercel.AI.Provider/AssistantCustomPart/) | A provider-specific part, identified by Kind. |
| [AssistantFilePart](/api/Vercel.AI.Provider/AssistantFilePart/) | A file in an assistant message. Maps to the assistant file part. |
| [AssistantModelMessage](/api/Vercel.AI.Provider/AssistantModelMessage/) | An assistant message. Subclass it to carry caller fields; they survive MarkSummaryMessage, which copies the message. |
| [AssistantReasoningFilePart](/api/Vercel.AI.Provider/AssistantReasoningFilePart/) | A file the model produced as part of its reasoning. Maps to the assistant reasoning-file part. |
| [AssistantReasoningPart](/api/Vercel.AI.Provider/AssistantReasoningPart/) | Reasoning in an assistant message. |
| [AssistantTextPart](/api/Vercel.AI.Provider/AssistantTextPart/) | Text in an assistant message. |
| [AssistantToolApprovalRequestPart](/api/Vercel.AI.Provider/AssistantToolApprovalRequestPart/) | A request to approve a tool call, kept in an assistant message. |
| [AssistantToolCallPart](/api/Vercel.AI.Provider/AssistantToolCallPart/) | A tool call in an assistant message. |
| [AssistantToolResultPart](/api/Vercel.AI.Provider/AssistantToolResultPart/) | A provider-executed tool result in an assistant message. |
| [AudioInput](/api/Vercel.AI.Provider/AudioInput/) | Audio sent to a transcription or translation model. |
| [AudioUsage](/api/Vercel.AI.Provider/AudioUsage/) | Numeric usage from a speech or transcription call. A count stays unset when the provider does not report that unit. |
| [AuthenticationException](/api/Vercel.AI.Provider/AuthenticationException/) | HTTP 401. |
| [BadRequestException](/api/Vercel.AI.Provider/BadRequestException/) | HTTP 400. |
| [BatchJob](/api/Vercel.AI.Provider/BatchJob/) | A submitted batch job. |
| [CallWarning](/api/Vercel.AI.Provider/CallWarning/) | A warning produced while calling a model. |
| [Citation](/api/Vercel.AI.Provider/Citation/) | A reference that supports generated text: the source it points at, plus the optional range of the text it supports and the cited passage. It is not a second copy of the retrieved sources. |
| [CustomContentPart](/api/Vercel.AI.Provider/CustomContentPart/) | A custom content part inside a tool result, used to carry provider-specific content. Maps to { type: 'custom', providerOptions } in the tool result content of LanguageModelV4Prompt. |
| [CustomStreamPart](/api/Vercel.AI.Provider/CustomStreamPart/) | A provider-specific part, identified by Kind. |
| [DocumentSourceStreamPart](/api/Vercel.AI.Provider/DocumentSourceStreamPart/) | A retrieved document, such as a file a search tool returned. |
| [EmbeddingCallOptions](/api/Vercel.AI.Provider/EmbeddingCallOptions/) | Per-call embedding settings. Maps to the options of doEmbed. |
| [EmbeddingResponseInfo](/api/Vercel.AI.Provider/EmbeddingResponseInfo/) | Raw HTTP response of an embedding call. Maps to response of doEmbed. |
| [EmbeddingResult](/api/Vercel.AI.Provider/EmbeddingResult/) | Embedding vector result. |
| [ErrorMessage](/api/Vercel.AI.Provider/ErrorMessage/) | Formats an unknown thrown value the way getErrorMessage does. |
| [ErrorStreamPart](/api/Vercel.AI.Provider/ErrorStreamPart/) | A stream error from the provider. |
| [EvaluationResult](/api/Vercel.AI.Provider/EvaluationResult/) | Deprecated name of RubricResult. |
| [FileContentPart](/api/Vercel.AI.Provider/FileContentPart/) | A file or image in a user message. |
| [FileDataContentPart](/api/Vercel.AI.Provider/FileDataContentPart/) | A deprecated file-data part inside a tool result. Use FileContentPart with inline data instead. Maps to { type: 'file-data', data, mediaType, filename?, providerOptions } in the tool result content. |
| [FileIdContentPart](/api/Vercel.AI.Provider/FileIdContentPart/) | A deprecated file-id part inside a tool result. Use FromProviderReference(string, IReadOnlyDictionary&lt;string, string&gt;, string, IReadOnlyDictionary&lt;string, JsonElement&gt;) instead. Maps to { type: 'file-id', fileId, providerOptions } in the tool result content, where fileId is a string or a map from provider name to file id. |
| [FileReferenceContentPart](/api/Vercel.AI.Provider/FileReferenceContentPart/) | A deprecated file-reference part inside a tool result. Use FromProviderReference(string, IReadOnlyDictionary&lt;string, string&gt;, string, IReadOnlyDictionary&lt;string, JsonElement&gt;) instead. Maps to { type: 'file-reference', providerReference, providerOptions } in the tool result content. |
| [FileStreamPart](/api/Vercel.AI.Provider/FileStreamPart/) | A file in a model stream. The data is inline bytes or a URL the SDK downloads before it emits the file. Maps to the file stream part. |
| [FileUrlContentPart](/api/Vercel.AI.Provider/FileUrlContentPart/) | A deprecated file-url part inside a tool result. Use FileContentPart with a URL instead. Maps to { type: 'file-url', url, mediaType?, providerOptions } in the tool result content. |
| [FinishReasons](/api/Vercel.AI.Provider/FinishReasons/) | Maps provider finish-reason strings onto FinishReason. |
| [FinishStreamPart](/api/Vercel.AI.Provider/FinishStreamPart/) | The stream finished. |
| [GeneratedContent](/api/Vercel.AI.Provider/GeneratedContent/) | Content the model generated. |
| [GeneratedCustom](/api/Vercel.AI.Provider/GeneratedCustom/) | A provider-specific content part, identified by Kind. It carries no data of its own; the provider keeps it in ProviderMetadata. |
| [GeneratedDocumentSource](/api/Vercel.AI.Provider/GeneratedDocumentSource/) | A document source, such as a retrieved file or a cited document. |
| [GeneratedFile](/api/Vercel.AI.Provider/GeneratedFile/) | A generated file. |
| [GeneratedImage](/api/Vercel.AI.Provider/GeneratedImage/) | One generated image. |
| [GeneratedReasoning](/api/Vercel.AI.Provider/GeneratedReasoning/) | Reasoning text kept separate from the answer. |
| [GeneratedReasoningFile](/api/Vercel.AI.Provider/GeneratedReasoningFile/) | A file the model produced as part of its reasoning. Maps to the reasoning-file content part. |
| [GeneratedSource](/api/Vercel.AI.Provider/GeneratedSource/) | A URL source cited by the model. |
| [GeneratedText](/api/Vercel.AI.Provider/GeneratedText/) | Generated text. |
| [GeneratedToolApprovalRequest](/api/Vercel.AI.Provider/GeneratedToolApprovalRequest/) | A request to approve a tool call, such as one a provider-executed MCP tool needs. A model returns it with ToolCallId only; the generation loop fills in ToolCall. |
| [GeneratedToolApprovalResponse](/api/Vercel.AI.Provider/GeneratedToolApprovalResponse/) | The answer to a tool approval request that the generation loop produced itself, such as an automatic approval or denial. Maps to the tool-approval-response output part. |
| [GeneratedToolCall](/api/Vercel.AI.Provider/GeneratedToolCall/) | A function tool call. |
| [GeneratedToolResult](/api/Vercel.AI.Provider/GeneratedToolResult/) | A tool result: one the provider produced itself, such as a web or file search, or one the generation loop produced by running a client tool. |
| [ImageCallOptions](/api/Vercel.AI.Provider/ImageCallOptions/) | Image call settings. |
| [ImageDataContentPart](/api/Vercel.AI.Provider/ImageDataContentPart/) | A deprecated image-data part inside a tool result. Use FileContentPart with inline data instead. Maps to { type: 'image-data', data, mediaType, providerOptions } in the tool result content. |
| [ImageFileIdContentPart](/api/Vercel.AI.Provider/ImageFileIdContentPart/) | A deprecated image-file-id part inside a tool result. Use FromProviderReference(string, IReadOnlyDictionary&lt;string, string&gt;, string, IReadOnlyDictionary&lt;string, JsonElement&gt;) with the image media type instead. Maps to { type: 'image-file-id', fileId, providerOptions } in the tool result content, where fileId is a string or a map from provider name to file id. |
| [ImageFileReferenceContentPart](/api/Vercel.AI.Provider/ImageFileReferenceContentPart/) | A deprecated image-file-reference part inside a tool result. Use FromProviderReference(string, IReadOnlyDictionary&lt;string, string&gt;, string, IReadOnlyDictionary&lt;string, JsonElement&gt;) with the image media type instead. Maps to { type: 'image-file-reference', providerReference, providerOptions } in the tool result content. |
| [ImageGenerationResult](/api/Vercel.AI.Provider/ImageGenerationResult/) | Image generation result. |
| [ImageModelExtensions](/api/Vercel.AI.Provider/ImageModelExtensions/) | Runs an ImageCallOptions call on an IImageModel. |
| [ImageResponseInfo](/api/Vercel.AI.Provider/ImageResponseInfo/) | Response metadata of an image call. Maps to response of doGenerate on an image model. |
| [ImageUrlContentPart](/api/Vercel.AI.Provider/ImageUrlContentPart/) | A deprecated image-url part inside a tool result. Use FileContentPart with the image media type and a URL instead. Maps to { type: 'image-url', url, providerOptions } in the tool result content. |
| [InternalServerException](/api/Vercel.AI.Provider/InternalServerException/) | HTTP 500-599. |
| [JsError](/api/Vercel.AI.Provider/JsError/) | JavaScript Error analog whose ToString() omits the stack. |
| [JsRangeError](/api/Vercel.AI.Provider/JsRangeError/) | JavaScript RangeError analog. |
| [JsTypeError](/api/Vercel.AI.Provider/JsTypeError/) | JavaScript TypeError analog. |
| [LanguageModelCallOptions](/api/Vercel.AI.Provider/LanguageModelCallOptions/) | Settings for one language-model call. Property names follow the V4 call options. |
| [LanguageModelGenerateResult](/api/Vercel.AI.Provider/LanguageModelGenerateResult/) | Result of DoGenerateAsync(LanguageModelCallOptions, CancellationToken). |
| [LanguageModelStreamPart](/api/Vercel.AI.Provider/LanguageModelStreamPart/) | One part of a language-model stream. |
| [LanguageModelStreamRequest](/api/Vercel.AI.Provider/LanguageModelStreamRequest/) | Request info for a stream call. Maps to the request field of doStream. |
| [LanguageModelStreamResponse](/api/Vercel.AI.Provider/LanguageModelStreamResponse/) | Response info for a stream call. Maps to the response field of doStream. |
| [LanguageModelStreamResult](/api/Vercel.AI.Provider/LanguageModelStreamResult/) | What DoStreamAsync(LanguageModelCallOptions, CancellationToken) returns: the stream plus the request and response info. Maps to the { stream, request, response } object returned by doStream. Enumerating the result enumerates Stream. A provider opens the HTTP response in DoStreamAsync. Dispose the result to release that response when you stop without enumerating the stream, or while you enumerate it. Disposing is safe to repeat, and it does nothing after the stream has ended. |
| [LanguageModelTool](/api/Vercel.AI.Provider/LanguageModelTool/) | A function tool definition sent to the model. |
| [LanguageModelUsage](/api/Vercel.AI.Provider/LanguageModelUsage/) | Token counts for a model call. |
| [MessageConversionException](/api/Vercel.AI.Provider/MessageConversionException/) | A UI message could not be converted to a model message. Maps to MessageConversionError. |
| [ModelMessage](/api/Vercel.AI.Provider/ModelMessage/) | A prompt message. |
| [NotFoundException](/api/Vercel.AI.Provider/NotFoundException/) | HTTP 404. |
| [PermissionDeniedException](/api/Vercel.AI.Provider/PermissionDeniedException/) | HTTP 403. |
| [PingStreamPart](/api/Vercel.AI.Provider/PingStreamPart/) | A transient provider heartbeat that keeps the stream connection alive. It carries no generated content or usage. Maps to ping. |
| [ProviderBase](/api/Vercel.AI.Provider/ProviderBase/) | Provider factory. Maps to ProviderV4. Modalities a provider does not implement throw AiSdkException. |
| [RateLimitException](/api/Vercel.AI.Provider/RateLimitException/) | HTTP 429. |
| [RawStreamPart](/api/Vercel.AI.Provider/RawStreamPart/) | One raw provider stream event. |
| [RealtimeModelV4AudioTranscription](/api/Vercel.AI.Provider/RealtimeModelV4AudioTranscription/) | Audio transcription options of a realtime session config. |
| [RealtimeModelV4Capabilities](/api/Vercel.AI.Provider/RealtimeModelV4Capabilities/) | Conversation semantics and supported transports. Maps to RealtimeModelV4.capabilities. |
| [RealtimeModelV4ClientEvent](/api/Vercel.AI.Provider/RealtimeModelV4ClientEvent/) | A normalized event sent by the client. Maps to the RealtimeModelV4ClientEvent union: Type is the tag (session-update, session-start, session-close, input-audio-mute, input-audio-unmute, context-append, input-audio-append, input-audio-commit, input-audio-clear, input-video-append, conversation-item-create, conversation-item-truncate, response-create, response-cancel). |
| [RealtimeModelV4ClientSecretOptions](/api/Vercel.AI.Provider/RealtimeModelV4ClientSecretOptions/) | Options of DoCreateClientSecretAsync(RealtimeModelV4ClientSecretOptions, CancellationToken). Maps to RealtimeModelV4ClientSecretOptions. |
| [RealtimeModelV4ClientSecretResult](/api/Vercel.AI.Provider/RealtimeModelV4ClientSecretResult/) | A client secret and the WebSocket URL to open with it. Maps to RealtimeModelV4ClientSecretResult. |
| [RealtimeModelV4ConversationItem](/api/Vercel.AI.Provider/RealtimeModelV4ConversationItem/) | A conversation item created by the client. Maps to RealtimeModelV4ConversationItem; Type is text-message, audio-message or function-call-output. |
| [RealtimeModelV4MediaStream](/api/Vercel.AI.Provider/RealtimeModelV4MediaStream/) | Media owned by the host application and handed to a provider transport. Maps to RealtimeModelV4MediaStream (the browser MediaStream). The host defines the concrete type; a transport must never stop the tracks of a caller-owned stream. |
| [RealtimeModelV4ResponseOptions](/api/Vercel.AI.Provider/RealtimeModelV4ResponseOptions/) | Options of a response-create client event. |
| [RealtimeModelV4ServerConnection](/api/Vercel.AI.Provider/RealtimeModelV4ServerConnection/) | Descriptor for a server-initiated upstream WebSocket connection. Maps to RealtimeModelV4ServerConnection: the URL to dial plus the headers (and optional subprotocols) to send on the handshake. It carries the long-lived provider credential in Headers and is meant for a trusted server that owns the socket. |
| [RealtimeModelV4ServerEvent](/api/Vercel.AI.Provider/RealtimeModelV4ServerEvent/) | A normalized event emitted by a realtime model (model to client). Maps to the RealtimeModelV4ServerEvent union: Type is the union tag (for example response-done) and the other members are the fields that tag carries; fields a tag does not define stay null. Raw holds the original provider event. |
| [RealtimeModelV4SessionConfig](/api/Vercel.AI.Provider/RealtimeModelV4SessionConfig/) | Maps to RealtimeModelV4SessionConfig. |
| [RealtimeModelV4ToolDefinition](/api/Vercel.AI.Provider/RealtimeModelV4ToolDefinition/) | A tool definition in a realtime session config. Maps to RealtimeModelV4ToolDefinition. |
| [RealtimeModelV4TransportConnectOptions](/api/Vercel.AI.Provider/RealtimeModelV4TransportConnectOptions/) | Arguments of ConnectAsync(RealtimeModelV4TransportConnectOptions). Maps to the options of connect. |
| [RealtimeModelV4TransportOptions](/api/Vercel.AI.Provider/RealtimeModelV4TransportOptions/) | Callbacks for a provider-owned transport. Maps to RealtimeModelV4TransportOptions. |
| [RealtimeModelV4TurnDetection](/api/Vercel.AI.Provider/RealtimeModelV4TurnDetection/) | Turn detection options. Maps to RealtimeModelV4SessionConfig.turnDetection. |
| [RealtimeModelV4Usage](/api/Vercel.AI.Provider/RealtimeModelV4Usage/) | Normalized realtime usage on completion events or provider custom snapshots. Maps to RealtimeModelV4Usage. Snapshots without a response association must not be summed as increments. Counts are the provider's raw counts: input buckets include cached tokens, and the cached portions are reported separately. Every field is optional; the whole usage is omitted when nothing is observable. |
| [RealtimeModelV4WebRTCConfig](/api/Vercel.AI.Provider/RealtimeModelV4WebRTCConfig/) | Provider-specific setup for the WebRTC event channel. Maps to the result of RealtimeModelV4.getWebRTCConfig. |
| [RealtimeModelV4WebSocketConfig](/api/Vercel.AI.Provider/RealtimeModelV4WebSocketConfig/) | URL and optional subprotocols a client opens a realtime WebSocket with. Maps to the result of RealtimeModelV4.getWebSocketConfig. |
| [ReasoningDeltaStreamPart](/api/Vercel.AI.Provider/ReasoningDeltaStreamPart/) | A reasoning delta. |
| [ReasoningEndStreamPart](/api/Vercel.AI.Provider/ReasoningEndStreamPart/) | Marks the end of one reasoning block. |
| [ReasoningFileStreamPart](/api/Vercel.AI.Provider/ReasoningFileStreamPart/) | A file the model produced as part of its reasoning, in a model stream. The data is inline bytes or a URL the SDK downloads before it emits the file. Maps to the reasoning-file stream part. |
| [ReasoningStartStreamPart](/api/Vercel.AI.Provider/ReasoningStartStreamPart/) | Marks the start of one reasoning block. |
| [RerankItem](/api/Vercel.AI.Provider/RerankItem/) | One reranked document. |
| [RerankResult](/api/Vercel.AI.Provider/RerankResult/) | Rerank result. |
| [ResponseMetadataStreamPart](/api/Vercel.AI.Provider/ResponseMetadataStreamPart/) | Identifies the provider response. |
| [RubricModels](/api/Vercel.AI.Provider/RubricModels/) | Helpers for IRubricModel. |
| [RubricResult](/api/Vercel.AI.Provider/RubricResult/) | Score of a candidate against a rubric. Returned by IRubricModel. |
| [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/) | Provider options keyed by provider name. Maps to SharedV4ProviderOptions. Build one with a collection initializer, new SharedProviderOptions { { "cohere", new { language = "en" } } }: the value of each entry is any object, such as an anonymous object, a typed options class or a dictionary, and no JSON handling is needed. It is a read-only dictionary of JSON objects, so it fits every ProviderOptions property. A typed options class, such as GoogleDecisionModelOptions, derives from it, so it is assigned to ProviderOptions as it is, without a conversion. It validates its values each time the entries are read. |
| [SourceStreamPart](/api/Vercel.AI.Provider/SourceStreamPart/) | A cited URL. |
| [SpeechCallOptions](/api/Vercel.AI.Provider/SpeechCallOptions/) | Speech call settings. |
| [SpeechResult](/api/Vercel.AI.Provider/SpeechResult/) | Speech synthesis result. |
| [StreamStartStreamPart](/api/Vercel.AI.Provider/StreamStartStreamPart/) | Marks the start of a stream and carries call warnings. |
| [SystemModelMessage](/api/Vercel.AI.Provider/SystemModelMessage/) | System instructions. Subclass it to carry caller fields; they survive MarkSummaryMessage, which copies the message. |
| [TextContentPart](/api/Vercel.AI.Provider/TextContentPart/) | Text in a user message. |
| [TextDeltaStreamPart](/api/Vercel.AI.Provider/TextDeltaStreamPart/) | A text delta. |
| [TextEndStreamPart](/api/Vercel.AI.Provider/TextEndStreamPart/) | Marks the end of one text block. |
| [TextStartStreamPart](/api/Vercel.AI.Provider/TextStartStreamPart/) | Marks the start of one text block. |
| [ToolApprovalRequestStreamPart](/api/Vercel.AI.Provider/ToolApprovalRequestStreamPart/) | A request to approve a tool call. |
| [ToolApprovalResponseModelMessage](/api/Vercel.AI.Provider/ToolApprovalResponseModelMessage/) | The caller's answer to a GeneratedToolApprovalRequest. Only a response with ProviderExecuted reaches the model; the generation loop drops the others from the prompt. |
| [ToolCallStreamPart](/api/Vercel.AI.Provider/ToolCallStreamPart/) | A completed tool call. |
| [ToolChoice](/api/Vercel.AI.Provider/ToolChoice/) | How the model should choose tools. Maps to toolChoice. |
| [ToolChoice.NamedChoice](/api/Vercel.AI.Provider/ToolChoice.NamedChoice/) | A named tool choice. |
| [ToolInputDeltaStreamPart](/api/Vercel.AI.Provider/ToolInputDeltaStreamPart/) | A streamed tool-argument fragment. |
| [ToolInputEndStreamPart](/api/Vercel.AI.Provider/ToolInputEndStreamPart/) | Marks the end of streamed tool input. |
| [ToolInputStartStreamPart](/api/Vercel.AI.Provider/ToolInputStartStreamPart/) | Marks the start of streamed tool input. |
| [ToolModelMessage](/api/Vercel.AI.Provider/ToolModelMessage/) | A tool result fed back to the model. Subclass it to carry caller fields; they survive MarkSummaryMessage, which copies the message. |
| [ToolResultStreamPart](/api/Vercel.AI.Provider/ToolResultStreamPart/) | A tool result the provider reported. |
| [TranscriptionResult](/api/Vercel.AI.Provider/TranscriptionResult/) | Transcription result. |
| [UnprocessableEntityException](/api/Vercel.AI.Provider/UnprocessableEntityException/) | HTTP 422. |
| [UploadedFile](/api/Vercel.AI.Provider/UploadedFile/) | An uploaded file. |
| [UploadedSkill](/api/Vercel.AI.Provider/UploadedSkill/) | An uploaded skill. |
| [UserContentPart](/api/Vercel.AI.Provider/UserContentPart/) | A user content part. |
| [UserModelMessage](/api/Vercel.AI.Provider/UserModelMessage/) | A user message. Subclass it to carry caller fields; they survive MarkSummaryMessage, which copies the message. |
| [VideoCallOptions](/api/Vercel.AI.Provider/VideoCallOptions/) | Video call settings. |
| [VideoResult](/api/Vercel.AI.Provider/VideoResult/) | Video generation result. |

## Interfaces

| Type | Summary |
| --- | --- |
| [IBatchModel](/api/Vercel.AI.Provider/IBatchModel/) | Batch model specification. |
| [ICapableRealtimeModel](/api/Vercel.AI.Provider/ICapableRealtimeModel/) | A realtime model that declares capabilities. Maps to the optional RealtimeModelV4.capabilities. It is a separate interface because netstandard2.0 has no default interface members. |
| [IClientRealtimeModel](/api/Vercel.AI.Provider/IClientRealtimeModel/) | The client-side codec of a realtime model. Maps to parseServerEvent, createServerEventParser, serializeClientEvent and getHealthCheckResponse of RealtimeModelV4. It is a separate interface because netstandard2.0 has no default interface members. |
| [IClientSecretRealtimeModel](/api/Vercel.AI.Provider/IClientSecretRealtimeModel/) | A realtime model that can create an ephemeral client secret for browser-side WebSocket connections. Maps to the optional RealtimeModelV4.doCreateClientSecret. It is a separate interface because netstandard2.0 has no default interface members. |
| [IEmbeddingModel](/api/Vercel.AI.Provider/IEmbeddingModel/) | Embedding model specification. |
| [IEvaluationModel](/api/Vercel.AI.Provider/IEvaluationModel/) | Deprecated name of IRubricModel. Pass it to EvaluationModel or AddEvaluationModel(string, IEvaluationModel). |
| [IFileStore](/api/Vercel.AI.Provider/IFileStore/) | File store used by uploadFile. |
| [IImageModel](/api/Vercel.AI.Provider/IImageModel/) | Image model specification. |
| [ILanguageModel](/api/Vercel.AI.Provider/ILanguageModel/) | Language model specification V4. doGenerate is DoGenerateAsync(LanguageModelCallOptions, CancellationToken) and doStream is DoStreamAsync(LanguageModelCallOptions, CancellationToken). |
| [IProviderTransportRealtimeModel](/api/Vercel.AI.Provider/IProviderTransportRealtimeModel/) | A realtime model that creates a provider-owned transport. Maps to the optional RealtimeModelV4.createTransport. It is a separate interface because netstandard2.0 has no default interface members. |
| [IRealtimeModel](/api/Vercel.AI.Provider/IRealtimeModel/) | Realtime model specification. |
| [IRealtimeModelV4Transport](/api/Vercel.AI.Provider/IRealtimeModelV4Transport/) | Transport for providers whose media protocol requires its own client. Maps to RealtimeModelV4Transport. Construction must not acquire media or open a connection. Provider-specific dependencies and session setup and cleanup belong to the implementation. |
| [IRealtimeSession](/api/Vercel.AI.Provider/IRealtimeSession/) | A realtime session. |
| [IRerankingModel](/api/Vercel.AI.Provider/IRerankingModel/) | Reranking model specification. |
| [IRubricModel](/api/Vercel.AI.Provider/IRubricModel/) | A model that scores a candidate against a rubric. Used by EvaluateAsync(EvaluateOptions, CancellationToken). |
| [IServerWebSocketRealtimeModel](/api/Vercel.AI.Provider/IServerWebSocketRealtimeModel/) | A realtime model that can open a server-owned WebSocket. Maps to the optional RealtimeModelV4.getServerWebSocketConfig. It is a separate interface because netstandard2.0 has no default interface members. |
| [ISkillStore](/api/Vercel.AI.Provider/ISkillStore/) | Skill store used by uploadSkill. |
| [ISpeechModel](/api/Vercel.AI.Provider/ISpeechModel/) | Speech model specification. |
| [ISpeechTranslationModel](/api/Vercel.AI.Provider/ISpeechTranslationModel/) | Speech translation model specification. |
| [ITranscriptionModel](/api/Vercel.AI.Provider/ITranscriptionModel/) | Transcription model specification. |
| [IVideoModel](/api/Vercel.AI.Provider/IVideoModel/) | Video model specification. |
| [IWebSocketConfigRealtimeModel](/api/Vercel.AI.Provider/IWebSocketConfigRealtimeModel/) | A realtime model that can build a client-secret WebSocket config. Maps to the optional RealtimeModelV4.getWebSocketConfig. |

## Enums

| Type | Summary |
| --- | --- |
| [FinishReason](/api/Vercel.AI.Provider/FinishReason/) | Why a language-model call stopped. |
| [RealtimeModelV4SessionIntent](/api/Vercel.AI.Provider/RealtimeModelV4SessionIntent/) | The realtime endpoint variant to open. Maps to RealtimeModelV4SessionIntent. Conversation is the conversational voice endpoint; Transcription is a dedicated transcription endpoint. Providers fail fast when an intent is not supported by their endpoint and codec. |
| [ToolInputEncoding](/api/Vercel.AI.Provider/ToolInputEncoding/) | Encoding of the deltas that follow a tool-input-start part. |
