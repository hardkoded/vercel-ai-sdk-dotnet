---
title: "Vercel.AI.Google"
description: "Google Gemini and Vertex provider."
editUrl: false
sidebar:
  label: "Vercel.AI.Google"
---

[API reference](/api/)

Google Gemini and Vertex provider.

## Classes

| Type | Summary |
| --- | --- |
| [ConvertToGoogleInteractionsInputResult](/api/Vercel.AI.Google/ConvertToGoogleInteractionsInputResult/) | The result of Convert(IReadOnlyList&lt;ModelMessage&gt;, string, bool?, string, IReadOnlyList&lt;LanguageModelTool&gt;). Maps to ConvertToGoogleInteractionsInputResult. |
| [DownloadToolResultFilesConfig](/api/Vercel.AI.Google/DownloadToolResultFilesConfig/) | The downloadToolResultFiles config of GoogleLanguageModelConfig. |
| [GoogleAssistantPart](/api/Vercel.AI.Google/GoogleAssistantPart/) | An assistant content part. |
| [GoogleAssistantTurn](/api/Vercel.AI.Google/GoogleAssistantTurn/) | An assistant turn. |
| [GoogleAudioMetadata](/api/Vercel.AI.Google/GoogleAudioMetadata/) | Clip selection for audio file parts. Maps to audioMetadata. |
| [GoogleAuthLibrary](/api/Vercel.AI.Google/GoogleAuthLibrary/) | Port of google-vertex-auth-google-auth-library.ts (createAuthTokenGenerator). |
| [GoogleAuthOptions](/api/Vercel.AI.Google/GoogleAuthOptions/) | Authentication options for Application Default Credentials. Maps to GoogleAuthOptions of google-auth-library. |
| [GoogleAutomaticActivityDetection](/api/Vercel.AI.Google/GoogleAutomaticActivityDetection/) | Server-side voice activity detection. Maps to automaticActivityDetection. |
| [GoogleBatchApi](/api/Vercel.AI.Google/GoogleBatchApi/) | Gemini Batch API. Starts, reads, cancels, and lists batches and downloads their results. |
| [GoogleCacheControl](/api/Vercel.AI.Google/GoogleCacheControl/) | Request-level context caching control of Gemini GenerateContent. Maps to the cacheControl object of GoogleLanguageModelOptions. |
| [GoogleCredentials](/api/Vercel.AI.Google/GoogleCredentials/) | A Google Cloud service account. Maps to GoogleCredentials. |
| [GoogleDecisionFileOptions](/api/Vercel.AI.Google/GoogleDecisionFileOptions/) | Per-file options for Gemini decision model state. Maps to GoogleDecisionFileOptions. |
| [GoogleDecisionModel](/api/Vercel.AI.Google/GoogleDecisionModel/) | Answers questions through the Gemini Decisions API (POST /decisions). Maps to DecisionGoogleModel. |
| [GoogleDecisionModelOptions](/api/Vercel.AI.Google/GoogleDecisionModelOptions/) | Call-level options for Gemini decision models. Maps to GoogleDecisionModelOptions. |
| [GoogleDocumentMetadata](/api/Vercel.AI.Google/GoogleDocumentMetadata/) | Page selection for document file parts. Maps to documentMetadata. |
| [GoogleEmbeddingContentPart](/api/Vercel.AI.Google/GoogleEmbeddingContentPart/) | A part of the multimodal content of one embedding value. Maps to the googleEmbeddingContentPartSchema union. |
| [GoogleEmbeddingFileDataPart](/api/Vercel.AI.Google/GoogleEmbeddingFileDataPart/) | A part that references a file. Maps to the { fileData } member of the content part union. |
| [GoogleEmbeddingInlineDataPart](/api/Vercel.AI.Google/GoogleEmbeddingInlineDataPart/) | A part with inline data, such as an image. Maps to the { inlineData } member of the content part union. |
| [GoogleEmbeddingModel](/api/Vercel.AI.Google/GoogleEmbeddingModel/) | Gemini embedding model. One value uses :embedContent; several values use :batchEmbedContents. |
| [GoogleEmbeddingModelOptions](/api/Vercel.AI.Google/GoogleEmbeddingModelOptions/) | Provider options of Google embedding models. Assign it to ProviderOptions as it is. Maps to GoogleEmbeddingModelOptions of google-embedding-model-options.ts. |
| [GoogleEmbeddingTextPart](/api/Vercel.AI.Google/GoogleEmbeddingTextPart/) | A text part. Maps to the { text } member of the content part union. |
| [GoogleFileAssistantPart](/api/Vercel.AI.Google/GoogleFileAssistantPart/) | An assistant file or reasoning file. |
| [GoogleFilePartOptions](/api/Vercel.AI.Google/GoogleFilePartOptions/) | Per-file options for Gemini GenerateContent, including tool-result files. Maps to GoogleFilePartOptions. |
| [GoogleFiles](/api/Vercel.AI.Google/GoogleFiles/) | Gemini Files API. Uploads a file with the resumable protocol and waits until it is ACTIVE. Maps to GoogleFiles in google-files.ts. |
| [GoogleFileSearchOptions](/api/Vercel.AI.Google/GoogleFileSearchOptions/) | Arguments of FileSearch(GoogleFileSearchOptions, string). Maps to GoogleFileSearchToolArgs. |
| [GoogleFilesUploadOptions](/api/Vercel.AI.Google/GoogleFilesUploadOptions/) | Google file upload options. Assign it to ProviderOptions as it is. Maps to googleFilesUploadOptionsSchema. |
| [GoogleFileUrls](/api/Vercel.AI.Google/GoogleFileUrls/) | URLs Gemini can read without downloading the bytes. |
| [GoogleFileUserPart](/api/Vercel.AI.Google/GoogleFileUserPart/) | A user file. Kind is url, data, text, or reference. |
| [GoogleFinishReason](/api/Vercel.AI.Google/GoogleFinishReason/) | Maps Gemini finish reasons onto the shared finish-reason enum. |
| [GoogleGeneratedFile](/api/Vercel.AI.Google/GoogleGeneratedFile/) | A generated file. Files the model marks as thoughts are GeneratedReasoningFile instead. |
| [GoogleImageConfig](/api/Vercel.AI.Google/GoogleImageConfig/) | Image generation settings. Maps to the imageConfig object of GoogleLanguageModelOptions. |
| [GoogleImageMetadata](/api/Vercel.AI.Google/GoogleImageMetadata/) | Role of an input image in a mask-constrained edit. Maps to imageMetadata. |
| [GoogleImageModel](/api/Vercel.AI.Google/GoogleImageModel/) | Gemini image generation. The call runs through GoogleLanguageModel with the IMAGE response modality, so the google provider options apply, and googleSearch enables Google Search grounding. |
| [GoogleImageModelOptions](/api/Vercel.AI.Google/GoogleImageModelOptions/) | Google image options of Gemini image models: the language model options and GoogleSearch. ResponseModalities is ignored. Assign it to ProviderOptions as it is. Maps to GoogleImageModelOptions. |
| [GoogleImageOutputOptions](/api/Vercel.AI.Google/GoogleImageOutputOptions/) | Image output format. Vertex AI only. Maps to the imageConfig.imageOutputOptions object. |
| [GoogleImageSettings](/api/Vercel.AI.Google/GoogleImageSettings/) | Image model settings. Maps to GoogleImageSettings. |
| [GoogleInputCapabilities](/api/Vercel.AI.Google/GoogleInputCapabilities/) | Maps to the inputs section of GoogleLanguageCapabilities. |
| [GoogleInteractionsAgent](/api/Vercel.AI.Google/GoogleInteractionsAgent/) | An agent to call through the Interactions API: { agent: name } or { managedAgent: name } upstream. |
| [GoogleInteractionsAgentConfig](/api/Vercel.AI.Google/GoogleInteractionsAgentConfig/) | The agent configuration of an interaction. Maps to the agentConfig union of GoogleLanguageModelInteractionsOptions. |
| [GoogleInteractionsAllowlistEntry](/api/Vercel.AI.Google/GoogleInteractionsAllowlistEntry/) | A domain an agent sandbox may reach. Maps to an entry of environment.network.allowlist. |
| [GoogleInteractionsAudioResponseFormat](/api/Vercel.AI.Google/GoogleInteractionsAudioResponseFormat/) | An audio output format. Maps to the { type: 'audio' } entry of responseFormat. |
| [GoogleInteractionsDeepResearchAgentConfig](/api/Vercel.AI.Google/GoogleInteractionsDeepResearchAgentConfig/) | The deep research agent configuration. Maps to the { type: 'deep-research' } member of agentConfig. |
| [GoogleInteractionsDynamicAgentConfig](/api/Vercel.AI.Google/GoogleInteractionsDynamicAgentConfig/) | The dynamic agent configuration. Maps to the { type: 'dynamic' } member of agentConfig. |
| [GoogleInteractionsEnvironment](/api/Vercel.AI.Google/GoogleInteractionsEnvironment/) | The sandbox environment of an agent call. Either reuse an existing sandbox with EnvironmentId (use "remote" to provision a fresh one), or provision a fresh sandbox with Sources and Network. Maps to the environment union of GoogleLanguageModelInteractionsOptions. |
| [GoogleInteractionsEnvironmentNetwork](/api/Vercel.AI.Google/GoogleInteractionsEnvironmentNetwork/) | The outbound network policy of an agent sandbox. Maps to environment.network. |
| [GoogleInteractionsEnvironmentSource](/api/Vercel.AI.Google/GoogleInteractionsEnvironmentSource/) | A source preloaded into an agent sandbox. Maps to an entry of environment.sources. |
| [GoogleInteractionsFileOptions](/api/Vercel.AI.Google/GoogleInteractionsFileOptions/) | Per-file options of the Gemini Interactions API. Assign it to the ProviderOptions of a file part as it is. Maps to GoogleInteractionsFileOptions of google-interactions-file-options.ts. |
| [GoogleInteractionsFinish](/api/Vercel.AI.Google/GoogleInteractionsFinish/) | Maps an Interactions API status onto a finish reason. |
| [GoogleInteractionsImageConfig](/api/Vercel.AI.Google/GoogleInteractionsImageConfig/) | Image settings of an interaction. Deprecated upstream in favor of GoogleInteractionsImageResponseFormat. Maps to the imageConfig object. |
| [GoogleInteractionsImageResponseFormat](/api/Vercel.AI.Google/GoogleInteractionsImageResponseFormat/) | An image output format. Maps to the { type: 'image' } entry of responseFormat. |
| [GoogleInteractionsInput](/api/Vercel.AI.Google/GoogleInteractionsInput/) | Converts a prompt into an Interactions input array. Maps to convertToGoogleInteractionsInput. |
| [GoogleInteractionsModel](/api/Vercel.AI.Google/GoogleInteractionsModel/) | Language model that posts to the Gemini Interactions API. |
| [GoogleInteractionsModelCapabilities](/api/Vercel.AI.Google/GoogleInteractionsModelCapabilities/) | The Interactions-only features of a Google model. Maps to the return type of getGoogleInteractionsModelCapabilities. |
| [GoogleInteractionsOutput](/api/Vercel.AI.Google/GoogleInteractionsOutput/) | Reads the steps of an Interactions response into generated content. Maps to parseGoogleInteractionsOutputs. |
| [GoogleInteractionsPageOptions](/api/Vercel.AI.Google/GoogleInteractionsPageOptions/) | Page selection of a document. Maps to pageOptions of the static processing object. |
| [GoogleInteractionsProcessing](/api/Vercel.AI.Google/GoogleInteractionsProcessing/) | How Gemini processes a file of an interaction. Maps to processing of GoogleInteractionsFileOptions. Setting any of the details below implies Static. |
| [GoogleInteractionsRealtimeEventMapper](/api/Vercel.AI.Google/GoogleInteractionsRealtimeEventMapper/) | Builds the interaction.create payload and holds the helpers shared by the Gemini Live Interactions API serializer and parser. Maps to the free functions of google-interactions-realtime-event-mapper.ts. |
| [GoogleInteractionsRealtimeModel](/api/Vercel.AI.Google/GoogleInteractionsRealtimeModel/) | Realtime model for the Gemini Live Interactions API (/interactions/live). Server-side WebSocket connections only. Holds per-connection serializer state (the first session-update creates the interaction, and session-close completes it), so use one instance per connection. Maps to GoogleInteractionsRealtimeModel. |
| [GoogleInteractionsRealtimeModelConfig](/api/Vercel.AI.Google/GoogleInteractionsRealtimeModelConfig/) | Settings of GoogleInteractionsRealtimeModel. Maps to GoogleInteractionsRealtimeModelConfig, which is GoogleRealtimeModelConfig plus conversation. |
| [GoogleInteractionsRealtimeModelOptions](/api/Vercel.AI.Google/GoogleInteractionsRealtimeModelOptions/) | Provider options (providerOptions.google) for Gemini Live Interactions API sessions. Maps to GoogleInteractionsRealtimeModelOptions. Assign it to ProviderOptions as it is, or put ToJsonObject() under its google key. |
| [GoogleInteractionsRealtimeParser](/api/Vercel.AI.Google/GoogleInteractionsRealtimeParser/) | Stateful server event parser for one live interaction. Interactions events carry no response or item ids, so synthetic ids are derived from interaction.status_update turns and transcript ids. Maps to GoogleInteractionsRealtimeParser. |
| [GoogleInteractionsRealtimeSerializer](/api/Vercel.AI.Google/GoogleInteractionsRealtimeSerializer/) | Serializes normalized client events for one live interaction. The first session-update creates the interaction; later ones update it. Maps to GoogleInteractionsRealtimeSerializer. |
| [GoogleInteractionsRealtimeThinkingConfig](/api/Vercel.AI.Google/GoogleInteractionsRealtimeThinkingConfig/) | Reasoning depth of a Gemini Live Interactions session. Maps to thinkingConfig of GoogleInteractionsRealtimeModelOptions. |
| [GoogleInteractionsResponseFormat](/api/Vercel.AI.Google/GoogleInteractionsResponseFormat/) | An output-format entry of an interaction. Maps to an entry of responseFormat of GoogleLanguageModelInteractionsOptions. |
| [GoogleInteractionsSpreadsheetOptions](/api/Vercel.AI.Google/GoogleInteractionsSpreadsheetOptions/) | Sheet selection of a spreadsheet. Maps to spreadsheetOptions of the static processing object. |
| [GoogleInteractionsSystemMessageOptions](/api/Vercel.AI.Google/GoogleInteractionsSystemMessageOptions/) | The google options of a system message sent to the Gemini Interactions API. Maps to GoogleInteractionsSystemMessageOptions in google-interactions-system-message-options.ts. |
| [GoogleInteractionsTextResponseFormat](/api/Vercel.AI.Google/GoogleInteractionsTextResponseFormat/) | A text output format. Maps to the { type: 'text' } entry of responseFormat. |
| [GoogleInteractionsToolOptions](/api/Vercel.AI.Google/GoogleInteractionsToolOptions/) | The google options of a function tool for the Gemini Interactions API. Maps to GoogleInteractionsToolOptions in google-interactions-system-message-options.ts. |
| [GoogleInteractionsTools](/api/Vercel.AI.Google/GoogleInteractionsTools/) | Maps tool definitions and toolChoice onto the Gemini Interactions tools[] and tool_choice request fields. Port of prepare-google-interactions-tools.ts. |
| [GoogleInteractionsVideoResponseFormat](/api/Vercel.AI.Google/GoogleInteractionsVideoResponseFormat/) | A video output format. Maps to the { type: 'video' } entry of responseFormat. |
| [GoogleJson](/api/Vercel.AI.Google/GoogleJson/) | JSON settings shared by Gemini request builders. |
| [GoogleJsonAccumulator](/api/Vercel.AI.Google/GoogleJsonAccumulator/) | Builds a JSON object from Gemini streaming partialArgs chunks. Concatenated text deltas plus Finalize() match the serialized object. Keys such as \_\_proto\_\_ are stored as ordinary properties. |
| [GoogleJsonSchema](/api/Vercel.AI.Google/GoogleJsonSchema/) | Rewrites JSON Schema so Gemini responseJsonSchema accepts it. |
| [GoogleLanguageCapabilities](/api/Vercel.AI.Google/GoogleLanguageCapabilities/) | Maps to GoogleLanguageCapabilities. |
| [GoogleLanguageModel](/api/Vercel.AI.Google/GoogleLanguageModel/) | Gemini language model. Posts to models/{id}:generateContent. |
| [GoogleLanguageModelConfig](/api/Vercel.AI.Google/GoogleLanguageModelConfig/) | Per-model config of GoogleLanguageModel. Maps the upstream GoogleLanguageModelConfig. Headers maps the upstream Resolvable: an object, a promise, a callback or an async callback are all a function that returns a task. Only provider, baseURL and headers are mapped; the id generator and the supported URLs come from the GoogleProvider. |
| [GoogleLanguageModelInteractionsOptions](/api/Vercel.AI.Google/GoogleLanguageModelInteractionsOptions/) | Provider options of google.Interactions(...) calls. Assign it to ProviderOptions as it is. Maps to GoogleLanguageModelInteractionsOptions of google-interactions-language-model-options.ts. |
| [GoogleLanguageModelOptions](/api/Vercel.AI.Google/GoogleLanguageModelOptions/) | Provider options of Gemini GenerateContent. Assign it to ProviderOptions as it is. Maps to GoogleLanguageModelOptions of google-language-model-options.ts. |
| [GoogleLatLng](/api/Vercel.AI.Google/GoogleLatLng/) | A latitude and longitude. Maps to the retrievalConfig.latLng object. |
| [GoogleMcpServerOptions](/api/Vercel.AI.Google/GoogleMcpServerOptions/) | Arguments of McpServer(GoogleMcpServerOptions, string). |
| [GoogleMediaResolution](/api/Vercel.AI.Google/GoogleMediaResolution/) | Rendering resolution for one file. Maps to mediaResolution. |
| [GoogleMessageOptions](/api/Vercel.AI.Google/GoogleMessageOptions/) | Settings for converting a prompt into Gemini contents. |
| [GoogleMessages](/api/Vercel.AI.Google/GoogleMessages/) | Converts prompts into Gemini contents. |
| [GoogleModelCapabilities](/api/Vercel.AI.Google/GoogleModelCapabilities/) | Tool capabilities of a model id, as declared in the model catalog. |
| [GoogleModelCapabilitiesLookup](/api/Vercel.AI.Google/GoogleModelCapabilitiesLookup/) | Public model capability lookup. Upstream googleModelCapabilities. |
| [GoogleModelCapability](/api/Vercel.AI.Google/GoogleModelCapability/) | Looks up the tool capabilities of a Gemini model id. Maps to getGoogleModelCapabilities. |
| [GoogleModelCatalog](/api/Vercel.AI.Google/GoogleModelCatalog/) | Model ids and what they support. Maps to google-model-catalog.ts. |
| [GoogleModelPath](/api/Vercel.AI.Google/GoogleModelPath/) | Builds the resource path Gemini expects for a model id. |
| [GoogleOptions](/api/Vercel.AI.Google/GoogleOptions/) | Gemini settings. |
| [GoogleParseContext](/api/Vercel.AI.Google/GoogleParseContext/) | Ids and metadata keys used while parsing a Gemini response. |
| [GooglePartialArgument](/api/Vercel.AI.Google/GooglePartialArgument/) | One streamed function-call argument fragment. |
| [GooglePartialArgumentsFinal](/api/Vercel.AI.Google/GooglePartialArgumentsFinal/) | The completed argument JSON and the suffix still needed to close it. |
| [GooglePartialArgumentsUpdate](/api/Vercel.AI.Google/GooglePartialArgumentsUpdate/) | The object and text produced by one GoogleJsonAccumulator update. |
| [GooglePreparedRequest](/api/Vercel.AI.Google/GooglePreparedRequest/) | A generateContent request body plus the warnings and extra headers that go with it. |
| [GooglePrepareTools](/api/Vercel.AI.Google/GooglePrepareTools/) | Prepares Gemini function and provider-defined tools. |
| [GooglePrompt](/api/Vercel.AI.Google/GooglePrompt/) | Gemini contents plus an optional system instruction. |
| [GoogleProvider](/api/Vercel.AI.Google/GoogleProvider/) | Google Gemini provider. |
| [GoogleProviderTool](/api/Vercel.AI.Google/GoogleProviderTool/) | A Gemini provider-defined tool such as Google Search. |
| [GoogleRealtimeClientSecret](/api/Vercel.AI.Google/GoogleRealtimeClientSecret/) | An ephemeral Gemini Live auth token and the WebSocket URL it opens. |
| [GoogleRealtimeEventMapper](/api/Vercel.AI.Google/GoogleRealtimeEventMapper/) | Stateful event mapper for Google's Gemini Live API. Google's events have no response or item ids and a single message can carry several pieces of data, so this class tracks turn state to generate consistent synthetic ids. No socket is opened, so this compiles on netstandard2.0. Maps to GoogleRealtimeEventMapper and buildGoogleSessionConfig in google-realtime-event-mapper.ts. |
| [GoogleRealtimeModel](/api/Vercel.AI.Google/GoogleRealtimeModel/) | Realtime model for Gemini Live. Maps to GoogleRealtimeModel. Event mapping is local; opening the Live socket is left to the caller, which uses GetServerWebSocketConfigAsync(RealtimeModelV4SessionIntent?, CancellationToken) or a client secret. |
| [GoogleRealtimeModelConfig](/api/Vercel.AI.Google/GoogleRealtimeModelConfig/) | Settings of GoogleRealtimeModel. Maps to GoogleRealtimeModelConfig. Headers maps the upstream Resolvable: an object, a promise, a callback or an async callback all fit a function that returns a task. |
| [GoogleRealtimeModelOptions](/api/Vercel.AI.Google/GoogleRealtimeModelOptions/) | Google realtime provider options, read from providerOptions.google. Maps to GoogleRealtimeModelOptions of google-realtime-model-options.ts. Assign it to ProviderOptions as it is, or put ToJsonObject() under its google key. |
| [GoogleRealtimeOptions](/api/Vercel.AI.Google/GoogleRealtimeOptions/) | Second argument of google.experimental_realtime(modelId, options). Maps to GoogleRealtimeOptions of google-realtime-model-options.ts. |
| [GoogleRealtimeThinkingConfig](/api/Vercel.AI.Google/GoogleRealtimeThinkingConfig/) | Gemini Live thinking configuration. Maps to thinkingConfig of GoogleRealtimeModelOptions. |
| [GoogleRealtimeTranslationConfig](/api/Vercel.AI.Google/GoogleRealtimeTranslationConfig/) | Gemini Live Translation configuration. Maps to translationConfig of GoogleRealtimeModelOptions. |
| [GoogleReasoning](/api/Vercel.AI.Google/GoogleReasoning/) | Reasoning text that can carry a thought signature. |
| [GoogleReasoningAssistantPart](/api/Vercel.AI.Google/GoogleReasoningAssistantPart/) | Assistant reasoning. |
| [GoogleReasoningCapabilities](/api/Vercel.AI.Google/GoogleReasoningCapabilities/) | Maps to the reasoning section of GoogleLanguageCapabilities. |
| [GoogleRequest](/api/Vercel.AI.Google/GoogleRequest/) | Builds a Gemini generateContent body. |
| [GoogleResponse](/api/Vercel.AI.Google/GoogleResponse/) | Parses a Gemini generateContent response. |
| [GoogleRetrievalConfig](/api/Vercel.AI.Google/GoogleRetrievalConfig/) | Grounding retrieval configuration. Maps to the retrievalConfig object of GoogleLanguageModelOptions. |
| [GoogleSafetySetting](/api/Vercel.AI.Google/GoogleSafetySetting/) | A safety setting. Maps to an entry of safetySettings of GoogleLanguageModelOptions. |
| [GoogleSamplingCapabilities](/api/Vercel.AI.Google/GoogleSamplingCapabilities/) | Maps to the sampling section of GoogleLanguageCapabilities. |
| [GoogleSearchOptions](/api/Vercel.AI.Google/GoogleSearchOptions/) | Arguments of GoogleSearch(GoogleSearchOptions, string). Maps to GoogleSearchToolArgs. |
| [GoogleServiceCollectionExtensions](/api/Vercel.AI.Google/GoogleServiceCollectionExtensions/) | Registers Google and Vertex. |
| [GoogleSpeechCall](/api/Vercel.AI.Google/GoogleSpeechCall/) | Speech request settings beyond the shared text and voice fields. |
| [GoogleSpeechInput](/api/Vercel.AI.Google/GoogleSpeechInput/) | Inspects a speech transcript before a model call. |
| [GoogleSpeechInspection](/api/Vercel.AI.Google/GoogleSpeechInspection/) | Transcript text and whether the voice is a custom voice. |
| [GoogleSpeechMetadata](/api/Vercel.AI.Google/GoogleSpeechMetadata/) | The speaker and style of a turn. Maps to speechMetadata. |
| [GoogleSpeechModel](/api/Vercel.AI.Google/GoogleSpeechModel/) | Gemini text-to-speech. Posts to generateContent with an audio response modality. |
| [GoogleSpeechModelOptions](/api/Vercel.AI.Google/GoogleSpeechModelOptions/) | Google speech options. Assign it to ProviderOptions as it is. Maps to GoogleSpeechModelOptions. |
| [GoogleSpeechMultiSpeakerVoiceConfig](/api/Vercel.AI.Google/GoogleSpeechMultiSpeakerVoiceConfig/) | Multi-speaker configuration of dialogue audio. Maps to multiSpeakerVoiceConfig. |
| [GoogleSpeechPreparation](/api/Vercel.AI.Google/GoogleSpeechPreparation/) | A prepared Gemini speech request. |
| [GoogleSpeechResult](/api/Vercel.AI.Google/GoogleSpeechResult/) | Speech audio plus the response metadata recorded for the call. |
| [GoogleSpeechSpeakerVoiceConfig](/api/Vercel.AI.Google/GoogleSpeechSpeakerVoiceConfig/) | A speaker and its prebuilt voice. Maps to an item of speakerVoiceConfigs. |
| [GoogleSpeechTranslation](/api/Vercel.AI.Google/GoogleSpeechTranslation/) | Speech translation configuration for the Gemini Live API. The socket itself is not opened here. |
| [GoogleSpeechTranslationModel](/api/Vercel.AI.Google/GoogleSpeechTranslationModel/) | Google speech translation model over the Gemini Live API WebSocket. Maps to GoogleSpeechTranslationModel. |
| [GoogleSpeechTranslationModelConfig](/api/Vercel.AI.Google/GoogleSpeechTranslationModelConfig/) | Settings of GoogleSpeechTranslationModel. Maps to GoogleSpeechTranslationModelConfig. |
| [GoogleSpeechTranslationModelOptions](/api/Vercel.AI.Google/GoogleSpeechTranslationModelOptions/) | Google speech translation options. Assign it to ProviderOptions as it is. Maps to GoogleSpeechTranslationModelOptions. |
| [GoogleSpeechTurn](/api/Vercel.AI.Google/GoogleSpeechTurn/) | A turn of a structured transcript. Maps to an item of turns. |
| [GoogleSpreadsheetMetadata](/api/Vercel.AI.Google/GoogleSpreadsheetMetadata/) | Sheet selection for spreadsheet file parts. Maps to spreadsheetMetadata. |
| [GoogleSystemTurn](/api/Vercel.AI.Google/GoogleSystemTurn/) | A system turn. |
| [GoogleText](/api/Vercel.AI.Google/GoogleText/) | Generated text that can carry a thought signature. |
| [GoogleTextAssistantPart](/api/Vercel.AI.Google/GoogleTextAssistantPart/) | Assistant text. |
| [GoogleTextUserPart](/api/Vercel.AI.Google/GoogleTextUserPart/) | User text. |
| [GoogleThinking](/api/Vercel.AI.Google/GoogleThinking/) | Maps the shared reasoning option onto Gemini thinking configuration. |
| [GoogleThinkingConfig](/api/Vercel.AI.Google/GoogleThinkingConfig/) | Thinking configuration. Maps to the thinkingConfig object of GoogleLanguageModelOptions. |
| [GoogleTokenUsage](/api/Vercel.AI.Google/GoogleTokenUsage/) | Token usage converted from Gemini usageMetadata. |
| [GoogleToolCall](/api/Vercel.AI.Google/GoogleToolCall/) | A tool call that records whether the provider executed it. |
| [GoogleToolCallAssistantPart](/api/Vercel.AI.Google/GoogleToolCallAssistantPart/) | An assistant function or server tool call. |
| [GoogleToolCapabilities](/api/Vercel.AI.Google/GoogleToolCapabilities/) | Maps to the tools section of GoogleLanguageCapabilities. |
| [GoogleToolContentPart](/api/Vercel.AI.Google/GoogleToolContentPart/) | One multimodal tool-result part. |
| [GoogleToolPreparation](/api/Vercel.AI.Google/GoogleToolPreparation/) | Tools and toolConfig prepared for a generateContent request. |
| [GoogleToolResultAssistantPart](/api/Vercel.AI.Google/GoogleToolResultAssistantPart/) | A tool result inside an assistant turn. Maps to the assistant tool-result part. |
| [GoogleToolResultPart](/api/Vercel.AI.Google/GoogleToolResultPart/) | One tool result. |
| [GoogleTools](/api/Vercel.AI.Google/GoogleTools/) | Factories for the Google provider-defined tools. Each returns a Tool that Google runs. Maps to googleTools. The name is the name the model and the results use. It defaults to the tool's wire name. |
| [GoogleToolTurn](/api/Vercel.AI.Google/GoogleToolTurn/) | A tool-result turn. |
| [GoogleTranscriptionModel](/api/Vercel.AI.Google/GoogleTranscriptionModel/) | Gemini transcription. Unary models post to the Interactions API. |
| [GoogleTranscriptionModelOptions](/api/Vercel.AI.Google/GoogleTranscriptionModelOptions/) | Google transcription options. Assign it to ProviderOptions as it is. Maps to GoogleTranscriptionModelOptions. |
| [GoogleTranscriptionStreamingOptions](/api/Vercel.AI.Google/GoogleTranscriptionStreamingOptions/) | Options of live transcription. Maps to streaming. |
| [GoogleTurn](/api/Vercel.AI.Google/GoogleTurn/) | One rich prompt turn used by the message converter. |
| [GoogleUsage](/api/Vercel.AI.Google/GoogleUsage/) | Converts Gemini usageMetadata. |
| [GoogleUserPart](/api/Vercel.AI.Google/GoogleUserPart/) | A user content part. |
| [GoogleUserTurn](/api/Vercel.AI.Google/GoogleUserTurn/) | A user turn. |
| [GoogleVertexAnthropicModelId](/api/Vercel.AI.Google/GoogleVertexAnthropicModelId/) | Known Claude model ids on Vertex AI. Any other string is accepted too. Maps to GoogleVertexModelIds['anthropic']. |
| [GoogleVertexAnthropicOptions](/api/Vercel.AI.Google/GoogleVertexAnthropicOptions/) | Settings for Anthropic on Vertex. |
| [GoogleVertexAnthropicProvider](/api/Vercel.AI.Google/GoogleVertexAnthropicProvider/) | Anthropic on Vertex. Sends the Anthropic Messages body to rawPredict with anthropic_version in the body. Vertex does not accept URL sources or strict tools. Native output is opt-in. |
| [GoogleVertexAuth](/api/Vercel.AI.Google/GoogleVertexAuth/) | Header construction for Vertex. Live Application Default Credentials are not contacted. |
| [GoogleVertexAuthEdge](/api/Vercel.AI.Google/GoogleVertexAuthEdge/) | Port of google-vertex-auth-edge.ts: signs a service account JWT and exchanges it for an access token, without Application Default Credentials. |
| [GoogleVertexCloudSpeechModel](/api/Vercel.AI.Google/GoogleVertexCloudSpeechModel/) | Cloud Text-to-Speech text:synthesize for Chirp 3 HD voices. |
| [GoogleVertexEdge](/api/Vercel.AI.Google/GoogleVertexEdge/) | Port of google-vertex-provider-edge.ts and the \*-provider-edge.ts files of the Anthropic, MaaS and xAI partner providers: the providers that sign in with a service account through GoogleVertexAuthEdge, without Application Default Credentials. A token generator that the options already hold is kept. |
| [GoogleVertexEmbeddingModel](/api/Vercel.AI.Google/GoogleVertexEmbeddingModel/) | Vertex AI embedding model. Most models use :predict. gemini-embedding-2 and gemini-embedding-2-preview use :embedContent, one value per call. Maps to GoogleVertexEmbeddingModel. |
| [GoogleVertexEmbeddingModelId](/api/Vercel.AI.Google/GoogleVertexEmbeddingModelId/) | Known embedding model ids on Vertex AI. Any other string is accepted too. Maps to GoogleVertexModelIds['embedding']. |
| [GoogleVertexEmbeddingModelOptions](/api/Vercel.AI.Google/GoogleVertexEmbeddingModelOptions/) | Provider options of Google Vertex embedding models. Assign it to ProviderOptions as it is. Maps to GoogleVertexEmbeddingModelOptions of google-vertex-embedding-model-options.ts. |
| [GoogleVertexEndpoints](/api/Vercel.AI.Google/GoogleVertexEndpoints/) | Vertex host and URL construction. Locations are single DNS labels so they cannot rewrite the host. |
| [GoogleVertexGeminiTranscriptionModel](/api/Vercel.AI.Google/GoogleVertexGeminiTranscriptionModel/) | Vertex Gemini transcription through generateContent. |
| [GoogleVertexGeminiTranscriptionModelId](/api/Vercel.AI.Google/GoogleVertexGeminiTranscriptionModelId/) | Known Gemini transcription model ids on Vertex AI. Any other string is accepted too. Maps to GoogleVertexModelIds['geminiTranscription']. |
| [GoogleVertexImageModel](/api/Vercel.AI.Google/GoogleVertexImageModel/) | Gemini image generation on Vertex AI. The call runs through GoogleLanguageModel with the IMAGE response modality. Provider options are read from googleVertex, then vertex. Maps to GoogleVertexImageModel. |
| [GoogleVertexImageModelId](/api/Vercel.AI.Google/GoogleVertexImageModelId/) | Known image model ids on Vertex AI. Any other string is accepted too. Maps to GoogleVertexModelIds['image']. |
| [GoogleVertexImageModelOptions](/api/Vercel.AI.Google/GoogleVertexImageModelOptions/) | Vertex image options of Gemini image models: the language model options, written under googleVertex. ResponseModalities is ignored. Assign it to ProviderOptions as it is. Maps to GoogleVertexImageModelOptions. |
| [GoogleVertexMaasModelId](/api/Vercel.AI.Google/GoogleVertexMaasModelId/) | Known Model as a Service (MaaS) model ids on Vertex AI. Any other string is accepted too. Maps to GoogleVertexModelIds['maas']. |
| [GoogleVertexMaasProvider](/api/Vercel.AI.Google/GoogleVertexMaasProvider/) | Vertex MaaS OpenAI-compatible endpoint. |
| [GoogleVertexModelId](/api/Vercel.AI.Google/GoogleVertexModelId/) | Known Gemini language model ids on Vertex AI. Any other string is accepted too. Maps to GoogleVertexModelIds['language']. |
| [GoogleVertexNode](/api/Vercel.AI.Google/GoogleVertexNode/) | Port of google-vertex-provider.ts and the \*-provider-node.ts files of the Anthropic, MaaS and xAI partner providers: the providers that authenticate with Application Default Credentials. GoogleVertexProvider is the port of google-vertex-provider-base.ts. |
| [GoogleVertexPartnerOptions](/api/Vercel.AI.Google/GoogleVertexPartnerOptions/) | Settings for the OpenAI-compatible MaaS and xAI endpoints on Vertex. |
| [GoogleVertexProvider](/api/Vercel.AI.Google/GoogleVertexProvider/) | Google Vertex AI provider. |
| [GoogleVertexRagStoreOptions](/api/Vercel.AI.Google/GoogleVertexRagStoreOptions/) | Arguments of VertexRagStore(GoogleVertexRagStoreOptions, string). |
| [GoogleVertexSpeechModelId](/api/Vercel.AI.Google/GoogleVertexSpeechModelId/) | Known speech model ids on Vertex AI. Any other string is accepted too. Maps to GoogleVertexModelIds['speech']. |
| [GoogleVertexSpeechTranscriptionModel](/api/Vercel.AI.Google/GoogleVertexSpeechTranscriptionModel/) | Cloud Speech-to-Text recognize. |
| [GoogleVertexTools](/api/Vercel.AI.Google/GoogleVertexTools/) | The provider-defined tools Vertex AI supports. Maps to googleVertexTools in google-vertex-tools.ts. |
| [GoogleVertexTranscriptionModelGeminiOptions](/api/Vercel.AI.Google/GoogleVertexTranscriptionModelGeminiOptions/) | Options of Gemini transcription models on Vertex, sent under googleVertex. Assign it to ProviderOptions as it is. Maps to GoogleVertexTranscriptionModelGeminiOptions. |
| [GoogleVertexTranscriptionModelId](/api/Vercel.AI.Google/GoogleVertexTranscriptionModelId/) | Known Cloud Speech-to-Text transcription model ids on Vertex AI. Any other string is accepted too. Maps to GoogleVertexModelIds['transcription']. |
| [GoogleVertexTranscriptionModelOptions](/api/Vercel.AI.Google/GoogleVertexTranscriptionModelOptions/) | Vertex Speech-to-Text (Chirp) transcription options, sent under googleVertex. Assign it to ProviderOptions as it is. Maps to GoogleVertexTranscriptionModelOptions. |
| [GoogleVertexVideoModel](/api/Vercel.AI.Google/GoogleVertexVideoModel/) | Google Vertex video model (Veo). DoStartAsync(VideoModelCall, CancellationToken) starts a long-running prediction and DoStatusAsync(VideoModelCall, CancellationToken) fetches it. The operation is a JSON object with the operationName. |
| [GoogleVertexVideoModelId](/api/Vercel.AI.Google/GoogleVertexVideoModelId/) | Known video model ids on Vertex AI. Any other string is accepted too. Maps to GoogleVertexModelIds['video']. |
| [GoogleVertexVideoModelOptions](/api/Vercel.AI.Google/GoogleVertexVideoModelOptions/) | Port of GoogleVertexVideoModelOptions (google-vertex-video-model-options.ts). Read from providerOptions.googleVertex, or the legacy providerOptions.vertex. |
| [GoogleVertexXaiModelId](/api/Vercel.AI.Google/GoogleVertexXaiModelId/) | Known xAI model ids on Vertex AI. Any other string is accepted too. Maps to GoogleVertexModelIds['xai']. |
| [GoogleVertexXaiProvider](/api/Vercel.AI.Google/GoogleVertexXaiProvider/) | xAI Grok models hosted on Vertex. |
| [GoogleVideoMetadata](/api/Vercel.AI.Google/GoogleVideoMetadata/) | Metadata for preprocessing video file parts. |
| [GoogleVideoModel](/api/Vercel.AI.Google/GoogleVideoModel/) | Veo video model. DoStartAsync(VideoModelCall, CancellationToken) posts predictLongRunning and DoStatusAsync(VideoModelCall, CancellationToken) reads the operation. The operation is a JSON object with the operationName. |
| [GoogleVideoModelOptions](/api/Vercel.AI.Google/GoogleVideoModelOptions/) | Provider options for Google video generation, read from providerOptions.google. Upstream GoogleVideoModelOptions. |
| [GoogleVideoModelReferenceImage](/api/Vercel.AI.Google/GoogleVideoModelReferenceImage/) | A reference image for Veo style or asset guidance. Upstream inline type of referenceImages. |
| [GoogleWarning](/api/Vercel.AI.Google/GoogleWarning/) | A warning produced while preparing a Gemini request. |
| [PrepareGoogleInteractionsToolsResult](/api/Vercel.AI.Google/PrepareGoogleInteractionsToolsResult/) | Result of Prepare(IReadOnlyList&lt;LanguageModelTool&gt;, ToolChoice): the tools and tool_choice request fields and the warnings. |
| [ToolResultDownloads](/api/Vercel.AI.Google/ToolResultDownloads/) | Settings for downloading remote files that a tool result returns. Maps to toolResultDownloads. |
| [VertexOptions](/api/Vercel.AI.Google/VertexOptions/) | Vertex settings. The default route stays compatible with the regional v1 publisher URL. |

