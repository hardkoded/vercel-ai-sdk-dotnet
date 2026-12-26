---
title: "Vercel.AI.Gateway"
description: "Vercel AI Gateway provider."
editUrl: false
sidebar:
  label: "Vercel.AI.Gateway"
---

[API reference](/api/)

Vercel AI Gateway provider.

## Classes

| Type | Summary |
| --- | --- |
| [DecisionFallbackCondition](/api/Vercel.AI.Gateway/DecisionFallbackCondition/) | A condition on the primary model's answers. Set the properties of one shape: ConfidenceBelow, ProbabilityBetween, Any, All or AtLeast. Groups nest at most five levels deep, which the SDK checks at runtime. Maps to DecisionFallbackCondition. |
| [DeepSeekFetchOutput](/api/Vercel.AI.Gateway/DeepSeekFetchOutput/) | Output of the DeepSeek Fetch tool: a DeepSeekFetchResponse or a GatewayToolError. Maps to DeepSeekFetchOutput. |
| [DeepSeekFetchResponse](/api/Vercel.AI.Gateway/DeepSeekFetchResponse/) | Output of the DeepSeek Fetch tool. Maps to DeepSeekFetchResponse. |
| [DeepSeekSearchOutput](/api/Vercel.AI.Gateway/DeepSeekSearchOutput/) | Output of the DeepSeek Search tool: a DeepSeekSearchResponse or a GatewayToolError. Maps to DeepSeekSearchOutput. |
| [DeepSeekSearchResponse](/api/Vercel.AI.Gateway/DeepSeekSearchResponse/) | Output of the DeepSeek Search tool. Maps to DeepSeekSearchResponse. |
| [DeepSeekSearchResult](/api/Vercel.AI.Gateway/DeepSeekSearchResult/) | One DeepSeek search result. Maps to DeepSeekSearchResult. |
| [GatewayAccessPolicyDeniedError](/api/Vercel.AI.Gateway/GatewayAccessPolicyDeniedError/) | An AI Gateway access policy that applies to the request does not allow the requested model or provider. |
| [GatewayAsyncJobMetadata](/api/Vercel.AI.Gateway/GatewayAsyncJobMetadata/) | Metadata for an asynchronous AI Gateway job. Maps to GatewayAsyncJobMetadata. |
| [GatewayAsyncJobWebhookDataBase](/api/Vercel.AI.Gateway/GatewayAsyncJobWebhookDataBase/) | Job fields of an AI Gateway webhook event. Maps to GatewayAsyncJobWebhookDataBase. |
| [GatewayAuthenticationError](/api/Vercel.AI.Gateway/GatewayAuthenticationError/) | Authentication failed. |
| [GatewayBatchApi](/api/Vercel.AI.Gateway/GatewayBatchApi/) | AI Gateway batch API. Downloads the JSONL results of a batch. |
| [GatewayBatchWebhookEvent](/api/Vercel.AI.Gateway/GatewayBatchWebhookEvent/) | Terminal webhook event of a batch job. Maps to GatewayBatchWebhookEvent. |
| [GatewayBrowserbaseFetch](/api/Vercel.AI.Gateway/GatewayBrowserbaseFetch/) | Declares the Gateway Browserbase Fetch tool: fetches a page through Browserbase and returns the raw body, Markdown, or JSON extracted with a schema. The AI Gateway executes it for any model. Maps to gatewayTools.browserbaseFetch. |
| [GatewayBrowserbaseFetchConfig](/api/Vercel.AI.Gateway/GatewayBrowserbaseFetchConfig/) | Configuration of the Gateway Browserbase Fetch tool. Maps to BrowserbaseFetchConfig. |
| [GatewayBrowserbaseSearch](/api/Vercel.AI.Gateway/GatewayBrowserbaseSearch/) | Declares the Gateway Browserbase Search tool: a web search through Browserbase. The AI Gateway executes it for any model. Maps to gatewayTools.browserbaseSearch. |
| [GatewayBrowserbaseSearchConfig](/api/Vercel.AI.Gateway/GatewayBrowserbaseSearchConfig/) | Configuration of the Gateway Browserbase Search tool. Maps to BrowserbaseSearchConfig. |
| [GatewayCatalogProviderOptions](/api/Vercel.AI.Gateway/GatewayCatalogProviderOptions/) | Options accepted under providerOptions.gateway, grouped by model type. Maps to gatewayProviderOptions. |
| [GatewayConditions](/api/Vercel.AI.Gateway/GatewayConditions/) | Shared Gateway condition constants. Maps to GATEWAY_CONDITIONS. |
| [GatewayConfig](/api/Vercel.AI.Gateway/GatewayConfig/) | Configuration shared by Gateway fetchers (GatewayConfig). |
| [GatewayCreditsResponse](/api/Vercel.AI.Gateway/GatewayCreditsResponse/) | The Gateway credit balance. Maps to GatewayCreditsResponse. |
| [GatewayDecisionModel](/api/Vercel.AI.Gateway/GatewayDecisionModel/) | Answers questions through the Gateway /decision-model route. |
| [GatewayDecisionModelId](/api/Vercel.AI.Gateway/GatewayDecisionModelId/) | Known AI Gateway model ids. Maps to GatewayDecisionModelId; any other string is accepted too. |
| [GatewayDeepSeekFetch](/api/Vercel.AI.Gateway/GatewayDeepSeekFetch/) | Declares the Gateway DeepSeek Fetch tool: fetches a page as Markdown through DeepSeek's standalone Fetch API. The AI Gateway executes it for any model, separate from native model web search. Maps to gatewayTools.deepseekFetch. |
| [GatewayDeepSeekFetchConfig](/api/Vercel.AI.Gateway/GatewayDeepSeekFetchConfig/) | Developer-only configuration of the Gateway DeepSeek Fetch tool. Maps to DeepSeekFetchConfig. |
| [GatewayDeepSeekSearch](/api/Vercel.AI.Gateway/GatewayDeepSeekSearch/) | Declares the Gateway DeepSeek Search tool: searches the web through DeepSeek's standalone Search API. The AI Gateway executes it for any model, separate from native model web search. Maps to gatewayTools.deepseekSearch. |
| [GatewayDeepSeekSearchConfig](/api/Vercel.AI.Gateway/GatewayDeepSeekSearchConfig/) | Developer-only configuration of the Gateway DeepSeek Search tool. Maps to DeepSeekSearchConfig. |
| [GatewayEmbeddingModel](/api/Vercel.AI.Gateway/GatewayEmbeddingModel/) | Gateway embedding model. |
| [GatewayEmbeddingModelId](/api/Vercel.AI.Gateway/GatewayEmbeddingModelId/) | Known AI Gateway model ids. Maps to GatewayEmbeddingModelId; any other string is accepted too. |
| [GatewayError](/api/Vercel.AI.Gateway/GatewayError/) | Base class for AI Gateway errors. The message includes [generationId] when one was returned. |
| [GatewayErrors](/api/Vercel.AI.Gateway/GatewayErrors/) | Parses Gateway auth headers and error bodies. |
| [GatewayExaSearch](/api/Vercel.AI.Gateway/GatewayExaSearch/) | Declares the Gateway Exa Search tool: a web search through Exa. The AI Gateway executes it for any model. Maps to gatewayTools.exaSearch. |
| [GatewayExaSearchConfig](/api/Vercel.AI.Gateway/GatewayExaSearchConfig/) | Configuration of the Gateway Exa Search tool. Maps to ExaSearchConfig. |
| [GatewayExaSearchContentsConfig](/api/Vercel.AI.Gateway/GatewayExaSearchContentsConfig/) | Content extraction controls of the Gateway Exa Search tool. Upstream types text, highlights and subpageTarget as a union: set either the plain value or its options, not both. Maps to ExaSearchContentsConfig. |
| [GatewayExaSearchExtrasConfig](/api/Vercel.AI.Gateway/GatewayExaSearchExtrasConfig/) | Extras of the Gateway Exa Search tool. Maps to ExaSearchExtrasConfig. |
| [GatewayExaSearchHighlightsConfig](/api/Vercel.AI.Gateway/GatewayExaSearchHighlightsConfig/) | Highlights options of the Gateway Exa Search tool. Maps to ExaSearchHighlightsConfig. |
| [GatewayExaSearchTextConfig](/api/Vercel.AI.Gateway/GatewayExaSearchTextConfig/) | Text extraction options of the Gateway Exa Search tool. Maps to ExaSearchTextConfig. |
| [GatewayExtractionModel](/api/Vercel.AI.Gateway/GatewayExtractionModel/) | Extracts typed field values through the Gateway /extraction-model route. Maps to GatewayExtractionModel. |
| [GatewayExtractionModelId](/api/Vercel.AI.Gateway/GatewayExtractionModelId/) | Known AI Gateway model ids. Maps to GatewayExtractionModelId; any other string is accepted too. |
| [GatewayFailedDependencyError](/api/Vercel.AI.Gateway/GatewayFailedDependencyError/) | A dependency required by the Gateway request was unavailable. Status 424 is not retried. |
| [GatewayFetchMetadata](/api/Vercel.AI.Gateway/GatewayFetchMetadata/) | Fetches the available models (GET /config) and the credits (GET /v1/credits) from the Gateway. |
| [GatewayFetchMetadataResponse](/api/Vercel.AI.Gateway/GatewayFetchMetadataResponse/) | The models the Gateway offers. Maps to GatewayFetchMetadataResponse. |
| [GatewayForbiddenError](/api/Vercel.AI.Gateway/GatewayForbiddenError/) | The request was rejected by policy. |
| [GatewayGenerationInfo](/api/Vercel.AI.Gateway/GatewayGenerationInfo/) | Information about a Gateway generation. |
| [GatewayGenerationInfoFetcher](/api/Vercel.AI.Gateway/GatewayGenerationInfoFetcher/) | Fetches generation info (GET /v1/generation?id=) from the Gateway. |
| [GatewayGenerationInfoParams](/api/Vercel.AI.Gateway/GatewayGenerationInfoParams/) | Parameters for GetGenerationInfoAsync(GatewayGenerationInfoParams, CancellationToken). |
| [GatewayImageModel](/api/Vercel.AI.Gateway/GatewayImageModel/) | Gateway image model. |
| [GatewayImageModelId](/api/Vercel.AI.Gateway/GatewayImageModelId/) | Known AI Gateway model ids. Maps to GatewayImageModelId; any other string is accepted too. |
| [GatewayInternalServerError](/api/Vercel.AI.Gateway/GatewayInternalServerError/) | The Gateway failed internally. |
| [GatewayInvalidRequestError](/api/Vercel.AI.Gateway/GatewayInvalidRequestError/) | The Gateway rejected the request. |
| [GatewayKnownLiveModelId](/api/Vercel.AI.Gateway/GatewayKnownLiveModelId/) | Realtime model ids that use the continuous Live API by default. Maps to gatewayLiveModelIds and GatewayKnownLiveModelId. Other ids use the realtime API unless Live is passed. |
| [GatewayLanguageModel](/api/Vercel.AI.Gateway/GatewayLanguageModel/) | Gateway language model. The request body is the V4 call options. |
| [GatewayLanguageModelEntry](/api/Vercel.AI.Gateway/GatewayLanguageModelEntry/) | A model the Gateway offers. Maps to GatewayLanguageModelEntry. |
| [GatewayLanguageModelSpecification](/api/Vercel.AI.Gateway/GatewayLanguageModelSpecification/) | The AI SDK specification of a Gateway model. Maps to GatewayLanguageModelSpecification. |
| [GatewayMintedClientSecret](/api/Vercel.AI.Gateway/GatewayMintedClientSecret/) | A client secret minted through the Gateway. ExpiresAt is epoch seconds. |
| [GatewayModelCapabilitiesLookup](/api/Vercel.AI.Gateway/GatewayModelCapabilitiesLookup/) | Public model capability lookup. Maps to gatewayModelCapabilities. |
| [GatewayModelCapabilitiesResult](/api/Vercel.AI.Gateway/GatewayModelCapabilitiesResult/) | Public metadata of a Gateway catalog model. Maps to the result of gatewayModelCapabilities. |
| [GatewayModelCatalogEntry](/api/Vercel.AI.Gateway/GatewayModelCatalogEntry/) | Catalog entry describing a valid AI Gateway model ID, the public upstream providers serving it, and the providerOptions accepted when called through AI Gateway. Maps to GatewayModelCatalogEntry. |
| [GatewayModelCatalogOptions](/api/Vercel.AI.Gateway/GatewayModelCatalogOptions/) | Builds GatewayModelCatalogEntry values from compact per-model specs, combining Gateway-level options with every serving or reconciled upstream provider namespace. Maps to gateway-model-catalog-options.ts. |
| [GatewayModelEndpointCapabilities](/api/Vercel.AI.Gateway/GatewayModelEndpointCapabilities/) | Metadata of one endpoint of a Gateway model. Maps to the value type of gatewayModelCapabilities().endpoints. |
| [GatewayModelFallback](/api/Vercel.AI.Gateway/GatewayModelFallback/) | A models fallback: a model ID, or a model with a When condition on the primary model's answers. Maps to GatewayModelFallback. |
| [GatewayModelId](/api/Vercel.AI.Gateway/GatewayModelId/) | Known AI Gateway model ids. Maps to GatewayModelId; any other string is accepted too. |
| [GatewayModelNotFoundError](/api/Vercel.AI.Gateway/GatewayModelNotFoundError/) | The requested model is not available. |
| [GatewayModelPricing](/api/Vercel.AI.Gateway/GatewayModelPricing/) | Pricing of a Gateway model, in USD per token. Maps to the pricing of GatewayLanguageModelEntry. |
| [GatewayModelRowSpec](/api/Vercel.AI.Gateway/GatewayModelRowSpec/) | Compact per-model catalog spec without the model type. Maps to GatewayModelRowSpec. |
| [GatewayModelSpec](/api/Vercel.AI.Gateway/GatewayModelSpec/) | Compact per-model catalog spec. Maps to GatewayModelSpec. |
| [GatewayModelTypes](/api/Vercel.AI.Gateway/GatewayModelTypes/) | Maps GatewayModelType to and from the upstream string literal. |
| [GatewayNotFoundError](/api/Vercel.AI.Gateway/GatewayNotFoundError/) | A Gateway resource was not found. |
| [GatewayOptions](/api/Vercel.AI.Gateway/GatewayOptions/) | AI Gateway settings. The default base URL is https://ai-gateway.vercel.sh/v4/ai. |
| [GatewayParallelSearch](/api/Vercel.AI.Gateway/GatewayParallelSearch/) | Declares the Gateway Parallel Search tool: a web search through Parallel. The AI Gateway executes it for any model. Maps to gatewayTools.parallelSearch. |
| [GatewayParallelSearchConfig](/api/Vercel.AI.Gateway/GatewayParallelSearchConfig/) | Configuration of the Gateway Parallel Search tool. Maps to ParallelSearchConfig. |
| [GatewayParallelSearchExcerpts](/api/Vercel.AI.Gateway/GatewayParallelSearchExcerpts/) | Excerpt configuration of the Gateway Parallel Search tool. Maps to ParallelSearchExcerpts. |
| [GatewayParallelSearchFetchPolicy](/api/Vercel.AI.Gateway/GatewayParallelSearchFetchPolicy/) | Fetch policy of the Gateway Parallel Search tool. Maps to ParallelSearchFetchPolicy. |
| [GatewayParallelSearchSourcePolicy](/api/Vercel.AI.Gateway/GatewayParallelSearchSourcePolicy/) | Source policy of the Gateway Parallel Search tool. Maps to ParallelSearchSourcePolicy. |
| [GatewayPerplexitySearch](/api/Vercel.AI.Gateway/GatewayPerplexitySearch/) | Declares the Gateway Perplexity Search tool: a web search through Perplexity. The AI Gateway executes it for any model. Maps to gatewayTools.perplexitySearch. |
| [GatewayPerplexitySearchConfig](/api/Vercel.AI.Gateway/GatewayPerplexitySearchConfig/) | Configuration of the Gateway Perplexity Search tool. Maps to PerplexitySearchConfig. |
| [GatewayProvider](/api/Vercel.AI.Gateway/GatewayProvider/) | Vercel AI Gateway provider. Language, embedding, image, and video calls use the Gateway V4 routes (/language-model, /embedding-model, /image-model, /video-model). |
| [GatewayProviderMetadata](/api/Vercel.AI.Gateway/GatewayProviderMetadata/) | Shape of the inner providerMetadata.gateway object returned by AI Gateway operations. Maps to GatewayProviderMetadata. Additional fields may be added without a package update. |
| [GatewayProviderOptions](/api/Vercel.AI.Gateway/GatewayProviderOptions/) | The gateway provider options of a call. Maps to GatewayProviderOptions. Service-owned options the Gateway adds without an SDK release go in AdditionalProperties. |
| [GatewayPublicModelCapabilities](/api/Vercel.AI.Gateway/GatewayPublicModelCapabilities/) | Public capability metadata projected by gatewayModelCapabilities(). Maps to GatewayPublicModelCapabilities. |
| [GatewayRateLimitError](/api/Vercel.AI.Gateway/GatewayRateLimitError/) | A Gateway rate limit. |
| [GatewayRealtimeAuth](/api/Vercel.AI.Gateway/GatewayRealtimeAuth/) | Shared WebSocket subprotocol contract for AI Gateway realtime, streaming transcription, and streaming speech auth. Maps to gateway-realtime-auth.ts. The Gateway auth (bearer) token travels through the Sec-WebSocket-Protocol handshake because a browser WebSocket cannot set request headers. |
| [GatewayRealtimeClientSecret](/api/Vercel.AI.Gateway/GatewayRealtimeClientSecret/) | A client secret together with the WebSocket URL to open. Maps to RealtimeModelV4ClientSecretResult. |
| [GatewayRealtimeModel](/api/Vercel.AI.Gateway/GatewayRealtimeModel/) | Realtime model backed by the AI Gateway. The Gateway normalizes realtime like every other modality, so this model is a thin identity codec over the normalized protocol; only the connection and authentication are Gateway-specific. |
| [GatewayRealtimeModelConfig](/api/Vercel.AI.Gateway/GatewayRealtimeModelConfig/) | Configuration of a GatewayRealtimeModel. Maps to GatewayRealtimeModelConfig. |
| [GatewayRealtimeModelId](/api/Vercel.AI.Gateway/GatewayRealtimeModelId/) | Known AI Gateway model ids. Maps to GatewayRealtimeModelId; any other string is accepted too. |
| [GatewayRealtimeModelLive](/api/Vercel.AI.Gateway/GatewayRealtimeModelLive/) | Live model backed by the AI Gateway. Live is a continuous conversation API: one session-start opens the session, PCM audio streams in both directions, and session-close ends it with final usage. The client speaks the Gateway's normalized Live protocol on /live-model, and the Gateway runs the provider mapping server-side, so server events arrive already normalized. Maps to GatewayRealtimeModelLive. |
| [GatewayRealtimeModelLiveConfig](/api/Vercel.AI.Gateway/GatewayRealtimeModelLiveConfig/) | Configuration of a GatewayRealtimeModelLive. Maps to GatewayRealtimeModelLiveConfig. |
| [GatewayRealtimeOptions](/api/Vercel.AI.Gateway/GatewayRealtimeOptions/) | Maps to GatewayRealtimeOptions. |
| [GatewayRealtimeWebSocketConfig](/api/Vercel.AI.Gateway/GatewayRealtimeWebSocketConfig/) | URL and subprotocols a client opens a WebSocket with. Maps to the result of getWebSocketConfig. |
| [GatewayRerankingModel](/api/Vercel.AI.Gateway/GatewayRerankingModel/) | Reranks documents through the Gateway /reranking-model route. Maps to GatewayRerankingModel. |
| [GatewayRerankingModelId](/api/Vercel.AI.Gateway/GatewayRerankingModelId/) | Known AI Gateway model ids. Maps to GatewayRerankingModelId; any other string is accepted too. |
| [GatewayResponseError](/api/Vercel.AI.Gateway/GatewayResponseError/) | The Gateway error body could not be read. |
| [GatewayServiceCollectionExtensions](/api/Vercel.AI.Gateway/GatewayServiceCollectionExtensions/) | Registers the Gateway provider. |
| [GatewaySpeechFactoryGetTokenResult](/api/Vercel.AI.Gateway/GatewaySpeechFactoryGetTokenResult/) | The result of minting a streaming speech client secret. Maps to GatewaySpeechFactoryGetTokenResult. |
| [GatewaySpeechModel](/api/Vercel.AI.Gateway/GatewaySpeechModel/) | Gateway speech model, routed through /speech-model. Maps to GatewaySpeechModel in gateway-speech-model.ts. Streaming speech runs over the /speech-model WebSocket. |
| [GatewaySpeechModelId](/api/Vercel.AI.Gateway/GatewaySpeechModelId/) | Known AI Gateway model ids. Maps to GatewaySpeechModelId; any other string is accepted too. |
| [GatewaySpendReport](/api/Vercel.AI.Gateway/GatewaySpendReport/) | Fetches a spend report (GET /v1/report) from the Gateway. |
| [GatewaySpendReportParams](/api/Vercel.AI.Gateway/GatewaySpendReportParams/) | Parameters of GetSpendReportAsync(GatewaySpendReportParams, CancellationToken). Maps to GatewaySpendReportParams. |
| [GatewaySpendReportResponse](/api/Vercel.AI.Gateway/GatewaySpendReportResponse/) | A spend report. Maps to GatewaySpendReportResponse. |
| [GatewaySpendReportRow](/api/Vercel.AI.Gateway/GatewaySpendReportRow/) | A row of a spend report. Maps to GatewaySpendReportRow. |
| [GatewayTakoContents](/api/Vercel.AI.Gateway/GatewayTakoContents/) | The Gateway Tako Contents tool. It fetches the data behind one Tako result: a card's rows, or a web page's extracted text. It pairs with GatewayTakoSearch. Maps to takoContents. |
| [GatewayTakoContentsConfig](/api/Vercel.AI.Gateway/GatewayTakoContentsConfig/) | Developer configuration for Tako Contents. Each value overrides the value the model sends in a tool call. Premium, MaxCostUsd and ExtraBody are developer-only: they are not in the input schema, so the model can't see or set them. The SDK sets no defaults; the Gateway applies them. A card export is billed at the card's content.export_pricing: a baseline plus a rate per 1,000 rows. Premium cells, and cards whose export_pricing.variable_cost_max_usd is set, can cost more. Use quote_only to get an export's price first. Maps to TakoContentsConfig. |
| [GatewayTakoSearch](/api/Vercel.AI.Gateway/GatewayTakoSearch/) | JSON schemas for the Gateway Tako search tool. |
| [GatewayTakoSearchConfig](/api/Vercel.AI.Gateway/GatewayTakoSearchConfig/) | Developer-only configuration of the Gateway Tako search tool. These options are not part of the tool input, so the model cannot see or set them. The Gateway applies the defaults and validates them. Maps to TakoSearchConfig. |
| [GatewayTimeoutError](/api/Vercel.AI.Gateway/GatewayTimeoutError/) | The client timed out before the Gateway responded. |
| [GatewayToolError](/api/Vercel.AI.Gateway/GatewayToolError/) | Error returned as the output of a Gateway provider-executed tool instead of a result. Maps to GatewayToolError. |
| [GatewayTranscriptionFactoryGetTokenResult](/api/Vercel.AI.Gateway/GatewayTranscriptionFactoryGetTokenResult/) | The result of minting a streaming transcription client secret. Maps to GatewayTranscriptionFactoryGetTokenResult. |
| [GatewayTranscriptionModel](/api/Vercel.AI.Gateway/GatewayTranscriptionModel/) | Gateway transcription model, routed through /transcription-model. Maps to GatewayTranscriptionModel. Streaming transcription runs over the /transcription-model WebSocket. |
| [GatewayTranscriptionModelId](/api/Vercel.AI.Gateway/GatewayTranscriptionModelId/) | Known AI Gateway model ids. Maps to GatewayTranscriptionModelId; any other string is accepted too. |
| [GatewayVideoModel](/api/Vercel.AI.Gateway/GatewayVideoModel/) | Gateway video model. DoGenerateAsync(VideoModelCall, CancellationToken) reads the first data event of an SSE response from /video-model. DoStartAsync(VideoModelCall, CancellationToken) and DoStatusAsync(VideoModelCall, CancellationToken) use /video-model/start and /video-model/status. Maps to GatewayVideoModel in gateway-video-model.ts. |
| [GatewayVideoModelId](/api/Vercel.AI.Gateway/GatewayVideoModelId/) | Known AI Gateway model ids. Maps to GatewayVideoModelId; any other string is accepted too. |
| [GatewayVideoWebhookEvent](/api/Vercel.AI.Gateway/GatewayVideoWebhookEvent/) | Terminal webhook event of an asynchronous video job. Maps to GatewayVideoWebhookEvent. |
| [GatewayWebhook](/api/Vercel.AI.Gateway/GatewayWebhook/) | Verifies AI Gateway webhook deliveries. Maps to gateway-webhook.ts. |
| [GatewayWebhookError](/api/Vercel.AI.Gateway/GatewayWebhookError/) | Error details of a failed AI Gateway webhook event. Maps to GatewayWebhookError. |
| [GatewayWebhookEvent](/api/Vercel.AI.Gateway/GatewayWebhookEvent/) | Verified AI Gateway webhook event. Maps to GatewayWebhookEvent. A batch event is a GatewayBatchWebhookEvent and a video event is a GatewayVideoWebhookEvent. An event type this version does not know is a plain GatewayWebhookEvent. |
| [GatewayWebhookVerificationError](/api/Vercel.AI.Gateway/GatewayWebhookVerificationError/) | A webhook delivery failed verification: a missing or invalid signature, a stale timestamp, an oversized body, or a malformed payload. It is never retryable. |
| [TakoCard](/api/Vercel.AI.Gateway/TakoCard/) | A card of a Tako search response. Maps to TakoCard. |
| [TakoCardSource](/api/Vercel.AI.Gateway/TakoCardSource/) | A source of a TakoCard. |
| [TakoContentItem](/api/Vercel.AI.Gateway/TakoContentItem/) | One content item: the Tako Search content shape (TakoResultContent) plus export fields. Card data also allows array columns, whose cells are arrays of objects. Maps to TakoContentItem. |
| [TakoContentsDataset](/api/Vercel.AI.Gateway/TakoContentsDataset/) | Inline dataset of a Tako Contents item. Columns of type array hold arrays of objects. Maps to TakoContentItem['dataset']. |
| [TakoContentsDatasetColumn](/api/Vercel.AI.Gateway/TakoContentsDatasetColumn/) | A column of a TakoContentsDataset. Type is a string because Tako may add types (array, boolean, date, datetime, number, string). |
| [TakoContentsDatasetSource](/api/Vercel.AI.Gateway/TakoContentsDatasetSource/) | Source of a TakoContentsDataset. Index is data or web, and any other string. |
| [TakoContentsManifestColumn](/api/Vercel.AI.Gateway/TakoContentsManifestColumn/) | A column of the manifest of a Tako Contents item. Maps to TakoContentItem['manifest']. |
| [TakoContentsOutput](/api/Vercel.AI.Gateway/TakoContentsOutput/) | Output of the Tako Contents tool: a TakoContentsResponse or a GatewayToolError. Maps to TakoContentsOutput (TakoContentsError \| TakoContentsResponse, where TakoContentsError is GatewayToolError). |
| [TakoContentsResponse](/api/Vercel.AI.Gateway/TakoContentsResponse/) | Output of the Tako Contents tool. Deserialize the tool output into TakoContentsOutput. Maps to TakoContentsResponse. |
| [TakoCostUsage](/api/Vercel.AI.Gateway/TakoCostUsage/) | Cost of one part of a Tako search. Maps to TakoSearchResponse['usage']['compute'] and ['variable_cost']. |
| [TakoDataFreshness](/api/Vercel.AI.Gateway/TakoDataFreshness/) | Freshness of the data of a TakoCard. |
| [TakoDataset](/api/Vercel.AI.Gateway/TakoDataset/) | Inline dataset of a result content. Maps to TakoResultContent['dataset']. |
| [TakoDatasetColumn](/api/Vercel.AI.Gateway/TakoDatasetColumn/) | A column of a TakoDataset. |
| [TakoDatasetSource](/api/Vercel.AI.Gateway/TakoDatasetSource/) | A source of a TakoDataset. |
| [TakoDataSourceConfig](/api/Vercel.AI.Gateway/TakoDataSourceConfig/) | Options of the curated data source. Maps to TakoDataSourceConfig. |
| [TakoDataUsage](/api/Vercel.AI.Gateway/TakoDataUsage/) | Data cost of a Tako search. Maps to TakoSearchResponse['usage']['data']. |
| [TakoExportPricing](/api/Vercel.AI.Gateway/TakoExportPricing/) | Pricing of exporting a card's rows. Maps to TakoResultContent['export_pricing']. |
| [TakoLocation](/api/Vercel.AI.Gateway/TakoLocation/) | End-user coordinates for localized results. Maps to TakoSearchConfig['location']. |
| [TakoManifestColumn](/api/Vercel.AI.Gateway/TakoManifestColumn/) | A column of the manifest of a result content. |
| [TakoMethodology](/api/Vercel.AI.Gateway/TakoMethodology/) | A methodology of a TakoCard. |
| [TakoMetricDefinition](/api/Vercel.AI.Gateway/TakoMetricDefinition/) | A metric definition of a TakoCard. |
| [TakoNode](/api/Vercel.AI.Gateway/TakoNode/) | A Data Graph node of a TakoCard. |
| [TakoOutputSettings](/api/Vercel.AI.Gateway/TakoOutputSettings/) | Settings that control card rendering. Maps to TakoSearchConfig['outputSettings']. |
| [TakoPlaceholder](/api/Vercel.AI.Gateway/TakoPlaceholder/) | Set when Tako withholds a card's data. Maps to TakoCard['placeholder']. |
| [TakoResultContent](/api/Vercel.AI.Gateway/TakoResultContent/) | Content of a card or web result. Maps to TakoResultContent. |
| [TakoSearchOutput](/api/Vercel.AI.Gateway/TakoSearchOutput/) | Output of the Tako search tool: a TakoSearchResponse or a GatewayToolError. Maps to TakoSearchOutput (TakoSearchError \| TakoSearchResponse, where TakoSearchError is GatewayToolError). |
| [TakoSearchResponse](/api/Vercel.AI.Gateway/TakoSearchResponse/) | Output of the Tako search tool. Deserialize the tool output into it. Maps to TakoSearchResponse. |
| [TakoSearchSourcesConfig](/api/Vercel.AI.Gateway/TakoSearchSourcesConfig/) | Sources to search. Maps to TakoSearchConfig['sources']. |
| [TakoUsage](/api/Vercel.AI.Gateway/TakoUsage/) | Usage of a Tako search. Maps to TakoSearchResponse['usage']. |
| [TakoWebResult](/api/Vercel.AI.Gateway/TakoWebResult/) | A web result of a Tako search response. Maps to TakoWebResult. |
| [TakoWebSourceConfig](/api/Vercel.AI.Gateway/TakoWebSourceConfig/) | Options of the web source. Maps to TakoWebSourceConfig. |
| [V4Json](/api/Vercel.AI.Gateway/V4Json/) | Serializes call options and parses results in the Language Model V4 JSON shape the Gateway expects. |
| [VercelRequestContext](/api/Vercel.AI.Gateway/VercelRequestContext/) | The ambient Vercel request context. Maps to the @vercel/request-context object that Vercel stores on globalThis[Symbol.for('@vercel/request-context')] and that getContext in @vercel/oidc reads. A .NET host supplies it with Use(IReadOnlyDictionary&lt;string, string&gt;), for example from ASP.NET Core middleware. |
| [VerifyGatewayWebhookOptions](/api/Vercel.AI.Gateway/VerifyGatewayWebhookOptions/) | Options of GatewayWebhook.VerifyGatewayWebhookAsync. Maps to VerifyGatewayWebhookOptions. |

