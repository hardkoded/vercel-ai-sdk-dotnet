#!/usr/bin/env python3
"""Rebuild tests/parity/generated/coverage-summary.json from UpstreamTest attributes.

The summary is checked by UpstreamParityTests. Issue bodies for features that
still have missing or partial upstream tests are written as JSON lines when
--issues is set.
"""

from __future__ import annotations

import argparse
import json
import re
from collections import defaultdict
from pathlib import Path
from typing import Callable

ROOT = Path(__file__).resolve().parents[1]
PARITY = ROOT / "tests" / "parity"
GENERATED = PARITY / "generated"
TEST_DIR = ROOT / "tests" / "Vercel.AI.Tests"

STRING = r'"(?:\\.|[^"\\])*"'
# Allow Type.Member so an id or a constant such as WebFetchToolFixture.FilePath + "..." resolves.
IDENT = r"[A-Za-z_][A-Za-z0-9_]*(?:\.[A-Za-z_][A-Za-z0-9_]*)*"
TERM = rf"(?:{STRING}|{IDENT})"
# The id is any concatenation of string literals and constants.
ATTR = re.compile(
    rf"\[UpstreamTest\(\s*(?P<id>{TERM}(?:\s*\+\s*{TERM})*)(?P<rest>\s*(?:,.*?)?)\)\]",
    re.S,
)
CONST_RE = re.compile(rf'const\s+string\s+([A-Za-z_][A-Za-z0-9_]*)\s*=\s*({TERM}(?:\s*\+\s*{TERM})*)\s*;')
TERM_RE = re.compile(rf"({STRING})|({IDENT})")
USING_STATIC_RE = re.compile(r"using\s+static\s+(?:[\w.]*\.)?(\w+)\s*;")
CLASS_RE = re.compile(r"\bclass\s+(\w+)")
METHOD_RE = re.compile(r"public\s+(?:async\s+)?(?:Task|void)\s+(\w+)\s*\(")
COVERAGE_RE = re.compile(r"Coverage\s*=\s*UpstreamCoverage\.(Covered|Partial)")
NOTE_RE = re.compile(r'Note\s*=\s*"((?:\\.|[^"\\])*)"')
COMMIT_ARGUMENT_RE = re.compile(rf"Commit\s*=\s*(?P<value>{TERM})")
COMMIT_SHA_RE = re.compile(r"^[0-9a-f]{40}$")


def unescape(value: str) -> str:
    return json.loads('"' + value + '"')


def join_terms(expression: str, resolve: Callable[[str], str]) -> str:
    """Value of a concatenation of string literals and constant names."""
    return "".join(
        unescape(literal[1:-1]) if literal else resolve(ident)
        for literal, ident in TERM_RE.findall(expression)
    )


def constant_resolver(
    paths: list[Path], all_raw: dict[Path, dict[str, str]]
) -> Callable[[Path, str], str]:
    """Resolve C# string constants in one test folder.

    A name is looked up in its own file first, then in the sibling files, so a
    constant like `Prefix = TestFile + "::"` can use `TestFile` from a shared file.
    A name that no file in the folder defines (for example one brought in by
    `using static`) falls back to the one file in the test tree that defines it.
    """
    raw = {path: all_raw[path] for path in paths}
    resolved: dict[tuple[Path, str], str] = {}

    def classes(path: Path) -> list[str]:
        return CLASS_RE.findall(path.read_text(encoding="utf-8"))

    def resolve(path: Path, name: str, stack: tuple[tuple[Path, str], ...] = ()) -> str:
        # Type.Member looks in the files that declare Type, this folder first.
        # A bare name looks in this folder, its own file first.
        qualifier, _, simple = name.rpartition(".")
        typed = []
        if qualifier:
            type_name = qualifier.rsplit(".", 1)[-1]
            typed = [p for p, consts in all_raw.items() if simple in consts and type_name in classes(p)]
            typed = [p for p in typed if p == path] or [p for p in typed if p in paths] or typed
        if typed:
            owner = typed[0]
            raw.setdefault(owner, all_raw[owner])
        elif simple in raw[path]:
            owner = path
        else:
            # Partial classes share constants; prefer a file that declares the same class.
            own_class = CLASS_RE.search(path.read_text(encoding="utf-8"))
            candidates = [p for p in paths if simple in raw[p]]
            same_class = [
                p
                for p in candidates
                if own_class and any(m.group(1) == own_class.group(1) for m in CLASS_RE.finditer(p.read_text(encoding="utf-8")))
            ]
            owner = next(iter(same_class or candidates), None)
        if owner is None:
            defining = [p for p, consts in all_raw.items() if simple in consts]
            if len(defining) > 1:
                # Prefer the file whose class the test file imports with `using static`.
                imported = set(USING_STATIC_RE.findall(path.read_text(encoding="utf-8")))
                defining = [p for p in defining if p.stem in imported] or defining
            if len(defining) == 1:
                owner = defining[0]
                raw.setdefault(owner, all_raw[owner])
        if owner is None:
            raise SystemExit(f"Unknown string constant {name} in {path}")
        key = (owner, simple)
        if key in stack:
            raise SystemExit(f"Circular string constant {name} in {owner}")
        if key not in resolved:
            resolved[key] = join_terms(raw[owner][simple], lambda ident: resolve(owner, ident, stack + (key,)))
        return resolved[key]

    return resolve


