---
title: "Vercel.AI"
description: "Client, text generation, streaming, tools, and agents."
editUrl: false
sidebar:
  label: "Vercel.AI"
---

[API reference](/api/)

Client, text generation, streaming, tools, and agents.

## Classes

| Type | Summary |
| --- | --- |
| [AbortPart](/api/Vercel.AI/AbortPart/) | The call was aborted. It is the last part of the stream. |
| [AbstractRealtimeSession](/api/Vercel.AI/AbstractRealtimeSession/) | A realtime session over a model. Maps to AbstractRealtimeSession. |
| [AddToolInputExamplesMiddleware](/api/Vercel.AI/AddToolInputExamplesMiddleware/) | Appends the input examples of function tools to their descriptions. It is for providers that do not support inputExamples natively. Maps to addToolInputExamplesMiddleware. |
| [Agent](/api/Vercel.AI/Agent/) | An agent that calls tools until StopWhen matches. Maps to ToolLoopAgent. |
| [Agent&lt;TCallOptions&gt;](/api/Vercel.AI/Agent-1/) | An agent that takes options on each call. Maps to ToolLoopAgent with a CALL_OPTIONS type. |
| [AgentInclude](/api/Vercel.AI/AgentInclude/) | The include setting of AgentOptions. Upstream types it as GenerateTextInclude &amp; StreamTextInclude, which C# cannot express, so it extends GenerateTextInclude with the RawChunks of StreamTextInclude. |
| [AgentOptions](/api/Vercel.AI/AgentOptions/) | Agent settings. |
| [AgentOptions&lt;TCallOptions&gt;](/api/Vercel.AI/AgentOptions-1/) | Agent settings with call options. Maps to ToolLoopAgentSettings with a CALL_OPTIONS type. |
| [Ai](/api/Vercel.AI/Ai/) | Static entry points. String model ids use the AI Gateway and AI_GATEWAY_API_KEY. |
| [AiClient](/api/Vercel.AI/AiClient/) | Default IAiClient. String model ids are resolved by the AI Gateway. |
| [AiSdkOptions](/api/Vercel.AI/AiSdkOptions/) | Options for AddAiSdk(IServiceCollection, Action&lt;AiSdkOptions&gt;). |
| [AiSdkServiceCollectionExtensions](/api/Vercel.AI/AiSdkServiceCollectionExtensions/) | Dependency injection for IAiClient. |
| [ApiOrProvider&lt;TApi, TProvider&gt;](/api/Vercel.AI/ApiOrProvider-2/) | An API or a provider that exposes one. Maps to the upstream Api \| ProviderV4 unions. |
| [AudioUtils](/api/Vercel.AI/AudioUtils/) | PCM16 audio helpers. Maps to audio-utils.ts. |
| [BrowserRealtimeAudio](/api/Vercel.AI/BrowserRealtimeAudio/) | Microphone capture and speaker playback over an audio context. Maps to BrowserRealtimeAudio. Members are serialized by a lock, and callbacks run on the calling thread. |
| [BrowserRealtimeAudioOptions](/api/Vercel.AI/BrowserRealtimeAudioOptions/) | Options of a IBrowserRealtimeAudio. Maps to BrowserRealtimeAudioOptions. |
| [BrowserRealtimeConnectOptions](/api/Vercel.AI/BrowserRealtimeConnectOptions/) | Arguments of Connect(BrowserRealtimeConnectOptions). Maps to the options of connect. |
| [BrowserRealtimeLiveConnectOptions](/api/Vercel.AI/BrowserRealtimeLiveConnectOptions/) | Arguments of Connect(BrowserRealtimeLiveConnectOptions). Maps to the options of connect. |
| [BrowserRealtimeLivePrepareOptions](/api/Vercel.AI/BrowserRealtimeLivePrepareOptions/) | Arguments of Prepare(BrowserRealtimeLivePrepareOptions). Maps to the options of prepare. |
| [BrowserRealtimeLiveWebSocket](/api/Vercel.AI/BrowserRealtimeLiveWebSocket/) | Continuous PCM16 audio-chunk media over a WebSocket relay or client-secret connection. Maps to BrowserRealtimeLiveWebSocket. |
| [BrowserRealtimeLiveWebSocketOptions](/api/Vercel.AI/BrowserRealtimeLiveWebSocketOptions/) | Options of a BrowserRealtimeLiveWebSocket. Maps to the constructor options. |
| [BrowserRealtimeTransport](/api/Vercel.AI/BrowserRealtimeTransport/) | A realtime client connection over a WebSocket. Maps to BrowserRealtimeTransport. |
| [BrowserRealtimeTransportOptions](/api/Vercel.AI/BrowserRealtimeTransportOptions/) | Options of a BrowserRealtimeTransport. Maps to BrowserRealtimeTransportOptions. |
| [BrowserRealtimeWebRTC](/api/Vercel.AI/BrowserRealtimeWebRTC/) | A realtime session over WebRTC: an SDP exchange through the app's endpoint, a data channel for events, the microphone and the model's audio. Maps to BrowserRealtimeWebRTC. |
| [BrowserRealtimeWebRTCConnectOptions](/api/Vercel.AI/BrowserRealtimeWebRTCConnectOptions/) | The options of ConnectAsync(BrowserRealtimeWebRTCConnectOptions). Maps to the parameter of connect. |
| [BrowserRealtimeWebRTCOptions](/api/Vercel.AI/BrowserRealtimeWebRTCOptions/) | The options of a BrowserRealtimeWebRTC. Maps to the constructor options of BrowserRealtimeWebRTC. |
| [ClientRealtimeWebSocket](/api/Vercel.AI/ClientRealtimeWebSocket/) | An IRealtimeWebSocket over ClientWebSocket. Stands in for the browser WebSocket that BrowserRealtimeTransport opens upstream. |
| [ConnectRealtime](/api/Vercel.AI/ConnectRealtime/) | Opens a server-owned realtime connection. Maps to connectRealtime in connect-realtime.ts. |
| [ConnectRealtimeOptions](/api/Vercel.AI/ConnectRealtimeOptions/) | The options of ConnectAsync(ConnectRealtimeOptions). Maps to the parameter of connectRealtime. |
| [CustomPart](/api/Vercel.AI/CustomPart/) | Content that only the provider understands, such as a compaction. Maps to the custom stream part. |
| [CustomProvider](/api/Vercel.AI/CustomProvider/) | A provider backed by caller-supplied models. Maps to customProvider. A model id that is not registered goes to FallbackProvider, or throws NoSuchModelError when there is none. |
| [DecisionCapabilities](/api/Vercel.AI/DecisionCapabilities/) | Upstream ModelCapabilities.decision. Not sealed: a provider derives its own type to expose the extra fields its catalog declares. |
| [DecisionInputCapabilities](/api/Vercel.AI/DecisionInputCapabilities/) | Upstream ModelCapabilities.decision.inputs. |
| [DecisionQuestionTypeCapabilities](/api/Vercel.AI/DecisionQuestionTypeCapabilities/) | Upstream ModelCapabilities.decision.questionTypes. |
| [DefaultEmbeddingSettingsMiddleware](/api/Vercel.AI/DefaultEmbeddingSettingsMiddleware/) | Applies default settings for an embedding model. Maps to defaultEmbeddingSettingsMiddleware. |
| [DefaultInstructionsMiddleware](/api/Vercel.AI/DefaultInstructionsMiddleware/) | Prepends default instructions when the prompt has no system message. Maps to defaultInstructionsMiddleware. |
| [DefaultSettingsMiddleware](/api/Vercel.AI/DefaultSettingsMiddleware/) | Fills call settings the caller left unset. Maps to defaultSettingsMiddleware. |
| [DocumentSourcePart](/api/Vercel.AI/DocumentSourcePart/) | A cited document. Maps to the source stream part of source type document. |
| [DurableParentSpanContext](/api/Vercel.AI/DurableParentSpanContext/) | The span a durable run was started under. Maps to the parentSpanContext of DurableTelemetryContext. |
| [DurableTelemetryContext](/api/Vercel.AI/DurableTelemetryContext/) | Serializable tracing identity shared by the processes of a durable run. Maps to DurableTelemetryContext in telemetry/telemetry.ts. |
| [DurableTelemetryEventContext](/api/Vercel.AI/DurableTelemetryEventContext/) | Identifies live model events and the run events reported after completion. Maps to DurableTelemetryEventContext. |
| [EmbeddingCapabilities](/api/Vercel.AI/EmbeddingCapabilities/) | Upstream ModelCapabilities.embedding. Not sealed: a provider derives its own type to expose the extra fields its catalog declares, and its lookup returns that instance, so a caller reads them with a cast. |
| [EmbeddingModelMiddleware](/api/Vercel.AI/EmbeddingModelMiddleware/) | Passes every operation through. Override what the middleware changes. |
| [EmbeddingModelMiddlewareExtensions](/api/Vercel.AI/EmbeddingModelMiddlewareExtensions/) | Wraps an embedding model with middleware. Maps to wrapEmbeddingModel. |
| [EmbeddingModelWrapContext](/api/Vercel.AI/EmbeddingModelWrapContext/) | What wrapEmbed receives: the call after transformParams, the model, and the way to continue. |
| [EmbedEventValue&lt;TOne, TMany&gt;](/api/Vercel.AI/EmbedEventValue-2/) | A single item for embed or a list for embedMany, as carried by embed events. |
| [EmbedOptions](/api/Vercel.AI/EmbedOptions/) | Embedding options. |
| [EncodedRealtimeFrame](/api/Vercel.AI/EncodedRealtimeFrame/) | The payload of a realtime WebSocket frame and its exact size on the wire. Maps to EncodedRealtimeFrame. Exactly one of Text, Bytes and Blob is set. |
| [EncodeRealtimeFrame](/api/Vercel.AI/EncodeRealtimeFrame/) | Wire budgets and frame encoding of the live continuous transports. Maps to encode-realtime-frame.ts. |
| [ErrorPart](/api/Vercel.AI/ErrorPart/) | The stream failed. |
| [EvaluateOptions](/api/Vercel.AI/EvaluateOptions/) | Evaluation options. |
| [ExecutedTool](/api/Vercel.AI/ExecutedTool/) | The result of executing a tool. |
| [ExecuteLanguageModelCallOptions&lt;T&gt;](/api/Vercel.AI/ExecuteLanguageModelCallOptions-1/) | The options of ExecuteLanguageModelCall: the model-call start event as context, the call id and the function that performs the model call. Maps to Partial&lt;LanguageModelCallStartEvent&gt; &amp; { callId, execute }. |
| [ExecuteToolOptions&lt;T&gt;](/api/Vercel.AI/ExecuteToolOptions-1/) | The options of ExecuteTool: the tool-execution start event as context, the ids and the function that runs the tool. Maps to Partial&lt;ToolExecutionStartEvent&gt; &amp; { callId, toolCallId, execute }. |
| [ExtractJsonMiddleware](/api/Vercel.AI/ExtractJsonMiddleware/) | Strips markdown JSON fences. Maps to extractJsonMiddleware. |
| [ExtractReasoningMiddleware](/api/Vercel.AI/ExtractReasoningMiddleware/) | Splits delimited reasoning, such as &lt;think&gt;...&lt;/think&gt;, out of text. Maps to extractReasoningMiddleware. |
| [FilePart](/api/Vercel.AI/FilePart/) | A file the model generated. A URL has been downloaded by the time this part is emitted. Maps to the file stream part. |
| [FinishPart](/api/Vercel.AI/FinishPart/) | The full stream finished. |
| [GenerateImageOptions](/api/Vercel.AI/GenerateImageOptions/) | Image generation options. |
| [GenerateSpeechOptions](/api/Vercel.AI/GenerateSpeechOptions/) | Speech options. |
| [GenerateTextEndEvent](/api/Vercel.AI/GenerateTextEndEvent/) | The event of a finished generateText or streamText call. Maps to GenerateTextEndEvent and StreamTextEndEvent. |
| [GenerateTextInclude](/api/Vercel.AI/GenerateTextInclude/) | What generateText keeps of each step. Large payloads, such as base64-encoded images, can cause memory issues. Maps to GenerateTextInclude. |
| [GenerateTextOptions](/api/Vercel.AI/GenerateTextOptions/) | Options for GenerateTextAsync(GenerateTextOptions, CancellationToken). Property names follow generateText. |
| [GenerateTextResult](/api/Vercel.AI/GenerateTextResult/) | Result of generateText. |
| [GenerateTextResult&lt;TOutput&gt;](/api/Vercel.AI/GenerateTextResult-1/) | Result of generateText whose parsed output has the type of the OutputSpec&lt;TOutput&gt; of the call. Maps to GenerateTextResult&lt;TOOLS, OUTPUT&gt;. |
| [GenerateTextStartEvent](/api/Vercel.AI/GenerateTextStartEvent/) | Passed to OnStart when the generation begins, before any model call. Maps to GenerateTextStartEvent. |
| [GenerateTextStepErrorEvent](/api/Vercel.AI/GenerateTextStepErrorEvent/) | Passed to OnStepError when a step that started fails before it produces a step result. Carries the step start event of the failed step and the error. Maps to GenerateTextStepErrorEvent. |
| [GenerateTextStepStartEvent](/api/Vercel.AI/GenerateTextStepStartEvent/) | Passed to OnStepStart when a step begins, before the provider is called. Maps to GenerateTextStepStartEvent. |
| [GenerateVideoOptions](/api/Vercel.AI/GenerateVideoOptions/) | Video options. |
| [ImageCapabilities](/api/Vercel.AI/ImageCapabilities/) | Upstream ModelCapabilities.image. Not sealed: a provider derives its own type to expose the extra fields its catalog declares, and its lookup returns that instance, so a caller reads them with a cast. |
| [ImageModelMiddleware](/api/Vercel.AI/ImageModelMiddleware/) | Passes every operation through. Override what the middleware changes. |
| [ImageModelMiddlewareExtensions](/api/Vercel.AI/ImageModelMiddlewareExtensions/) | Wraps an image model with middleware. Maps to wrapImageModel. |
| [ImageModelWrapContext](/api/Vercel.AI/ImageModelWrapContext/) | What wrapGenerate receives for an image model: the call after transformParams, the model, and the way to continue. |
| [LanguageCapabilities](/api/Vercel.AI/LanguageCapabilities/) | Upstream ModelCapabilities.language. Not sealed: a provider derives its own type to expose the extra fields its catalog declares, and its lookup returns that instance, so a caller reads them with a cast. |
| [LanguageInputCapabilities](/api/Vercel.AI/LanguageInputCapabilities/) | Upstream ModelCapabilities.language.inputs. |
| [LanguageModelCallEndEvent](/api/Vercel.AI/LanguageModelCallEndEvent/) | Passed to OnLanguageModelCallEnd after a provider model call returns. |
| [LanguageModelCallStartEvent](/api/Vercel.AI/LanguageModelCallStartEvent/) | Passed to OnLanguageModelCallStart before the model is called. |
| [LanguageModelMiddleware](/api/Vercel.AI/LanguageModelMiddleware/) | Passes every operation through. Override what the middleware changes. |
| [LanguageModelMiddlewareExtensions](/api/Vercel.AI/LanguageModelMiddlewareExtensions/) | Wraps a language model with middleware. Maps to wrapLanguageModel. |
| [LanguageModelRequestMetadata](/api/Vercel.AI/LanguageModelRequestMetadata/) | Metadata for a language model request. Maps to LanguageModelRequestMetadata. |
| [LanguageModelResponseMetadata](/api/Vercel.AI/LanguageModelResponseMetadata/) | Metadata for a language model response, as the finish-step part carries it. Maps to Omit&lt;LanguageModelResponseMetadata, 'messages' \| 'body'&gt;. |
| [LanguageModelWrapContext](/api/Vercel.AI/LanguageModelWrapContext/) | What wrapGenerate and wrapStream receive: the call options, the model, and both ways to continue. |
| [LanguageReasoningCapabilities](/api/Vercel.AI/LanguageReasoningCapabilities/) | Upstream ModelCapabilities.language.reasoning. |
| [LanguageSamplingCapabilities](/api/Vercel.AI/LanguageSamplingCapabilities/) | Upstream ModelCapabilities.language.sampling. |
| [LanguageToolCapabilities](/api/Vercel.AI/LanguageToolCapabilities/) | Upstream ModelCapabilities.language.tools. |
| [ModelCapabilities](/api/Vercel.AI/ModelCapabilities/) | Model metadata shared by provider implementations and generated documentation. Upstream ModelCapabilities. These declarations describe the capabilities exposed by the provider. They do not introduce validation or change request behavior. A null section is undeclared, not explicitly unsupported. |
| [ModelCapability](/api/Vercel.AI/ModelCapability/) | Support declared by a provider's model catalog. Upstream ModelCapability (boolean \| 'unknown' \| { condition: string }). Unknown is distinct from unsupported. A condition describes when support is available; it is documentation, not an expression to execute. |
| [ModelEntry&lt;TRequestConfig&gt;](/api/Vercel.AI/ModelEntry-1/) | One provider-owned model record, which can declare several operations. Upstream ModelEntry&lt;RequestConfig&gt;. TRequestConfig is a provider-defined type for request encoding and defaults. Feature support belongs in Capabilities, including provider-specific features. |
| [ModelProviderOptions](/api/Vercel.AI/ModelProviderOptions/) | Per-model support for the options in the provider's ProviderOptionDefinitions, keyed by the same sections and option names. Upstream ModelProviderOptions. |
| [OutputChunkTimingStats](/api/Vercel.AI/OutputChunkTimingStats/) | Timing statistics for the gaps between generated output chunks, in milliseconds. |
| [OutputSpec](/api/Vercel.AI/OutputSpec/) | Structured output selector. Maps to Output. |
| [OutputSpec&lt;TOutput&gt;](/api/Vercel.AI/OutputSpec-1/) | Structured output selector whose complete output is deserialized to TOutput. Maps to Output&lt;OUTPUT&gt;. |
| [PingPart](/api/Vercel.AI/PingPart/) | A transient provider heartbeat. It contains no generated content, does not reset model-output timeouts, and is omitted from UI message streams. Providers may require an explicit opt-in. Maps to TextStreamPingPart. |
| [PrepareStepContext](/api/Vercel.AI/PrepareStepContext/) | Context passed to prepareStep. |
| [PrepareStepUpdate](/api/Vercel.AI/PrepareStepUpdate/) | Optional changes applied before a step. |
| [ProviderOptionDefinition](/api/Vercel.AI/ProviderOptionDefinition/) | A provider option, declared once at the provider level. Upstream ProviderOptionDefinition. |
| [ProviderOptionDefinitions](/api/Vercel.AI/ProviderOptionDefinitions/) | The provider options a provider accepts, grouped by the operation they configure. Upstream ProviderOptionDefinitions. Section names match ModelCapabilities; option names match the keys accepted under providerOptions.&lt;provider&gt; for that operation. |
| [ProviderRegistry](/api/Vercel.AI/ProviderRegistry/) | Looks up provider models by provider:model ids. Maps to createProviderRegistry. Everything after the first separator is the model id, so model ids may contain the separator. |
| [RawPart](/api/Vercel.AI/RawPart/) | A raw chunk of the provider stream. It appears only when RawChunks is set. |
| [RealtimeAudioEnvironment](/api/Vercel.AI/RealtimeAudioEnvironment/) | The browser audio APIs BrowserRealtimeAudio and BrowserRealtimeLiveWebSocket use: new AudioContext({ sampleRate }) and navigator.mediaDevices.getUserMedia({ audio: true }). They have no .NET counterpart, so the host supplies them. |
| [RealtimeBlob](/api/Vercel.AI/RealtimeBlob/) | A binary WebSocket message whose text is decoded on demand. Stands in for the JavaScript Blob that a browser WebSocket delivers. |
| [RealtimeCapabilities](/api/Vercel.AI/RealtimeCapabilities/) | Upstream ModelCapabilities.realtime. |
| [RealtimeCommand](/api/Vercel.AI/RealtimeCommand/) | The command a RealtimeCommandTracker completed. |
| [RealtimeCommandTracker](/api/Vercel.AI/RealtimeCommandTracker/) | Attempt-local ACK correlation; unresolved commands are never evicted. Maps to RealtimeCommandTracker. |
| [RealtimeConnection](/api/Vercel.AI/RealtimeConnection/) | A server-owned realtime connection opened by ConnectAsync(ConnectRealtimeOptions). Maps to RealtimeConnection. |
| [RealtimeConnectionCloseOptions](/api/Vercel.AI/RealtimeConnectionCloseOptions/) | The options of CloseAsync(RealtimeConnectionCloseOptions). Maps to close({ timeoutMs }). |
| [RealtimeConnectOptions](/api/Vercel.AI/RealtimeConnectOptions/) | Arguments of Connect(RealtimeConnectOptions). Maps to connect options. |
| [RealtimeDataChannelMessage](/api/Vercel.AI/RealtimeDataChannelMessage/) | A message received on a data channel: text, bytes or a RealtimeBlob. Stands in for the data of a MessageEvent. |
| [RealtimeEventChannel](/api/Vercel.AI/RealtimeEventChannel/) | One codec queue per connection; retired connections cannot deliver late work. Maps to RealtimeEventChannel. |
| [RealtimeEventChannelOptions](/api/Vercel.AI/RealtimeEventChannelOptions/) | The options of a RealtimeEventChannel. Maps to the constructor options of RealtimeEventChannel. |
| [RealtimeEventReducer](/api/Vercel.AI/RealtimeEventReducer/) | Folds normalized server events into UI messages. Maps to RealtimeEventReducer. |
| [RealtimeReducerEffect](/api/Vercel.AI/RealtimeReducerEffect/) | An effect the caller must run after a reduction. Maps to RealtimeReducerEffect. |
| [RealtimeReduction](/api/Vercel.AI/RealtimeReduction/) | The result of ReduceServerEventAsync(RealtimeState, RealtimeModelV4ServerEvent). |
| [RealtimeSessionApi](/api/Vercel.AI/RealtimeSessionApi/) | Application endpoints for token, SDP, provider-managed, or relay connections. Maps to RealtimeSessionOptions.api. |
| [RealtimeSessionOptions](/api/Vercel.AI/RealtimeSessionOptions/) | Maps to RealtimeSessionOptions. |
| [RealtimeSessionState](/api/Vercel.AI/RealtimeSessionState/) | Session-level state of a realtime conversation. Maps to RealtimeSessionState. |
| [RealtimeSetupResponse](/api/Vercel.AI/RealtimeSetupResponse/) | Response shape for the realtime setup/token endpoint. Maps to RealtimeSetupResponse. |
| [RealtimeSetupValidator](/api/Vercel.AI/RealtimeSetupValidator/) | Validates the realtime setup response. Maps to validate-realtime-setup.ts. |
| [RealtimeState](/api/Vercel.AI/RealtimeState/) | The state a RealtimeEventReducer folds events into. Maps to RealtimeState. |
| [RealtimeToolCall](/api/Vercel.AI/RealtimeToolCall/) | A tool call the model requested. Maps to toolCall of onToolCall. |
| [RealtimeToolCallArgs](/api/Vercel.AI/RealtimeToolCallArgs/) | The argument of onToolCall. Maps to { toolCall }. |
| [RealtimeToolDefinitions](/api/Vercel.AI/RealtimeToolDefinitions/) | Converts a tool set into realtime session tool definitions. Maps to experimental_getRealtimeToolDefinitions. |
| [RealtimeToolOutput](/api/Vercel.AI/RealtimeToolOutput/) | The output of a tool call. Maps to RealtimeToolOutput. |
| [RealtimeToolOutputResult](/api/Vercel.AI/RealtimeToolOutputResult/) | The result of AddToolOutput(RealtimeState, string, JsonElement). |
| [RealtimeTrackEvent](/api/Vercel.AI/RealtimeTrackEvent/) | A remote track. Maps to the RTCTrackEvent of ontrack. |
| [RealtimeWebRTCEnvironment](/api/Vercel.AI/RealtimeWebRTCEnvironment/) | The browser APIs BrowserRealtimeWebRTC uses: RTCPeerConnection, navigator.mediaDevices.getUserMedia, the audio element and fetch. They have no .NET counterpart, so the host supplies them. |
| [RealtimeWebSocketCloseEvent](/api/Vercel.AI/RealtimeWebSocketCloseEvent/) | How a socket closed. Maps to CloseEvent. |
| [RealtimeWebSocketMessage](/api/Vercel.AI/RealtimeWebSocketMessage/) | A message received from a socket. Exactly one of the properties is set. Maps to MessageEvent.data. |
| [ReasoningDeltaPart](/api/Vercel.AI/ReasoningDeltaPart/) | Reasoning delta. Maps to reasoning-delta. |
| [ReasoningEndPart](/api/Vercel.AI/ReasoningEndPart/) | A reasoning block ended. Maps to reasoning-end. |
| [ReasoningFilePart](/api/Vercel.AI/ReasoningFilePart/) | A file the model generated as part of its reasoning. A URL has been downloaded by the time this part is emitted. Maps to the reasoning-file stream part. |
| [ReasoningStartPart](/api/Vercel.AI/ReasoningStartPart/) | A reasoning block started. Maps to reasoning-start. |
| [RequestOrigin](/api/Vercel.AI/RequestOrigin/) | Removes credentials, paths, queries, and fragments of a request URL before telemetry. Maps to telemetry/get-request-origin.ts. |
| [RerankingCapabilities](/api/Vercel.AI/RerankingCapabilities/) | Upstream ModelCapabilities.reranking. Not sealed: a provider derives its own type to expose the extra fields its catalog declares, and its lookup returns that instance, so a caller reads them with a cast. |
| [RerankingDocumentCapabilities](/api/Vercel.AI/RerankingDocumentCapabilities/) | Upstream ModelCapabilities.reranking.documents. |
| [RerankOptions](/api/Vercel.AI/RerankOptions/) | Rerank options. |
| [ResetStepPart](/api/Vercel.AI/ResetStepPart/) | Discards the parts received since the most recent StartStepPart. It comes before the replacement output of an interrupted step attempt. Maps to TextStreamResetStepPart. |
| [SimulateStreamingMiddleware](/api/Vercel.AI/SimulateStreamingMiddleware/) | Turns a non-streaming model into a stream of one call. Maps to simulateStreamingMiddleware. |
| [SourcePart](/api/Vercel.AI/SourcePart/) | A cited source. |
| [SpeechCapabilities](/api/Vercel.AI/SpeechCapabilities/) | Upstream ModelCapabilities.speech. Not sealed: a provider derives its own type to expose the extra fields its catalog declares, and its lookup returns that instance, so a caller reads them with a cast. |
| [SpeechTranslationCapabilities](/api/Vercel.AI/SpeechTranslationCapabilities/) | Upstream ModelCapabilities.speechTranslation. |
| [StartPart](/api/Vercel.AI/StartPart/) | The full stream started. It is the first part of the stream. |
| [StartStepPart](/api/Vercel.AI/StartStepPart/) | A step started. It comes before the parts of that step. |
| [SteeringMessagePart](/api/Vercel.AI/SteeringMessagePart/) | Experimental. A steering message that was added to the run before the step with the given number. Streamed before the output of that step. Maps to the steering-message stream part. StreamText emits it when it delivers a message sent with ExperimentalSteering. |
| [StepFinishPart](/api/Vercel.AI/StepFinishPart/) | A step finished. |
| [StepModel](/api/Vercel.AI/StepModel/) | Information about the model that produced a step. Maps to the model object of StepResult. |
| [StepPerformance](/api/Vercel.AI/StepPerformance/) | Performance metrics for one step. Maps to StepResultPerformance. |
| [StepResponse](/api/Vercel.AI/StepResponse/) | Response information of one step. Maps to LanguageModelResponseMetadata &amp; { messages, body? } on StepResult.response. |
| [StepResult](/api/Vercel.AI/StepResult/) | One language-model step, including any tool results from that step. |
| [StopCondition](/api/Vercel.AI/StopCondition/) | Stops the tool loop. The default for generateText is IsStepCount(int) of 1. |
| [StopWhen](/api/Vercel.AI/StopWhen/) | Stop-condition factories. Maps to isStepCount, hasToolCall, and isLoopFinished. |
| [StreamAbortContext](/api/Vercel.AI/StreamAbortContext/) | Passed to OnAbort. |
| [StreamTextChunkEvent](/api/Vercel.AI/StreamTextChunkEvent/) | Passed to OnChunk. Maps to the event of onChunk. |
| [StreamTextInclude](/api/Vercel.AI/StreamTextInclude/) | What streamText keeps of the request and the provider stream. Maps to StreamTextInclude. |
| [StreamTextOnErrorResult](/api/Vercel.AI/StreamTextOnErrorResult/) | The result of OnErrorRetry. Maps to { retry?: boolean }. |
| [StreamTextOptions](/api/Vercel.AI/StreamTextOptions/) | Options for StreamTextAsync(StreamTextOptions, CancellationToken). |
| [StreamTextResult](/api/Vercel.AI/StreamTextResult/) | Result of streamText. Enumerating Stream(CancellationToken) or awaiting Text consumes the same buffered events. |
| [StreamTextResult&lt;TOutput&gt;](/api/Vercel.AI/StreamTextResult-1/) | Result of streamText whose parsed output has the type of the OutputSpec&lt;TOutput&gt; of the call. Maps to StreamTextResult&lt;TOOLS, OUTPUT&gt;. |
| [StreamTextSingleConsumerResult](/api/Vercel.AI/StreamTextSingleConsumerResult/) | A single-consumer view of a text generation, without replay or final content members. Maps to StreamTextSingleConsumerResult. Choose one stream projection. A second one throws. |
| [StreamTextTransformOptions](/api/Vercel.AI/StreamTextTransformOptions/) | The options a StreamTextTransform receives. Maps to the argument of StreamTextTransform. |
| [TelemetryErrorEvent](/api/Vercel.AI/TelemetryErrorEvent/) | The event an integration receives in OnError. Upstream passes the plain object { callId, error, aiVersion } to onError; the port needs a type for it. |
| [TelemetryOptions](/api/Vercel.AI/TelemetryOptions/) | Telemetry configuration. Maps to TelemetryOptions in telemetry/telemetry-options.ts. |
| [TelemetryRegistry](/api/Vercel.AI/TelemetryRegistry/) | Globally registered telemetry integrations. Maps to telemetry-registry.ts and globalThis.AI_SDK_TELEMETRY_INTEGRATIONS. |
| [TelemetryTracingChannelMessage](/api/Vercel.AI/TelemetryTracingChannelMessage/) | The value a tracing channel subscriber receives. Maps to TelemetryTracingChannelMessage. Result and Error are set before the asyncEnd and error events, like the context object of a Node tracing channel. |
| [TelemetryTracingEventType](/api/Vercel.AI/TelemetryTracingEventType/) | The kinds of span the tracing channel publishes. Maps to TelemetryTracingEventType. |
| [TextDeltaPart](/api/Vercel.AI/TextDeltaPart/) | Text delta. Maps to text-delta. |
| [TextEndPart](/api/Vercel.AI/TextEndPart/) | A text block ended. Maps to text-end. |
| [TextStartPart](/api/Vercel.AI/TextStartPart/) | A text block started. Maps to text-start. |
| [TextStreamPart](/api/Vercel.AI/TextStreamPart/) | A part of the streamText full stream. |
| [Tool](/api/Vercel.AI/Tool/) | A tool the model can call. Maps to tool(). |
| [ToolApprovalRequestPart](/api/Vercel.AI/ToolApprovalRequestPart/) | A tool call needs approval before it runs. Maps to the tool-approval-request stream part. |
| [ToolApprovalResponsePart](/api/Vercel.AI/ToolApprovalResponsePart/) | A tool approval request was answered. Maps to the tool-approval-response stream part. |
| [ToolCallPart](/api/Vercel.AI/ToolCallPart/) | A tool call. |
| [ToolErrorPart](/api/Vercel.AI/ToolErrorPart/) | A tool call failed or was denied. A successful call is a ToolResultPart. |
| [ToolExecutionEndEvent](/api/Vercel.AI/ToolExecutionEndEvent/) | Passed to OnToolExecutionEnd after a tool ran. |
| [ToolExecutionOptions](/api/Vercel.AI/ToolExecutionOptions/) | The options a tool receives when it runs. Maps to the second argument of execute. |
| [ToolExecutionStartEvent](/api/Vercel.AI/ToolExecutionStartEvent/) | Passed to OnToolExecutionStart before a tool runs. |
| [ToolInputAvailableOptions](/api/Vercel.AI/ToolInputAvailableOptions/) | The options of OnInputAvailable. Maps to { input } &amp; ToolExecutionOptions. |
| [ToolInputDeltaOptions](/api/Vercel.AI/ToolInputDeltaOptions/) | The options of OnInputDelta. Maps to { inputTextDelta } &amp; ToolExecutionOptions. |
| [ToolInputDeltaPart](/api/Vercel.AI/ToolInputDeltaPart/) | A streamed tool-input fragment. |
| [ToolInputEndPart](/api/Vercel.AI/ToolInputEndPart/) | The model finished streaming tool input. |
| [ToolInputExample](/api/Vercel.AI/ToolInputExample/) | One example input of a tool. Maps to { input: JSONObject } in inputExamples. |
| [ToolInputStartPart](/api/Vercel.AI/ToolInputStartPart/) | The model started streaming tool input. |
| [ToolOutputDeniedPart](/api/Vercel.AI/ToolOutputDeniedPart/) | A tool call was denied, so its tool did not run. Maps to the tool-output-denied stream part. |
| [ToolResultPart](/api/Vercel.AI/ToolResultPart/) | A tool result. |
| [TracingChannel](/api/Vercel.AI/TracingChannel/) | The telemetry tracing channel. Maps to telemetry/tracing-channel.ts. Upstream publishes on a Node diagnostics_channel tracing channel. The port publishes on a DiagnosticListener with the same name, one event per sub-channel of the tracing channel: start, end, asyncStart, asyncEnd and error. Each event value is a TelemetryTracingChannelMessage. |
| [TracingChannelStepEvent](/api/Vercel.AI/TracingChannelStepEvent/) | The event of a step span. Upstream publishes the object literal { callId, stepNumber }, which needs a type here. |
| [TranscribeOptions](/api/Vercel.AI/TranscribeOptions/) | Transcription options. |
| [TranscriptionCapabilities](/api/Vercel.AI/TranscriptionCapabilities/) | Upstream ModelCapabilities.transcription. Not sealed: a provider derives its own type to expose the extra fields its catalog declares, and its lookup returns that instance, so a caller reads them with a cast. |
| [TranslateOptions](/api/Vercel.AI/TranslateOptions/) | Speech translation options. |
| [VideoCapabilities](/api/Vercel.AI/VideoCapabilities/) | Upstream ModelCapabilities.video. Not sealed: a provider derives its own type to expose the extra fields its catalog declares, and its lookup returns that instance, so a caller reads them with a cast. |
| [VideoInputCapabilities](/api/Vercel.AI/VideoInputCapabilities/) | Upstream ModelCapabilities.video.inputs. |
| [WrapProvider](/api/Vercel.AI/WrapProvider/) | Wraps the models of a provider with middleware. Maps to wrapProvider. |

