#!/usr/bin/env python3
"""Check that a port covers the unit tests an upstream commit adds or changes.

Lists the vitest tests that <upstream-sha> adds or changes in *.test.ts files,
using the ids of tests/parity/upstream-unit-tests.jsonl, and compares them with
the [UpstreamTest] links of the .NET tests and the "Not ported" section of the
PR body. Each upstream test is reported as one of:

  COVERED        a .NET test links it with Coverage = Covered
  PARTIAL        a .NET test links it with Coverage = Partial
  (renamed)      after COVERED or PARTIAL: the id is not in the catalog any more
                 (upstream renamed a describe or moved the file later), and the
                 current id of the same test title carries the link
  ACKNOWLEDGED   the PR body lists it under a "Not ported" heading
  AMBIGUOUS      only a link from the PR diff matches, and its prefix cannot be
                 resolved, so its title fits several tests. Define the prefix
                 constant in the same diff, or list the test under Not ported
  MISSING        none of the above

The exit code is 1 when any test is MISSING or AMBIGUOUS. Tests in packages
that the catalog marks out of scope, and in integration or e2e files, are
listed apart and never fail the check.

By default the links come from the current working tree. With --pr they also
come from the added lines of the pull request diff, and the acknowledged gaps
from its body (needs `gh auth login`). With --base they also come from the
diff against that ref, and no PR body is read. Run it from a tree that is up
to date with main, so tests linked before the PR count as linked.

A test that already had a link counts as linked, even when the commit changed
it: the script cannot tell whether the .NET test follows the change. Review the
rows marked "changed" by hand.

A changed test is a test whose lines overlap a changed line of the commit. The
range of a test runs to the line before the next test, so a helper edited
between two tests marks the test above it.
"""

from __future__ import annotations

import argparse
import importlib.util
import json
import re
import subprocess
import sys
from pathlib import Path

BUILD = Path(__file__).resolve().parent
REPO = "hardkoded/vercel-ai-sdk-dotnet"
DEFAULT_UPSTREAM = Path("/Users/dario/Code/vercel/ai")
HUNK = re.compile(r"^@@ -\d+(?:,\d+)? \+(\d+)(?:,(\d+))? @@", re.M)
HEADING = re.compile(r"^\s{0,3}#{1,6}\s+(.*)$")


def load_module(name: str, filename: str):
    """Import a sibling script. Their file names have hyphens."""
    spec = importlib.util.spec_from_file_location(name, BUILD / filename)
    module = importlib.util.module_from_spec(spec)
    sys.modules[name] = module
    spec.loader.exec_module(module)
    return module


collector = load_module("collect_upstream_tests", "collect-upstream-tests.py")
report = load_module("parity_report", "parity-report.py")


def run(args: list[str]) -> str:
    result = subprocess.run(args, capture_output=True, text=True, encoding="utf-8")
    if result.returncode != 0:
        raise SystemExit(f"{' '.join(args)} failed:\n{result.stderr.strip()}")
    return result.stdout


def git_show(repo: Path, rev: str, path: str) -> str | None:
    result = subprocess.run(
        ["git", "-C", str(repo), "show", f"{rev}:{path}"],
        capture_output=True,
        text=True,
        encoding="utf-8",
        errors="replace",
    )
    return result.stdout if result.returncode == 0 else None


def file_tests(relative: str, text: str) -> list[dict[str, object]]:
    """Parse one test file into rows with the same ids as the catalog."""
    seen: dict[str, int] = {}
    tests: list[dict[str, object]] = []
    for test in collector.extract_tests(text):
        title = str(test["title"])
        suite_path = " > ".join(str(part) for part in test["suite"])
        base = f"{relative}::{suite_path}::{title}" if suite_path else f"{relative}::{title}"
        seen[base] = seen.get(base, 0) + 1
        test_id = base if seen[base] == 1 else f"{base} #{seen[base]}"
        tests.append({"id": test_id, "line": int(test["line"]), "title": title, "suite": suite_path})
    return tests


