---
title: "GatewayProviderOptions"
description: "The gateway provider options of a call. Maps to GatewayProviderOptions. Service-owned options the Gateway adds without an SDK release go in AdditionalPropert..."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewayProviderOptions"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewayProviderOptions"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public sealed class GatewayProviderOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


The `gateway` provider options of a call. Maps to `GatewayProviderOptions`. Service-owned options the Gateway
adds without an SDK release go in [AdditionalProperties](#Vercel_AI_Gateway_GatewayProviderOptions_AdditionalProperties).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L18)

## Properties

<a id="Vercel_AI_Gateway_GatewayProviderOptions_AdditionalProperties_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_AdditionalProperties"></a>

### AdditionalProperties


```csharp
public IDictionary<string, JsonNode?>? AdditionalProperties { get; set; }
```


Service-owned options the Gateway validates and applies at runtime. They are written after the typed options and
can not replace them.

**Value:** [IDictionary&lt;string, JsonNode&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.idictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L123)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_AllowFallbackFromFast_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_AllowFallbackFromFast"></a>

### AllowFallbackFromFast


```csharp
public bool? AllowFallbackFromFast { get; set; }
```


When `speed: "fast"` (or a `-fast` model ID) is requested and no fast provider is available, fall back to
the standard model. Set to &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool"&gt;false&lt;/a&gt; to skip the automatic attempt at the standard version.
Defaults to &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool"&gt;true&lt;/a&gt;.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L31)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_Byok_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_Byok"></a>

### Byok


```csharp
public IDictionary<string, IList<IDictionary<string, JsonNode?>>>? Byok { get; set; }
```


Request-scoped BYOK credentials to use instead of cached credentials.

**Value:** [IDictionary&lt;string, IList&lt;IDictionary&lt;string, JsonNode&gt;&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.idictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L34)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_Caching_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_Caching"></a>

### Caching


```csharp
public string? Caching { get; set; }
```


Enables automatic caching behavior when supported by the Gateway. The only value is `auto`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L37)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_DisallowPromptTraining_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_DisallowPromptTraining"></a>

### DisallowPromptTraining


```csharp
public bool? DisallowPromptTraining { get; set; }
```


Filter to providers that do not train on prompt data.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L46)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_Entries_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L21)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_ExperimentalStreamingImageDecoding_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_ExperimentalStreamingImageDecoding"></a>

### ExperimentalStreamingImageDecoding


```csharp
public bool? ExperimentalStreamingImageDecoding { get; set; }
```


Experimental, image models only: decode large base64 images while reading the response to reduce peak memory.
Defaults to &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool"&gt;false&lt;/a&gt;. Maps to `experimental_streamingImageDecoding`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L43)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_Has_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_Has"></a>

### Has


```csharp
public IList<string>? Has { get; set; }
```


Restrict routing to provider models that satisfy every given entry: capability tags (`implicit-caching`,
`reasoning`, `tool-use`, `vision`, `structured-output`) or weight-format conditions such as
`quantization:fp8` and `!quantization:fp8`.

**Value:** [IList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L59)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_Headquarters_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_Headquarters"></a>

### Headquarters


```csharp
public IList<string>? Headquarters { get; set; }
```


Route only to providers headquartered in these countries (ISO 3166-1 alpha-2 codes, such as `US` and `DE`),
or prefix every code with `!` to exclude countries instead. A list can't mix the two.

**Value:** [IList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L52)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_IdempotencyKey_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_IdempotencyKey"></a>

### IdempotencyKey


```csharp
public string? IdempotencyKey { get; set; }
```


Idempotency key for `experimental_startBatch`: retries with the same key replay the original batch instead of
creating a duplicate.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L65)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_Models_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_Models"></a>

### Models


```csharp
public IList<GatewayModelFallback>? Models { get; set; }
```


Fallback models to try in order. On decision requests, the first entry can be a conditional fallback that reruns the
decision when [When](/api/Vercel.AI.Gateway/GatewayModelFallback/#Vercel_AI_Gateway_GatewayModelFallback_When) matches the primary answers.

**Value:** [IList&lt;GatewayModelFallback&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L71)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_Only_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_Only"></a>

### Only


```csharp
public IList<string>? Only { get; set; }
```


Provider slugs that are the only ones allowed to be used.

**Value:** [IList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L74)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_Order_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_Order"></a>

### Order


```csharp
public IList<string>? Order { get; set; }
```


Provider slugs specifying the provider attempt order.

**Value:** [IList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L77)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_ProviderTimeoutsByok_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_ProviderTimeoutsByok"></a>

### ProviderTimeoutsByok


```csharp
public IDictionary<string, double>? ProviderTimeoutsByok { get; set; }
```


Per-provider timeouts for BYOK credentials in milliseconds.

**Value:** [IDictionary&lt;string, double&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.idictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L80)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_QuotaEntityId_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_QuotaEntityId"></a>

### QuotaEntityId


```csharp
public string? QuotaEntityId { get; set; }
```


Entity identifier against which quota is tracked.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L83)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_ServiceTier_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_ServiceTier"></a>

### ServiceTier


```csharp
public string? ServiceTier { get; set; }
```


Unified service tier intent: `flex`, `priority` or `fast` (an alias for `priority`). AI Gateway
translates it into the tier option of the provider that serves the request.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L89)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_SessionAffinity_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_SessionAffinity"></a>

### SessionAffinity


```csharp
public bool? SessionAffinity { get; set; }
```


Set to &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool"&gt;false&lt;/a&gt; to stop AI Gateway from pinning and promoting providers for this request. Session
affinity is on by default for language models.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L95)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_SessionId_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_SessionId"></a>

### SessionId


```csharp
public string? SessionId { get; set; }
```


Stable, opaque identifier for the conversation, agent run, or workflow that this request belongs to. AI Gateway
groups requests with the same ID into a session and tries the provider that served the session's last request first,
so that provider's prompt cache stays warm.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L102)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_Sort_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_Sort"></a>

### Sort


```csharp
public string? Sort { get; set; }
```


Sort providers by a performance or cost metric before routing: `cost`, `tps` or `ttft`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L105)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_Speed_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_Speed"></a>

### Speed


```csharp
public string? Speed { get; set; }
```


Request the faster serving path (`fast`) for models that offer one.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L108)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_Tags_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_Tags"></a>

### Tags


```csharp
public IList<string>? Tags { get; set; }
```


User-specified tags for reporting and filtering usage.

**Value:** [IList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L111)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_User_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_User"></a>

### User


```csharp
public string? User { get; set; }
```


End-user identifier for spend tracking and attribution.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L114)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_ZeroDataRetention_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_ZeroDataRetention"></a>

### ZeroDataRetention


```csharp
public bool? ZeroDataRetention { get; set; }
```


Filter to providers with zero data retention agreements.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L117)

## Methods

<a id="Vercel_AI_Gateway_GatewayProviderOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and returns them as call provider options under `gateway`, ready for
`LanguageModelCallOptions.ProviderOptions`.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentError](/api/Vercel.AI.Util/InvalidArgumentError/) | An option has the wrong value. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L130)
