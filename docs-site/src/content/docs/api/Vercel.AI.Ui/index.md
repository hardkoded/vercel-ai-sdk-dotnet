---
title: "Vercel.AI.Ui"
description: "UI message conversion."
editUrl: false
sidebar:
  label: "Vercel.AI.Ui"
---

[API reference](/api/)

UI message conversion.

## Classes

| Type | Summary |
| --- | --- |
| [AbstractChat](/api/Vercel.AI.Ui/AbstractChat/) | Abstract base of a chat. It holds the state machine of sending, streaming, stopping, resuming and queueing messages. Maps to AbstractChat. |
| [CallCompletionApi](/api/Vercel.AI.Ui/CallCompletionApi/) | Calls a completion endpoint. Maps to callCompletionApi. |
| [CallCompletionApiOptions](/api/Vercel.AI.Ui/CallCompletionApiOptions/) | Options of CallAsync(CallCompletionApiOptions). Maps to the options of callCompletionApi. |
| [ChatAddToolApprovalResponseOptions](/api/Vercel.AI.Ui/ChatAddToolApprovalResponseOptions/) | Options of AddToolApprovalResponseAsync(ChatAddToolApprovalResponseOptions). Maps to ChatAddToolApproveResponseFunction. |
| [ChatAddToolOutputOptions](/api/Vercel.AI.Ui/ChatAddToolOutputOptions/) | The kinds of tool output AddToolOutputAsync(ChatAddToolOutputOptions) records. |
| [ChatInit](/api/Vercel.AI.Ui/ChatInit/) | Options of AbstractChat. Maps to ChatInit. |
| [ChatOnFinishOptions](/api/Vercel.AI.Ui/ChatOnFinishOptions/) | Options of OnFinish. Maps to the argument of ChatOnFinishCallback. |
| [ChatRegenerateOptions](/api/Vercel.AI.Ui/ChatRegenerateOptions/) | Options of RegenerateAsync(ChatRegenerateOptions, CancellationToken). |
| [ChatRequestOptions](/api/Vercel.AI.Ui/ChatRequestOptions/) | Per-request options of a chat. Maps to ChatRequestOptions of chat.ts. |
| [ChatTransportReconnectToStreamOptions](/api/Vercel.AI.Ui/ChatTransportReconnectToStreamOptions/) | Options of ReconnectToStreamAsync(ChatTransportReconnectToStreamOptions, CancellationToken). |
| [ChatTransportRequestInit](/api/Vercel.AI.Ui/ChatTransportRequestInit/) | The request a HttpChatTransport passes to its fetch function. Maps to the RequestInit it builds. |
| [ChatTransportSendMessagesOptions](/api/Vercel.AI.Ui/ChatTransportSendMessagesOptions/) | Options of SendMessagesAsync(ChatTransportSendMessagesOptions, CancellationToken). |
| [ChatTrigger](/api/Vercel.AI.Ui/ChatTrigger/) | Values of Trigger. |
| [CompletionRequestInit](/api/Vercel.AI.Ui/CompletionRequestInit/) | The request CallCompletionApi passes to its fetch function. Maps to the RequestInit it builds. |
| [CompletionStreamProtocol](/api/Vercel.AI.Ui/CompletionStreamProtocol/) | Stream protocols of StreamProtocol. |
| [ConvertToModelMessagesOptions](/api/Vercel.AI.Ui/ConvertToModelMessagesOptions/) | Options of ConvertToModelMessages(IReadOnlyList&lt;UIMessage&gt;, ConvertToModelMessagesOptions). |
| [CreateUIApiCallError](/api/Vercel.AI.Ui/CreateUIApiCallError/) | Builds the error for a failed UI request. Maps to createUIApiCallError. |
| [CustomContentUIPart](/api/Vercel.AI.Ui/CustomContentUIPart/) | A provider-specific part. Maps to CustomContentUIPart. |
| [DataUIPart](/api/Vercel.AI.Ui/DataUIPart/) | A data part. Its type is data-{name}. Maps to DataUIPart. |
| [DefaultChatTransport](/api/Vercel.AI.Ui/DefaultChatTransport/) | Chat transport for the UI message stream protocol (server-sent events). Maps to DefaultChatTransport. |
| [DefaultChatTransportInitOptions](/api/Vercel.AI.Ui/DefaultChatTransportInitOptions/) | Options of DefaultChatTransport. |
| [DirectChatTransport](/api/Vercel.AI.Ui/DirectChatTransport/) | A transport that directly communicates with an IAgent in-process, without going through HTTP. Useful for server-side rendering, testing without network and single-process applications. Maps to DirectChatTransport. |
| [DirectChatTransport&lt;TCallOptions&gt;](/api/Vercel.AI.Ui/DirectChatTransport-1/) | A DirectChatTransport for an agent that takes call options. Maps to DirectChatTransport with a CALL_OPTIONS type. |
| [DirectChatTransportOptions](/api/Vercel.AI.Ui/DirectChatTransportOptions/) | Options of DirectChatTransport. Maps to DirectChatTransportOptions. |
| [DirectChatTransportOptions&lt;TCallOptions&gt;](/api/Vercel.AI.Ui/DirectChatTransportOptions-1/) | Options of DirectChatTransport&lt;TCallOptions&gt;. Maps to DirectChatTransportOptions with a CALL_OPTIONS type. |
| [FileUIPart](/api/Vercel.AI.Ui/FileUIPart/) | A file part. Maps to FileUIPart. |
| [HttpChatTransport](/api/Vercel.AI.Ui/HttpChatTransport/) | Base of the transports that send chat messages over HTTP. Maps to HttpChatTransport. |
| [HttpChatTransportInitOptions](/api/Vercel.AI.Ui/HttpChatTransportInitOptions/) | Options of HttpChatTransport. Maps to HttpChatTransportInitOptions. |
| [PreparedReconnectToStreamRequest](/api/Vercel.AI.Ui/PreparedReconnectToStreamRequest/) | Output of PrepareReconnectToStreamRequest. |
| [PreparedSendMessagesRequest](/api/Vercel.AI.Ui/PreparedSendMessagesRequest/) | Output of PrepareSendMessagesRequest. |
| [PreparedWebSocketChatTransportReconnectToStreamRequest](/api/Vercel.AI.Ui/PreparedWebSocketChatTransportReconnectToStreamRequest/) | Output of PrepareWebSocketChatTransportReconnectToStreamRequest. Each property replaces the default when set. |
| [PreparedWebSocketChatTransportSendMessagesRequest](/api/Vercel.AI.Ui/PreparedWebSocketChatTransportSendMessagesRequest/) | Output of PrepareWebSocketChatTransportSendMessagesRequest. Each property replaces the default when set. |
| [PrepareReconnectToStreamRequestOptions](/api/Vercel.AI.Ui/PrepareReconnectToStreamRequestOptions/) | Input of PrepareReconnectToStreamRequest. |
| [PrepareSendMessagesRequestOptions](/api/Vercel.AI.Ui/PrepareSendMessagesRequestOptions/) | Input of PrepareSendMessagesRequest. |
| [PrepareWebSocketChatTransportReconnectToStreamRequestOptions](/api/Vercel.AI.Ui/PrepareWebSocketChatTransportReconnectToStreamRequestOptions/) | Input of PrepareWebSocketChatTransportReconnectToStreamRequest. |
| [PrepareWebSocketChatTransportSendMessagesRequestOptions](/api/Vercel.AI.Ui/PrepareWebSocketChatTransportSendMessagesRequestOptions/) | Input of PrepareWebSocketChatTransportSendMessagesRequest. |
| [ProcessTextStream](/api/Vercel.AI.Ui/ProcessTextStream/) | Reads a UTF-8 text stream chunk by chunk. Maps to processTextStream. |
| [ReasoningFileUIPart](/api/Vercel.AI.Ui/ReasoningFileUIPart/) | A file produced as reasoning. Maps to ReasoningFileUIPart. |
| [ReasoningUIPart](/api/Vercel.AI.Ui/ReasoningUIPart/) | A reasoning part. Maps to ReasoningUIPart. |
| [RequestCredentials](/api/Vercel.AI.Ui/RequestCredentials/) | The credentials modes of a chat request. Maps to RequestCredentials. |
| [SafeValidateUIMessagesResult](/api/Vercel.AI.Ui/SafeValidateUIMessagesResult/) | The result of SafeValidateUIMessagesAsync(ValidateUIMessagesOptions). Maps to SafeValidateUIMessagesResult. |
| [SafeValidateWebSocketChatTransportRequestResult](/api/Vercel.AI.Ui/SafeValidateWebSocketChatTransportRequestResult/) | The result of SafeValidateWebSocketChatTransportRequestAsync(JsonElement). Maps to SafeValidateWebSocketChatTransportRequestResult. |
| [SendMessageInput](/api/Vercel.AI.Ui/SendMessageInput/) | The message that SendMessageAsync(SendMessageInput, ChatRequestOptions, CancellationToken) sends. C# has no union types, so the three upstream shapes (a message with parts, text with files and files) share one class. |
| [SourceDocumentUIPart](/api/Vercel.AI.Ui/SourceDocumentUIPart/) | A source that is a document. Maps to SourceDocumentUIPart. |
| [SourceUrlUIPart](/api/Vercel.AI.Ui/SourceUrlUIPart/) | A source that is a URL. Maps to SourceUrlUIPart. |
| [SteeringMessageUIPart](/api/Vercel.AI.Ui/SteeringMessageUIPart/) | A user message that steered the run, shown at the step that received it. Maps to SteeringMessageUIPart. |
| [StepStartUIPart](/api/Vercel.AI.Ui/StepStartUIPart/) | Marks the start of a step. Maps to StepStartUIPart. |
| [TextStreamChatTransport](/api/Vercel.AI.Ui/TextStreamChatTransport/) | Chat transport for endpoints that stream plain text. Maps to TextStreamChatTransport. |
| [TextUIPart](/api/Vercel.AI.Ui/TextUIPart/) | A text part. Maps to TextUIPart. |
| [ToolUIApproval](/api/Vercel.AI.Ui/ToolUIApproval/) | The approval of a tool call in a ToolUIPart. |
| [ToolUIPart](/api/Vercel.AI.Ui/ToolUIPart/) | A tool invocation part. Its type is tool-{name}, or dynamic-tool for a tool whose name is not known up front. Maps to ToolUIPart and DynamicToolUIPart. |
| [UIMessage](/api/Vercel.AI.Ui/UIMessage/) | A message shown in a chat UI, made of parts. Maps to UIMessage. |
| [UIMessageCompletion](/api/Vercel.AI.Ui/UIMessageCompletion/) | Checks on the last assistant message of a chat. Maps to last-assistant-message-is-complete-with-\*.ts. |
| [UIMessageConversion](/api/Vercel.AI.Ui/UIMessageConversion/) | Conversion of UI messages to model messages. Maps to convertToModelMessages. |
| [UIMessagePart](/api/Vercel.AI.Ui/UIMessagePart/) | A part of a UIMessage. Maps to UIMessagePart. |
| [UIMessageParts](/api/Vercel.AI.Ui/UIMessageParts/) | Type guards and name helpers for UI message parts. Maps to the part helpers of ui-messages.ts. |
| [ValidateUIMessagesOptions](/api/Vercel.AI.Ui/ValidateUIMessagesOptions/) | Options of ValidateUIMessagesAsync(ValidateUIMessagesOptions). Maps to ValidateUIMessagesOptions. |
| [WebSocketChatTransport](/api/Vercel.AI.Ui/WebSocketChatTransport/) | A IChatTransport that multiplexes correlated UI message streams over one persistent WebSocket connection. The server must implement the protocol represented by WebSocketChatTransportRequest and WebSocketChatTransportResponse. Maps to WebSocketChatTransport. |
| [WebSocketChatTransportAbortRequest](/api/Vercel.AI.Ui/WebSocketChatTransportAbortRequest/) | An abort frame. Maps to WebSocketChatTransportAbortRequest. |
| [WebSocketChatTransportFrameType](/api/Vercel.AI.Ui/WebSocketChatTransportFrameType/) | The type values of the frames of WebSocketChatTransport. |
| [WebSocketChatTransportInitOptions](/api/Vercel.AI.Ui/WebSocketChatTransportInitOptions/) | Options for WebSocketChatTransport. Maps to WebSocketChatTransportInitOptions. |
| [WebSocketChatTransportRequest](/api/Vercel.AI.Ui/WebSocketChatTransportRequest/) | A client-to-server frame used by WebSocketChatTransport. Maps to WebSocketChatTransportRequest. |
| [WebSocketChatTransportResponse](/api/Vercel.AI.Ui/WebSocketChatTransportResponse/) | A server-to-client frame used by WebSocketChatTransport. Maps to WebSocketChatTransportResponse. |
| [WebSocketChatTransportResumeRequest](/api/Vercel.AI.Ui/WebSocketChatTransportResumeRequest/) | A resume frame. Maps to WebSocketChatTransportResumeRequest. |
| [WebSocketChatTransportSendRequest](/api/Vercel.AI.Ui/WebSocketChatTransportSendRequest/) | A send frame. Maps to WebSocketChatTransportSendRequest. |

