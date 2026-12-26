---
title: "GoogleInteractionsToolOptions"
description: "The google options of a function tool for the Gemini Interactions API. Maps to GoogleInteractionsToolOptions in google-interactions-system-message-options.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleInteractionsToolOptions"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleInteractionsToolOptions"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleInteractionsToolOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


The `google` options of a function tool for the Gemini Interactions API. Maps to
`GoogleInteractionsToolOptions` in `google-interactions-system-message-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsSystemMessageOptions.cs#L138)

## Properties

<a id="Vercel_AI_Google_GoogleInteractionsToolOptions_Entries_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsToolOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsSystemMessageOptions.cs#L141)

<a id="Vercel_AI_Google_GoogleInteractionsToolOptions_OmitFromRequestTools_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsToolOptions_OmitFromRequestTools"></a>

### OmitFromRequestTools


```csharp
public bool? OmitFromRequestTools { get; set; }
```


Omits this function from the top-level tools list. Keep it registered in the SDK to validate and execute
calls after adding it through [AddedTools](/api/Vercel.AI.Google/GoogleInteractionsSystemMessageOptions/#Vercel_AI_Google_GoogleInteractionsSystemMessageOptions_AddedTools).

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsSystemMessageOptions.cs#L147)

## Methods

<a id="Vercel_AI_Google_GoogleInteractionsToolOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsToolOptions_ToProviderOptions_System_String_"></a>

### ToProviderOptions(string)


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions(string providerOptionsName = "google")
```


Returns the options as tool provider options under `providerOptionsName` (`google` by
default), ready for `Tool.ProviderOptions`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerOptionsName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsSystemMessageOptions.cs#L153)