## Structs

| Type | Summary |
| --- | --- |
| [TakoContentsCell](/api/Vercel.AI.Gateway/TakoContentsCell/) | A card data cell: a boolean, number, string, null, or an array of objects. Maps to TakoContentsCell. |
| [TakoDatasetCell](/api/Vercel.AI.Gateway/TakoDatasetCell/) | A dataset cell: a boolean, number, string or null. Maps to TakoDatasetCell. |

## Enums

| Type | Summary |
| --- | --- |
| [AutoCacheKind](/api/Vercel.AI.Gateway/AutoCacheKind/) | Auto-caching strategy. Maps to AutoCacheKind. |
| [GatewayCaching](/api/Vercel.AI.Gateway/GatewayCaching/) | Automatic caching behavior. Maps to the caching enum. |
| [GatewayCredentialType](/api/Vercel.AI.Gateway/GatewayCredentialType/) | The kind of credentials a request used. |
| [GatewayModelType](/api/Vercel.AI.Gateway/GatewayModelType/) | Modality of a Gateway catalog model. Maps to GatewayModelType. |
| [GatewayModelVariant](/api/Vercel.AI.Gateway/GatewayModelVariant/) | Synthesized variant suffix. Maps to GatewayModelVariant. |
| [GatewayRealtimeApi](/api/Vercel.AI.Gateway/GatewayRealtimeApi/) | The Gateway API a realtime model id is routed to. Maps to GatewayRealtimeOptions.api. |
| [GatewayServiceTier](/api/Vercel.AI.Gateway/GatewayServiceTier/) | Unified service tier intent. Maps to the serviceTier enum. |
| [GatewaySort](/api/Vercel.AI.Gateway/GatewaySort/) | Metric the Gateway sorts providers by. Maps to the sort enum. |
| [GatewaySpeed](/api/Vercel.AI.Gateway/GatewaySpeed/) | Serving path of a request. Maps to the speed enum. |
| [GatewaySpendReportDatePart](/api/Vercel.AI.Gateway/GatewaySpendReportDatePart/) | The time granularity of a spend report grouped by day. |
| [GatewaySpendReportGroupBy](/api/Vercel.AI.Gateway/GatewaySpendReportGroupBy/) | The primary aggregation dimension of a spend report. |
| [ServiceTierSupport](/api/Vercel.AI.Gateway/ServiceTierSupport/) | Priced service tiers a provider offers. Maps to ServiceTierSupport. |