def load_links() -> list[dict[str, str]]:
    links: list[dict[str, str]] = []
    paths = sorted(TEST_DIR.rglob("*.cs"))
    folders: dict[Path, list[Path]] = defaultdict(list)
    for path in paths:
        folders[path.parent].append(path)
    all_raw = {path: dict(CONST_RE.findall(path.read_text(encoding="utf-8"))) for path in paths}
    resolvers = {folder: constant_resolver(files, all_raw) for folder, files in folders.items()}
    for path in paths:
        text = path.read_text(encoding="utf-8")
        resolve_constant = resolvers[path.parent]
        class_name = "Tests"
        cursor = 0
        for match in ATTR.finditer(text):
            class_match = None
            for candidate in CLASS_RE.finditer(text, cursor, match.start()):
                class_match = candidate
            if class_match is not None:
                class_name = class_match.group(1)
            method = METHOD_RE.search(text, match.end())
            if method is None:
                raise SystemExit(f"No test method after UpstreamTest in {path}")
            rest = match.group("rest")
            coverage = COVERAGE_RE.search(rest)
            note = NOTE_RE.search(rest)
            commit = COMMIT_ARGUMENT_RE.search(rest)
            upstream_id = join_terms(match.group("id"), lambda name: resolve_constant(path, name))
            link = {
                "upstreamId": upstream_id,
                "dotnetTest": f"Vercel.AI.Tests.{class_name}.{method.group(1)}",
                "coverage": coverage.group(1) if coverage else "Partial",
            }
            if note:
                link["note"] = unescape(note.group(1))
            if commit:
                value = commit.group("value")
                link["commit"] = (
                    unescape(value[1:-1])
                    if value.startswith('"')
                    else resolve_constant(path, value)
                )
            links.append(link)
            cursor = match.end()
    seen: dict[str, str] = {}
    duplicates: list[str] = []
    for link in links:
        previous = seen.get(link["upstreamId"])
        if previous is not None:
            duplicates.append(f"{link['upstreamId']}\n  {previous}\n  {link['dotnetTest']}")
        else:
            seen[link["upstreamId"]] = link["dotnetTest"]
    if duplicates:
        raise SystemExit("Duplicate upstream ids:\n" + "\n".join(duplicates))
    return links


def load_catalog() -> tuple[list[dict[str, object]], dict[str, object]]:
    rows = [
        json.loads(line)
        for line in (PARITY / "upstream-unit-tests.jsonl").read_text(encoding="utf-8").splitlines()
        if line
    ]
    manifest = json.loads((PARITY / "manifest.json").read_text(encoding="utf-8"))
    return rows, manifest


def summarize(rows: list[dict[str, object]], links: list[dict[str, str]], commit: str) -> dict[str, object]:
    linked = {link["upstreamId"]: link for link in links}
    features: dict[str, dict[str, object]] = {}
    covered = partial = missing = 0
    for row in rows:
        if row["scope"] != "in-scope":
            continue
        feature_name = str(row["feature"])
        feature = features.get(feature_name)
        if feature is None:
            feature = {
                "feature": feature_name,
                "dotnetProject": row.get("dotnetProject") or "",
                "inScope": 0,
                "covered": 0,
                "partial": 0,
                "missing": 0,
            }
            features[feature_name] = feature
        feature["inScope"] = int(feature["inScope"]) + 1
        link = linked.get(str(row["id"]))
        if link is None:
            feature["missing"] = int(feature["missing"]) + 1
            missing += 1
        elif link["coverage"] == "Covered":
            feature["covered"] = int(feature["covered"]) + 1
            covered += 1
        else:
            feature["partial"] = int(feature["partial"]) + 1
            partial += 1
    in_scope = sum(1 for row in rows if row["scope"] == "in-scope")
    return {
        "upstreamCommit": commit,
        "unitTests": len(rows),
        "inScope": in_scope,
        "outOfScope": len(rows) - in_scope,
        "covered": covered,
        "partial": partial,
        "missing": missing,
        "features": [features[name] for name in sorted(features)],
    }


