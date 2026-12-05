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
<a id="Vercel_AI_Google_GoogleInteractionsInput_Convert_System_Collections_Generic_IReadOnlyList_Vercel_AI_Provider_ModelMessage__System_String_System_Nullable_System_Boolean__System_String_"></a>

### `Convert(IReadOnlyList<ModelMessage>, string?, bool?, string?)`


```csharp
public static ConvertToGoogleInteractionsInputResult Convert(IReadOnlyList<ModelMessage> prompt, string? previousInteractionId = null, bool? store = null, string? mediaResolution = null)
```


Converts shared messages into Interactions steps. User turns become `user_input` steps. Assistant content becomes
`model_output`, `thought`, `function_call`, and processing steps. Tool results become `function_result` steps.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `prompt` | [IReadOnlyList&lt;ModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) | The prompt. |
| `previousInteractionId` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Drops assistant turns whose parts carry this interaction id, unless &lt;code class="paramref"&gt;store&lt;/code&gt; is false. |
| `store` | [bool?](https://learn.microsoft.com/dotnet/api/system.boolean) | The `store` option. |
| `mediaResolution` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Default `resolution` of image and video blocks: `low`, `medium`, `high`, or `ultra_high`. |

**Returns:** [ConvertToGoogleInteractionsInputResult](/api/Vercel.AI.Google/ConvertToGoogleInteractionsInputResult/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractions.cs#L76)
