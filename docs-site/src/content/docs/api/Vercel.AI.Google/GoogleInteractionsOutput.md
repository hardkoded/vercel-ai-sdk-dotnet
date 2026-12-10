---
title: "GoogleInteractionsOutput"
description: "Reads the steps of an Interactions response into generated content. Maps to parseGoogleInteractionsOutputs."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleInteractionsOutput"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleInteractionsOutput"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public static class GoogleInteractionsOutput
```


Reads the `steps` of an Interactions response into generated content. Maps to `parseGoogleInteractionsOutputs`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractions.cs#L1075)

## Methods

<a id="Vercel_AI_Google_GoogleInteractionsOutput_Parse_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsOutput_Parse_System_Text_Json_Nodes_JsonArray_System_Func_System_String__System_String_"></a>

### `Parse(JsonArray?, Func<string>, string?)`


```csharp
public static (IReadOnlyList<GeneratedContent> Content, bool HasFunctionCall) Parse(JsonArray? steps, Func<string> generateId, string? interactionId = null)
```


Walks `steps` and emits content: text with its annotation sources, images and videos as files, thoughts as reasoning,
processing steps as custom parts, function calls, and built-in tool calls and results. `user_input` steps are skipped.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `steps` | [JsonArray](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonarray) | The `steps` of the interaction. |
| `generateId` | [Func&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.func-1) | Creates ids for steps that have none. |
| `interactionId` | [string](https://learn.microsoft.com/dotnet/api/system.string) | The interaction id, stamped on each part's `providerMetadata.google.interactionId` so a later turn can compact history. |

**Returns:** [(IReadOnlyList&lt;GeneratedContent&gt; Content, bool HasFunctionCall)](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractions.cs#L1104)
