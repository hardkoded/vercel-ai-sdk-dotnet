---
title: "GoogleVertexTools"
description: "The provider-defined tools Vertex AI supports. Maps to googleVertexTools in google-vertex-tools.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleVertexTools"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleVertexTools"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public static class GoogleVertexTools
```


The provider-defined tools Vertex AI supports. Maps to `googleVertexTools` in `google-vertex-tools.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L224)

## Methods

<a id="Vercel_AI_Google_GoogleVertexTools_CodeExecution_"></a>
<a id="Vercel_AI_Google_GoogleVertexTools_CodeExecution_System_String_"></a>

### CodeExecution(string)


```csharp
public static Tool CodeExecution(string name = "code_execution")
```


Maps to `codeExecution`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L260)

<a id="Vercel_AI_Google_GoogleVertexTools_EnterpriseWebSearch_"></a>
<a id="Vercel_AI_Google_GoogleVertexTools_EnterpriseWebSearch_System_String_"></a>

### EnterpriseWebSearch(string)


```csharp
public static Tool EnterpriseWebSearch(string name = "enterprise_web_search")
```


Maps to `enterpriseWebSearch`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L236)

<a id="Vercel_AI_Google_GoogleVertexTools_FileSearch_"></a>
<a id="Vercel_AI_Google_GoogleVertexTools_FileSearch_Vercel_AI_Google_GoogleFileSearchOptions_System_String_"></a>

### FileSearch(GoogleFileSearchOptions, string)


```csharp
public static Tool FileSearch(GoogleFileSearchOptions options, string name = "file_search")
```


Maps to `fileSearch`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [GoogleFileSearchOptions](/api/Vercel.AI.Google/GoogleFileSearchOptions/) |  |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L254)

<a id="Vercel_AI_Google_GoogleVertexTools_GoogleMaps_"></a>
<a id="Vercel_AI_Google_GoogleVertexTools_GoogleMaps_System_String_"></a>

### GoogleMaps(string)


```csharp
public static Tool GoogleMaps(string name = "google_maps")
```


Maps to `googleMaps`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L242)

<a id="Vercel_AI_Google_GoogleVertexTools_GoogleSearch_"></a>
<a id="Vercel_AI_Google_GoogleVertexTools_GoogleSearch_Vercel_AI_Google_GoogleSearchOptions_System_String_"></a>

### GoogleSearch(GoogleSearchOptions?, string)


```csharp
public static Tool GoogleSearch(GoogleSearchOptions? options = null, string name = "google_search")
```


Maps to `googleSearch`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [GoogleSearchOptions](/api/Vercel.AI.Google/GoogleSearchOptions/) |  |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L227)

<a id="Vercel_AI_Google_GoogleVertexTools_McpServer_"></a>
<a id="Vercel_AI_Google_GoogleVertexTools_McpServer_Vercel_AI_Google_GoogleMcpServerOptions_System_String_"></a>

### McpServer(GoogleMcpServerOptions?, string)


```csharp
public static Tool McpServer(GoogleMcpServerOptions? options = null, string name = "mcp_server")
```


Maps to `mcpServer`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [GoogleMcpServerOptions](/api/Vercel.AI.Google/GoogleMcpServerOptions/) |  |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L275)

<a id="Vercel_AI_Google_GoogleVertexTools_UrlContext_"></a>
<a id="Vercel_AI_Google_GoogleVertexTools_UrlContext_System_String_"></a>

### UrlContext(string)


```csharp
public static Tool UrlContext(string name = "url_context")
```


Maps to `urlContext`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L248)

<a id="Vercel_AI_Google_GoogleVertexTools_VertexRagStore_"></a>
<a id="Vercel_AI_Google_GoogleVertexTools_VertexRagStore_Vercel_AI_Google_GoogleVertexRagStoreOptions_System_String_"></a>

### VertexRagStore(GoogleVertexRagStoreOptions, string)


```csharp
public static Tool VertexRagStore(GoogleVertexRagStoreOptions options, string name = "vertex_rag_store")
```


Maps to `vertexRagStore`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [GoogleVertexRagStoreOptions](/api/Vercel.AI.Google/GoogleVertexRagStoreOptions/) |  |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L266)
