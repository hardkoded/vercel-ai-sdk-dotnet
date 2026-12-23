---
title: "IAsyncToolExecutionProtocol"
description: "Experimental. Protocol supplied by a wait tool for running client tools across steps. Attach it with WithExperimentalAsyncToolExecution. A tool can be shared..."
editUrl: false
prev: false
next: false
sidebar:
  label: "IAsyncToolExecutionProtocol"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_IAsyncToolExecutionProtocol"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public interface IAsyncToolExecutionProtocol
```


Experimental. Protocol supplied by a wait tool for running client tools across steps. Attach it with
`WithExperimentalAsyncToolExecution`. A tool can be shared by concurrent calls, so keep per-call state out of fields.
Maps to `AsyncToolExecutionProtocol` in `async-tool-execution.ts`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/AsyncToolExecutionProtocol.cs#L14)
