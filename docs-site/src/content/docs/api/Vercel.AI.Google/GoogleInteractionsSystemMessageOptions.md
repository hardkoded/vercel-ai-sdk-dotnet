---
title: "GoogleInteractionsSystemMessageOptions"
description: "The google options of a system message sent to the Gemini Interactions API. Maps to GoogleInteractionsSystemMessageOptions in google-interactions-system-mess..."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleInteractionsSystemMessageOptions"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleInteractionsSystemMessageOptions"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleInteractionsSystemMessageOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


The `google` options of a system message sent to the Gemini Interactions API. Maps to
`GoogleInteractionsSystemMessageOptions` in `google-interactions-system-message-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsSystemMessageOptions.cs#L15)

## Properties

<a id="Vercel_AI_Google_GoogleInteractionsSystemMessageOptions_AddedTools_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsSystemMessageOptions_AddedTools"></a>

### AddedTools


```csharp
public IReadOnlyList<string>? AddedTools { get; set; }
```


Names of registered function tools to add at this point in the conversation.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsSystemMessageOptions.cs#L24)

<a id="Vercel_AI_Google_GoogleInteractionsSystemMessageOptions_Entries_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsSystemMessageOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsSystemMessageOptions.cs#L18)

<a id="Vercel_AI_Google_GoogleInteractionsSystemMessageOptions_RemovedTools_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsSystemMessageOptions_RemovedTools"></a>

### RemovedTools


```csharp
public IReadOnlyList<string>? RemovedTools { get; set; }
```


Names of registered function tools to remove at this point in the conversation.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsSystemMessageOptions.cs#L27)

<a id="Vercel_AI_Google_GoogleInteractionsSystemMessageOptions_SystemInput_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsSystemMessageOptions_SystemInput"></a>

### SystemInput


```csharp
public bool? SystemInput { get; set; }
```


Sends this message as a `system_input`, even before the first local user turn.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsSystemMessageOptions.cs#L21)

## Methods

<a id="Vercel_AI_Google_GoogleInteractionsSystemMessageOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsSystemMessageOptions_ToProviderOptions_System_String_"></a>

### ToProviderOptions(string)


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions(string providerOptionsName = "google")
```


Returns the options as provider options under `providerOptionsName` (`google` by
default), ready for `SystemModelMessage.ProviderOptions`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerOptionsName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsSystemMessageOptions.cs#L33)