def hunk_ranges(diff: str) -> list[tuple[int, int]]:
    """New-side line ranges of a -U0 diff. A deletion-only hunk counts as the
    line before the deletion, which belongs to the test that lost lines."""
    ranges = []
    for match in HUNK.finditer(diff):
        start = int(match.group(1))
        count = int(match.group(2)) if match.group(2) is not None else 1
        ranges.append((start, start + count - 1) if count else (start, start))
    return ranges


def changed_lines(repo: Path, sha: str, path: str) -> list[tuple[int, int]]:
    return hunk_ranges(run(["git", "-C", str(repo), "diff", "-U0", "--no-renames", f"{sha}^", sha, "--", path]))


def commit_tests(repo: Path, sha: str) -> list[dict[str, object]]:
    """Tests the commit adds or changes. `how` is added or changed."""
    run(["git", "-C", str(repo), "rev-parse", "--verify", f"{sha}^{{commit}}"])
    names = run(
        [
            "git", "-C", str(repo), "diff", "--name-only", "--no-renames", "--diff-filter=AM",
            f"{sha}^", sha, "--", "*.test.ts", "*.test.tsx",
        ]
    ).splitlines()
    found: list[dict[str, object]] = []
    for path in names:
        new_text = git_show(repo, sha, path)
        if new_text is None:
            continue
        new_tests = file_tests(path, new_text)
        old_text = git_show(repo, f"{sha}^", path)
        old_ids = {test["id"] for test in file_tests(path, old_text)} if old_text else set()
        ranges = changed_lines(repo, sha, path)
        for index, test in enumerate(new_tests):
            start = int(test["line"])
            end = int(new_tests[index + 1]["line"]) - 1 if index + 1 < len(new_tests) else 10**9
            if test["id"] not in old_ids:
                how = "added"
            elif any(low <= end and high >= start for low, high in ranges):
                how = "changed"
            else:
                continue
            found.append({**test, "file": path, "how": how})
    return found


def scope_of(path: str) -> str:
    """in-scope, or the reason the catalog leaves the file out of the port."""
    reason = collector.is_excluded_file(Path(path))
    if reason:
        return reason
    parts = path.split("/")
    if parts[0] != "packages" or len(parts) < 2:
        return "out-of-scope"
    return collector.scope_for(parts[1])[0]


def resolve_expression(
    expression: str, constants: dict[str, str], classes: set[str], stack: tuple[str, ...] = ()
) -> str | None:
    """Value of a concatenation of C# strings and constants, or None when a name
    in its chain is unknown. Type.Member is known only when Type is in classes,
    so another class's constant of the same name never stands in for it."""
    parts = []
    for literal, ident in report.TERM_RE.findall(expression):
        if literal:
            parts.append(report.unescape(literal[1:-1]))
            continue
        qualifier, _, name = ident.rpartition(".")
        if qualifier and qualifier.rsplit(".", 1)[-1] not in classes:
            return None
        if name not in constants or name in stack:
            return None
        value = resolve_expression(constants[name], constants, classes, stack + (name,))
        if value is None:
            return None
        parts.append(value)
    return "".join(parts)


