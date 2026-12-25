# Upstream unit-test parity

This directory tracks vitest unit tests from [vercel/ai](https://github.com/vercel/ai) against the .NET suite. The snapshot is the commit in `COMPATIBILITY.md`. Integration and end-to-end files are excluded and listed in `manifest.json`. Packages that `COMPATIBILITY.md` does not port are in the catalog with `"scope": "out-of-scope"`. Upstream cases that build a value the typed API cannot hold (for example a non-JSON state) are out of scope with `"scopeReason": "rejected-by-types"`; the compiler rejects them. They are listed in `TESTS_REJECTED_BY_TYPES` in `build/collect-upstream-tests.py`. Cases about browser-only APIs with no .NET type (`convertFileListToFileUIParts` and the DOM `FileList`) are out of scope with `"scopeReason": "browser-only"` and are listed in `TESTS_BROWSER_ONLY`. Cases that test JavaScript runtime behavior or build values .NET cannot hold (cross-realm objects, `ArrayBuffer` and stream inputs, `DOMException`, cyclic `cause`, Node heap regressions, and `convertAsyncIteratorToReadableStream` / `createNullLanguageModelUsage`, which the port does not have) are also listed in `TESTS_REJECTED_BY_TYPES`. Two `is-url-supported.test.ts` cases check the JavaScript-only `RegExp.lastIndex`, and the Amazon Bedrock `should throw error when called with new keyword` case needs a JavaScript `new` on a provider function (a C# `new` cannot reach one), and the `global.test.ts` case type-checks the TypeScript `globalThis.AI_SDK_*` declarations across SDK versions (.NET has no ambient globals); they are out of scope with `"scopeReason": "js-only"` (`TESTS_JS_ONLY`). The case for a deprecated alias of a renamed export is out of scope with `"scopeReason": "no-deprecated-alias"` (`TESTS_NOT_PORTED_NO_DEPRECATED_ALIAS`), because the port is v0 and keeps no alias. Every `lazy-schemas.test.ts` case mocks `zod/v4` to count schema constructions; the port has no Zod, so those are out of scope with `"scopeReason": "zod-only"` (`FILES_NOT_PORTED_ZOD_ONLY`).

| File | Role |
| --- | --- |
| `upstream-unit-tests.jsonl` | One upstream `it` / `test` per line. `id` is `path::suite::title`. |
| `manifest.json` | Commit and excluded files. It holds no counts. Count the catalog (`build/parity-report.py` does) so PRs that add tests do not conflict here. |
| `generated/` | Ignored by git. `build/parity-report.py` writes `coverage-summary.json` (in-scope totals per feature) and `issues.json` (one GitHub issue per feature with missing or partial tests; `url` is filled by `build/open-upstream-test-issues.py`, which reuses an issue with the same title). |

A .NET test that asserts the same behavior links the upstream id:

```csharp
[UpstreamTest(
    "packages/ai/src/util/cosine-similarity.test.ts::should calculate cosine similarity correctly",
    Coverage = UpstreamCoverage.Partial,
    Note = "Asserts identical vectors only.")]
```

`Covered` means that upstream case is implemented. `Partial` means a .NET test overlaps it and the rest of the case is still open. An in-scope id with no attribute is missing. `python3 build/parity-report.py` writes both files into `generated/` on demand. They are not committed, so PRs that add tests do not conflict on them.

`python3 build/open-upstream-test-issues.py` opens one GitHub issue per feature that does not yet have a `url`. It needs `gh auth login` on `hardkoded/vercel-ai-sdk-dotnet`.

Before you open a port PR, check it against the upstream commit it ports:

```bash
python3 build/check-commit-ports.py <upstream-sha>
python3 build/check-commit-ports.py <upstream-sha> --pr <number>
```

The script lists the unit tests the commit adds or changes (with the catalog ids) and marks each one `COVERED` or `PARTIAL` (linked by `[UpstreamTest]`; `(renamed)` follows when the commit id is not in the catalog any more because upstream renamed a describe or moved the file later, and the current id of the same test title carries the link), `ACKNOWLEDGED` (named under a `Not ported` heading in the PR body), `AMBIGUOUS` (the only match is a diff link with an unresolved prefix and a title shared by several tests; define the constant in the same diff), or `MISSING`. A `Not ported` entry must be, written exactly (backticks and case do not matter), a test title, a describe name, or `describe chain::title` as the report prints it (the chain may be its last describe names, such as `doStream > shell tool::should stream shell tool results`). A test that already had a link counts as linked even when the commit changed it, so a changed test can show `COVERED` or `PARTIAL` without proof that the new behavior is ported. Review the rows marked `changed` by hand. It exits with 1 when any test is `MISSING` or `AMBIGUOUS`. `--self-test` checks the script's own diff and body logic. Tests in packages that are not ported, and in integration or e2e files, are listed apart. `--base` reads the links from the diff against that ref and does not read the PR body, so use `--pr` once the body is written. The default upstream clone is `/Users/dario/Code/vercel/ai`; pass `--upstream-repo` for another path.

Refresh the catalog when the compatibility commit moves:

```bash
git clone --filter=blob:none --sparse https://github.com/vercel/ai.git /tmp/vercel-ai
git -C /tmp/vercel-ai fetch --filter=blob:none origin <commit>
git -C /tmp/vercel-ai checkout <commit>
git -C /tmp/vercel-ai sparse-checkout set packages
python3 build/collect-upstream-tests.py /tmp/vercel-ai
python3 build/parity-report.py
```

Run `build/parity-report.py` before `build/open-upstream-test-issues.py`. The opener needs `generated/issues.json` and stops with an error if it is missing.
