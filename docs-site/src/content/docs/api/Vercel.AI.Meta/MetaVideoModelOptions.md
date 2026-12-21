---
title: "MetaVideoModelOptions"
description: "The meta provider options of a video call. Maps to metaVideoModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "MetaVideoModelOptions"
  hidden: true
---

<a id="Vercel_AI_Meta_MetaVideoModelOptions"></a>

Namespace: [Vercel.AI.Meta](/api/Vercel.AI.Meta/)


```csharp
public sealed class MetaVideoModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


The `meta` provider options of a video call. Maps to `metaVideoModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoModelOptions.cs#L54)

## Properties

<a id="Vercel_AI_Meta_MetaVideoModelOptions_Entries_"></a>
<a id="Vercel_AI_Meta_MetaVideoModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoModelOptions.cs#L57)

<a id="Vercel_AI_Meta_MetaVideoModelOptions_PreviousVideo_"></a>
<a id="Vercel_AI_Meta_MetaVideoModelOptions_PreviousVideo"></a>

### PreviousVideo


```csharp
public MetaVideoReference? PreviousVideo { get; set; }
```


A clip to continue from its final frame.

**Value:** [MetaVideoReference](/api/Vercel.AI.Meta/MetaVideoReference/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoModelOptions.cs#L112)

<a id="Vercel_AI_Meta_MetaVideoModelOptions_Ratio_"></a>
<a id="Vercel_AI_Meta_MetaVideoModelOptions_Ratio"></a>

### Ratio


```csharp
public string? Ratio { get; set; }
```


Output aspect ratio. Takes precedence over the top-level aspect ratio.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoModelOptions.cs#L115)

<a id="Vercel_AI_Meta_MetaVideoModelOptions_ReferenceAudios_"></a>
<a id="Vercel_AI_Meta_MetaVideoModelOptions_ReferenceAudios"></a>

### ReferenceAudios


```csharp
public IReadOnlyList<MetaVideoReference> ReferenceAudios { get; set; }
```


Up to 5 reference voice or music clips, named `@Audio1`, `@Audio2`, ... in the prompt.

**Value:** [IReadOnlyList&lt;MetaVideoReference&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoModelOptions.cs#L109)

<a id="Vercel_AI_Meta_MetaVideoModelOptions_ReferenceImages_"></a>
<a id="Vercel_AI_Meta_MetaVideoModelOptions_ReferenceImages"></a>

### ReferenceImages


```csharp
public IReadOnlyList<MetaVideoReference> ReferenceImages { get; set; }
```


Up to 20 reference images, named `@Image1`, `@Image2`, ... in the prompt.

**Value:** [IReadOnlyList&lt;MetaVideoReference&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoModelOptions.cs#L103)

<a id="Vercel_AI_Meta_MetaVideoModelOptions_ReferenceVideos_"></a>
<a id="Vercel_AI_Meta_MetaVideoModelOptions_ReferenceVideos"></a>

### ReferenceVideos


```csharp
public IReadOnlyList<MetaVideoReference> ReferenceVideos { get; set; }
```


Up to 5 reference videos, named `@Video1`, `@Video2`, ... in the prompt.

**Value:** [IReadOnlyList&lt;MetaVideoReference&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoModelOptions.cs#L106)

<a id="Vercel_AI_Meta_MetaVideoModelOptions_Resolution_"></a>
<a id="Vercel_AI_Meta_MetaVideoModelOptions_Resolution"></a>

### Resolution


```csharp
public string? Resolution { get; set; }
```


Output resolution tier. Takes precedence over the top-level resolution.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoModelOptions.cs#L118)

<a id="Vercel_AI_Meta_MetaVideoModelOptions_SafetyIdentifier_"></a>
<a id="Vercel_AI_Meta_MetaVideoModelOptions_SafetyIdentifier"></a>

### SafetyIdentifier


```csharp
public string? SafetyIdentifier { get; set; }
```


A stable end-user identifier, up to 64 characters, for abuse detection.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoModelOptions.cs#L121)

## Methods

<a id="Vercel_AI_Meta_MetaVideoModelOptions_Parse_"></a>
<a id="Vercel_AI_Meta_MetaVideoModelOptions_Parse_System_Nullable_System_Text_Json_JsonElement__"></a>

### Parse(JsonElement?)


```csharp
public static MetaVideoModelOptions? Parse(JsonElement? providerOptions)
```


Reads the `meta` entry of `providerOptions`. Maps to `parseProviderOptions` with `metaVideoModelOptions`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerOptions` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [MetaVideoModelOptions](./)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | A known option has the wrong type or value. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoModelOptions.cs#L125)

<a id="Vercel_AI_Meta_MetaVideoModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Meta_MetaVideoModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and builds the `meta` provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | An option has a value that Meta does not accept. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoModelOptions.cs#L166)
