# Contributing

This is an independent reimplementation of the public Vercel AI SDK. Do not copy Vercel’s TypeScript into this repository. Match the public HTTP APIs and the V4 specification, and keep the Apache-2.0 header on every C# file:

```
// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0
```

## JavaScript to C#

| JavaScript | C# |
| --- | --- |
| `generateText` | `GenerateTextAsync` |
| `streamText` | `StreamTextAsync`, returning `StreamTextResult` |
| `embed` / `embedMany` | `EmbedAsync` / `EmbedManyAsync` |
| `AbortSignal` | `CancellationToken` |
| `camelCase` options | PascalCase properties |
| thrown errors | `AiSdkException` and the `ApiException` subclasses. A caller cancel is an `OperationCanceledException` (`ApiUserAbortException` derives from it) |
| `tool()` | `Tool.Function` with a typed input |
| `stopWhen: isStepCount(1)` | `StopWhen.IsStepCount(1)` |
| `wrapLanguageModel` | `WrapLanguageModel` |
| string model id | `GenerateTextOptions.ModelId`, resolved by Gateway |

Projects multi-target `net10.0` and `netstandard2.0` unless they depend on ASP.NET Core. Avoid APIs that are missing on `netstandard2.0`, including `string.StartsWith(string, StringComparison)`, `Random.Shared`, and `SHA256.HashData`.

Warnings are errors. `dotnet test Vercel.AI.slnx -c Release` is the check that has to pass.

## Formatting

[CSharpier](https://csharpier.com) owns formatting. Run `dotnet tool restore` once, then `dotnet csharpier format .` before you push. Do not run `dotnet format whitespace`, because it fights CSharpier (`IDE0055` is off). A [Husky.Net](https://github.com/alirezanet/Husky.Net) pre-push hook runs `dotnet csharpier check .` and blocks unformatted pushes. Building `src/Vercel.AI` installs the hook, except in CI (`CI=true`) or when `HUSKY=0` is set. CI runs the same check.

To skip the bulk-format commit in `git blame`, run `git config blame.ignoreRevsFile .git-blame-ignore-revs`.

Provider tests should mock `HttpMessageHandler` and assert the request URL and authentication header. Live calls belong in `[SkippableFact]` tests that skip when the provider’s environment variable is empty.

When the upstream commit in `COMPATIBILITY.md` moves, update that file and the provider notes in the same change.

## Generated model tables

The model capability and provider option tables in `docs/articles/models/`, between `<!-- model-capabilities:<id>:start -->` markers, and `src/Vercel.AI/Google/GoogleVertexModelIds.cs` are generated from the model catalogs. Do not edit them by hand. After you change the catalog, run `dotnet run --project scripts/Vercel.AI.ModelCapabilitiesDocs.Scripts` from the repo root and commit the result. CI runs it with `-- --check` and fails on stale files. To generate the tables of a new provider, register it in `Providers.cs`, as upstream does in `tools/model-capabilities-docs/providers.mjs`.

## Porting an upstream commit

Link every ported test with `[UpstreamTest]` (see `tests/parity/README.md`). Before you open the pull request, run `python3 build/check-commit-ports.py <upstream-sha>` on your branch. It lists the tests the commit adds or changes and marks each one COVERED, PARTIAL, ACKNOWLEDGED, AMBIGUOUS, or MISSING. Port every MISSING test, or list it under a `Not ported` heading in the PR body with the reason. Write each entry as the exact test title, the describe name, or `describe chain::title`. Then run it again with `--pr <number>` so it reads that heading. The script needs a `vercel/ai` clone that has the commit (default `/Users/dario/Code/vercel/ai`, or pass `--upstream-repo`).

## Examples

New docs and examples use the typed API: `Tool.Function` with an input record, `OutputSpec.Object<T>()` and `OutputSpec.Array<T>()`, `JsonSchemas.FromType<T>()`, and the `Create` and `Get*` helpers of tool calls and results. Never write a schema, tool input, or tool result as a JSON string. The exception is a schema that is known only at run time.

Every code block in `README.md` comes from a runnable project in `examples/`. Do not type code into the README by hand. Use the same way for new code in `docs/articles`. The guides in `docs/articles` already do: the provider guides take theirs from `examples/ProviderDocs` and the other guides from `examples/ArticleDocs`, which only compiles them. [MarkdownSnippets.MsBuild](https://github.com/SimonCropp/MarkdownSnippets) rewrites the markdown when `examples/GenerateText` builds, so the code cannot drift from the API. CI fails when the committed markdown does not match the build output.

The published site is Astro Starlight in `docs-site/`. It copies `docs/articles/` when it builds. Preview steps are in [docs-site/README.md](docs-site/README.md).

To add an example:

1. Create `examples/<Name>/<Name>.csproj` with `Microsoft.NET.Sdk` and a `Description`. `examples/Directory.Build.props` makes it a `net10.0` console app that references `Vercel.AI`.
2. Write `Program.cs` with the C# file header. Call a real model when `AI_GATEWAY_API_KEY` (or the provider's key) is set. When the key is missing, print which variable to set and exit.
3. Put the code to show between `#region name` and `#endregion`. Region names must be unique across the repository.
4. Add the project to `Vercel.AI.slnx`.
5. Reference the snippet in a markdown file with `<!-- snippet: name -->` and `<!-- endSnippet -->`.
6. Run `dotnet build Vercel.AI.slnx` and commit the markdown it rewrites. Check that `dotnet run --project examples/<Name>` works.
