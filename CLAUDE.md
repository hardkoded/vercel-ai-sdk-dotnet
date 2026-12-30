# Porting an upstream change

- Port every test that the upstream commit adds or changes. Keep its name, steps, and assertions.
- The port is v0, so it can break its public API. When upstream renames an export and keeps the old name as a deprecated alias, port only the new name. Do not add an `[Obsolete]` alias.
- A deprecated upstream member that is not a plain alias (a second name for the same value) is ported and kept while upstream keeps it. Say "Deprecated upstream" and the replacement in its XML docs, without `[Obsolete]` (COMPATIBILITY.md, "Deprecated members"; issue #3158).
- Before you report a port as ready, run `python3 build/check-commit-ports.py <upstream-sha> --pr <n>`. It must show no MISSING or AMBIGUOUS test. Every test it lists as ACKNOWLEDGED must be named under "Not ported" in the PR body. A changed test that already had a link needs a manual look.
- A test that needs a real model or a testbed page is still a test to port. Port the page too. Run it as a real-model test (`[Category("RealModel")]`).
- When the port adds or changes public API or user-visible behavior, update `docs/articles/` in the same PR. Mirror what upstream's `docs/**/*.mdx` say about that member, in the port's C# names. The published site is Astro Starlight in `docs-site/`. It copies those articles and generates the API reference. Do not add DocFX output.
- Skip an upstream test only when the port has no such feature at all (for example, tracing). Name each skipped test and the reason in the PR report.
- Lay out ported tests like upstream:
  - Each upstream test file is a directory, named in PascalCase. `protected-app-options.test.ts` becomes `ProtectedAppOptions/`.
  - Each `describe` in that file is one test class file inside the directory. `describe('web({ locale, timezoneId })')` becomes `ProtectedAppOptions/WebLocaleTimezoneIdTests.cs`.
  - Each `it` is one test method, named after the `it` text.
  - A class holds every `it` of its upstream `describe`, not only the ones the commit adds.
  - Tests outside any `describe` go in `<Directory>/<Directory>Tests.cs`.
  - The directory sits in the test project that runs the test, and the namespace follows it.
- A test that sets `LogWarnings.Logger` or another static `LogWarnings` member, directly or through a support helper, goes in a class with `[Collection("LogWarnings")]`. Without it, parallel tests write to its recorder.
- Every test ports an upstream `it`. Do not keep a test that has no upstream `it`, even for .NET-only code. If an upstream `it` covers the behavior, port that `it` instead. The one exception is `tests/Vercel.AI.Tests/UpstreamParityTests.cs`, which checks the parity catalog and the `[UpstreamTest]` links themselves.
- The parity catalog lists only `*.test.ts` files under upstream `packages/`. A port of a `*.test-d.ts` check, of an `examples/` or `tools/` test, or of an `@vercel/oidc` test (`vercel/vercel`, `packages/oidc`) has no `[UpstreamTest]` link. Put a comment on the class that names the upstream file.
- A ported test checks everything its upstream `it` checks. If a part needs a feature the port does not have, name it in the PR report. Do not keep an upstream name on a test that checks only part of it.
- Out-of-scope work and follow-ups: whenever a port leaves something out (a skipped or partial test, a missing feature, a caveat you found), open a GitHub issue for it. Do this even when the PR report already names it. Search existing issues first to avoid duplicates. Link the issue from the PR report and reference the PR in the issue.
- Type-only upstream code (per-model inferred `providerOptions` types, return types narrowed by model id, and their `*.test-d.ts` checks) has no C# form (COMPATIBILITY.md, "Upstream tests not ported"; issue #2925). Test the runtime behavior a check describes, when it has one. Skip the rest, name it in the PR report, and do not open a follow-up issue. A `*.test-d.ts` check of a plain option type (values, property names) is still a test to port.
- Public types mirror upstream types. Never use `object`, `dynamic`, or `JsonElement` for a parameter or property that upstream types. Before you pick a C# type, read the upstream type and check how this port already exposes the same shape. For a `string | Model` union (such as `LanguageModel` or `DecisionModel`), use a typed model property plus a `ModelId` string property, as `Agent` and `AiClient` do. Copy the rule they use when both or neither is set. Do not copy an `object?` signature you find in older code (for example `Transcribe.cs`). It is a known deviation, not a precedent.


# Reviewing .NET and C# code

The `dotnet-claude-kit` plugin is enabled for this repo through `.claude/settings.json`. Use its skills:

- Before you write or edit C# code, load the `dotnet-claude-kit:modern-csharp` skill and follow it. If it conflicts with `netstandard2.0` compatibility or with the style of the file you edit, the file and `netstandard2.0` win.
- After every C# change, and before you report the work as ready or open a PR, run the `dotnet-claude-kit:code-review` skill on the diff. Fix every critical and high finding, or explain in the PR why you did not.
- If the Roslyn MCP tools (`cwm-roslyn-navigator`) are available, use them for symbol lookup and antipattern detection. If they are not, review by hand and say so in the report.
- If a skill suggestion conflicts with the points below, the points below win.

Also check these points. Upstream parity, the last but one point, wins over the others.

- **Cleanup on failure.** Dispose every `HttpResponseMessage`, stream, reader, enumerator, and `CancellationTokenSource` when a later step throws or the caller stops early. Look for a resource created before a call that can throw, with no `using`, `await using`, or `finally`. Put all disposals in a `finally` so one throw does not skip the next.
- **Streaming.** Do not do synchronous I/O in an async path. Do not dispose a `StreamWriter` or `StreamReader` over a response stream with a synchronous `Dispose` when the host forbids it (Kestrel does). Stop reading the provider response when the consumer stops.
- **Cancellation.** Pass the caller's `CancellationToken` down to every awaited call. Mark an `IAsyncEnumerable` token parameter with `[EnumeratorCancellation]`. A caller cancel must surface as cancellation. Do not catch `OperationCanceledException` to return `null`, an empty result, or a provider error.
- **Waits and caches.** Every network or process wait needs a bound. Do not cache a failed `Lazy<Task>` or a faulted `Task`. Write files through a unique temp name, then move.
- **Secrets.** Do not put an API key, a bearer token, or a signed header into an exception message, a warning, provider metadata, or a log line. Redact before you copy a request or response into an error. Do not follow a URL from outside text without checking the scheme.
- **Shared state.** A provider or model instance is shared across calls. Keep per-call state in the call, not in a field. Use `Interlocked` or a lock for a counter or a cache that concurrent calls touch. Do not add a mutable `static`.
- **Regex.** Use `\z`, not `$`, when a whole-string match must reject a trailing newline. Give a regex that matches outside text a match timeout.
- **Lone surrogates.** A provider delta can end inside an emoji. Read a JSON string with `JsonElement.GetStringValue()` (`JsonStrings`), not `GetString()`. Parse a response into nodes with `JsonStrings.ParseNode` or `element.ToNode()`, and write such a string with `JsonStrings.Node`. A property name with a lone surrogate stays encoded in a `JsonElement` or `JsonNode` (COMPATIBILITY.md, "Lone surrogates in JSON"; issue #3263, not planned). A parsed one cannot look up or list the real name, so do not try to change that. Only `SecureJson` also encodes a literal U+FDD0, so never pass it the `GetRawText()` of a parsed element or node: use `element.SourceText()`, also for a raw stream part or a response body.
- **Writing JSON.** Do not call `ToJsonString`, `JsonSerializer.Serialize`, `SerializeToElement`, `SerializeToNode`, `JsonElement.WriteTo` or `JsonDocument.Parse(string)` directly: they lose or reject a lone surrogate. Use `StringifyJson`, `JsonStrings.Serialize`, `SerializeToElement`, `SerializeToNode`, `WriteKeepingSurrogates` and `ParseDocument`. In a converter, write a string with `WriteStringKeepingSurrogates`.
- **JSON and culture.** Use `CultureInfo.InvariantCulture` when you format or parse a number or date for a wire format. Do not swallow a `JsonException` to hide a bad provider response. Report it as an error.
- **Response parsing.** Do not call `JsonDocument.Parse`, `JsonNode.Parse` or `JsonStrings.ParseDocument`/`ParseNode` on a response, an error body or a stream event. Use `ResponseHandlers` (`CreateJsonResponseHandler`, `ParseJsonResponse` with a check of the fields you read, or `ParseJsonResponseDocument` for a success body you only walk), `JsonParsing`, or `SecureJson` (`ParseDocument`/`ParseNode` inside a `catch (JsonException)`), as upstream's `ai-sdk/no-direct-json-parse` lint rule requires. A response that can hold a token or secret goes through `SecureJson` with a fixed error message. The build enforces this in `src/` (RS0030, `src/BannedSymbols.txt`), as upstream's rule does: it also bans `JsonSerializer.Deserialize` of text and `ReadFromJsonAsync`. For a node use `ToElement()`, and for a JSON constant `JsonStrings.ParseLiteral`. Suppress any other direct parse with `#pragma warning disable RS0030 // reason` around that statement only. The SDK's own string parse helpers (`OperationJson.Parse`, `JsonValues.ParseOrEmpty`, `GoogleJson.ParseObject`, `TypedJson.Deserialize`) are banned too: do not add a helper that parses any string. `JsonStrings.ParseLiteral` takes a constant only (CA1857).
- **Compatibility.** Code in `src/` must build for `netstandard2.0` and `net10.0`. Use a polyfill from `src/Polyfill` when a newer API is missing.
- **Upstream parity.** Check each fix against upstream first. If upstream behaves the same on purpose, report it. Do not "fix" it in the port.
- **Modern C#.** Match the file you edit. Use collection expressions, primary constructors, and `field` in new code where `netstandard2.0` allows. Do not rewrite untouched code to modernize it.

# Before you push

- CSharpier owns formatting. Run `dotnet csharpier format .` from the repo root before every commit/push. The Husky.Net pre-push hook runs `dotnet csharpier check .` and blocks unformatted pushes. Do not run `dotnet format whitespace` or a plain `dotnet format`, because their whitespace pass fights CSharpier. Use `dotnet format style` / `dotnet format analyzers` only.
