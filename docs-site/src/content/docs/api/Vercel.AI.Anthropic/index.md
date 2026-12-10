---
title: "Vercel.AI.Anthropic"
description: "Anthropic Messages provider."
editUrl: false
sidebar:
  label: "Vercel.AI.Anthropic"
---

[API reference](/api/)

Anthropic Messages provider.

## Classes

| Type | Summary |
| --- | --- |
| [AnthropicAwsApiKeyFetch](/api/Vercel.AI.Anthropic/AnthropicAwsApiKeyFetch/) | API-key fetch wrapper. The transport is read when the call is sent, not when the wrapper is created. |
| [AnthropicAwsCredentials](/api/Vercel.AI.Anthropic/AnthropicAwsCredentials/) | AWS credentials used to sign Claude Platform requests. |
| [AnthropicAwsFetch](/api/Vercel.AI.Anthropic/AnthropicAwsFetch/) | Claude Platform on AWS fetch behavior. GET and POST requests without a body skip signing. POST bodies are signed for service aws-external-anthropic. |
| [AnthropicAwsModelCapabilitiesLookup](/api/Vercel.AI.Anthropic/AnthropicAwsModelCapabilitiesLookup/) | Public model capability lookup of Claude Platform on AWS. Upstream anthropicAwsModelCapabilities. |
| [AnthropicAwsPreparedCall](/api/Vercel.AI.Anthropic/AnthropicAwsPreparedCall/) | A request after the Claude Platform fetch wrapper has applied user-agent and SigV4. |
| [AnthropicAwsProvider](/api/Vercel.AI.Anthropic/AnthropicAwsProvider/) | Anthropic on AWS. Same Messages body, with regional hosts, workspace ids, and SigV4. |
| [AnthropicBashResult](/api/Vercel.AI.Anthropic/AnthropicBashResult/) | Output of a bash sandbox command. |
| [AnthropicBashTool](/api/Vercel.AI.Anthropic/AnthropicBashTool/) | Runs a bash provider tool through a caller-supplied sandbox. |
| [AnthropicBatch](/api/Vercel.AI.Anthropic/AnthropicBatch/) | Validation and status mapping for the Anthropic Message Batches API. |
| [AnthropicBatchApi](/api/Vercel.AI.Anthropic/AnthropicBatchApi/) | Anthropic Message Batches API. Starts, inspects, cancels, and lists batches, and downloads the JSONL results of a finished batch. |
| [AnthropicBatchCounts](/api/Vercel.AI.Anthropic/AnthropicBatchCounts/) | Request counts derived from an Anthropic message batch. |
| [AnthropicCacheControlValidator](/api/Vercel.AI.Anthropic/AnthropicCacheControlValidator/) | Reads cachecontrol and enforces Anthropic's four-breakpoint limit. |
| [AnthropicComputerToolsetMemberConfig](/api/Vercel.AI.Anthropic/AnthropicComputerToolsetMemberConfig/) | Configuration of one member of the computer toolset. Maps to a configs entry of computerToolset20260801. |
| [AnthropicContainer](/api/Vercel.AI.Anthropic/AnthropicContainer/) | Copies the latest Anthropic container id into the next call's provider options. |
| [AnthropicCustomContent](/api/Vercel.AI.Anthropic/AnthropicCustomContent/) | A provider block the V4 content list has no dedicated type for. |
| [AnthropicErrorData](/api/Vercel.AI.Anthropic/AnthropicErrorData/) | Parsed Anthropic error body. Unknown fields are dropped. details keeps errorcode and unsupported. |
| [AnthropicEvaluationAnswer](/api/Vercel.AI.Anthropic/AnthropicEvaluationAnswer/) | One parsed answer. |
| [AnthropicEvaluationModel](/api/Vercel.AI.Anthropic/AnthropicEvaluationModel/) | Builds and scores Anthropic evaluation requests on the Messages API. |
| [AnthropicEvaluationQuestion](/api/Vercel.AI.Anthropic/AnthropicEvaluationQuestion/) | One evaluation question. |
| [AnthropicEvaluationResult](/api/Vercel.AI.Anthropic/AnthropicEvaluationResult/) | Evaluation call result. |
| [AnthropicFileDeleteResult](/api/Vercel.AI.Anthropic/AnthropicFileDeleteResult/) | Result of deleting an Anthropic file. |
| [AnthropicFileDownload](/api/Vercel.AI.Anthropic/AnthropicFileDownload/) | Downloaded Anthropic file bytes. |
| [AnthropicFiles](/api/Vercel.AI.Anthropic/AnthropicFiles/) | Anthropic Files API upload. |
| [AnthropicInlineToolResult](/api/Vercel.AI.Anthropic/AnthropicInlineToolResult/) | The Anthropic form of a tool that a mid-conversation tool change defines by value. |
| [AnthropicJsonSchema](/api/Vercel.AI.Anthropic/AnthropicJsonSchema/) | Relaxes a JSON Schema so it can be sent as Anthropic outputconfig.format.schema. The caller's original schema is not modified. |
| [AnthropicLanguageCapabilities](/api/Vercel.AI.Anthropic/AnthropicLanguageCapabilities/) | Maps to AnthropicLanguageCapabilities. |
| [AnthropicLanguageModel](/api/Vercel.AI.Anthropic/AnthropicLanguageModel/) | Anthropic Messages language model. |
| [AnthropicMessagesRequest](/api/Vercel.AI.Anthropic/AnthropicMessagesRequest/) | Builds an Anthropic Messages request from SDK call options. |
| [AnthropicModelCapabilities](/api/Vercel.AI.Anthropic/AnthropicModelCapabilities/) | What a Claude model id accepts on the Messages API. |
| [AnthropicModelCapabilitiesLookup](/api/Vercel.AI.Anthropic/AnthropicModelCapabilitiesLookup/) | Public model capability lookup. Upstream anthropicModelCapabilities. |
| [AnthropicModelSettings](/api/Vercel.AI.Anthropic/AnthropicModelSettings/) | Optional settings that let a Messages-compatible provider adjust the shared Anthropic adapter. |
| [AnthropicOptions](/api/Vercel.AI.Anthropic/AnthropicOptions/) | Anthropic Messages API settings. |
| [AnthropicParseContext](/api/Vercel.AI.Anthropic/AnthropicParseContext/) | Settings for mapping an Anthropic Messages response onto SDK content. |
| [AnthropicPreparedRequest](/api/Vercel.AI.Anthropic/AnthropicPreparedRequest/) | A Messages request body plus the betas and warnings that go with it. |
| [AnthropicPreparedTools](/api/Vercel.AI.Anthropic/AnthropicPreparedTools/) | Tools and tool choice ready for a Messages request. |
| [AnthropicPrompt](/api/Vercel.AI.Anthropic/AnthropicPrompt/) | Converts SDK prompt messages into Anthropic message blocks. |
| [AnthropicPromptResult](/api/Vercel.AI.Anthropic/AnthropicPromptResult/) | Anthropic system and messages produced from an SDK prompt. |
| [AnthropicProvider](/api/Vercel.AI.Anthropic/AnthropicProvider/) | Anthropic Messages provider. |
| [AnthropicReasoning](/api/Vercel.AI.Anthropic/AnthropicReasoning/) | Maps SDK reasoning levels onto Anthropic thinking and effort. |
| [AnthropicReasoningCapabilities](/api/Vercel.AI.Anthropic/AnthropicReasoningCapabilities/) | Maps to the reasoning section of AnthropicLanguageCapabilities. |
| [AnthropicReasoningConfig](/api/Vercel.AI.Anthropic/AnthropicReasoningConfig/) | Thinking and effort derived from a top-level reasoning level. |
| [AnthropicReasoningContent](/api/Vercel.AI.Anthropic/AnthropicReasoningContent/) | Reasoning content with a thinking signature or redacted payload. |
| [AnthropicResponse](/api/Vercel.AI.Anthropic/AnthropicResponse/) | Maps an Anthropic Messages JSON body onto a generate result. |
| [AnthropicSamplingCapabilities](/api/Vercel.AI.Anthropic/AnthropicSamplingCapabilities/) | Maps to the sampling section of AnthropicLanguageCapabilities. |
| [AnthropicServiceCollectionExtensions](/api/Vercel.AI.Anthropic/AnthropicServiceCollectionExtensions/) | Registers Anthropic. |
| [AnthropicSkillFile](/api/Vercel.AI.Anthropic/AnthropicSkillFile/) | A skill file sent as multipart files[]. |
| [AnthropicSkills](/api/Vercel.AI.Anthropic/AnthropicSkills/) | Anthropic Skills API. |
| [AnthropicSkillUpload](/api/Vercel.AI.Anthropic/AnthropicSkillUpload/) | Result of uploading a skill. |
| [AnthropicStopReason](/api/Vercel.AI.Anthropic/AnthropicStopReason/) | Maps an Anthropic stopreason onto the SDK finish reason. |
| [AnthropicStream](/api/Vercel.AI.Anthropic/AnthropicStream/) | Turns Anthropic SSE JSON events into SDK stream parts. |
| [AnthropicStreamError](/api/Vercel.AI.Anthropic/AnthropicStreamError/) | HTTP status implied by an Anthropic stream error type. |
| [AnthropicText](/api/Vercel.AI.Anthropic/AnthropicText/) | Generated text that also carries Anthropic provider metadata, such as citations. |
| [AnthropicToolCapabilities](/api/Vercel.AI.Anthropic/AnthropicToolCapabilities/) | Maps to the tools section of AnthropicLanguageCapabilities. |
| [AnthropicToolDefinition](/api/Vercel.AI.Anthropic/AnthropicToolDefinition/) | A function or provider tool passed to AnthropicToolPreparer. |
| [AnthropicToolPreparer](/api/Vercel.AI.Anthropic/AnthropicToolPreparer/) | Builds the Anthropic tools and toolchoice fields. |
| [AnthropicTools](/api/Vercel.AI.Anthropic/AnthropicTools/) | Factories of the Anthropic provider-defined tools. Maps to anthropic.tools. |
| [AnthropicUploadedFile](/api/Vercel.AI.Anthropic/AnthropicUploadedFile/) | Files API upload or metadata result. |
| [AnthropicUsage](/api/Vercel.AI.Anthropic/AnthropicUsage/) | Converts an Anthropic usage object into SDK token counts. |
| [AnthropicWarning](/api/Vercel.AI.Anthropic/AnthropicWarning/) | A warning produced while preparing an Anthropic request. |
| [CitationDocument](/api/Vercel.AI.Anthropic/CitationDocument/) | A document of the prompt that citations point to. Maps to CitationDocument. |
| [MapAnthropicUsageIteration](/api/Vercel.AI.Anthropic/MapAnthropicUsageIteration/) | Maps a wire usage.iterations row onto the providerMetadata.anthropic.iterations shape. |

## Delegates

| Type | Summary |
| --- | --- |
| [AnthropicInlineToolConverter](/api/Vercel.AI.Anthropic/AnthropicInlineToolConverter/) | Converts a tool that a mid-conversation tool change adds by value (a function or provider tool object) into its Anthropic definition. Maps to AnthropicInlineToolConverter. |
| [AnthropicMediaPartConverter](/api/Vercel.AI.Anthropic/AnthropicMediaPartConverter/) | Converts one file part for a provider that speaks the Messages protocol. Receives the part in the SDK message JSON shape. Returns the image or video block without cachecontrol, or <a href="https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null">null</a> to use the default conversion. |
