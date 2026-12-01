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
| [CallCompletionApi](/api/Vercel.AI.Ui/CallCompletionApi/) | Calls a completion endpoint. Maps to callCompletionApi. |
| [CallCompletionApiOptions](/api/Vercel.AI.Ui/CallCompletionApiOptions/) | Options of CallAsync(CallCompletionApiOptions). Maps to the options of callCompletionApi. |
| [CompletionRequestInit](/api/Vercel.AI.Ui/CompletionRequestInit/) | The request CallCompletionApi passes to its fetch function. Maps to the RequestInit it builds. |
| [CompletionStreamProtocol](/api/Vercel.AI.Ui/CompletionStreamProtocol/) | Stream protocols of StreamProtocol. |
| [ConvertToModelMessagesOptions](/api/Vercel.AI.Ui/ConvertToModelMessagesOptions/) | Options of ConvertToModelMessagesOptions). |
| [CreateUIApiCallError](/api/Vercel.AI.Ui/CreateUIApiCallError/) | Builds the error for a failed UI request. Maps to createUIApiCallError. |
| [CustomContentUIPart](/api/Vercel.AI.Ui/CustomContentUIPart/) | A provider-specific part. Maps to CustomContentUIPart. |
| [DataUIPart](/api/Vercel.AI.Ui/DataUIPart/) | A data part. Its type is data-{name}. Maps to DataUIPart. |
| [FileUIPart](/api/Vercel.AI.Ui/FileUIPart/) | A file part. Maps to FileUIPart. |
| [ProcessTextStream](/api/Vercel.AI.Ui/ProcessTextStream/) | Reads a UTF-8 text stream chunk by chunk. Maps to processTextStream. |
| [ReasoningFileUIPart](/api/Vercel.AI.Ui/ReasoningFileUIPart/) | A file produced as reasoning. Maps to ReasoningFileUIPart. |
| [ReasoningUIPart](/api/Vercel.AI.Ui/ReasoningUIPart/) | A reasoning part. Maps to ReasoningUIPart. |
| [SafeValidateUIMessagesResult](/api/Vercel.AI.Ui/SafeValidateUIMessagesResult/) | The result of SafeValidateUIMessagesAsync(ValidateUIMessagesOptions). Maps to SafeValidateUIMessagesResult. |
| [SourceDocumentUIPart](/api/Vercel.AI.Ui/SourceDocumentUIPart/) | A source that is a document. Maps to SourceDocumentUIPart. |
| [SourceUrlUIPart](/api/Vercel.AI.Ui/SourceUrlUIPart/) | A source that is a URL. Maps to SourceUrlUIPart. |
| [SteeringMessageUIPart](/api/Vercel.AI.Ui/SteeringMessageUIPart/) | A user message that steered the run, shown at the step that received it. Maps to SteeringMessageUIPart. |
| [StepStartUIPart](/api/Vercel.AI.Ui/StepStartUIPart/) | Marks the start of a step. Maps to StepStartUIPart. |
| [TextUIPart](/api/Vercel.AI.Ui/TextUIPart/) | A text part. Maps to TextUIPart. |
| [ToolUIApproval](/api/Vercel.AI.Ui/ToolUIApproval/) | The approval of a tool call in a ToolUIPart. |
| [ToolUIPart](/api/Vercel.AI.Ui/ToolUIPart/) | A tool invocation part. Its type is tool-{name}, or dynamic-tool for a tool whose name is not known up front. Maps to ToolUIPart and DynamicToolUIPart. |
| [UIMessage](/api/Vercel.AI.Ui/UIMessage/) | A message shown in a chat UI, made of parts. Maps to UIMessage. |
| [UIMessageCompletion](/api/Vercel.AI.Ui/UIMessageCompletion/) | Checks on the last assistant message of a chat. Maps to last-assistant-message-is-complete-with-.ts. |
| [UIMessageConversion](/api/Vercel.AI.Ui/UIMessageConversion/) | Conversion of UI messages to model messages. Maps to convertToModelMessages. |
| [UIMessagePart](/api/Vercel.AI.Ui/UIMessagePart/) | A part of a UIMessage. Maps to UIMessagePart. |
| [UIMessageParts](/api/Vercel.AI.Ui/UIMessageParts/) | Type guards and name helpers for UI message parts. Maps to the part helpers of ui-messages.ts. |
| [ValidateUIMessagesOptions](/api/Vercel.AI.Ui/ValidateUIMessagesOptions/) | Options of ValidateUIMessagesAsync(ValidateUIMessagesOptions). Maps to ValidateUIMessagesOptions. |

## Enums

| Type | Summary |
| --- | --- |
| [ToolUIPartState](/api/Vercel.AI.Ui/ToolUIPartState/) | The state of a ToolUIPart. |
| [UIMessageRole](/api/Vercel.AI.Ui/UIMessageRole/) | The role of a UIMessage. |

## Delegates

| Type | Summary |
| --- | --- |
| [CompletionFetch](/api/Vercel.AI.Ui/CompletionFetch/) | Sends the completion request. The default sends it with HttpClient. |
