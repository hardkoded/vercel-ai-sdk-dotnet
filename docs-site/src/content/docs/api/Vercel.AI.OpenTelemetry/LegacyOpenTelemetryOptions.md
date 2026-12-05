---
title: "LegacyOpenTelemetryOptions"
description: "Options of LegacyOpenTelemetry. Maps to the { tracer?: Tracer } constructor argument."
editUrl: false
prev: false
next: false
sidebar:
  label: "LegacyOpenTelemetryOptions"
  hidden: true
---

<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetryOptions"></a>

Namespace: [Vercel.AI.OpenTelemetry](/api/Vercel.AI.OpenTelemetry/)


```csharp
public sealed class LegacyOpenTelemetryOptions
```


Options of [LegacyOpenTelemetry](/api/Vercel.AI.OpenTelemetry/LegacyOpenTelemetry/). Maps to the `{ tracer?: Tracer }` constructor argument.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenTelemetry/LegacyOpenTelemetry.cs#L18)

## Properties

<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetryOptions_Tracer_"></a>
<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetryOptions_Tracer"></a>

### Tracer


```csharp
public ActivitySource? Tracer { get; set; }
```


The tracer to use for the telemetry data. Null uses the `ai` activity source.

**Value:** [ActivitySource](https://learn.microsoft.com/dotnet/api/system.diagnostics.activitysource)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenTelemetry/LegacyOpenTelemetry.cs#L21)
