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
public sealed class GatewayProviderOptions
```


The `gateway` provider options of a call. Maps to `GatewayProviderOptions`. Service-owned options the Gateway
adds without an SDK release go in [AdditionalProperties](#Vercel_AI_Gateway_GatewayProviderOptions_AdditionalProperties).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L17)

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L119)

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L27)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_Byok_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_Byok"></a>

### Byok


```csharp
public IDictionary<string, IList<IDictionary<string, JsonNode?>>>? Byok { get; set; }
```


Request-scoped BYOK credentials to use instead of cached credentials.

**Value:** [IDictionary&lt;string, IList&lt;IDictionary&lt;string, JsonNode&gt;&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.idictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L30)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_Caching_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_Caching"></a>

### Caching


```csharp
public string? Caching { get; set; }
```


Enables automatic caching behavior when supported by the Gateway. The only value is `auto`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L33)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_DisallowPromptTraining_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_DisallowPromptTraining"></a>

### DisallowPromptTraining


```csharp
public bool? DisallowPromptTraining { get; set; }
```


Filter to providers that do not train on prompt data.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L42)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_ExperimentalStreamingImageDecoding_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_ExperimentalStreamingImageDecoding"></a>

### ExperimentalStreamingImageDecoding


```csharp
public bool? ExperimentalStreamingImageDecoding { get; set; }
```


Experimental, image models only: decode large base64 images while reading the response to reduce peak memory.
Defaults to &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool"&gt;false&lt;/a&gt;. Maps to `experimental_streamingImageDecoding`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L39)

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L55)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_Headquarters_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_Headquarters"></a>

### Headquarters


```csharp
public IList<string>? Headquarters { get; set; }
```


Route only to providers headquartered in these countries (ISO 3166-1 alpha-2 codes, such as `US` and `DE`),
or prefix every code with `!` to exclude countries instead. A list can't mix the two.

**Value:** [IList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L48)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_IdempotencyKey_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_IdempotencyKey"></a>

### IdempotencyKey


```csharp
public string? IdempotencyKey { get; set; }
```


Idempotency key for `experimental_startBatch`: retries with the same key replay the original batch instead of
creating a duplicate.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L61)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_Models_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_Models"></a>

### Models


```csharp
public IList<GatewayModelFallback>? Models { get; set; }
```


Fallback models to try in order. On decision requests, the first entry can be a conditional fallback that reruns the
decision when [When](/api/Vercel.AI.Gateway/GatewayModelFallback/#Vercel_AI_Gateway_GatewayModelFallback_When) matches the primary answers.

**Value:** [IList&lt;GatewayModelFallback&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L67)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_Only_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_Only"></a>

### Only


```csharp
public IList<string>? Only { get; set; }
```


Provider slugs that are the only ones allowed to be used.

**Value:** [IList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L70)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_Order_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_Order"></a>

### Order


```csharp
public IList<string>? Order { get; set; }
```


Provider slugs specifying the provider attempt order.

**Value:** [IList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L73)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_ProviderTimeoutsByok_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_ProviderTimeoutsByok"></a>

### ProviderTimeoutsByok


```csharp
public IDictionary<string, double>? ProviderTimeoutsByok { get; set; }
```


Per-provider timeouts for BYOK credentials in milliseconds.

**Value:** [IDictionary&lt;string, double&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.idictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L76)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_QuotaEntityId_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_QuotaEntityId"></a>

### QuotaEntityId


```csharp
public string? QuotaEntityId { get; set; }
```


Entity identifier against which quota is tracked.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L79)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_ServiceTier_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_ServiceTier"></a>

### ServiceTier


```csharp
public string? ServiceTier { get; set; }
```


Unified service tier intent: `flex`, `priority` or `fast` (an alias for `priority`). AI Gateway
translates it into the tier option of the provider that serves the request.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L85)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_SessionAffinity_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_SessionAffinity"></a>

### SessionAffinity


```csharp
public bool? SessionAffinity { get; set; }
```


Set to &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool"&gt;false&lt;/a&gt; to stop AI Gateway from pinning and promoting providers for this request. Session
affinity is on by default for language models.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L91)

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L98)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_Sort_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_Sort"></a>

### Sort


```csharp
public string? Sort { get; set; }
```


Sort providers by a performance or cost metric before routing: `cost`, `tps` or `ttft`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L101)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_Speed_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_Speed"></a>

### Speed


```csharp
public string? Speed { get; set; }
```


Request the faster serving path (`fast`) for models that offer one.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L104)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_Tags_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_Tags"></a>

### Tags


```csharp
public IList<string>? Tags { get; set; }
```


User-specified tags for reporting and filtering usage.

**Value:** [IList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L107)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_User_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_User"></a>

### User


```csharp
public string? User { get; set; }
```


End-user identifier for spend tracking and attribution.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L110)

<a id="Vercel_AI_Gateway_GatewayProviderOptions_ZeroDataRetention_"></a>
<a id="Vercel_AI_Gateway_GatewayProviderOptions_ZeroDataRetention"></a>

### ZeroDataRetention


```csharp
public bool? ZeroDataRetention { get; set; }
```


Filter to providers with zero data retention agreements.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L113)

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L126)
