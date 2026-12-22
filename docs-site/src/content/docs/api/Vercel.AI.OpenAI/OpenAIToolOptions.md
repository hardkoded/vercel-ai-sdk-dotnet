---
title: "OpenAIToolOptions"
description: "The openai options of a tool. Maps to OpenAIToolOptions in openai-responses-prepare-tools.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIToolOptions"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIToolOptions"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIToolOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


The `openai` options of a tool. Maps to `OpenAIToolOptions` in `openai-responses-prepare-tools.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIToolOptions.cs#L12)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIToolOptions_AllowedCallers_"></a>
<a id="Vercel_AI_OpenAI_OpenAIToolOptions_AllowedCallers"></a>

### AllowedCallers


```csharp
public IReadOnlyList<string>? AllowedCallers { get; set; }
```


Who may call the tool: `direct` and/or `programmatic`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIToolOptions.cs#L18)

<a id="Vercel_AI_OpenAI_OpenAIToolOptions_Async_"></a>
<a id="Vercel_AI_OpenAI_OpenAIToolOptions_Async"></a>

### Async


```csharp
public bool? Async { get; set; }
```


Whether the model can continue generating after calling this tool without waiting for its result.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIToolOptions.cs#L21)

<a id="Vercel_AI_OpenAI_OpenAIToolOptions_DeferLoading_"></a>
<a id="Vercel_AI_OpenAI_OpenAIToolOptions_DeferLoading"></a>

### DeferLoading


```csharp
public bool? DeferLoading { get; set; }
```


Defers loading the tool.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIToolOptions.cs#L24)

<a id="Vercel_AI_OpenAI_OpenAIToolOptions_Entries_"></a>
<a id="Vercel_AI_OpenAI_OpenAIToolOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIToolOptions.cs#L15)

<a id="Vercel_AI_OpenAI_OpenAIToolOptions_Namespace_"></a>
<a id="Vercel_AI_OpenAI_OpenAIToolOptions_Namespace"></a>

### Namespace


```csharp
public OpenAIToolNamespace? Namespace { get; set; }
```


The namespace the tool belongs to.

**Value:** [OpenAIToolNamespace](/api/Vercel.AI.OpenAI/OpenAIToolNamespace/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIToolOptions.cs#L36)

<a id="Vercel_AI_OpenAI_OpenAIToolOptions_OmitFromRequestTools_"></a>
<a id="Vercel_AI_OpenAI_OpenAIToolOptions_OmitFromRequestTools"></a>

### OmitFromRequestTools


```csharp
public bool? OmitFromRequestTools { get; set; }
```


Omits this function from the Responses request's top-level tools array. Use for tools supplied in history
through `additionalTools`. The tool stays active in the SDK so its calls can still be validated and executed.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIToolOptions.cs#L30)

<a id="Vercel_AI_OpenAI_OpenAIToolOptions_OutputSchema_"></a>
<a id="Vercel_AI_OpenAI_OpenAIToolOptions_OutputSchema"></a>

### OutputSchema


```csharp
public JsonObject? OutputSchema { get; set; }
```


The JSON Schema of the tool output, an object.

**Value:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIToolOptions.cs#L33)

## Methods

<a id="Vercel_AI_OpenAI_OpenAIToolOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_OpenAI_OpenAIToolOptions_ToProviderOptions_System_String_"></a>

### ToProviderOptions(string)


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions(string providerOptionsName = "openai")
```


Returns the options as tool provider options under `providerOptionsName` (`openai` by
default), ready for `Tool.ProviderOptions`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerOptionsName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIToolOptions.cs#L42)