## Structs

| Type | Summary |
| --- | --- |
| [EnrichedStreamPart](/api/Vercel.AI/EnrichedStreamPart/) | A stream part with the partial output that it produces, as the element transform reads it. Maps to EnrichedStreamPart. |

## Interfaces

| Type | Summary |
| --- | --- |
| [IAgent](/api/Vercel.AI/IAgent/) | An agent that streams a reply to model messages. Maps to the Agent interface. |
| [IAgent&lt;TCallOptions&gt;](/api/Vercel.AI/IAgent-1/) | An agent that streams a reply to model messages and takes call options. Maps to the Agent interface with a CALL_OPTIONS type. |
| [IAiClient](/api/Vercel.AI/IAiClient/) | Core AI SDK client. Maps to the ai package functions. |
| [IAiTelemetry](/api/Vercel.AI/IAiTelemetry/) | Telemetry hook invoked around generate and stream calls. |
| [IBrowserRealtimeAudio](/api/Vercel.AI/IBrowserRealtimeAudio/) | Microphone capture and speaker playback. Maps to BrowserRealtimeAudio. .NET has no browser audio stack, so the host supplies the implementation through AudioFactory. |
| [IBrowserRealtimeTransport](/api/Vercel.AI/IBrowserRealtimeTransport/) | The WebSocket transport of a realtime session. Maps to the public surface of BrowserRealtimeTransport. It is an interface so a session can run over a test transport, as upstream mocks the module. |
| [IDurableTelemetry](/api/Vercel.AI/IDurableTelemetry/) | The durable hook of a telemetry integration. Maps to the type of experimental_durable in Telemetry. |
| [IEmbeddingModelMiddleware](/api/Vercel.AI/IEmbeddingModelMiddleware/) | Embedding-model middleware. Maps to EmbeddingModelMiddleware. |
| [IExecuteLanguageModelCall](/api/Vercel.AI/IExecuteLanguageModelCall/) | The wrapper an integration provides as ExecuteLanguageModelCall. Upstream types it as a generic function, which a C# delegate property cannot express. |
| [IExecuteTool](/api/Vercel.AI/IExecuteTool/) | The wrapper an integration provides as ExecuteTool. Upstream types it as a generic function, which a C# delegate property cannot express. |
| [IImageModelMiddleware](/api/Vercel.AI/IImageModelMiddleware/) | Image-model middleware. Maps to ImageModelMiddleware. |
| [ILanguageModelMiddleware](/api/Vercel.AI/ILanguageModelMiddleware/) | Language-model middleware. Maps to LanguageModelMiddleware. |
| [IOperationEndEvent](/api/Vercel.AI/IOperationEndEvent/) | An event passed to OnEnd when an operation completes. Stands in for the OperationEndEvent union in telemetry/telemetry.ts, which C# cannot express. |
| [IOperationStartEvent](/api/Vercel.AI/IOperationStartEvent/) | An event passed to OnStart when an operation begins. Stands in for the OperationStartEvent union in telemetry/telemetry.ts, which C# cannot express. |
| [IRealtimeAudioBuffer](/api/Vercel.AI/IRealtimeAudioBuffer/) | A buffer of samples. Stands in for the browser AudioBuffer. |
| [IRealtimeAudioContext](/api/Vercel.AI/IRealtimeAudioContext/) | An audio graph. Stands in for the browser AudioContext. |
| [IRealtimeAudioElement](/api/Vercel.AI/IRealtimeAudioElement/) | The audio output. Stands in for the browser HTMLAudioElement. |
| [IRealtimeAudioNode](/api/Vercel.AI/IRealtimeAudioNode/) | A node of an audio graph. Stands in for the browser AudioNode. |
| [IRealtimeBufferSourceNode](/api/Vercel.AI/IRealtimeBufferSourceNode/) | Plays one buffer. Stands in for the browser AudioBufferSourceNode. |
| [IRealtimeDataChannel](/api/Vercel.AI/IRealtimeDataChannel/) | A data channel. Stands in for the browser RTCDataChannel. |
| [IRealtimeMediaStream](/api/Vercel.AI/IRealtimeMediaStream/) | A set of tracks. Stands in for the browser MediaStream. |
| [IRealtimeMediaStreamTrack](/api/Vercel.AI/IRealtimeMediaStreamTrack/) | An audio track. Stands in for the browser MediaStreamTrack, which has no .NET counterpart. |
| [IRealtimePeerConnection](/api/Vercel.AI/IRealtimePeerConnection/) | A peer connection. Stands in for the browser RTCPeerConnection. |
| [IRealtimeRtpSender](/api/Vercel.AI/IRealtimeRtpSender/) | The sender of a peer connection. Stands in for the browser RTCRtpSender. |
| [IRealtimeScriptProcessorNode](/api/Vercel.AI/IRealtimeScriptProcessorNode/) | Receives microphone samples. Stands in for the browser ScriptProcessorNode. |
| [IRealtimeWebSocket](/api/Vercel.AI/IRealtimeWebSocket/) | The WebSocket a BrowserRealtimeTransport drives. Stands in for the browser WebSocket: the handlers are the onopen, onmessage, onerror and onclose properties. |
| [ITelemetry](/api/Vercel.AI/ITelemetry/) | Implement this interface to create custom telemetry integrations. A callback is optional: return null from a property to skip it. Maps to Telemetry in telemetry/telemetry.ts. Only onStart, onObjectStepStart, onObjectStepEnd and the text generation callbacks ( onStepStart, onLanguageModelCallStart, onLanguageModelCallEnd, onToolExecutionStart, onToolExecutionEnd, onStepEnd, onEnd, onAbort and onError) and the extract and decide callbacks are ported so far. |

