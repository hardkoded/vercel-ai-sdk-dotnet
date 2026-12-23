---
title: "AnthropicTools"
description: "Factories of the Anthropic provider-defined tools. Maps to anthropic.tools."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicTools"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicTools"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public static class AnthropicTools
```


Factories of the Anthropic provider-defined tools. Maps to `anthropic.tools`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicTools.Registry.cs#L12)

## Properties

<a id="Vercel_AI_Anthropic_AnthropicTools_ComputerToolset20260801Members_"></a>
<a id="Vercel_AI_Anthropic_AnthropicTools_ComputerToolset20260801Members"></a>

### ComputerToolset20260801Members


```csharp
public static IReadOnlyList<string> ComputerToolset20260801Members { get; }
```


Member tools of the computer toolset. Each member is returned by the API as its own `tool_use` block;
the AI SDK exposes it as the `action` of a single computer tool call. Maps to `computerToolset_20260801Members`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicTools.ComputerToolset.cs#L27)

<a id="Vercel_AI_Anthropic_AnthropicTools_Factories_"></a>
<a id="Vercel_AI_Anthropic_AnthropicTools_Factories"></a>

### Factories


```csharp
public static IReadOnlyDictionary<string, Func<Tool>> Factories { get; }
```


Factory of each Anthropic provider tool, keyed by tool id. Calling a factory returns the tool with its default
arguments, and its [InputSchema](/api/Vercel.AI/Tool/#Vercel_AI_Tool_InputSchema). Maps to `anthropicTools`.

**Value:** [IReadOnlyDictionary&lt;string, Func&lt;Tool&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicTools.Registry.cs#L103)

## Methods

<a id="Vercel_AI_Anthropic_AnthropicTools_ComputerToolset20260801_"></a>
<a id="Vercel_AI_Anthropic_AnthropicTools_ComputerToolset20260801_System_Collections_Generic_IReadOnlyDictionary_System_String_Vercel_AI_Anthropic_AnthropicComputerToolsetMemberConfig__System_String_"></a>

### `ComputerToolset20260801(IReadOnlyDictionary<string, AnthropicComputerToolsetMemberConfig>?, string)`


```csharp
public static Tool ComputerToolset20260801(IReadOnlyDictionary<string, AnthropicComputerToolsetMemberConfig>? configs = null, string name = "computer")
```


Creates the computer toolset tool (`anthropic.computer_toolset_20260801`). Its local input schema drops
the members that `configs` disables from the `action` enum.
Members you omit keep their defaults (all members enabled, including `zoom`). Maps to `computerToolset_20260801`.
Required for Claude Opus and Sonnet 5.5 and 5.6, and Fable 5.2. Also supported on Opus 5, Sonnet 5, Fable 5,
Fable 5.1, and Opus 4.8.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `configs` | [IReadOnlyDictionary&lt;string, AnthropicComputerToolsetMemberConfig&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) | Per-member configuration, keyed by a name of [ComputerToolset20260801Members](#Vercel_AI_Anthropic_AnthropicTools_ComputerToolset20260801Members). |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Tool name. Default: `computer`. |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicTools.ComputerToolset.cs#L38)

<a id="Vercel_AI_Anthropic_AnthropicTools_Wait20261101_"></a>
<a id="Vercel_AI_Anthropic_AnthropicTools_Wait20261101_System_Nullable_System_Int32__System_String_"></a>

### Wait20261101(int?, string)


```csharp
public static Tool Wait20261101(int? maxWaitSeconds = null, string name = "wait")
```


Creates the wait tool (`anthropic.wait_20261101`), which lets Claude wait for the results of running
client tools. Send a result that is not final with the `status` of
[AnthropicToolResultProviderOptions](/api/Vercel.AI.Anthropic/AnthropicToolResultProviderOptions/). Maps to `wait_20261101`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `maxWaitSeconds` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) | Longest wait, from 1 to 86400 seconds. |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Tool name. Default: `wait`. |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicTools.Registry.cs#L125)

<a id="Vercel_AI_Anthropic_AnthropicTools_WebFetch20250910OutputSchema_"></a>
<a id="Vercel_AI_Anthropic_AnthropicTools_WebFetch20250910OutputSchema"></a>

### WebFetch20250910OutputSchema()


```csharp
public static JsonElement WebFetch20250910OutputSchema()
```


JSON Schema of the output of `web_fetch_20250910`. Maps to `webFetch_20250910OutputSchema`.

**Returns:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicTools.Registry.cs#L82)

<a id="Vercel_AI_Anthropic_AnthropicTools_WebFetch20260209OutputSchema_"></a>
<a id="Vercel_AI_Anthropic_AnthropicTools_WebFetch20260209OutputSchema"></a>

### WebFetch20260209OutputSchema()


```csharp
public static JsonElement WebFetch20260209OutputSchema()
```


JSON Schema of the output of `web_fetch_20260209`. Maps to `webFetch_20260209OutputSchema`.

**Returns:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicTools.Registry.cs#L85)

<a id="Vercel_AI_Anthropic_AnthropicTools_WebFetch20260318OutputSchema_"></a>
<a id="Vercel_AI_Anthropic_AnthropicTools_WebFetch20260318OutputSchema"></a>

### WebFetch20260318OutputSchema()


```csharp
public static JsonElement WebFetch20260318OutputSchema()
```


JSON Schema of the output of `web_fetch_20260318`. Maps to `webFetch_20260318OutputSchema`.

**Returns:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicTools.Registry.cs#L88)

<a id="Vercel_AI_Anthropic_AnthropicTools_WebSearch20250305OutputSchema_"></a>
<a id="Vercel_AI_Anthropic_AnthropicTools_WebSearch20250305OutputSchema"></a>

### WebSearch20250305OutputSchema()


```csharp
public static JsonElement WebSearch20250305OutputSchema()
```


JSON Schema of the output of `web_search_20250305`. Maps to `webSearch_20250305OutputSchema`.

**Returns:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicTools.Registry.cs#L91)

<a id="Vercel_AI_Anthropic_AnthropicTools_WebSearch20260209OutputSchema_"></a>
<a id="Vercel_AI_Anthropic_AnthropicTools_WebSearch20260209OutputSchema"></a>

### WebSearch20260209OutputSchema()


```csharp
public static JsonElement WebSearch20260209OutputSchema()
```


JSON Schema of the output of `web_search_20260209`. Maps to `webSearch_20260209OutputSchema`.

**Returns:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicTools.Registry.cs#L94)

<a id="Vercel_AI_Anthropic_AnthropicTools_WebSearch20260318OutputSchema_"></a>
<a id="Vercel_AI_Anthropic_AnthropicTools_WebSearch20260318OutputSchema"></a>

### WebSearch20260318OutputSchema()


```csharp
public static JsonElement WebSearch20260318OutputSchema()
```


JSON Schema of the output of `web_search_20260318`. Maps to `webSearch_20260318OutputSchema`.

**Returns:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicTools.Registry.cs#L97)
