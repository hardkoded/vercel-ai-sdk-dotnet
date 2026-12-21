---
title: "GoogleTools"
description: "Factories for the Google provider-defined tools. Each returns a Tool that Google runs. Maps to googleTools. The name is the name the model and the results us..."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleTools"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleTools"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public static class GoogleTools
```


Factories for the Google provider-defined tools. Each returns a [Tool](/api/Vercel.AI/Tool/) that Google runs. Maps to `googleTools`.
The `name` is the name the model and the results use. It defaults to the tool's wire name.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L76)

## Methods

<a id="Vercel_AI_Google_GoogleTools_CodeExecution_"></a>
<a id="Vercel_AI_Google_GoogleTools_CodeExecution_System_String_"></a>

### CodeExecution(string)


```csharp
public static Tool CodeExecution(string name = "code_execution")
```


The `google.code_execution` tool. Maps to `codeExecution`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L141)

<a id="Vercel_AI_Google_GoogleTools_EnterpriseWebSearch_"></a>
<a id="Vercel_AI_Google_GoogleTools_EnterpriseWebSearch_System_String_"></a>

### EnterpriseWebSearch(string)


```csharp
public static Tool EnterpriseWebSearch(string name = "enterprise_web_search")
```


The `google.enterprise_web_search` tool. Only available on Vertex AI. Maps to `enterpriseWebSearch`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L95)

<a id="Vercel_AI_Google_GoogleTools_FileSearch_"></a>
<a id="Vercel_AI_Google_GoogleTools_FileSearch_Vercel_AI_Google_GoogleFileSearchOptions_System_String_"></a>

### FileSearch(GoogleFileSearchOptions, string)


```csharp
public static Tool FileSearch(GoogleFileSearchOptions options, string name = "file_search")
```


The `google.file_search` tool. Maps to `fileSearch`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [GoogleFileSearchOptions](/api/Vercel.AI.Google/GoogleFileSearchOptions/) |  |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L113)

<a id="Vercel_AI_Google_GoogleTools_GoogleMaps_"></a>
<a id="Vercel_AI_Google_GoogleTools_GoogleMaps_System_String_"></a>

### GoogleMaps(string)


```csharp
public static Tool GoogleMaps(string name = "google_maps")
```


The `google.google_maps` tool. Maps to `googleMaps`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L101)

<a id="Vercel_AI_Google_GoogleTools_GoogleSearch_"></a>
<a id="Vercel_AI_Google_GoogleTools_GoogleSearch_Vercel_AI_Google_GoogleSearchOptions_System_String_"></a>

### GoogleSearch(GoogleSearchOptions?, string)


```csharp
public static Tool GoogleSearch(GoogleSearchOptions? options = null, string name = "google_search")
```


The `google.google_search` tool. Maps to `googleSearch`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [GoogleSearchOptions](/api/Vercel.AI.Google/GoogleSearchOptions/) |  |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L79)

<a id="Vercel_AI_Google_GoogleTools_McpServer_"></a>
<a id="Vercel_AI_Google_GoogleTools_McpServer_Vercel_AI_Google_GoogleMcpServerOptions_System_String_"></a>

### McpServer(GoogleMcpServerOptions?, string)


```csharp
public static Tool McpServer(GoogleMcpServerOptions? options = null, string name = "mcp_server")
```


The `google.mcp_server` tool. Only available with `Interactions(...)`. Maps to `mcpServer`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [GoogleMcpServerOptions](/api/Vercel.AI.Google/GoogleMcpServerOptions/) |  |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L168)

<a id="Vercel_AI_Google_GoogleTools_UrlContext_"></a>
<a id="Vercel_AI_Google_GoogleTools_UrlContext_System_String_"></a>

### UrlContext(string)


```csharp
public static Tool UrlContext(string name = "url_context")
```


The `google.url_context` tool. Maps to `urlContext`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L107)

<a id="Vercel_AI_Google_GoogleTools_VertexRagStore_"></a>
<a id="Vercel_AI_Google_GoogleTools_VertexRagStore_Vercel_AI_Google_GoogleVertexRagStoreOptions_System_String_"></a>

### VertexRagStore(GoogleVertexRagStoreOptions, string)


```csharp
public static Tool VertexRagStore(GoogleVertexRagStoreOptions options, string name = "vertex_rag_store")
```


The `google.vertex_rag_store` tool. Maps to `vertexRagStore`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [GoogleVertexRagStoreOptions](/api/Vercel.AI.Google/GoogleVertexRagStoreOptions/) |  |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L147)
