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
| [AnthropicAdaptiveThinking](/api/Vercel.AI.Anthropic/AnthropicAdaptiveThinking/) | Adaptive thinking, for Sonnet 4.6, Opus 4.6 and newer models. Maps to the { type: 'adaptive' } member. |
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
| [AnthropicBetweenToolsThinking](/api/Vercel.AI.Anthropic/AnthropicBetweenToolsThinking/) | No upfront thinking, but progress notes between tool calls, for claude-sonnet-5-5. Maps to the { type: 'between_tools' } member. |
| [AnthropicBlockBinding](/api/Vercel.AI.Anthropic/AnthropicBlockBinding/) | How thinking blocks are bound to an existing thinking prefix. Maps to the thinking.blockBinding object. |
| [AnthropicBlockBindingThinking](/api/Vercel.AI.Anthropic/AnthropicBlockBindingThinking/) | Controls only how thinking blocks are bound to an existing thinking prefix. Maps to the { blockBinding } member of thinking. |
| [AnthropicCacheControl](/api/Vercel.AI.Anthropic/AnthropicCacheControl/) | A cache breakpoint. Maps to the cacheControl option of AnthropicLanguageModelOptions. |
| [AnthropicCacheControlValidator](/api/Vercel.AI.Anthropic/AnthropicCacheControlValidator/) | Reads cache_control and enforces Anthropic's four-breakpoint limit. |
| [AnthropicCitationsOptions](/api/Vercel.AI.Anthropic/AnthropicCitationsOptions/) | Citation settings of a document. Maps to citations. |
| [AnthropicClearThinkingEdit](/api/Vercel.AI.Anthropic/AnthropicClearThinkingEdit/) | Clears old thinking blocks. Maps to the clear_thinking_20251015 edit. |
| [AnthropicClearToolUsesEdit](/api/Vercel.AI.Anthropic/AnthropicClearToolUsesEdit/) | Clears old tool uses. Maps to the clear_tool_uses_20250919 edit. |
| [AnthropicCompactEdit](/api/Vercel.AI.Anthropic/AnthropicCompactEdit/) | Compacts the conversation. Maps to the compact_20260112 edit. |
| [AnthropicCompaction](/api/Vercel.AI.Anthropic/AnthropicCompaction/) | An on-demand summary of the conversation. Maps to the compaction option. |
| [AnthropicComputerToolsetMemberConfig](/api/Vercel.AI.Anthropic/AnthropicComputerToolsetMemberConfig/) | Configuration of one member of the computer toolset. Maps to a configs entry of computerToolset_20260801. |
| [AnthropicContainer](/api/Vercel.AI.Anthropic/AnthropicContainer/) | Copies the latest Anthropic container id into the next call's provider options. |
| [AnthropicContainerOptions](/api/Vercel.AI.Anthropic/AnthropicContainerOptions/) | The code execution container of a request. Maps to the container option of AnthropicLanguageModelOptions. |
| [AnthropicContainerSkill](/api/Vercel.AI.Anthropic/AnthropicContainerSkill/) | An Agent Skill of a container. Maps to an entry of container.skills. |
| [AnthropicContextEdit](/api/Vercel.AI.Anthropic/AnthropicContextEdit/) | An edit of the context of a request. Maps to an entry of contextManagement.edits. |
| [AnthropicContextTrigger](/api/Vercel.AI.Anthropic/AnthropicContextTrigger/) | A trigger of a context management edit. Maps to the trigger object. |
| [AnthropicCustomContent](/api/Vercel.AI.Anthropic/AnthropicCustomContent/) | A provider block the V4 content list has no dedicated type for. |
| [AnthropicDangerousToolUseSafeguard](/api/Vercel.AI.Anthropic/AnthropicDangerousToolUseSafeguard/) | A server-side safeguard that classifies every tool_use block for dangerous actions. Maps to an entry of safeguards with the type dangerous_tool_use. |
| [AnthropicDisabledThinking](/api/Vercel.AI.Anthropic/AnthropicDisabledThinking/) | Disables thinking. Maps to the { type: 'disabled' } member. |
| [AnthropicEnabledThinking](/api/Vercel.AI.Anthropic/AnthropicEnabledThinking/) | Extended thinking with a token budget, for models before Opus 4.6. Maps to the { type: 'enabled' } member. |
| [AnthropicErrorData](/api/Vercel.AI.Anthropic/AnthropicErrorData/) | Parsed Anthropic error body. Unknown fields are dropped. details keeps error_code and unsupported. |
| [AnthropicEvaluationAnswer](/api/Vercel.AI.Anthropic/AnthropicEvaluationAnswer/) | One parsed answer. |
| [AnthropicEvaluationModel](/api/Vercel.AI.Anthropic/AnthropicEvaluationModel/) | Builds and scores Anthropic evaluation requests on the Messages API. |
| [AnthropicEvaluationQuestion](/api/Vercel.AI.Anthropic/AnthropicEvaluationQuestion/) | One evaluation question. |
| [AnthropicEvaluationResult](/api/Vercel.AI.Anthropic/AnthropicEvaluationResult/) | Evaluation call result. |
| [AnthropicFallbackModel](/api/Vercel.AI.Anthropic/AnthropicFallbackModel/) | An explicit fallback model of AnthropicFallbacks. Maps to an entry of the fallbacks array. |
| [AnthropicFallbacks](/api/Vercel.AI.Anthropic/AnthropicFallbacks/) | Server-side fallback configuration: when the safety classifiers of the primary model block a turn, the API retries it on a fallback model. Maps to the fallbacks option. Set either UseDefault or Models. |
| [AnthropicFileDeleteResult](/api/Vercel.AI.Anthropic/AnthropicFileDeleteResult/) | Result of deleting an Anthropic file. |
| [AnthropicFileDownload](/api/Vercel.AI.Anthropic/AnthropicFileDownload/) | Downloaded Anthropic file bytes. |
| [AnthropicFilePartProviderOptions](/api/Vercel.AI.Anthropic/AnthropicFilePartProviderOptions/) | Provider options of a file part. Assign it to ProviderOptions of a file part as it is. Maps to AnthropicFilePartProviderOptions. |
| [AnthropicFiles](/api/Vercel.AI.Anthropic/AnthropicFiles/) | Anthropic Files API upload. |
| [AnthropicInlineToolResult](/api/Vercel.AI.Anthropic/AnthropicInlineToolResult/) | The Anthropic form of a tool that a mid-conversation tool change defines by value. |
| [AnthropicJsonSchema](/api/Vercel.AI.Anthropic/AnthropicJsonSchema/) | Relaxes a JSON Schema so it can be sent as Anthropic output_config.format.schema. The caller's original schema is not modified. |
| [AnthropicLanguageCapabilities](/api/Vercel.AI.Anthropic/AnthropicLanguageCapabilities/) | Maps to AnthropicLanguageCapabilities. |
| [AnthropicLanguageModel](/api/Vercel.AI.Anthropic/AnthropicLanguageModel/) | Anthropic Messages language model. |
| [AnthropicLanguageModelOptions](/api/Vercel.AI.Anthropic/AnthropicLanguageModelOptions/) | Provider options of Anthropic messages. Assign it to ProviderOptions of a call, a message or a message part as it is. Maps to AnthropicLanguageModelOptions of anthropic-language-model-options.ts. |
| [AnthropicMcpServer](/api/Vercel.AI.Anthropic/AnthropicMcpServer/) | An MCP server to use in a request. Maps to an entry of mcpServers. |
| [AnthropicMcpToolConfiguration](/api/Vercel.AI.Anthropic/AnthropicMcpToolConfiguration/) | Tool settings of an MCP server. Maps to mcpServers[].toolConfiguration. |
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
| [AnthropicStopReason](/api/Vercel.AI.Anthropic/AnthropicStopReason/) | Maps an Anthropic stop_reason onto the SDK finish reason. |
| [AnthropicStream](/api/Vercel.AI.Anthropic/AnthropicStream/) | Turns Anthropic SSE JSON events into SDK stream parts. |
| [AnthropicStreamError](/api/Vercel.AI.Anthropic/AnthropicStreamError/) | HTTP status implied by an Anthropic stream error type. |
| [AnthropicSystemMessageProviderOptions](/api/Vercel.AI.Anthropic/AnthropicSystemMessageProviderOptions/) | Provider options of a system message. Assign it to ProviderOptions of a system message as it is. Maps to AnthropicSystemMessageProviderOptions. |
| [AnthropicTaskBudget](/api/Vercel.AI.Anthropic/AnthropicTaskBudget/) | A token budget for agentic turns. Advisory only. Maps to the taskBudget option. |
| [AnthropicText](/api/Vercel.AI.Anthropic/AnthropicText/) | Generated text that also carries Anthropic provider metadata, such as citations. |
| [AnthropicThinkingOption](/api/Vercel.AI.Anthropic/AnthropicThinkingOption/) | Configuration of Claude's extended thinking. Maps to the thinking union of AnthropicLanguageModelOptions. |
| [AnthropicThread](/api/Vercel.AI.Anthropic/AnthropicThread/) | A short-lived server-side message thread. Maps to the thread option. |
| [AnthropicToolCapabilities](/api/Vercel.AI.Anthropic/AnthropicToolCapabilities/) | Maps to the tools section of AnthropicLanguageCapabilities. |
| [AnthropicToolChange](/api/Vercel.AI.Anthropic/AnthropicToolChange/) | A change of the conversation's tool set: Add(string), Add(Tool) or Remove(string). Maps to an entry of toolChanges. |
| [AnthropicToolDefinition](/api/Vercel.AI.Anthropic/AnthropicToolDefinition/) | A function or provider tool passed to AnthropicToolPreparer. |
| [AnthropicToolOptions](/api/Vercel.AI.Anthropic/AnthropicToolOptions/) | Provider options of a tool. Assign it to Tool.ProviderOptions as it is. Maps to AnthropicToolOptions. |
| [AnthropicToolPreparer](/api/Vercel.AI.Anthropic/AnthropicToolPreparer/) | Builds the Anthropic tools and tool_choice fields. |
| [AnthropicToolResultProviderOptions](/api/Vercel.AI.Anthropic/AnthropicToolResultProviderOptions/) | Provider options of a tool result. Assign it to ProviderOptions of a tool result part as it is. Maps to AnthropicToolResultProviderOptions. |
| [AnthropicTools](/api/Vercel.AI.Anthropic/AnthropicTools/) | Factories of the Anthropic provider-defined tools. Maps to anthropic.tools. |
| [AnthropicUploadedFile](/api/Vercel.AI.Anthropic/AnthropicUploadedFile/) | Files API upload or metadata result. |
| [AnthropicUsage](/api/Vercel.AI.Anthropic/AnthropicUsage/) | Converts an Anthropic usage object into SDK token counts. |
| [AnthropicWarning](/api/Vercel.AI.Anthropic/AnthropicWarning/) | A warning produced while preparing an Anthropic request. |
| [CitationDocument](/api/Vercel.AI.Anthropic/CitationDocument/) | A document of the prompt that citations point to. Maps to CitationDocument. |
| [MapAnthropicUsageIteration](/api/Vercel.AI.Anthropic/MapAnthropicUsageIteration/) | Maps a wire usage.iterations row onto the providerMetadata.anthropic.iterations shape. |