def diff_links(diff: str) -> list[dict[str, str]]:
    """Links from the lines a diff adds, file by file so that each file's
    constants resolve its own prefixes. As in parity-report.py, an attribute
    counts only when a test method follows it, and a commented-out attribute
    does not count. Context lines are read too, so an attribute added above an
    unchanged method works. A prefix that cannot be resolved from the diff makes
    the link match by id suffix instead."""
    links = []
    for section in re.split(r"^diff --git ", diff, flags=re.M):
        text = ""
        added_spans = []
        for line in section.splitlines():
            if line.startswith("+") and not line.startswith("+++"):
                added_spans.append((len(text), len(text) + len(line)))
                text += line[1:] + "\n"
            elif line.startswith(" "):
                text += line[1:] + "\n"
        constants = dict(report.CONST_RE.findall(text))
        classes = set(report.CLASS_RE.findall(text))
        for match in report.ATTR.finditer(text):
            line_start = text.rfind("\n", 0, match.start()) + 1
            if text[line_start:match.start()].strip():
                continue  # commented out, or not at the start of a line
            if not any(low <= match.start() < high for low, high in added_spans):
                continue
            if report.METHOD_RE.search(text, match.end()) is None:
                continue
            expression = match.group("id")
            link = {"coverage": "Covered" if "UpstreamCoverage.Covered" in match.group("rest") else "Partial"}
            upstream_id = resolve_expression(expression, constants, classes)
            if upstream_id is not None:
                link["upstreamId"] = upstream_id
            else:
                literals = re.findall(report.STRING, expression)
                if not literals:
                    continue  # nothing to match by
                link["suffix"] = "".join(report.unescape(literal[1:-1]) for literal in literals)
            links.append(link)
    return links


def tree_links() -> list[dict[str, str]]:
    return [{"upstreamId": link["upstreamId"], "coverage": link["coverage"]} for link in report.load_links()]


def find_link(test_id: str, links: list[dict[str, str]], ids: list[str]) -> tuple[dict[str, str] | None, bool]:
    """The link for a test id, and whether the match is ambiguous. A suffix
    link counts only when exactly one test of the commit ends with it."""
    for link in links:
        if link.get("upstreamId") == test_id:
            return link, False
    ambiguous = False
    for link in links:
        suffix = link.get("suffix")
        if suffix and test_id.endswith(suffix):
            if sum(1 for other in ids if other.endswith(suffix)) > 1:
                ambiguous = True
                continue
            return link, False
    return None, ambiguous


def load_catalog() -> dict[str, dict[str, object]]:
    """The catalog rows by id."""
    lines = (BUILD.parent / "tests" / "parity" / "upstream-unit-tests.jsonl").read_text(encoding="utf-8").splitlines()
    rows = (json.loads(line) for line in lines if line.strip())
    return {str(row["id"]): row for row in rows}


def find_renamed(test: dict[str, object], catalog: dict[str, dict[str, object]], links: list[dict[str, str]]) -> tuple[str, dict[str, str]] | None:
    """The current id and link of a test whose id is stale. An id that the
    catalog does not hold was renamed or moved after the commit. The test is
    then the one current test with the same title in the same file or, when the
    file moved, in a file of the same name, narrowed by describe chain when
    several share the title. The match must be unique and linked."""
    if test["id"] in catalog:
        return None
    path = str(test["file"])
    same_title = [row for row in catalog.values() if row["title"] == test["title"]]
    for fits in (lambda row: row["file"] == path, lambda row: Path(str(row["file"])).name == Path(path).name):
        tier = [row for row in same_title if fits(row)]
        if tier:
            if len(tier) > 1:
                tier = [row for row in tier if row.get("suite", "") == test["suite"]]
            if len(tier) != 1:
                return None
            link, _ = find_link(str(tier[0]["id"]), links, list(catalog))
            return (str(tier[0]["id"]), link) if link else None
    return None


def normalize(name: str) -> str:
    return " ".join(name.replace("`", "").lower().split())


def not_ported_entries(body: str) -> set[str]:
    """Entries under every heading that contains "Not ported", up to the next
    heading. An entry is a backtick span, a whole bullet, or the bullet text
    before its first colon. Entries are kept as written."""
    entries: set[str] = set()
    inside = False
    for line in body.splitlines():
        heading = HEADING.match(line)
        if heading:
            inside = "not ported" in heading.group(1).lower()
            continue
        if not inside:
            continue
        text = re.sub(r"^\s*(?:[-*+]|\d+\.)\s*", "", line)
        candidates = re.findall(r"`([^`]+)`", text) + [text, re.split(r":\s", text)[0]]
        entries.update(normalize(candidate) for candidate in candidates)
    return entries


