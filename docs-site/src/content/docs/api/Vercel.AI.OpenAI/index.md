---
title: "Vercel.AI.OpenAI"
description: "OpenAI Chat Completions, Responses, images, speech, and transcription."
editUrl: false
sidebar:
  label: "Vercel.AI.OpenAI"
---

[API reference](/api/)

OpenAI Chat Completions, Responses, images, speech, and transcription.

## Classes

| Type | Summary |
| --- | --- |
| [OpenAIApplyPatchInput](/api/Vercel.AI.OpenAI/OpenAIApplyPatchInput/) | The input the model sends to the apply_patch tool. |
| [OpenAIApplyPatchOperation](/api/Vercel.AI.OpenAI/OpenAIApplyPatchOperation/) | A patch operation of the apply_patch tool: create_file, delete_file, or update_file. |
| [OpenAIApplyPatchOutput](/api/Vercel.AI.OpenAI/OpenAIApplyPatchOutput/) | The output of the apply_patch tool, what the application sends back. |
| [OpenAIApplyPatchToolOptions](/api/Vercel.AI.OpenAI/OpenAIApplyPatchToolOptions/) | Options of ApplyPatch(OpenAIApplyPatchToolOptions). |
| [OpenAIApproximateLocation](/api/Vercel.AI.OpenAI/OpenAIApproximateLocation/) | An approximate user location for the OpenAI web search tools. |
| [OpenAIBatchApi](/api/Vercel.AI.OpenAI/OpenAIBatchApi/) | OpenAI Batch API. Starts, reads, cancels, and lists Responses batches, and downloads their results. |
| [OpenAIBatchProviderOptions](/api/Vercel.AI.OpenAI/OpenAIBatchProviderOptions/) | OpenAI batch options. Assign it to ProviderOptions as it is. Maps to openaiBatchProviderOptionsSchema. |
| [OpenAICallWarning](/api/Vercel.AI.OpenAI/OpenAICallWarning/) | A warning produced while preparing an OpenAI request. |
| [OpenAIChatLanguageModel](/api/Vercel.AI.OpenAI/OpenAIChatLanguageModel/) | OpenAI Chat Completions language model. |
| [OpenAIChatMessageOptions](/api/Vercel.AI.OpenAI/OpenAIChatMessageOptions/) | The openai provider options of a chat message. Assign it to the ProviderOptions of a message as it is. |
| [OpenAIChatMessageResult](/api/Vercel.AI.OpenAI/OpenAIChatMessageResult/) | Chat Completions messages and the warnings produced while converting them. |
| [OpenAIChatMessages](/api/Vercel.AI.OpenAI/OpenAIChatMessages/) | Converts prompts into OpenAI Chat Completions messages. |
| [OpenAIChatPrediction](/api/Vercel.AI.OpenAI/OpenAIChatPrediction/) | A predicted output of the Chat API. Maps to the prediction option. |
| [OpenAIChatPreparedRequest](/api/Vercel.AI.OpenAI/OpenAIChatPreparedRequest/) | Chat Completions request body and the warnings produced while building it. |
| [OpenAIChatPromptMessage](/api/Vercel.AI.OpenAI/OpenAIChatPromptMessage/) | One prompt message converted into an OpenAI chat message. |
| [OpenAIChatPromptPart](/api/Vercel.AI.OpenAI/OpenAIChatPromptPart/) | One user or assistant content part. |
| [OpenAIChatToolPreparation](/api/Vercel.AI.OpenAI/OpenAIChatToolPreparation/) | Chat Completions tools and tool choice. |
| [OpenAIChatTools](/api/Vercel.AI.OpenAI/OpenAIChatTools/) | Prepares Chat Completions function tools. |
| [OpenAIChunkingStrategy](/api/Vercel.AI.OpenAI/OpenAIChunkingStrategy/) | Controls how the audio is split into chunks before transcription. Leave the properties unset to send auto; set any of them to send a server_vad object. Maps to chunkingStrategy. |
| [OpenAICodeInterpreterToolOptions](/api/Vercel.AI.OpenAI/OpenAICodeInterpreterToolOptions/) | Options of CodeInterpreter(OpenAICodeInterpreterToolOptions). ContainerId and FileIds are alternatives; with neither the container is created automatically. |
| [OpenAICompletionLanguageModel](/api/Vercel.AI.OpenAI/OpenAICompletionLanguageModel/) | OpenAI legacy completions language model. |
| [OpenAICompletionPreparedRequest](/api/Vercel.AI.OpenAI/OpenAICompletionPreparedRequest/) | Completion request body and warnings. |
| [OpenAICompletionPrompt](/api/Vercel.AI.OpenAI/OpenAICompletionPrompt/) | A completion prompt and its default stop sequences. |
| [OpenAIComputerAction](/api/Vercel.AI.OpenAI/OpenAIComputerAction/) | One UI action of the computer tool. Type says which members are set: click, double_click, drag, keypress, move, screenshot, scroll, type, or wait. |
| [OpenAIComputerInput](/api/Vercel.AI.OpenAI/OpenAIComputerInput/) | The input the model sends to the computer tool. |
| [OpenAIComputerOutput](/api/Vercel.AI.OpenAI/OpenAIComputerOutput/) | The output of the computer tool, what the application sends back. |
| [OpenAIComputerPoint](/api/Vercel.AI.OpenAI/OpenAIComputerPoint/) | A point of the path of a drag OpenAIComputerAction. |
| [OpenAIComputerSafetyCheck](/api/Vercel.AI.OpenAI/OpenAIComputerSafetyCheck/) | A safety check of the computer tool. |
| [OpenAIComputerScreenshot](/api/Vercel.AI.OpenAI/OpenAIComputerScreenshot/) | A screenshot of the computer tool. It needs ImageUrl or FileId. |
| [OpenAIComputerToolOptions](/api/Vercel.AI.OpenAI/OpenAIComputerToolOptions/) | Options of Computer(OpenAIComputerToolOptions). |
| [OpenAICustomToolOptions](/api/Vercel.AI.OpenAI/OpenAICustomToolOptions/) | Options of CustomTool(OpenAICustomToolOptions). |
| [OpenAIDecisionModel](/api/Vercel.AI.OpenAI/OpenAIDecisionModel/) | Answers questions through the OpenAI Decisions API (POST /decisions). |
| [OpenAIDecisionModelOptions](/api/Vercel.AI.OpenAI/OpenAIDecisionModelOptions/) | OpenAI decision options. Assign it to ProviderOptions as it is. Maps to OpenAIDecisionModelOptions. |
| [OpenAIEmbeddingCallResult](/api/Vercel.AI.OpenAI/OpenAIEmbeddingCallResult/) | Embedding vectors plus the raw response. |
| [OpenAIEmbeddingModel](/api/Vercel.AI.OpenAI/OpenAIEmbeddingModel/) | OpenAI embeddings model. |
| [OpenAIEmbeddingModelOptions](/api/Vercel.AI.OpenAI/OpenAIEmbeddingModelOptions/) | OpenAI embedding options. Assign it to ProviderOptions as it is. Maps to OpenAIEmbeddingModelOptions. |
| [OpenAIFileDeleteResult](/api/Vercel.AI.OpenAI/OpenAIFileDeleteResult/) | Result of DeleteAsync(OpenAIFileReference, CancellationToken). |
| [OpenAIFileDownload](/api/Vercel.AI.OpenAI/OpenAIFileDownload/) | Result of DownloadAsync(OpenAIFileReference, CancellationToken). |
| [OpenAIFileMetadata](/api/Vercel.AI.OpenAI/OpenAIFileMetadata/) | Metadata returned by the OpenAI Files API. |
| [OpenAIFileReference](/api/Vercel.AI.OpenAI/OpenAIFileReference/) | A file reference that carries an OpenAI file id. |
| [OpenAIFileSearchFilter](/api/Vercel.AI.OpenAI/OpenAIFileSearchFilter/) | A file search filter: a comparison (Key, Type, one value) or a compound (and/or over Filters). |
| [OpenAIFileSearchToolOptions](/api/Vercel.AI.OpenAI/OpenAIFileSearchToolOptions/) | Options of FileSearch(OpenAIFileSearchToolOptions). |
| [OpenAIFilesOptions](/api/Vercel.AI.OpenAI/OpenAIFilesOptions/) | Provider options of an OpenAI file upload. Maps to OpenAIFilesOptions of openai-files-options.ts. |
| [OpenAIFileStore](/api/Vercel.AI.OpenAI/OpenAIFileStore/) | OpenAI file store. |
| [OpenAIImageCall](/api/Vercel.AI.OpenAI/OpenAIImageCall/) | Image generation settings beyond the shared prompt and size. |
| [OpenAIImageCapabilities](/api/Vercel.AI.OpenAI/OpenAIImageCapabilities/) | Image capabilities of an OpenAI model. Maps to OpenAIImageCapabilities of openai-model-catalog.ts. |
| [OpenAIImageFile](/api/Vercel.AI.OpenAI/OpenAIImageFile/) | An image file sent to the edits endpoint. |
| [OpenAIImageGeneration](/api/Vercel.AI.OpenAI/OpenAIImageGeneration/) | Image generation result, including usage and warnings. |
| [OpenAIImageGenerationToolOptions](/api/Vercel.AI.OpenAI/OpenAIImageGenerationToolOptions/) | Options of ImageGeneration(OpenAIImageGenerationToolOptions). Maps to the upstream imageGeneration args. |
| [OpenAIImageModel](/api/Vercel.AI.OpenAI/OpenAIImageModel/) | OpenAI image generation and edit model. |
| [OpenAIImageModelEditOptions](/api/Vercel.AI.OpenAI/OpenAIImageModelEditOptions/) | Options of an OpenAI image edit. Maps to OpenAIImageModelEditOptions. |
| [OpenAIImageModelGenerationOptions](/api/Vercel.AI.OpenAI/OpenAIImageModelGenerationOptions/) | Options of an OpenAI image generation. Maps to OpenAIImageModelGenerationOptions. |
| [OpenAIImageModelOptions](/api/Vercel.AI.OpenAI/OpenAIImageModelOptions/) | Provider options of the OpenAI image API, set under providerOptions.openai. Routers that also call the OpenAI image API (Azure) accept these options under their own provider options key. Maps to OpenAIImageModelOptions and to openaiImageModelGenerationOptionsShape and openaiImageModelEditOptionsShape in openai-image-model-options.ts. |
| [OpenAIImageSvgOptions](/api/Vercel.AI.OpenAI/OpenAIImageSvgOptions/) | Selects the model and reasoning effort that author SVG output. Requires outputFormat: "svg". |
| [OpenAIImageSvgReasoningOptions](/api/Vercel.AI.OpenAI/OpenAIImageSvgReasoningOptions/) | The svg reasoning settings of OpenAIImageSvgOptions. |
| [OpenAIJsonSchema](/api/Vercel.AI.OpenAI/OpenAIJsonSchema/) | Removes JSON Schema keywords OpenAI does not enforce: string propertyNames and regex lookaround in pattern. A singleton local reference allOf becomes a direct $ref, and at the schema root the referenced definition is expanded. |
| [OpenAIJsonSchemaResult](/api/Vercel.AI.OpenAI/OpenAIJsonSchemaResult/) | JSON Schema adjusted for OpenAI structured outputs. |
| [OpenAILanguageCapabilities](/api/Vercel.AI.OpenAI/OpenAILanguageCapabilities/) | Language capabilities of an OpenAI endpoint. The shared LanguageCapabilities section does not carry everything OpenAI declares, so this class adds the service tiers, the prompt cache and the configuration updates, and Tools becomes an OpenAIToolCapabilities. |
| [OpenAILanguageInputCapabilities](/api/Vercel.AI.OpenAI/OpenAILanguageInputCapabilities/) | Input support of an OpenAI language endpoint. Upstream inputs, which OpenAI extends with video. |
| [OpenAILanguageModelCapabilities](/api/Vercel.AI.OpenAI/OpenAILanguageModelCapabilities/) | Request limits of an OpenAI language model, read from the language model matrix. |
| [OpenAILanguageModelChatOptions](/api/Vercel.AI.OpenAI/OpenAILanguageModelChatOptions/) | Provider options of the OpenAI Chat Completions API. Assign it to ProviderOptions as it is. Maps to OpenAILanguageModelChatOptions of openai-chat-language-model-options.ts. |
| [OpenAILanguageModelCompletionOptions](/api/Vercel.AI.OpenAI/OpenAILanguageModelCompletionOptions/) | OpenAI completion options. Assign it to ProviderOptions as it is. Maps to OpenAILanguageModelCompletionOptions. |
| [OpenAILanguageModelResponsesOptions](/api/Vercel.AI.OpenAI/OpenAILanguageModelResponsesOptions/) | Provider options of the OpenAI Responses API. Assign it to ProviderOptions as it is. Maps to OpenAILanguageModelResponsesOptions of openai-responses-language-model-options.ts. |
| [OpenAILocalShellAction](/api/Vercel.AI.OpenAI/OpenAILocalShellAction/) | The action of a OpenAILocalShellInput. Maps to the action of the upstream local shell input. |
| [OpenAILocalShellInput](/api/Vercel.AI.OpenAI/OpenAILocalShellInput/) | The input the model sends to the local shell tool. |
| [OpenAILocalShellOutput](/api/Vercel.AI.OpenAI/OpenAILocalShellOutput/) | The output of the local shell tool, what the application sends back. |
| [OpenAILocalShellToolOptions](/api/Vercel.AI.OpenAI/OpenAILocalShellToolOptions/) | Options of LocalShell(OpenAILocalShellToolOptions). |
| [OpenAIMcpToolOptions](/api/Vercel.AI.OpenAI/OpenAIMcpToolOptions/) | Options of Mcp(OpenAIMcpToolOptions). One of ServerUrl, ConnectorId, or TunnelId must be set. TunnelId cannot be combined with ServerUrl or ConnectorId. |
| [OpenAIModelCapabilitiesLookup](/api/Vercel.AI.OpenAI/OpenAIModelCapabilitiesLookup/) | Public model capability lookup. Upstream openaiModelCapabilities. |
| [OpenAIOptions](/api/Vercel.AI.OpenAI/OpenAIOptions/) | OpenAI provider settings. |
| [OpenAIPromptCacheBreakpointOptions](/api/Vercel.AI.OpenAI/OpenAIPromptCacheBreakpointOptions/) | Prompt cache breakpoint options of a message or a message part, such as a text part. Assign it to the ProviderOptions of the message or the part as it is. Maps to the promptCacheBreakpoint option that getPromptCacheBreakpoint of convert-to-openai-chat-messages.ts reads. |
| [OpenAIPromptCacheCapabilities](/api/Vercel.AI.OpenAI/OpenAIPromptCacheCapabilities/) | Prompt cache support of an OpenAI language model. Upstream promptCache. |
| [OpenAIPromptCacheOptions](/api/Vercel.AI.OpenAI/OpenAIPromptCacheOptions/) | Prompt cache behavior for GPT-5.6 and later models. Maps to promptCacheOptions. |
| [OpenAIProvider](/api/Vercel.AI.OpenAI/OpenAIProvider/) | OpenAI provider: Chat Completions, Responses, embeddings, images, speech, transcription, files, and batches. |
| [OpenAIRealtimeClientSecret](/api/Vercel.AI.OpenAI/OpenAIRealtimeClientSecret/) | A realtime client secret. |
| [OpenAIRealtimeModel](/api/Vercel.AI.OpenAI/OpenAIRealtimeModel/) | OpenAI Realtime session URI builder and WebSocket client. |
| [OpenAIRealtimeModelConfig](/api/Vercel.AI.OpenAI/OpenAIRealtimeModelConfig/) | Settings of OpenAIRealtimeModel. Maps to OpenAIRealtimeModelConfig. Headers maps the upstream Resolvable: an object, a promise, a callback or an async callback all fit a function that returns a task. |
| [OpenAIRealtimeModelLive](/api/Vercel.AI.OpenAI/OpenAIRealtimeModelLive/) | OpenAI Live realtime model: a continuous conversation over a server WebSocket or WebRTC. Maps to OpenAIRealtimeModelLive. |
| [OpenAIRealtimeModelLiveDataChannel](/api/Vercel.AI.OpenAI/OpenAIRealtimeModelLiveDataChannel/) | Data channel permissions of a Live WebRTC client. |
| [OpenAIRealtimeModelLiveOptions](/api/Vercel.AI.OpenAI/OpenAIRealtimeModelLiveOptions/) | Experimental Live options under sessionConfig.providerOptions.openai. Maps to OpenAIRealtimeModelLiveOptions. Assign it to ProviderOptions as it is; ToJsonObject() builds the value under openai. |
| [OpenAIRealtimeModelLiveServerEventSelector](/api/Vercel.AI.OpenAI/OpenAIRealtimeModelLiveServerEventSelector/) | A server event the Live data channel forwards to the client. |
| [OpenAIRealtimeModelLiveWebRTCConfig](/api/Vercel.AI.OpenAI/OpenAIRealtimeModelLiveWebRTCConfig/) | The data channel a Live WebRTC client opens. Maps to the result of getWebRTCConfig. |
| [OpenAIRealtimeModelLiveWebRTCSession](/api/Vercel.AI.OpenAI/OpenAIRealtimeModelLiveWebRTCSession/) | The answer of a Live WebRTC session creation. Maps to the result of doCreateWebRTCSession. |
| [OpenAIRealtimeOptions](/api/Vercel.AI.OpenAI/OpenAIRealtimeOptions/) | Options of RealtimeModel(string, OpenAIRealtimeOptions). Maps to OpenAIRealtimeOptions. |
| [OpenAIRealtimeWebSocketConfig](/api/Vercel.AI.OpenAI/OpenAIRealtimeWebSocketConfig/) | URL and subprotocols a client opens a WebSocket with. Maps to the result of getWebSocketConfig. |
| [OpenAIResponsesAdditionalTool](/api/Vercel.AI.OpenAI/OpenAIResponsesAdditionalTool/) | A single OpenAI-format tool definition that can be loaded at a position in the conversation. History is replayable, so the provider treats these as references to tools registered for the current request and sends its own definition for the registered tool. Maps to OpenAIResponsesAdditionalTool. |
| [OpenAIResponsesAllowedTools](/api/Vercel.AI.OpenAI/OpenAIResponsesAllowedTools/) | The tools a request may call, sent as tool_choice: { type: "allowed_tools" }. Maps to the allowedTools option of the OpenAI Responses provider options. |
| [OpenAIResponsesAudioFormat](/api/Vercel.AI.OpenAI/OpenAIResponsesAudioFormat/) | Audio format metadata of an audio/\* input in the Responses API. Maps to OpenAIResponsesAudioFormat. Optional for the container formats (audio/wav, audio/mpeg, audio/mp4, audio/webm, audio/ogg). Required for raw mono signed 16-bit little-endian PCM (audio/pcm) with an integer SampleRate from 8,000 to 48,000 Hz. |
| [OpenAIResponsesCompactionProviderMetadata](/api/Vercel.AI.OpenAI/OpenAIResponsesCompactionProviderMetadata/) | Maps to OpenaiResponsesCompactionProviderMetadata. |
| [OpenAIResponsesContextManagement](/api/Vercel.AI.OpenAI/OpenAIResponsesContextManagement/) | Server-side compaction. Maps to an entry of contextManagement of the Responses options. |
| [OpenAIResponsesCustomToolDefinition](/api/Vercel.AI.OpenAI/OpenAIResponsesCustomToolDefinition/) | A custom tool definition (type: 'custom'). |
| [OpenAIResponsesCustomToolFormat](/api/Vercel.AI.OpenAI/OpenAIResponsesCustomToolFormat/) | The input format of a custom tool: free text, or a regex / lark grammar. |
| [OpenAIResponsesFilePartOptions](/api/Vercel.AI.OpenAI/OpenAIResponsesFilePartOptions/) | The openai options of a file part in Responses history. Maps to OpenAIResponsesFilePartOptions. |
| [OpenAIResponsesFunctionToolDefinition](/api/Vercel.AI.OpenAI/OpenAIResponsesFunctionToolDefinition/) | A function tool definition (type: 'function'). |
| [OpenAIResponsesInputTransformation](/api/Vercel.AI.OpenAI/OpenAIResponsesInputTransformation/) | Maps to OpenAIResponsesInputTransformation. |
| [OpenAIResponsesLanguageModel](/api/Vercel.AI.OpenAI/OpenAIResponsesLanguageModel/) | OpenAI Responses API language model. |
| [OpenAIResponsesNamespaceToolDefinition](/api/Vercel.AI.OpenAI/OpenAIResponsesNamespaceToolDefinition/) | A namespace of function tools (type: 'namespace'). |
| [OpenAIResponsesPreparedRequest](/api/Vercel.AI.OpenAI/OpenAIResponsesPreparedRequest/) | Responses API request body and the warnings produced while building it. |
| [OpenAIResponsesPromptCacheBreakpoint](/api/Vercel.AI.OpenAI/OpenAIResponsesPromptCacheBreakpoint/) | An explicit prompt cache breakpoint. mode is always explicit. |
| [OpenAIResponsesPromptCacheDiagnostics](/api/Vercel.AI.OpenAI/OpenAIResponsesPromptCacheDiagnostics/) | Maps to OpenAIResponsesPromptCacheDiagnostics. |
| [OpenAIResponsesProviderMetadata](/api/Vercel.AI.OpenAI/OpenAIResponsesProviderMetadata/) | Maps to OpenaiResponsesProviderMetadata: { openai: ResponsesProviderMetadata }. |
| [OpenAIResponsesReasoningProviderMetadata](/api/Vercel.AI.OpenAI/OpenAIResponsesReasoningProviderMetadata/) | Maps to OpenaiResponsesReasoningProviderMetadata. |
| [OpenAIResponsesSourceDocumentProviderMetadata](/api/Vercel.AI.OpenAI/OpenAIResponsesSourceDocumentProviderMetadata/) | Maps to OpenaiResponsesSourceDocumentProviderMetadata. |
| [OpenAIResponsesSystemMessageOptions](/api/Vercel.AI.OpenAI/OpenAIResponsesSystemMessageOptions/) | The openai options of a system message in Responses history. Maps to OpenAIResponsesSystemMessageOptions. |
| [OpenAIResponsesTextFormat](/api/Vercel.AI.OpenAI/OpenAIResponsesTextFormat/) | Text format accepted by textFormat and textFormatUpdate: OpenAIResponsesTextFormatText or OpenAIResponsesTextFormatJsonSchema. Maps to OpenAIResponsesTextFormat (openai-responses-text-format.ts). |
| [OpenAIResponsesTextFormatJsonSchema](/api/Vercel.AI.OpenAI/OpenAIResponsesTextFormatJsonSchema/) | A JSON Schema format (the json_schema type). |
| [OpenAIResponsesTextFormatText](/api/Vercel.AI.OpenAI/OpenAIResponsesTextFormatText/) | The plain text format (type: 'text'). |
| [OpenAIResponsesTextProviderMetadata](/api/Vercel.AI.OpenAI/OpenAIResponsesTextProviderMetadata/) | Maps to OpenaiResponsesTextProviderMetadata. |
| [OpenAIResponsesTokenLogprob](/api/Vercel.AI.OpenAI/OpenAIResponsesTokenLogprob/) | A token of a log probability entry. Maps to the items of OpenAIResponsesLogprobs. |
| [OpenAIResponsesToolCallProviderMetadata](/api/Vercel.AI.OpenAI/OpenAIResponsesToolCallProviderMetadata/) | Maps to OpenaiResponsesToolCallProviderMetadata. |
| [OpenAIResponsesToolResultOptions](/api/Vercel.AI.OpenAI/OpenAIResponsesToolResultOptions/) | The openai options of an ordinary tool result in Responses history. Maps to OpenAIResponsesToolResultOptions. |
| [OpenAIResponsesTopLogprob](/api/Vercel.AI.OpenAI/OpenAIResponsesTopLogprob/) | An alternative of a OpenAIResponsesTokenLogprob. |
| [OpenAIServiceCollectionExtensions](/api/Vercel.AI.OpenAI/OpenAIServiceCollectionExtensions/) | Registers OpenAIProvider. |
| [OpenAIServiceTierCapabilities](/api/Vercel.AI.OpenAI/OpenAIServiceTierCapabilities/) | Service tier support of an OpenAI language model. Upstream serviceTiers. |
| [OpenAIShellAction](/api/Vercel.AI.OpenAI/OpenAIShellAction/) | The shell action of a OpenAIShellInput. Maps to the action of the upstream shell input. |
| [OpenAIShellContainerSkill](/api/Vercel.AI.OpenAI/OpenAIShellContainerSkill/) | A skill of a containerAuto shell environment: OpenAIShellSkillReference or OpenAIShellInlineSkill. |
| [OpenAIShellDomainSecret](/api/Vercel.AI.OpenAI/OpenAIShellDomainSecret/) | A domain secret of an allowlist network policy. |
| [OpenAIShellEnvironment](/api/Vercel.AI.OpenAI/OpenAIShellEnvironment/) | Environment of Shell(OpenAIShellToolOptions): containerAuto, containerReference, or local. |
| [OpenAIShellInlineSkill](/api/Vercel.AI.OpenAI/OpenAIShellInlineSkill/) | An inline skill of a containerAuto shell environment: a base64 encoded zip archive. |
| [OpenAIShellInput](/api/Vercel.AI.OpenAI/OpenAIShellInput/) | The input the model sends to the shell tool. |
| [OpenAIShellLocalSkill](/api/Vercel.AI.OpenAI/OpenAIShellLocalSkill/) | A skill available in a local shell environment. |
| [OpenAIShellOutcome](/api/Vercel.AI.OpenAI/OpenAIShellOutcome/) | The outcome of one shell command: timeout, or exit with ExitCode. |
| [OpenAIShellOutput](/api/Vercel.AI.OpenAI/OpenAIShellOutput/) | The output of the shell tool, what the application sends back. |
| [OpenAIShellOutputItem](/api/Vercel.AI.OpenAI/OpenAIShellOutputItem/) | The output of one shell command. |
| [OpenAIShellSkillReference](/api/Vercel.AI.OpenAI/OpenAIShellSkillReference/) | A skillReference skill of a containerAuto shell environment. |
| [OpenAIShellToolOptions](/api/Vercel.AI.OpenAI/OpenAIShellToolOptions/) | Options of Shell(OpenAIShellToolOptions). |
| [OpenAISkillFile](/api/Vercel.AI.OpenAI/OpenAISkillFile/) | One file uploaded as part of a skill. |
| [OpenAISkillStore](/api/Vercel.AI.OpenAI/OpenAISkillStore/) | OpenAI skill store. |
| [OpenAISkillUpload](/api/Vercel.AI.OpenAI/OpenAISkillUpload/) | Skill upload result. |
| [OpenAISpeechCall](/api/Vercel.AI.OpenAI/OpenAISpeechCall/) | Speech synthesis settings. |
| [OpenAISpeechModel](/api/Vercel.AI.OpenAI/OpenAISpeechModel/) | OpenAI speech model. |
| [OpenAISpeechModelOptions](/api/Vercel.AI.OpenAI/OpenAISpeechModelOptions/) | OpenAI speech model options. Assign it to ProviderOptions as it is. Routers that also call the OpenAI speech API (Azure) accept the same options under their own key. Maps to OpenAISpeechModelOptions of openai-speech-model-options.ts. |
| [OpenAISpeechPreparation](/api/Vercel.AI.OpenAI/OpenAISpeechPreparation/) | Speech request body and warnings. |
| [OpenAISpeechResult](/api/Vercel.AI.OpenAI/OpenAISpeechResult/) | Speech audio plus the response metadata recorded for the call. |
| [OpenAISpeechTranslationModel](/api/Vercel.AI.OpenAI/OpenAISpeechTranslationModel/) | OpenAI speech translation model. REST calls use /audio/translations. Realtime streaming uses the /realtime/translations WebSocket. |
| [OpenAISpeechTranslationModelOptions](/api/Vercel.AI.OpenAI/OpenAISpeechTranslationModelOptions/) | OpenAI speech translation options. Upstream defines none, so it has no properties. Maps to OpenAISpeechTranslationModelOptions. |
| [OpenAIStreamingTranscriptionOptions](/api/Vercel.AI.OpenAI/OpenAIStreamingTranscriptionOptions/) | Options for streaming transcription models such as gpt-live-transcribe. Maps to streaming. |
| [OpenAIText](/api/Vercel.AI.OpenAI/OpenAIText/) | Generated text that carries the Responses output item id and its annotations. |
| [OpenAIToolCapabilities](/api/Vercel.AI.OpenAI/OpenAIToolCapabilities/) | Tool support of an OpenAI language endpoint. Upstream tools of the responses and chat endpoints. |
| [OpenAIToolNamespace](/api/Vercel.AI.OpenAI/OpenAIToolNamespace/) | The namespace of an OpenAIToolOptions. |
| [OpenAIToolOptions](/api/Vercel.AI.OpenAI/OpenAIToolOptions/) | The openai options of a tool. Maps to OpenAIToolOptions in openai-responses-prepare-tools.ts. |
| [OpenAITools](/api/Vercel.AI.OpenAI/OpenAITools/) | Factories for the OpenAI provider-defined tools, the port of upstream openaiTools. Each builds the Tool that OpenAI Responses maps to a hosted or client tool, with the input and output schemas of the upstream factory. |
| [OpenAIToolSearchInput](/api/Vercel.AI.OpenAI/OpenAIToolSearchInput/) | The input the model sends to the tool search tool. |
| [OpenAIToolSearchOutput](/api/Vercel.AI.OpenAI/OpenAIToolSearchOutput/) | The output of the tool search tool, what the application sends back. |
| [OpenAIToolSearchToolOptions](/api/Vercel.AI.OpenAI/OpenAIToolSearchToolOptions/) | Options of ToolSearch(OpenAIToolSearchToolOptions). |
| [OpenAITranscriptionCall](/api/Vercel.AI.OpenAI/OpenAITranscriptionCall/) | Transcription settings beyond the audio payload. |
| [OpenAITranscriptionCapabilities](/api/Vercel.AI.OpenAI/OpenAITranscriptionCapabilities/) | Transcription capabilities of an OpenAI model. Maps to OpenAITranscriptionCapabilities of openai-model-catalog.ts. |
| [OpenAITranscriptionModel](/api/Vercel.AI.OpenAI/OpenAITranscriptionModel/) | OpenAI audio transcription model. |
| [OpenAITranscriptionModelOptions](/api/Vercel.AI.OpenAI/OpenAITranscriptionModelOptions/) | OpenAI transcription options. Assign it to ProviderOptions as it is. Routers that also call the OpenAI transcription API, such as Azure, accept these options under their own providerOptions key. Maps to OpenAITranscriptionModelOptions of openai-transcription-model-options.ts. |
| [OpenAITranscriptionResponse](/api/Vercel.AI.OpenAI/OpenAITranscriptionResponse/) | Response metadata recorded for a transcription. |
| [OpenAITranscriptionResult](/api/Vercel.AI.OpenAI/OpenAITranscriptionResult/) | Transcript with timed segments and response metadata. |
| [OpenAIUnsupportedTool](/api/Vercel.AI.OpenAI/OpenAIUnsupportedTool/) | A non-function tool passed to Chat Completions preparation. |
| [OpenAIVideoAudio](/api/Vercel.AI.OpenAI/OpenAIVideoAudio/) | The audio of a read result. Maps to the inline audio object of videoReadOutputSchema; typed here because C# has no inline shapes. |
| [OpenAIVideoFrame](/api/Vercel.AI.OpenAI/OpenAIVideoFrame/) | A frame of a read result. Maps to the inline frames element of videoReadOutputSchema; typed here because C# has no inline shapes. |
| [OpenAIVideoFrameCrop](/api/Vercel.AI.OpenAI/OpenAIVideoFrameCrop/) | A crop rectangle of the frames a video_read call requests. Maps to frames.crop. |
| [OpenAIVideoFrameOptions](/api/Vercel.AI.OpenAI/OpenAIVideoFrameOptions/) | The frame options of a video_read call. Maps to frames. |
| [OpenAIVideoFrameSize](/api/Vercel.AI.OpenAI/OpenAIVideoFrameSize/) | The size of the frames a video_read call requests. Maps to frames.size. |
| [OpenAIVideoMetadata](/api/Vercel.AI.OpenAI/OpenAIVideoMetadata/) | The metadata of a video. |
| [OpenAIVideoReadInput](/api/Vercel.AI.OpenAI/OpenAIVideoReadInput/) | The input of a video_read call. Maps to OpenAIVideoReadInput: a metadata or a read call. |
| [OpenAIVideoReadOutput](/api/Vercel.AI.OpenAI/OpenAIVideoReadOutput/) | The result of a video_read call. Maps to OpenAIVideoReadOutput. |
| [OpenAIVideoReadOutputValue](/api/Vercel.AI.OpenAI/OpenAIVideoReadOutputValue/) | The output of a video_read result: a text, the metadata of a video, or the frames and audio of a read. Set Text, Metadata, or Frames and Audio. |
| [OpenAIVideoReadToolOptions](/api/Vercel.AI.OpenAI/OpenAIVideoReadToolOptions/) | Options of VideoRead(OpenAIVideoReadToolOptions). Maps to OpenAIVideoReadArgs and the factory options of videoRead; named like the other \*ToolOptions of this port, which also carry execute. |
| [OpenAIWebSearchAction](/api/Vercel.AI.OpenAI/OpenAIWebSearchAction/) | The action of a WebSearch(OpenAIWebSearchToolOptions) call: search, openPage, or findInPage. Maps to action of webSearchOutputSchema. |
| [OpenAIWebSearchImageSettings](/api/Vercel.AI.OpenAI/OpenAIWebSearchImageSettings/) | Image settings of OpenAIWebSearchToolOptions. Maps to the upstream imageSettings arg. |
| [OpenAIWebSearchOutput](/api/Vercel.AI.OpenAI/OpenAIWebSearchOutput/) | The output of the WebSearch(OpenAIWebSearchToolOptions) tool. Read it with GetOutput&lt;OpenAIWebSearchOutput&gt;() on a tool result that is not an error. Maps to webSearchOutputSchema. |
| [OpenAIWebSearchPreviewAction](/api/Vercel.AI.OpenAI/OpenAIWebSearchPreviewAction/) | The action of a web_search_preview call: search, openPage, or findInPage. Maps to action of webSearchPreviewOutputSchema. |
| [OpenAIWebSearchPreviewOutput](/api/Vercel.AI.OpenAI/OpenAIWebSearchPreviewOutput/) | The output of the web_search_preview tool. Read it with GetOutput&lt;OpenAIWebSearchPreviewOutput&gt;() on a tool result that is not an error. Maps to webSearchPreviewOutputSchema. |
| [OpenAIWebSearchPreviewToolOptions](/api/Vercel.AI.OpenAI/OpenAIWebSearchPreviewToolOptions/) | Options of WebSearchPreview(OpenAIWebSearchPreviewToolOptions). |
| [OpenAIWebSearchResult](/api/Vercel.AI.OpenAI/OpenAIWebSearchResult/) | One result of a WebSearch(OpenAIWebSearchToolOptions) call: an imageResult or a textResult. Maps to an entry of results in webSearchOutputSchema. |
| [OpenAIWebSearchSource](/api/Vercel.AI.OpenAI/OpenAIWebSearchSource/) | A source the model cites for a WebSearch(OpenAIWebSearchToolOptions) call: a url or an api. Maps to an entry of sources in webSearchOutputSchema. |
| [OpenAIWebSearchToolOptions](/api/Vercel.AI.OpenAI/OpenAIWebSearchToolOptions/) | Options of WebSearch(OpenAIWebSearchToolOptions). |
| [PreparedResponsesTools](/api/Vercel.AI.OpenAI/PreparedResponsesTools/) | Tools prepared for the OpenAI Responses API. |
| [PrepareResponsesToolsOptions](/api/Vercel.AI.OpenAI/PrepareResponsesToolsOptions/) | Options of PrepareResponsesTools(IReadOnlyList&lt;LanguageModelTool&gt;, ToolChoice, PrepareResponsesToolsOptions) besides the tools and the tool choice. |
| [ResponsesCompactionProviderMetadata](/api/Vercel.AI.OpenAI/ResponsesCompactionProviderMetadata/) | The openai entry of the provider metadata of a compaction part. Maps to ResponsesCompactionProviderMetadata. |
| [ResponsesContainerFileCitationAnnotation](/api/Vercel.AI.OpenAI/ResponsesContainerFileCitationAnnotation/) | container_file_citation. |
| [ResponsesDirectToolCallCaller](/api/Vercel.AI.OpenAI/ResponsesDirectToolCallCaller/) | A tool call the model made directly ({ type: 'direct' }). |
| [ResponsesFileCitationAnnotation](/api/Vercel.AI.OpenAI/ResponsesFileCitationAnnotation/) | file_citation. |
| [ResponsesFilePathAnnotation](/api/Vercel.AI.OpenAI/ResponsesFilePathAnnotation/) | file_path. |
| [ResponsesOutputTextAnnotationProviderMetadata](/api/Vercel.AI.OpenAI/ResponsesOutputTextAnnotationProviderMetadata/) | An annotation of an output text. Maps to the annotation of response.output_text.annotation.added. |
| [ResponsesProgramToolCallCaller](/api/Vercel.AI.OpenAI/ResponsesProgramToolCallCaller/) | A tool call a program made ({ type: 'program', callerId }). |
| [ResponsesProviderMetadata](/api/Vercel.AI.OpenAI/ResponsesProviderMetadata/) | The openai entry of the provider metadata of a Responses result. Maps to ResponsesProviderMetadata in openai-responses-provider-metadata.ts. |
| [ResponsesReasoningProviderMetadata](/api/Vercel.AI.OpenAI/ResponsesReasoningProviderMetadata/) | The openai entry of the provider metadata of a reasoning part. Maps to ResponsesReasoningProviderMetadata. |
| [ResponsesSourceDocumentProviderMetadata](/api/Vercel.AI.OpenAI/ResponsesSourceDocumentProviderMetadata/) | The openai entry of the provider metadata of a document source. Maps to ResponsesSourceDocumentProviderMetadata. The type is file_search, file_citation, container_file_citation or file_path. |
| [ResponsesTextProviderMetadata](/api/Vercel.AI.OpenAI/ResponsesTextProviderMetadata/) | The openai entry of the provider metadata of a text part. Maps to ResponsesTextProviderMetadata. |
| [ResponsesToolCallCaller](/api/Vercel.AI.OpenAI/ResponsesToolCallCaller/) | The caller of a tool call. Maps to the caller of ResponsesToolCallProviderMetadata. |
| [ResponsesToolCallProviderMetadata](/api/Vercel.AI.OpenAI/ResponsesToolCallProviderMetadata/) | The openai entry of the provider metadata of a tool call. Maps to ResponsesToolCallProviderMetadata. |
| [ResponsesUrlCitationAnnotation](/api/Vercel.AI.OpenAI/ResponsesUrlCitationAnnotation/) | url_citation. |