def issue_body(feature: dict[str, object], rows: list[dict[str, object]], links: list[dict[str, str]], commit: str) -> str:
    name = str(feature["feature"])
    feature_rows = [row for row in rows if row.get("feature") == name and row.get("scope") == "in-scope"]
    by_id = {link["upstreamId"]: link for link in links}
    partials = []
    missing_by_file: dict[str, list[dict[str, object]]] = defaultdict(list)
    for row in feature_rows:
        link = by_id.get(str(row["id"]))
        if link is None:
            missing_by_file[str(row["file"])].append(row)
        elif link["coverage"] != "Covered":
            partials.append((row, link))

    lines = [
        f"Implement the upstream unit tests for `{name}` in `{feature['dotnetProject']}`.",
        "",
        f"Parity target: [vercel/ai@{commit[:12]}](https://github.com/vercel/ai/tree/{commit}) (`COMPATIBILITY.md`).",
        "",
        "The checklist is `tests/parity/upstream-unit-tests.jsonl`, filtered by this feature. "
        "When a .NET test asserts the same behavior, mark the upstream id on that method:",
        "",
        "```csharp",
        '[UpstreamTest("packages/.../file.test.ts::suite::title", Coverage = UpstreamCoverage.Covered)]',
        "```",
        "",
        "`UpstreamParityTests` fails if the id is unknown. "
        "Rebuild the summary with `python3 build/parity-report.py`.",
        "",
        "Do not copy the TypeScript. Reimplement the public behavior and assert the same outcomes.",
        "",
        f"In scope: {feature['inScope']}. Covered: {feature['covered']}. Partial: {feature['partial']}. Missing: {feature['missing']}.",
    ]
    if partials:
        lines.extend(["", "## Partial", ""])
        for row, link in partials:
            note = f" — {link['note']}" if link.get("note") else ""
            lines.append(f"- `{row['id']}`")
            lines.append(f"  - `{link['dotnetTest']}` ({link['coverage']}){note}")
    lines.extend(["", "## Missing", ""])
    for file_name in sorted(missing_by_file):
        cases = missing_by_file[file_name]
        lines.append(f"### `{file_name}` ({len(cases)})")
        lines.append("")
        shown = cases if len(cases) <= 40 else cases[:40]
        for row in shown:
            suite = f"{row['suite']} — " if row.get("suite") else ""
            runtime = " [node]" if row.get("runtime") == "node" else ""
            lines.append(f"- line {row['line']}: {suite}{row['title']}{runtime}")
        if len(cases) > len(shown):
            lines.append(f"- {len(cases) - len(shown)} more in this file; filter the catalog by `{file_name}`.")
        lines.append("")
    body = "\n".join(lines).rstrip() + "\n"
    if len(body) > 60000:
        # Keep the file index and drop per-test lines for the largest files.
        lines = [line for line in lines if not line.startswith("- line ")]
        lines.append("The per-test titles were omitted because the list exceeds the GitHub issue size. Filter the catalog by this feature.")
        lines.append("")
        body = "\n".join(lines).rstrip() + "\n"
    return body


def write_issue_index(summary: dict[str, object]) -> None:
    path = GENERATED / "issues.json"
    existing: dict[str, str] = {}
    if path.exists():
        previous = json.loads(path.read_text(encoding="utf-8"))
        for issue in previous.get("issues", []):
            url = issue.get("url")
            if url:
                existing[str(issue["feature"])] = str(url)
    issues = []
    for feature in summary["features"]:
        if int(feature["missing"]) == 0 and int(feature["partial"]) == 0 and feature["feature"] not in existing:
            continue
        issues.append(
            {
                "feature": feature["feature"],
                "title": f"Cover upstream unit tests: {feature['feature']}",
                "dotnetProject": feature["dotnetProject"],
                "inScope": feature["inScope"],
                "covered": feature["covered"],
                "partial": feature["partial"],
                "missing": feature["missing"],
                "url": existing.get(str(feature["feature"])),
            }
        )
    path.write_text(json.dumps({"issues": issues}, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--issues", type=Path, help="Write one JSON object per feature issue")
    args = parser.parse_args()
    rows, manifest = load_catalog()
    links = load_links()
    known = {str(row["id"]) for row in rows}
    missing_ids = [
        link["upstreamId"]
        for link in links
        if link["upstreamId"] not in known
        and not COMMIT_SHA_RE.fullmatch(link.get("commit", ""))
    ]
    if missing_ids:
        raise SystemExit("Unknown upstream ids:\n" + "\n".join(missing_ids))
    # Catalog-new Commit links are validated by UpstreamParityTests / check-commit-ports
    # against their named SHA; keep the snapshot summary on the pinned catalog only.
    catalog_links = [link for link in links if link["upstreamId"] in known]
    summary = summarize(rows, catalog_links, str(manifest["upstreamCommit"]))
    GENERATED.mkdir(exist_ok=True)
    (GENERATED / "coverage-summary.json").write_text(
        json.dumps(summary, indent=2, ensure_ascii=False) + "\n",
        encoding="utf-8",
    )
    write_issue_index(summary)
    print(
        f"coverage: {summary['covered']} covered, {summary['partial']} partial, "
        f"{summary['missing']} missing across {len(summary['features'])} features"
    )
    if args.issues:
        commit = str(manifest["upstreamCommit"])
        with args.issues.open("w", encoding="utf-8") as handle:
            for feature in summary["features"]:
                if int(feature["missing"]) == 0 and int(feature["partial"]) == 0:
                    continue
                payload = {
                    "feature": feature["feature"],
                    "title": f"Cover upstream unit tests: {feature['feature']}",
                    "body": issue_body(feature, rows, links, commit),
                }
                handle.write(json.dumps(payload, ensure_ascii=False) + "\n")
        print(f"wrote issue payloads to {args.issues}")


if __name__ == "__main__":
    main()