def acknowledged(test: dict[str, object], entries: set[str]) -> bool:
    """An entry is kept as written. A bare entry names a test title or a
    describe name (suite-wide). A qualified entry (`chain > title`,
    `chain::title`, or `outer > inner`) must be a tail of the test's own chain,
    so it never reaches the same title in another suite."""
    title = normalize(str(test["title"]))
    suite = normalize(str(test["suite"]))
    bare = {title}
    qualified = []
    if suite:
        bare.update({suite, suite.split(" > ")[-1]})
        qualified = [f"{suite} > {title}", f"{suite}::{title}", suite]
    if title in entries:
        return True  # the exact title, even when it contains " > " or "::"
    for entry in entries:
        if " > " in entry or "::" in entry:
            if any(name == entry or name.endswith(" > " + entry) for name in qualified):
                return True
        elif entry in bare:
            return True
    return False


def self_test() -> None:
    """Checks of the diff, type name and body logic that need no upstream clone."""
    source = (
        "namespace A.B;\n"
        '// class Comment {\n'
        '/* class Block { */\n'
        'class Outer(string s = "class Primary {") : Base\n'
        "{\n"
        '    string a = @"class Verbatim { "" }";\n'
        '    string b = $"{Get("}")} class Hole {{";\n'
        '    string c = """\n        class Raw { "\n        """;\n'
        "    char d = '}';\n"
        "    void M<T>() where T : class { }\n"
        "    record Inner<T>;\n"
        "    private sealed class Nested { }\n"
        "}\n"
        "class Next<T, U> { }\n"
    )
    names = [name for _, _, name in report.type_names(report.mask_code(source))]
    assert names == ["A.B.Outer", "A.B.Outer+Nested", "A.B.Next`2"], names
    source = (
        "class First\n"
        "{\n"
        "#if false\n"
        "    this isn't \"compiled\n"
        "#if X\n"
        "#endif\n"
        "    /* { class Skipped {\n"
        "#endif\n"
        '    string a = $$\"\"\"{{Get(\"\"\"}\"\"\")}}\"\"\";\n'
        '    string b = $"{true:\'}}}" + $"{global::X.Y(a ? b : c):N}";\n'
        "    class Box<[Attr(typeof(Map<int, string>), 2)] T> { }\n"
        "}\n"
    )
    names = [name for _, _, name in report.type_names(report.mask_code(source))]
    assert names == ["First", "First+Box`1"], names
    assert report.NOTE_RE.search(", Note = null") is None
    assert report.unescape(r"\x41\u0042\U00000043\uD83D\uDE00\\n\"") == 'ABC\U0001F600\\n"'
    assert hunk_ranges("@@ -10,2 +9,0 @@\n@@ -20 +18,3 @@\n") == [(9, 9), (18, 20)]
    diff = (
        "diff --git a/T.cs b/T.cs\n"
        + "+    private const string TestFile = \"a.test.ts\";\n"
        + "+    private const string Prefix = TestFile + \"::\";\n"
        + "+    class T {}\n"
        + "+    [UpstreamTest(T.Prefix + \"own\")]\n"
        + "+    public void Own() {}\n"
        + "+    [UpstreamTest(Other.Prefix + \"other\")]\n"
        + "+    public void Other() {}\n"
        + "+    [UpstreamTest(Prefix + \"ok\", Coverage = UpstreamCoverage.Covered)]\n"
        + "+    public void Ok() {}\n"
        + "+    // [UpstreamTest(\"commented\")]\n"
        + "+    [UpstreamTest(Unknown + \"far\")]\n"
        + " [Fact]\n"
        + " public void Far() {}\n"
        + "+    [UpstreamTest(\"orphan\")]\n"
    )
    ids = [link.get("upstreamId") or "~" + link["suffix"] for link in diff_links(diff)]
    assert ids == ["a.test.ts::own", "~other", "a.test.ts::ok", "~far"], ids
    entries = not_ported_entries("## Not ported\n- `should pass correct event information on success`: no hook\n- `suite A > should x`\n## Tests\n- other\n")
    test = {"title": "should pass correct event information", "suite": "suite B"}
    assert not acknowledged(test, entries)
    assert acknowledged({"title": "should pass correct event information on success", "suite": ""}, entries)
    assert acknowledged({"title": "should x", "suite": "suite A"}, entries)
    assert not acknowledged({"title": "other", "suite": ""}, entries)
    entries = not_ported_entries("## Not ported\n- `A > doGenerate > shell tool::should do it`\n- `doStream > shell tool::should stream`\n")
    assert acknowledged({"title": "should do it", "suite": "Root > A > doGenerate > shell tool"}, entries)
    assert not acknowledged({"title": "should do it", "suite": "Root > doStream > shell tool"}, entries)
    assert acknowledged({"title": "should stream", "suite": "Root > doStream > shell tool"}, entries)
    assert not acknowledged({"title": "should stream", "suite": "Root > doStream > other shell tool"}, entries)
    entries = not_ported_entries("## Not ported\n- `suite A > should x`\n")
    assert acknowledged({"title": "should x", "suite": "suite A"}, entries)
    assert not acknowledged({"title": "should x", "suite": "suite B"}, entries)
    assert not acknowledged({"title": "should x", "suite": ""}, entries)
    entries = not_ported_entries("## Not ported\n- `shell tool`\n- `should y`\n")
    assert acknowledged({"title": "z", "suite": "Root > shell tool"}, entries)
    assert acknowledged({"title": "should y", "suite": "Other"}, entries)
    one = [{"suffix": "::dup title", "coverage": "Covered"}]
    ids = ["a.test.ts::dup title", "b.test.ts::dup title", "c.test.ts::solo"]
    assert find_link(ids[0], one, ids) == (None, True)
    assert find_link(ids[0], one, ids[:1] + ids[2:])[0] == one[0]
    assert find_link(ids[1], [{"upstreamId": ids[1], "coverage": "Covered"}], ids)[0] is not None
    entries = not_ported_entries("## Not ported\n- `should map A > B`\n- `parses a::b`\n")
    assert acknowledged({"title": "should map A > B", "suite": ""}, entries)
    assert acknowledged({"title": "parses a::b", "suite": "Root"}, entries)
    assert not acknowledged({"title": "other", "suite": "Root"}, entries)
    row = lambda file, suite, title: {"id": f"{file}::{suite}::{title}", "file": file, "suite": suite, "title": title}
    catalog = {r["id"]: r for r in (
        row("a/x.test.ts", "S > two", "t"), row("a/x.test.ts", "S > one", "t"), row("b/y.test.ts", "S", "u"),
        row("c/y.test.ts", "S", "u"), row("a/x.test.ts", "S", "v"), row("a/z.test.ts", "S", "w"),
    )}
    top = {"id": "a/z.test.ts::w", "file": "a/z.test.ts", "title": "w"}  # top-level test: the catalog omits "suite"
    catalog[top["id"]] = top
    links = [{"upstreamId": cid, "coverage": "Partial"} for cid in catalog if "y.test" not in cid]
    assert find_renamed(row("a/x.test.ts", "S > old", "t"), catalog, links) is None  # two titles share the file and no suite matches
    assert find_renamed(row("a/x.test.ts", "S > one", "t"), catalog, links) is None  # id is current
    assert find_renamed(row("a/x.test.ts", "S > old", "v"), catalog, links)[0] == "a/x.test.ts::S::v"
    assert find_renamed(row("old/x.test.ts", "S", "v"), catalog, links)[0] == "a/x.test.ts::S::v"  # moved file
    assert find_renamed(row("old/y.test.ts", "S", "u"), catalog, links) is None  # two files of that name
    assert find_renamed(row("a/x.test.ts", "S", "gone"), catalog, links) is None  # no test with the title
    assert find_renamed(row("a/x.test.ts", "S > old", "v"), catalog, []) is None  # not linked
    assert find_renamed(row("a/z.test.ts", "S > old", "w"), catalog, links) is None  # a top-level candidate without suite does not raise
    assert find_renamed(row("a/z.test.ts", "", "w"), catalog, links)[0] == "a/z.test.ts::w"
    print("self-test passed")