## Enums

| Type | Summary |
| --- | --- |
| [GoogleCacheControlMode](/api/Vercel.AI.Google/GoogleCacheControlMode/) | Mode of request-level context caching. Maps to the cacheControl.mode enum. |
| [GoogleDecisionResolution](/api/Vercel.AI.Google/GoogleDecisionResolution/) | Visual resolution of decision state. Maps to the resolutionSchema enum of google-decision-model-options.ts. |
| [GoogleDocumentContentLayer](/api/Vercel.AI.Google/GoogleDocumentContentLayer/) | Content layer of a document. Maps to documentMetadata.contentLayers. |
| [GoogleEmbeddingTaskType](/api/Vercel.AI.Google/GoogleEmbeddingTaskType/) | Intended use of the embeddings. Maps to the taskType enum. |
| [GoogleHarmBlockThreshold](/api/Vercel.AI.Google/GoogleHarmBlockThreshold/) | Block threshold of a safety setting. Maps to the threshold enum. |
| [GoogleHarmCategory](/api/Vercel.AI.Google/GoogleHarmCategory/) | Category of a safety setting. Maps to the safetySettings[].category enum. |
| [GoogleImageAspectRatio](/api/Vercel.AI.Google/GoogleImageAspectRatio/) | Aspect ratio of a generated image. Maps to the imageConfig.aspectRatio enum. |
| [GoogleImageBackground](/api/Vercel.AI.Google/GoogleImageBackground/) | Alpha handling of generated images. Maps to the imageConfig.background enum. |
| [GoogleImageOutputMimeType](/api/Vercel.AI.Google/GoogleImageOutputMimeType/) | Image output format. Vertex AI only. Maps to the imageOutputOptions.mimeType enum. |
| [GoogleImageReferenceType](/api/Vercel.AI.Google/GoogleImageReferenceType/) | Role of an input image in a mask-constrained edit. Maps to the imageMetadata.referenceType enum. |
| [GoogleImageSize](/api/Vercel.AI.Google/GoogleImageSize/) | Size of a generated image. Maps to the imageConfig.imageSize enum. |
| [GoogleImageTask](/api/Vercel.AI.Google/GoogleImageTask/) | Image task of a request. Maps to the imageConfig.task enum. |
| [GoogleInteractionsEnvironmentSourceType](/api/Vercel.AI.Google/GoogleInteractionsEnvironmentSourceType/) | Kind of an environment source. Maps to the environment.sources[].type enum. |
| [GoogleInteractionsFileResolution](/api/Vercel.AI.Google/GoogleInteractionsFileResolution/) | Visual resolution of one file. Maps to the resolution enum of GoogleInteractionsFileOptions. |
| [GoogleInteractionsMediaResolution](/api/Vercel.AI.Google/GoogleInteractionsMediaResolution/) | Media resolution of an interaction. Maps to the mediaResolution enum. |
| [GoogleInteractionsPageLayer](/api/Vercel.AI.Google/GoogleInteractionsPageLayer/) | Content layer of a document page. Maps to pageOptions.contentLayers. |
| [GoogleInteractionsProcessingMode](/api/Vercel.AI.Google/GoogleInteractionsProcessingMode/) | How Gemini processes a file. Maps to the processing enum and its static object. |
| [GoogleInteractionsRealtimeConversation](/api/Vercel.AI.Google/GoogleInteractionsRealtimeConversation/) | Conversation semantics of a Gemini Live Interactions API model. Maps to GoogleInteractionsRealtimeConversation of google-interactions-realtime-model-options.ts. |
| [GoogleInteractionsReferenceType](/api/Vercel.AI.Google/GoogleInteractionsReferenceType/) | Role of an input image in a mask-constrained edit. Maps to the referenceType enum. |
| [GoogleInteractionsResponseModality](/api/Vercel.AI.Google/GoogleInteractionsResponseModality/) | Output modality of an interaction. Maps to the responseModalities enum. |
| [GoogleInteractionsSpreadsheetLayer](/api/Vercel.AI.Google/GoogleInteractionsSpreadsheetLayer/) | Content layer of a spreadsheet. Maps to spreadsheetOptions.contentLayers. |
| [GoogleInteractionsThinkingSummaries](/api/Vercel.AI.Google/GoogleInteractionsThinkingSummaries/) | Whether the model returns thinking summaries. Maps to the thinkingSummaries enum. |
| [GoogleInteractionsVideoAspectRatio](/api/Vercel.AI.Google/GoogleInteractionsVideoAspectRatio/) | Aspect ratio of a generated video. Maps to the video responseFormat.aspectRatio enum. |
| [GoogleInteractionsVideoDelivery](/api/Vercel.AI.Google/GoogleInteractionsVideoDelivery/) | How a generated video is delivered. Maps to the video responseFormat.delivery enum. |
| [GoogleInteractionsVideoLayer](/api/Vercel.AI.Google/GoogleInteractionsVideoLayer/) | Content layer of a video. Maps to contentLayers of the static processing object. |
| [GoogleInteractionsVideoResolution](/api/Vercel.AI.Google/GoogleInteractionsVideoResolution/) | Resolution of a generated video. Maps to the video responseFormat.resolution enum. |
| [GoogleInteractionsVisualization](/api/Vercel.AI.Google/GoogleInteractionsVisualization/) | Whether a deep research agent visualizes its findings. Maps to the visualization enum. |
| [GoogleMediaProcessing](/api/Vercel.AI.Google/GoogleMediaProcessing/) | How Gemini processes a video file part. Maps to the mediaProcessing enum. |
| [GoogleMediaResolutionLevel](/api/Vercel.AI.Google/GoogleMediaResolutionLevel/) | Media resolution of a request. Maps to the mediaResolution enum. |
| [GooglePersonGeneration](/api/Vercel.AI.Google/GooglePersonGeneration/) | Whether people may be generated. Vertex AI only. Maps to the imageConfig.personGeneration enum. |
| [GoogleProminentPeople](/api/Vercel.AI.Google/GoogleProminentPeople/) | Whether prominent people may be generated. Vertex AI only. Maps to the imageConfig.prominentPeople enum. |
| [GoogleRealtimeApi](/api/Vercel.AI.Google/GoogleRealtimeApi/) | Realtime API selected by Api. Maps to the api option of GoogleRealtimeOptions. |
| [GoogleRequestType](/api/Vercel.AI.Google/GoogleRequestType/) | Request type of a Vertex AI request. Maps to the requestType enum. |
| [GoogleResponseModality](/api/Vercel.AI.Google/GoogleResponseModality/) | Output modality of a Gemini response. Maps to the responseModalities enum. |
| [GoogleServiceTier](/api/Vercel.AI.Google/GoogleServiceTier/) | Service tier of a Gemini request. Maps to the serviceTier enum. |
| [GoogleSharedRequestType](/api/Vercel.AI.Google/GoogleSharedRequestType/) | Shared (PayGo) tier of a Vertex AI request. Maps to the sharedRequestType enum. |
| [GoogleSpreadsheetContentLayer](/api/Vercel.AI.Google/GoogleSpreadsheetContentLayer/) | Content layer of a spreadsheet. Maps to spreadsheetMetadata.contentLayers. |
| [GoogleThinkingLevel](/api/Vercel.AI.Google/GoogleThinkingLevel/) | Thinking depth of a Gemini 3 model. Maps to the thinkingLevel enum. |
| [GoogleTranscriptionMode](/api/Vercel.AI.Google/GoogleTranscriptionMode/) | Transcription output formatting. Maps to the mode enum. |
| [GoogleVideoContentLayer](/api/Vercel.AI.Google/GoogleVideoContentLayer/) | Content layer of a video. Maps to videoMetadata.contentLayers. |