## Enums

| Type | Summary |
| --- | --- |
| [AnthropicCacheTtl](/api/Vercel.AI.Anthropic/AnthropicCacheTtl/) | Lifetime of a cache breakpoint. Maps to the cacheControl.ttl enum. |
| [AnthropicContextTriggerType](/api/Vercel.AI.Anthropic/AnthropicContextTriggerType/) | Trigger metric of a context management edit. Maps to the trigger.type enum. |
| [AnthropicEffort](/api/Vercel.AI.Anthropic/AnthropicEffort/) | How much effort the model spends on thinking, text responses and tool calls. Maps to the effort enum. |
| [AnthropicInferenceGeo](/api/Vercel.AI.Anthropic/AnthropicInferenceGeo/) | Where model inference runs. Maps to the inferenceGeo enum. |
| [AnthropicPrefixMismatchBehavior](/api/Vercel.AI.Anthropic/AnthropicPrefixMismatchBehavior/) | What happens when a thinking block does not match the existing prefix. Maps to the blockBinding.prefixMismatchBehavior enum. |
| [AnthropicServiceTier](/api/Vercel.AI.Anthropic/AnthropicServiceTier/) | Request admission tier. Maps to the serviceTier enum. |
| [AnthropicSkillType](/api/Vercel.AI.Anthropic/AnthropicSkillType/) | Kind of an Agent Skill. Maps to the container.skills[].type enum. |
| [AnthropicSpeed](/api/Vercel.AI.Anthropic/AnthropicSpeed/) | Inference speed. Maps to the speed enum. |
| [AnthropicStructuredOutputMode](/api/Vercel.AI.Anthropic/AnthropicStructuredOutputMode/) | How structured outputs are generated. Maps to the structuredOutputMode enum. |
| [AnthropicSystemMessageClearAt](/api/Vercel.AI.Anthropic/AnthropicSystemMessageClearAt/) | When an ephemeral system message is cleared. Maps to the clearAt enum. |
| [AnthropicSystemMessageEffort](/api/Vercel.AI.Anthropic/AnthropicSystemMessageEffort/) | Effort set by a system message. Maps to the effort enum. |
| [AnthropicThinkingDisplay](/api/Vercel.AI.Anthropic/AnthropicThinkingDisplay/) | Whether thinking content is included in the response. Maps to the thinking.display enum. |
| [AnthropicThreadType](/api/Vercel.AI.Anthropic/AnthropicThreadType/) | Whether a request creates or continues a server-side message thread. Maps to thread.type. |
| [AnthropicToolResultStatus](/api/Vercel.AI.Anthropic/AnthropicToolResultStatus/) | State of a client tool call. Maps to the status enum of a tool result. |

## Delegates

| Type | Summary |
| --- | --- |
| [AnthropicInlineToolConverter](/api/Vercel.AI.Anthropic/AnthropicInlineToolConverter/) | Converts a tool that a mid-conversation tool change adds by value (a function or provider tool object) into its Anthropic definition. Maps to AnthropicInlineToolConverter. |
| [AnthropicMediaPartConverter](/api/Vercel.AI.Anthropic/AnthropicMediaPartConverter/) | Converts one file part for a provider that speaks the Messages protocol. Receives the part in the SDK message JSON shape. Returns the image or video block without cache_control, or &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null"&gt;null&lt;/a&gt; to use the default conversion. |