## Interfaces

| Type | Summary |
| --- | --- |
| [IChatState](/api/Vercel.AI.Ui/IChatState/) | The state a chat keeps its status, error and messages in. Maps to ChatState. A UI framework implements it to observe the changes. |
| [IChatTransport](/api/Vercel.AI.Ui/IChatTransport/) | Transport for chat message communication and streaming. Maps to ChatTransport. Chunks are UI message chunk objects (UIMessageChunk). |
| [IQueuedMessagesChatState](/api/Vercel.AI.Ui/IQueuedMessagesChatState/) | A IChatState that keeps the queued messages itself. Maps to the optional experimental_queuedMessages member of ChatState. A state that does not implement it keeps the queue in the chat, without change notifications. |

## Enums

| Type | Summary |
| --- | --- |
| [ChatStatus](/api/Vercel.AI.Ui/ChatStatus/) | The status of a chat. Maps to ChatStatus. |
| [ToolUIPartState](/api/Vercel.AI.Ui/ToolUIPartState/) | The state of a ToolUIPart. |
| [UIMessageRole](/api/Vercel.AI.Ui/UIMessageRole/) | The role of a UIMessage. |

## Delegates

| Type | Summary |
| --- | --- |
| [ChatTransportFetch](/api/Vercel.AI.Ui/ChatTransportFetch/) | Sends a chat request. Maps to FetchFunction. The default sends it with HttpClient. |
| [CompletionFetch](/api/Vercel.AI.Ui/CompletionFetch/) | Sends the completion request. The default sends it with HttpClient. |
| [PrepareReconnectToStreamRequest](/api/Vercel.AI.Ui/PrepareReconnectToStreamRequest/) | Prepares the reconnect request. Maps to PrepareReconnectToStreamRequest. |
| [PrepareSendMessagesRequest](/api/Vercel.AI.Ui/PrepareSendMessagesRequest/) | Prepares the send-messages request. Maps to PrepareSendMessagesRequest. |
| [PrepareWebSocketChatTransportReconnectToStreamRequest](/api/Vercel.AI.Ui/PrepareWebSocketChatTransportReconnectToStreamRequest/) | Customizes resume request frames before they are transmitted. Maps to PrepareWebSocketChatTransportReconnectToStreamRequest. |
| [PrepareWebSocketChatTransportSendMessagesRequest](/api/Vercel.AI.Ui/PrepareWebSocketChatTransportSendMessagesRequest/) | Customizes send request frames before they are transmitted. Maps to PrepareWebSocketChatTransportSendMessagesRequest. |