def main() -> None:
    parser = argparse.ArgumentParser(
        description=__doc__,
        formatter_class=argparse.RawDescriptionHelpFormatter,
    )
    parser.add_argument("sha", nargs="?", help="Upstream commit in the vercel/ai clone")
    parser.add_argument("--self-test", action="store_true", help="Run the built-in checks of the diff and body logic and exit")
    parser.add_argument(
        "--upstream-repo",
        type=Path,
        default=DEFAULT_UPSTREAM,
        help=f"Path to a vercel/ai clone that has the commit (default: {DEFAULT_UPSTREAM})",
    )
    source = parser.add_mutually_exclusive_group()
    source.add_argument("--pr", type=int, help="Pull request number: read its diff and its Not ported section")
    source.add_argument("--base", help="Git ref: read [UpstreamTest] links added since it (git diff REF...HEAD)")
    args = parser.parse_args()
    if args.self_test:
        self_test()
        return
    if not args.sha:
        parser.error("the sha argument is required")

    repo = args.upstream_repo.resolve()
    if not (repo / ".git").exists():
        raise SystemExit(f"No git checkout at {repo}. Pass --upstream-repo.")

    ack = ""
    if args.pr:
        links = tree_links() + diff_links(run(["gh", "pr", "diff", str(args.pr), "--repo", REPO]))
        body = run(["gh", "pr", "view", str(args.pr), "--repo", REPO, "--json", "body", "-q", ".body"])
        ack = not_ported_entries(body)
    elif args.base:
        links = tree_links() + diff_links(run(["git", "-C", str(BUILD.parent), "diff", f"{args.base}...HEAD", "--", "tests"]))
    else:
        links = tree_links()

    catalog = load_catalog()
    rows = []
    skipped = []
    found = commit_tests(repo, args.sha)
    ids = [str(test["id"]) for test in found if scope_of(str(test["file"])) == "in-scope"]
    for test in found:
        scope = scope_of(str(test["file"]))
        if scope != "in-scope":
            skipped.append((test, scope))
            continue
        link, ambiguous = find_link(str(test["id"]), links, ids)
        renamed = None
        if not link and not ambiguous and not (ack and acknowledged(test, ack)):
            match = find_renamed(test, catalog, links)
            if match:
                renamed, link = match
        if link:
            status = "COVERED" if link["coverage"] == "Covered" else "PARTIAL"
        elif ack and acknowledged(test, ack):
            status = "ACKNOWLEDGED"
        else:
            status = "AMBIGUOUS" if ambiguous else "MISSING"
        rows.append((status, test, renamed))

    print(f"Upstream commit {args.sha}: {len(rows)} in-scope tests added or changed, {len(skipped)} out of scope.\n")
    for status, test, renamed in rows:
        label = f"{status} (renamed)" if renamed else status
        print(f"{label:<17} {test['how']:<8} {test['id']}" + (f"\n{'':<26}now {renamed}" if renamed else ""))
    if skipped:
        print("\nOut of scope:")
        for test, scope in skipped:
            print(f"  ({scope}) {test['id']}")
    names = ("COVERED", "PARTIAL", "ACKNOWLEDGED", "AMBIGUOUS", "MISSING")
    counts = {name: sum(1 for status, _, _ in rows if status == name) for name in names}
    print("\n" + ", ".join(f"{count} {name}" for name, count in counts.items()))
    sys.exit(1 if counts["MISSING"] or counts["AMBIGUOUS"] else 0)


if __name__ == "__main__":
    main()