## Enums

| Type | Summary |
| --- | --- |
| [DurableTelemetryPhase](/api/Vercel.AI/DurableTelemetryPhase/) | Whether a durable event is reported live from a step or replayed after the run completed. Maps to the phase of DurableTelemetryEventContext. |
| [LanguageModelCallType](/api/Vercel.AI/LanguageModelCallType/) | Whether a call is a generate or a stream call. Maps to the type argument of transformParams. |
| [RealtimeAudioContextState](/api/Vercel.AI/RealtimeAudioContextState/) | The state of an IRealtimeAudioContext. Maps to AudioContext.state. |
| [RealtimeDataChannelState](/api/Vercel.AI/RealtimeDataChannelState/) | The state of a data channel. Maps to RTCDataChannel.readyState. |
| [RealtimeFinalization](/api/Vercel.AI/RealtimeFinalization/) | How a realtime session ended. Maps to the finalization union of RealtimeSessionState. |
| [RealtimeIceConnectionState](/api/Vercel.AI/RealtimeIceConnectionState/) | The ICE state of a peer connection. Maps to RTCPeerConnection.iceConnectionState. |
| [RealtimeIceGatheringState](/api/Vercel.AI/RealtimeIceGatheringState/) | The ICE gathering state. Maps to RTCPeerConnection.iceGatheringState. |
| [RealtimeMediaStreamTrackState](/api/Vercel.AI/RealtimeMediaStreamTrackState/) | The state of a media track. Maps to MediaStreamTrack.readyState. |
| [RealtimePeerConnectionState](/api/Vercel.AI/RealtimePeerConnectionState/) | The state of a peer connection. Maps to RTCPeerConnection.connectionState. |
| [RealtimeStatus](/api/Vercel.AI/RealtimeStatus/) | The status of a realtime connection. Maps to RealtimeStatus. |
| [RealtimeWebSocketReadyState](/api/Vercel.AI/RealtimeWebSocketReadyState/) | The state of a IRealtimeWebSocket. Maps to WebSocket.readyState. |

## Delegates

| Type | Summary |
| --- | --- |
| [BrowserRealtimeAudioFactory](/api/Vercel.AI/BrowserRealtimeAudioFactory/) | Creates the audio of a session. Maps to new BrowserRealtimeAudio(options). |
| [BrowserRealtimeTransportFactory](/api/Vercel.AI/BrowserRealtimeTransportFactory/) | Creates the transport of a session. Maps to new BrowserRealtimeTransport(options). |
| [StreamTextTransform](/api/Vercel.AI/StreamTextTransform/) | A transformation that is applied to the stream of parts. It receives the stream and returns the transformed stream. The transformation must maintain the stream structure for StreamTextAsync to work correctly. Maps to StreamTextTransform. |