## Enums

| Type | Summary |
| --- | --- |
| [OpenAIPromptCacheMode](/api/Vercel.AI.OpenAI/OpenAIPromptCacheMode/) | Whether OpenAI also places an implicit prompt cache breakpoint. Maps to the promptCacheOptions.mode enum. |
| [OpenAIPromptCacheRetention](/api/Vercel.AI.OpenAI/OpenAIPromptCacheRetention/) | Retention policy of the prompt cache. Maps to the promptCacheRetention enum. |
| [OpenAIPromptCacheTtl](/api/Vercel.AI.OpenAI/OpenAIPromptCacheTtl/) | Minimum lifetime of a prompt cache entry. Maps to the promptCacheOptions.ttl enum. |
| [OpenAIRealtimeModelLiveSpeechEagerness](/api/Vercel.AI.OpenAI/OpenAIRealtimeModelLiveSpeechEagerness/) | How readily a Live model starts a reply during a pause. Maps to the speechEagerness enum. |
| [OpenAIReasoningContext](/api/Vercel.AI.OpenAI/OpenAIReasoningContext/) | Which available reasoning items GPT-5.6 can use. Maps to the reasoningContext enum. |
| [OpenAIReasoningEffort](/api/Vercel.AI.OpenAI/OpenAIReasoningEffort/) | Reasoning effort of a request. Maps to the reasoningEffort enum of the Chat options and to reasoningEffortUpdate of the Responses options. |
| [OpenAIReasoningMode](/api/Vercel.AI.OpenAI/OpenAIReasoningMode/) | How much model work GPT-5.6 performs before it returns a final answer. Maps to the reasoningMode enum. |
| [OpenAIResponsesAllowedToolsMode](/api/Vercel.AI.OpenAI/OpenAIResponsesAllowedToolsMode/) | How the model uses the allowed tools. Maps to allowedTools.mode. |
| [OpenAIResponsesInclude](/api/Vercel.AI.OpenAI/OpenAIResponsesInclude/) | Extra fields of a Responses response. Maps to the include enum. |
| [OpenAIServiceTier](/api/Vercel.AI.OpenAI/OpenAIServiceTier/) | Service tier of a request. Maps to the serviceTier enum. |
| [OpenAISystemMessageMode](/api/Vercel.AI.OpenAI/OpenAISystemMessageMode/) | Role used for system messages. Maps to the systemMessageMode enum. |
| [OpenAITextVerbosity](/api/Vercel.AI.OpenAI/OpenAITextVerbosity/) | Verbosity of the responses. Maps to the textVerbosity enum. |
| [OpenAITimestampGranularity](/api/Vercel.AI.OpenAI/OpenAITimestampGranularity/) | A timestamp granularity of a transcript. Maps to the timestampGranularities enum. |
| [OpenAITranscriptionDelay](/api/Vercel.AI.OpenAI/OpenAITranscriptionDelay/) | Latency and accuracy tradeoff of realtime transcription. Maps to the delay enum. |
| [OpenAITranscriptionResponseFormat](/api/Vercel.AI.OpenAI/OpenAITranscriptionResponseFormat/) | The format of the transcription response. Maps to the responseFormat enum. |
| [OpenAITruncation](/api/Vercel.AI.OpenAI/OpenAITruncation/) | Output truncation. Maps to the truncation enum. |
