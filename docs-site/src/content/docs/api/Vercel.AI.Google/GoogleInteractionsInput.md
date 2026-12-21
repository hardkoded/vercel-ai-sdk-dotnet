---
title: "GoogleInteractionsInput"
description: "Converts a prompt into an Interactions input array. Maps to convertToGoogleInteractionsInput."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleInteractionsInput"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleInteractionsInput"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public static class GoogleInteractionsInput
```


Converts a prompt into an Interactions `input` array. Maps to `convertToGoogleInteractionsInput`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractions.cs#L66)

## Methods

<a id="Vercel_AI_Google_GoogleInteractionsInput_Convert_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsInput_Convert_System_Collections_Generic_IReadOnlyList_Vercel_AI_Provider_ModelMessage__System_String_System_Nullable_System_Boolean__System_String_System_Collections_Generic_IReadOnlyList_Vercel_AI_Provider_LanguageModelTool__"></a>

### `Convert(IReadOnlyList<ModelMessage>, string?, bool?, string?, IReadOnlyList<LanguageModelTool>?)`


```csharp
public static ConvertToGoogleInteractionsInputResult Convert(IReadOnlyList<ModelMessage> prompt, string? previousInteractionId = null, bool? store = null, string? mediaResolution = null, IReadOnlyList<LanguageModelTool>? tools = null)
```


Converts shared messages into Interactions steps. User turns become `user_input` steps. Assistant content becomes
`model_output`, `thought`, `function_call`, and processing steps. Tool results become `function_result` steps.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `prompt` | [IReadOnlyList&lt;ModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) | The prompt. |
| `previousInteractionId` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Drops assistant turns whose parts carry this interaction id, unless `store` is false. |
| `store` | [bool?](https://learn.microsoft.com/dotnet/api/system.boolean) | The `store` option. |
| `mediaResolution` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Default `resolution` of image and video blocks: `low`, `medium`, `high`, or `ultra_high`. |
| `tools` | [IReadOnlyList&lt;LanguageModelTool&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) | The registered tools. A system message's `addedTools` and `removedTools` resolve against its function tools. |

**Returns:** [ConvertToGoogleInteractionsInputResult](/api/Vercel.AI.Google/ConvertToGoogleInteractionsInputResult/)

Leading system messages form the baseline `system_instruction`. Later system messages (or explicit `systemInput` / tool updates) become
`system_input` steps directly before their user turn, with added tools resolved from the registered function definitions.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractions.cs#L81)
