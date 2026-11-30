---
title: "RealtimeSetupValidator"
description: "Validates the realtime setup response. Maps to validate-realtime-setup.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimeSetupValidator"
  hidden: true
---

<a id="Vercel_AI_RealtimeSetupValidator"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public static class RealtimeSetupValidator
```


Validates the realtime setup response. Maps to `validate-realtime-setup.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/ValidateRealtimeSetup.cs#L11)

## Methods

<a id="Vercel_AI_RealtimeSetupValidator_ValidateRealtimeSetup_"></a>
<a id="Vercel_AI_RealtimeSetupValidator_ValidateRealtimeSetup_System_Text_Json_JsonElement_"></a>

### ValidateRealtimeSetup(JsonElement)


```csharp
public static RealtimeSetupResponse ValidateRealtimeSetup(JsonElement payload)
```


Validates and converts a setup payload. Maps to `validateRealtimeSetup`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `payload` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [RealtimeSetupResponse](/api/Vercel.AI/RealtimeSetupResponse/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/ValidateRealtimeSetup.cs#L17)
