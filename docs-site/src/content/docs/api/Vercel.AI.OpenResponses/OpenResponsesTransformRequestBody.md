---
title: "OpenResponsesTransformRequestBody"
description: "Changes the request body before it is sent, for example to add vendor-specific fields. Maps to OpenResponsesTransformRequestBody of open-responses-config.ts...."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenResponsesTransformRequestBody"
  hidden: true
---

<a id="Vercel_AI_OpenResponses_OpenResponsesTransformRequestBody"></a>

Namespace: [Vercel.AI.OpenResponses](/api/Vercel.AI.OpenResponses/)


```csharp
public delegate JsonObject? OpenResponsesTransformRequestBody(JsonObject args, OpenResponsesTransformRequestBodyContext context)
```


Changes the request body before it is sent, for example to add vendor-specific fields. Maps to
`OpenResponsesTransformRequestBody` of `open-responses-config.ts`. Return null to keep the body as it was.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `args` | [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject) |  |
| `context` | [OpenResponsesTransformRequestBodyContext](/api/Vercel.AI.OpenResponses/OpenResponsesTransformRequestBodyContext/) |  |

**Returns:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesConfig.cs#L15)
