---
title: "OpenAITools"
description: "Factories for the OpenAI provider-defined tools, the port of upstream openaiTools. Each builds the Tool that OpenAI Responses maps to a hosted or client tool..."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAITools"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAITools"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public static class OpenAITools
```


Factories for the OpenAI provider-defined tools, the port of upstream `openaiTools`. Each builds the
[Tool](/api/Vercel.AI/Tool/) that OpenAI Responses maps to a hosted or client tool, with the input and output schemas of the
upstream factory.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L524)

## Methods

<a id="Vercel_AI_OpenAI_OpenAITools_ApplyPatch_"></a>
<a id="Vercel_AI_OpenAI_OpenAITools_ApplyPatch_Vercel_AI_OpenAI_OpenAIApplyPatchToolOptions_"></a>

### ApplyPatch(OpenAIApplyPatchToolOptions?)


```csharp
public static Tool ApplyPatch(OpenAIApplyPatchToolOptions? options = null)
```


The apply patch tool (`openai.apply_patch`). The application executes it, so the options take the execute callback.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [OpenAIApplyPatchToolOptions](/api/Vercel.AI.OpenAI/OpenAIApplyPatchToolOptions/) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L718)

<a id="Vercel_AI_OpenAI_OpenAITools_CodeInterpreter_"></a>
<a id="Vercel_AI_OpenAI_OpenAITools_CodeInterpreter_Vercel_AI_OpenAI_OpenAICodeInterpreterToolOptions_"></a>

### CodeInterpreter(OpenAICodeInterpreterToolOptions?)


```csharp
public static Tool CodeInterpreter(OpenAICodeInterpreterToolOptions? options = null)
```


The code interpreter tool (`openai.code_interpreter`).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [OpenAICodeInterpreterToolOptions](/api/Vercel.AI.OpenAI/OpenAICodeInterpreterToolOptions/) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L794)

<a id="Vercel_AI_OpenAI_OpenAITools_Computer_"></a>
<a id="Vercel_AI_OpenAI_OpenAITools_Computer_Vercel_AI_OpenAI_OpenAIComputerToolOptions_"></a>

### Computer(OpenAIComputerToolOptions?)


```csharp
public static Tool Computer(OpenAIComputerToolOptions? options = null)
```


The computer tool (`openai.computer`). The application executes it, so the options take the execute callback.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [OpenAIComputerToolOptions](/api/Vercel.AI.OpenAI/OpenAIComputerToolOptions/) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L737)

<a id="Vercel_AI_OpenAI_OpenAITools_CustomTool_"></a>
<a id="Vercel_AI_OpenAI_OpenAITools_CustomTool_Vercel_AI_OpenAI_OpenAICustomToolOptions_"></a>

### CustomTool(OpenAICustomToolOptions)


```csharp
public static Tool CustomTool(OpenAICustomToolOptions options)
```


A custom tool (`openai.custom`) with the name given in `options`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [OpenAICustomToolOptions](/api/Vercel.AI.OpenAI/OpenAICustomToolOptions/) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L900)

<a id="Vercel_AI_OpenAI_OpenAITools_FileSearch_"></a>
<a id="Vercel_AI_OpenAI_OpenAITools_FileSearch_Vercel_AI_OpenAI_OpenAIFileSearchToolOptions_"></a>

### FileSearch(OpenAIFileSearchToolOptions)


```csharp
public static Tool FileSearch(OpenAIFileSearchToolOptions options)
```


The file search tool (`openai.file_search`).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [OpenAIFileSearchToolOptions](/api/Vercel.AI.OpenAI/OpenAIFileSearchToolOptions/) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L753)

<a id="Vercel_AI_OpenAI_OpenAITools_ImageGeneration_"></a>
<a id="Vercel_AI_OpenAI_OpenAITools_ImageGeneration_Vercel_AI_OpenAI_OpenAIImageGenerationToolOptions_"></a>

### ImageGeneration(OpenAIImageGenerationToolOptions?)


```csharp
public static Tool ImageGeneration(OpenAIImageGenerationToolOptions? options = null)
```


The image generation tool (`openai.image_generation`).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [OpenAIImageGenerationToolOptions](/api/Vercel.AI.OpenAI/OpenAIImageGenerationToolOptions/) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L527)

<a id="Vercel_AI_OpenAI_OpenAITools_LocalShell_"></a>
<a id="Vercel_AI_OpenAI_OpenAITools_LocalShell_Vercel_AI_OpenAI_OpenAILocalShellToolOptions_"></a>

### LocalShell(OpenAILocalShellToolOptions?)


```csharp
public static Tool LocalShell(OpenAILocalShellToolOptions? options = null)
```


The local shell tool (`openai.local_shell`). The application executes it, so the options take the execute callback.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [OpenAILocalShellToolOptions](/api/Vercel.AI.OpenAI/OpenAILocalShellToolOptions/) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L702)

<a id="Vercel_AI_OpenAI_OpenAITools_Mcp_"></a>
<a id="Vercel_AI_OpenAI_OpenAITools_Mcp_Vercel_AI_OpenAI_OpenAIMcpToolOptions_"></a>

### Mcp(OpenAIMcpToolOptions)


```csharp
public static Tool Mcp(OpenAIMcpToolOptions options)
```


The MCP tool (`openai.mcp`).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [OpenAIMcpToolOptions](/api/Vercel.AI.OpenAI/OpenAIMcpToolOptions/) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L627)

<a id="Vercel_AI_OpenAI_OpenAITools_ProgrammaticToolCalling_"></a>
<a id="Vercel_AI_OpenAI_OpenAITools_ProgrammaticToolCalling"></a>

### ProgrammaticToolCalling()


```csharp
public static Tool ProgrammaticToolCalling()
```


The programmatic tool calling tool (`openai.programmatic_tool_calling`).

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L1011)

<a id="Vercel_AI_OpenAI_OpenAITools_Shell_"></a>
<a id="Vercel_AI_OpenAI_OpenAITools_Shell_Vercel_AI_OpenAI_OpenAIShellToolOptions_"></a>

### Shell(OpenAIShellToolOptions?)


```csharp
public static Tool Shell(OpenAIShellToolOptions? options = null)
```


The shell tool (`openai.shell`). A local call is executed by the application, so the options take the execute callback.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [OpenAIShellToolOptions](/api/Vercel.AI.OpenAI/OpenAIShellToolOptions/) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L833)

<a id="Vercel_AI_OpenAI_OpenAITools_ToolSearch_"></a>
<a id="Vercel_AI_OpenAI_OpenAITools_ToolSearch_Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_"></a>

### ToolSearch(OpenAIToolSearchToolOptions?)


```csharp
public static Tool ToolSearch(OpenAIToolSearchToolOptions? options = null)
```


The tool search tool (`openai.tool_search`).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [OpenAIToolSearchToolOptions](/api/Vercel.AI.OpenAI/OpenAIToolSearchToolOptions/) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L935)

<a id="Vercel_AI_OpenAI_OpenAITools_VideoRead_"></a>
<a id="Vercel_AI_OpenAI_OpenAITools_VideoRead_Vercel_AI_OpenAI_OpenAIVideoReadToolOptions_"></a>

### VideoRead(OpenAIVideoReadToolOptions?)


```csharp
public static Tool VideoRead(OpenAIVideoReadToolOptions? options = null)
```


The video read tool (`openai.video_read`). It lets `gpt-6.3-astra` inspect video files agentically in the
Responses API, either through OpenAI-hosted reads (`server`, the default) or client-side reads (`client`),
which the application fulfills with [Execute](/api/Vercel.AI.OpenAI/OpenAIVideoReadToolOptions/#Vercel_AI_OpenAI_OpenAIVideoReadToolOptions_Execute).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [OpenAIVideoReadToolOptions](/api/Vercel.AI.OpenAI/OpenAIVideoReadToolOptions/) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L966)

<a id="Vercel_AI_OpenAI_OpenAITools_WebSearch_"></a>
<a id="Vercel_AI_OpenAI_OpenAITools_WebSearch_Vercel_AI_OpenAI_OpenAIWebSearchToolOptions_"></a>

### WebSearch(OpenAIWebSearchToolOptions?)


```csharp
public static Tool WebSearch(OpenAIWebSearchToolOptions? options = null)
```


The web search tool (`openai.web_search`).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [OpenAIWebSearchToolOptions](/api/Vercel.AI.OpenAI/OpenAIWebSearchToolOptions/) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L570)

<a id="Vercel_AI_OpenAI_OpenAITools_WebSearchPreview_"></a>
<a id="Vercel_AI_OpenAI_OpenAITools_WebSearchPreview_Vercel_AI_OpenAI_OpenAIWebSearchPreviewToolOptions_"></a>

### WebSearchPreview(OpenAIWebSearchPreviewToolOptions?)


```csharp
public static Tool WebSearchPreview(OpenAIWebSearchPreviewToolOptions? options = null)
```


The web search preview tool (`openai.web_search_preview`).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [OpenAIWebSearchPreviewToolOptions](/api/Vercel.AI.OpenAI/OpenAIWebSearchPreviewToolOptions/) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L987)
