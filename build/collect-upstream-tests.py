#!/usr/bin/env python3
"""Collect vitest unit tests from a vercel/ai checkout.

Writes tests/parity/upstream-unit-tests.jsonl and tests/parity/manifest.json.
The catalog is the parity snapshot for the commit recorded in COMPATIBILITY.md.
Integration and end-to-end files are listed in the manifest and omitted from
the catalog. Packages that COMPATIBILITY.md does not port stay in the catalog
with scope "out-of-scope" so the inventory is complete.
"""

from __future__ import annotations

import argparse
import json
import re
import sys
from pathlib import Path

NOT_PORTED = {
    "react",
    "vue",
    "svelte",
    "angular",
    "rsc",
    "valibot",
    "langchain",
    "llamaindex",
    "devtools",
    "codemod",
    "test-server",
    "tui",
    "policy-opa",
    "code-mode",
}

HOOKS = {"beforeEach", "afterEach", "beforeAll", "afterAll"}

# JavaScript package name -> .NET project. None means the package is not ported.
DOTNET_PROJECTS = {
    "ai": "Vercel.AI",
    "provider": "Vercel.AI.Provider",
    "provider-utils": "Vercel.AI.ProviderUtils",
    "gateway": "Vercel.AI.Gateway",
    "openai-compatible": "Vercel.AI.OpenAICompatible",
    "openai": "Vercel.AI.OpenAI",
    "anthropic": "Vercel.AI.Anthropic",
    "anthropic-aws": "Vercel.AI.Anthropic",
    "google": "Vercel.AI.Google",
    "google-vertex": "Vercel.AI.Google",
    "amazon-bedrock": "Vercel.AI.AmazonBedrock",
    "azure": "Vercel.AI.Azure",
    "cohere": "Vercel.AI.Cohere",
    "mistral": "Vercel.AI.Mistral",
    "alibaba": "Vercel.AI.Alibaba",
    "assemblyai": "Vercel.AI.AssemblyAI",
    "baseten": "Vercel.AI.Baseten",
    "black-forest-labs": "Vercel.AI.BlackForestLabs",
    "bytedance": "Vercel.AI.ByteDance",
    "cartesia": "Vercel.AI.Cartesia",
    "cerebras": "Vercel.AI.Cerebras",
    "deepgram": "Vercel.AI.Deepgram",
    "deepinfra": "Vercel.AI.DeepInfra",
    "deepseek": "Vercel.AI.DeepSeek",
    "elevenlabs": "Vercel.AI.ElevenLabs",
    "fal": "Vercel.AI.Fal",
    "fireworks": "Vercel.AI.Fireworks",
    "fish-audio": "Vercel.AI.FishAudio",
    "gladia": "Vercel.AI.Gladia",
    "gmicloud": "Vercel.AI.GmiCloud",
    "groq": "Vercel.AI.Groq",
    "heygen": "Vercel.AI",
    "liquid": "Vercel.AI",
    "subquadratic": "Vercel.AI",
    "huggingface": "Vercel.AI.HuggingFace",
    "hume": "Vercel.AI.Hume",
    "inworld": "Vercel.AI.Inworld",
    "meta": "Vercel.AI",
    "klingai": "Vercel.AI.KlingAI",
    "luma": "Vercel.AI.Luma",
    "minimax": "Vercel.AI.MiniMax",
    "moonshotai": "Vercel.AI.Moonshot",
    "open-responses": "Vercel.AI.OpenResponses",
    "otel": "Vercel.AI.OpenTelemetry",
    "perplexity": "Vercel.AI.Perplexity",
    "prodia": "Vercel.AI.Prodia",
    "quiverai": "Vercel.AI.QuiverAI",
    "replicate": "Vercel.AI.Replicate",
    "revai": "Vercel.AI.RevAI",
    "scaledown": "Vercel.AI.ScaleDown",
    "tencent": "Vercel.AI.Tencent",
    "togetherai": "Vercel.AI.TogetherAI",
    "topaz": "Vercel.AI",
    "typesafe-ai": "Vercel.AI.TypeSafeAi",
    "voyage": "Vercel.AI.Voyage",
    "xai": "Vercel.AI.Xai",
    "zai": "Vercel.AI.Zai",
    "mcp": "Vercel.AI.Mcp",
    "tool-web-fetch": "Vercel.AI",
    "parallel": "Vercel.AI",
}


def not_ported(package: str) -> bool:
    if package in NOT_PORTED:
        return True
    return package.startswith(("harness", "workflow", "sandbox-"))


def is_ident_char(ch: str) -> bool:
    return ch.isalnum() or ch in "_$"


# A slash after one of these tokens starts a regex literal, not division.
REGEX_PREV_CHARS = set("([{:;,=!?&|~^%<>+-*}")
REGEX_PREV_WORDS = {
    "return",
    "throw",
    "case",
    "typeof",
    "void",
    "delete",
    "await",
    "yield",
    "else",
    "do",
    "in",
    "of",
    "instanceof",
}


class Scanner:
    def __init__(self, text: str) -> None:
        self.s = text
        self.n = len(text)
        self.i = 0
        self.line = 1

    def eof(self) -> bool:
        return self.i >= self.n

    def ch(self, k: int = 0) -> str:
        j = self.i + k
        return self.s[j] if 0 <= j < self.n else ""

    def adv(self, count: int = 1) -> None:
        for _ in range(count):
            if self.eof():
                return
            if self.s[self.i] == "\n":
                self.line += 1
            self.i += 1

    def skip_ws_comments(self) -> None:
        while not self.eof():
            c = self.ch()
            if c in " \t\r\n":
                self.adv()
                continue
            if c == "/" and self.ch(1) == "/":
                while not self.eof() and self.ch() != "\n":
                    self.adv()
                continue
            if c == "/" and self.ch(1) == "*":
                self.adv(2)
                while not self.eof() and not (self.ch() == "*" and self.ch(1) == "/"):
                    self.adv()
                if not self.eof():
                    self.adv(2)
                continue
            return

    def skip_string(self, quote: str) -> None:
        self.adv()
        if quote == "`":
            self._skip_template_body()
            return
        while not self.eof():
            c = self.ch()
            if c == "\\":
                self.adv(2)
                continue
            if c == quote:
                self.adv()
                return
            self.adv()

    def _skip_template_body(self) -> None:
        while not self.eof():
            c = self.ch()
            if c == "\\":
                self.adv(2)
                continue
            if c == "`":
                self.adv()
                return
            if c == "$" and self.ch(1) == "{":
                self.adv(2)
                self._skip_balanced_brace()
                continue
            self.adv()

    def _skip_balanced_brace(self) -> None:
        depth = 1
        while not self.eof() and depth:
            c = self.ch()
            if c in " \t\r\n":
                self.adv()
                continue
            if c == "/":
                self.consume_slash()
                continue
            if c in "\"'`":
                self.skip_string(c)
                continue
            if c == "{":
                depth += 1
                self.adv()
                continue
            if c == "}":
                depth -= 1
                self.adv()
                continue
            self.adv()

    def read_ident(self) -> str:
        start = self.i
        if not self.eof() and (self.ch().isalpha() or self.ch() in "_$"):
            self.adv()
            while not self.eof() and is_ident_char(self.ch()):
                self.adv()
        return self.s[start:self.i]

    def read_string(self) -> str | None:
        quote = self.ch()
        if quote not in "\"'`":
            return None
        self.adv()
        if quote == "`":
            return self._read_template_body()
        chars: list[str] = []
        while not self.eof():
            c = self.ch()
            if c == "\\":
                self.adv()
                if self.eof():
                    break
                esc = self.ch()
                chars.append(
                    {
                        "n": "\n",
                        "t": "\t",
                        "r": "\r",
                        "\\": "\\",
                        "'": "'",
                        '"': '"',
                        "`": "`",
                    }.get(esc, esc)
                )
                self.adv()
                continue
            if c == quote:
                self.adv()
                return "".join(chars)
            chars.append(c)
            self.adv()
        return "".join(chars)

    def _read_template_body(self) -> str:
        chars: list[str] = []
        while not self.eof():
            c = self.ch()
            if c == "\\":
                self.adv()
                if self.eof():
                    break
                chars.append(self.ch())
                self.adv()
                continue
            if c == "`":
                self.adv()
                return "".join(chars)
            if c == "$" and self.ch(1) == "{":
                chars.append("${")
                self.adv(2)
                start = self.i
                self._skip_balanced_brace()
                chars.append(self.s[start:self.i])
                continue
            chars.append(c)
            self.adv()
        return "".join(chars)

    def previous_token(self) -> str:
        j = self.i - 1
        while j >= 0 and self.s[j] in " \t\r\n":
            j -= 1
        if j >= 1 and self.s[j] == "/" and self.s[j - 1] == "*":
            j -= 2
            while j >= 1 and not (self.s[j] == "/" and self.s[j - 1] == "*"):
                j -= 1
            j -= 2
            while j >= 0 and self.s[j] in " \t\r\n":
                j -= 1
        if j < 0:
            return ""
        ch = self.s[j]
        if is_ident_char(ch):
            end = j
            while j >= 0 and is_ident_char(self.s[j]):
                j -= 1
            return self.s[j + 1 : end + 1]
        return ch

    def is_regex_start(self) -> bool:
        prev = self.previous_token()
        return prev == "" or prev in REGEX_PREV_CHARS or prev in REGEX_PREV_WORDS

    def skip_regex(self) -> None:
        """Consume a /.../flags literal. Current character is the opening slash."""
        self.adv()
        in_class = False
        while not self.eof():
            c = self.ch()
            if c == "\\":
                self.adv(2)
                continue
            if c == "\n":
                return
            if c == "[":
                in_class = True
            elif c == "]" and in_class:
                in_class = False
            elif c == "/" and not in_class:
                self.adv()
                while self.ch().isalnum() or self.ch() == "_":
                    self.adv()
                return
            self.adv()

    def consume_slash(self) -> None:
        """Consume a comment, regex literal, or division operator."""
        if self.ch(1) in "/*":
            self.skip_ws_comments()
            return
        if self.is_regex_start():
            self.skip_regex()
            return
        self.adv()

    def skip_type_args(self) -> None:
        """Skip `<...>` type arguments. The `>` of `=>` does not close them."""
        depth = 0
        while not self.eof():
            c = self.ch()
            if c in "\"'`":
                self.skip_string(c)
                continue
            if c == "=" and self.ch(1) == ">":
                self.adv(2)
                continue
            if c == "<":
                depth += 1
            elif c == ">":
                depth -= 1
                if depth == 0:
                    self.adv()
                    return
            self.adv()

    def skip_balanced_paren(self) -> None:
        if self.ch() != "(":
            return
        depth = 0
        while not self.eof():
            c = self.ch()
            if c in " \t\r\n":
                self.adv()
                continue
            if c == "/":
                self.consume_slash()
                continue
            if c in "\"'`":
                self.skip_string(c)
                continue
            if c == "(":
                depth += 1
                self.adv()
                continue
            if c == ")":
                depth -= 1
                self.adv()
                if depth == 0:
                    return
                continue
            self.adv()


def _collapse(title: str) -> str:
    return " ".join(title.split())


def parse_call(ts: Scanner, brace: list[int]) -> tuple[str | None, int, bool]:
    """Parse it/test/describe arguments. Current character is '('.

    When the callback body starts, brace[0] is incremented and the scanner is
    left just after that '{'. The returned flag is true only in that case.
    """
    paren = 0
    seen_arrow = False
    title: str | None = None
    title_line = ts.line
    while not ts.eof():
        c = ts.ch()
        if c in " \t\r\n":
            ts.adv()
            continue
        if c == "/":
            ts.consume_slash()
            continue
        if c in "\"'`":
            if paren == 1 and title is None:
                title_line = ts.line
                title = ts.read_string()
            else:
                ts.skip_string(c)
            continue
        if c == "(":
            paren += 1
            ts.adv()
            continue
        if c == ")":
            paren -= 1
            ts.adv()
            if paren == 0:
                return title, title_line, False
            continue
        if c == "{":
            if paren == 1 and seen_arrow:
                brace[0] += 1
                ts.adv()
                return title, title_line, True
            ts._skip_balanced_brace_from_open()
            continue
        if c == "=" and ts.ch(1) == ">":
            seen_arrow = True
            ts.adv(2)
            continue
        if c.isalpha() or c in "_$":
            word = ts.read_ident()
            if word == "function":
                seen_arrow = True
            continue
        ts.adv()
    return title, title_line, False


def _skip_balanced_brace_from_open(self: Scanner) -> None:
    if self.ch() != "{":
        return
    self.adv()
    self._skip_balanced_brace()


Scanner._skip_balanced_brace_from_open = _skip_balanced_brace_from_open  # type: ignore[attr-defined]


def parse_invocation(ts: Scanner, brace: list[int]) -> tuple[list[str], str | None, int, bool] | None:
    """Parse modifiers and the call. Current position is just after the ident."""
    modifiers: list[str] = []
    while True:
        ts.skip_ws_comments()
        if ts.ch() == ".":
            ts.adv()
            ts.skip_ws_comments()
            mod = ts.read_ident()
            if not mod:
                return None
            modifiers.append(mod)
            ts.skip_ws_comments()
            if ts.ch() == "<":
                # Generic type arguments, as in `it.each<Case>([...])`.
                ts.skip_type_args()
                ts.skip_ws_comments()
            if ts.ch() == "(":
                if HOOKS.intersection(modifiers):
                    ts.skip_balanced_paren()
                    return None
                ts.skip_balanced_paren()
                continue
            if ts.ch() == "`" and mod == "each":
                ts.skip_string("`")
                continue
            continue
        if ts.ch() == "(":
            if HOOKS.intersection(modifiers):
                ts.skip_balanced_paren()
                return None
            title, title_line, entered = parse_call(ts, brace)
            return modifiers, title, title_line, entered
        return None


def extract_tests(text: str) -> list[dict[str, object]]:
    ts = Scanner(text)
    brace = [0]
    describes: list[tuple[str, int]] = []
    found: list[dict[str, object]] = []
    while not ts.eof():
        c = ts.ch()
        if c in " \t\r\n":
            ts.adv()
            continue
        if c == "/":
            ts.consume_slash()
            continue
        if c in "\"'`":
            ts.skip_string(c)
            continue
        if c == "{":
            brace[0] += 1
            ts.adv()
            continue
        if c == "}":
            brace[0] -= 1
            while describes and brace[0] < describes[-1][1]:
                describes.pop()
            ts.adv()
            continue
        prev = ts.s[ts.i - 1] if ts.i else ""
        if (c.isalpha() or c in "_$") and not is_ident_char(prev):
            line = ts.line
            word = ts.read_ident()
            # `pattern.test(` is RegExp.test, not a vitest call.
            if prev != "." and word in {"it", "test", "describe"}:
                parsed = parse_invocation(ts, brace)
                if parsed is None:
                    continue
                modifiers, title, title_line, entered = parsed
                label = _collapse(title) if title else "<dynamic>"
                if word == "describe":
                    if entered:
                        describes.append((label, brace[0]))
                    continue
                suite = [name for name, _depth in describes]
                found.append(
                    {
                        "line": title_line or line,
                        "title": label,
                        "suite": suite,
                        "modifiers": modifiers,
                        "kind": word,
                    }
                )
            continue
        ts.adv()
    return found


def feature_for(package: str, relative_file: str) -> str:
    """Feature is the package plus the directory of the test file.

    The src/ segment is omitted so packages/ai/src/generate-text/stop-condition.test.ts
    is ai/generate-text. Files that live beside src, such as packages/ai/internal,
    stay under ai/internal.
    """
    prefix = f"packages/{package}/"
    tail = relative_file[len(prefix) :] if relative_file.startswith(prefix) else relative_file
    if tail.startswith("src/"):
        tail = tail[4:]
    parent = str(Path(tail).parent)
    if parent == ".":
        return package
    return f"{package}/{parent}"


# Features whose subject has no .NET counterpart. The port has no Zod schema model,
# so zod3-to-json-schema has nothing to convert. Decided not to add one (issue #1982).
FEATURES_WITHOUT_DOTNET_COUNTERPART = {
    "provider-utils/to-json-schema/zod3-to-json-schema": "no-zod-model",
}

# Upstream cases that build a value the typed API cannot hold. The compiler rejects it,
# so there is nothing to assert at run time. Keyed by catalog id; see issue #504.
# The decide cases stay in scope as Partial: their linked tests check the values that can be built.
TESTS_REJECTED_BY_TYPES = {
    # Passes responseFormat { type: "xml" }, which the typed ResponseFormat cannot hold (#2290).
    "packages/amazon-bedrock/src/amazon-bedrock-chat-language-model.test.ts::doGenerate::should handle unsupported response format types",
    # provider-utils cases that test JavaScript runtime behavior or build values .NET cannot hold
    # (cross-realm objects, ArrayBuffer and stream inputs, DOMException, cyclic causes, Node
    # heap regressions, and functions the port lacks). Decided in issue #2187.
    "packages/provider-utils/src/connect-to-websocket.test.ts::connectToWebSocket::should request ArrayBuffer frames only when onMessageBinary is set",
    "packages/provider-utils/src/convert-async-iterator-to-readable-stream.test.ts::convertAsyncIteratorToReadableStream::calls iterator.return() on cancel and triggers finally",
    "packages/provider-utils/src/convert-async-iterator-to-readable-stream.test.ts::convertAsyncIteratorToReadableStream::does not enqueue further values after cancel",
    "packages/provider-utils/src/convert-async-iterator-to-readable-stream.test.ts::convertAsyncIteratorToReadableStream::works with iterator without return() method",
    "packages/provider-utils/src/convert-async-iterator-to-readable-stream.test.ts::convertAsyncIteratorToReadableStream::ignores errors from iterator.return()",
    "packages/ai/src/generate-text/generated-file.test.ts::DefaultGeneratedFile::handles cross-realm Uint8Array data",
    "packages/ai/src/generate-text/generated-file.test.ts::DefaultGeneratedFile::handles cross-realm ArrayBuffer data",
    "packages/provider-utils/src/convert-inline-file-data-to-uint8-array.test.ts::convertInlineFileDataToUint8Array::converts cross-realm Uint8Array data",
    "packages/provider-utils/src/convert-inline-file-data-to-uint8-array.test.ts::convertInlineFileDataToUint8Array::converts ArrayBuffer data",
    "packages/provider-utils/src/convert-inline-file-data-to-uint8-array.test.ts::convertInlineFileDataToUint8Array::converts cross-realm ArrayBuffer data",
    "packages/provider-utils/src/convert-inline-file-data-to-uint8-array.test.ts::convertInlineFileDataToUint8Array::rejects stream data with UnsupportedFunctionalityError and cancels the stream",
    "packages/provider-utils/src/create-null-language-model-usage.test.ts::createNullLanguageModelUsage::creates usage with all token counts undefined",
    "packages/provider-utils/src/create-null-language-model-usage.test.ts::createNullLanguageModelUsage::creates a fresh usage object",
    "packages/provider-utils/src/create-text-output-capture.test.ts::createTextOutputCapture::does not keep a large source alive through a retained substring",
    "packages/provider-utils/src/cross-realm-file-data.node.test.ts::cross-realm file data::distinguishes foreign byte views and buffers from provider references",
    "packages/provider-utils/src/cross-realm-file-data.node.test.ts::cross-realm file data::preserves the bounds of a foreign inline byte view",
    "packages/provider-utils/src/detect-media-type.test.ts::detectMediaType::returns undefined for inherited property name %s",
    "packages/provider-utils/src/handle-fetch-error.test.ts::handleFetchError > node.js fetch errors::should stop traversing cyclic error causes",
    "packages/provider-utils/src/is-abort-error.test.ts::isAbortError::returns false when DOMException is not a constructor",
    "packages/provider-utils/src/parse-json.test.ts::safeParseJSON::should preserve rawValue even after schema transformation",
    "packages/provider-utils/src/parse-json.test.ts::safeParseJSON::should handle nested objects and preserve raw values",
    "packages/provider-utils/src/parse-json.test.ts::safeParseJSON::should handle arrays and preserve raw values",
    "packages/provider-utils/src/read-response-with-size-limit.test.ts::readResponseWithSizeLimit::should read a $name correctly",
    "packages/provider-utils/src/read-response-with-size-limit.test.ts::readResponseWithSizeLimit::should concatenate compact chunks instead of oversized backing buffers",
    "packages/provider-utils/src/response-handler.node.test.ts::createJsonResponseHandler with experimental_binaryFields memory regression::decodes ${imageCount} x ${imageMiB} MiB images within a ${maxOldSpaceMiB} MiB heap",
    "packages/provider-utils/src/response-handler.node.test.ts::createJsonResponseHandler with experimental_binaryFields memory regression::reports a Standard Schema validator that rejects a ${imageMiB} MiB image within a ${maxOldSpaceMiB} MiB heap",
    "packages/provider-utils/src/response-handler.node.test.ts::createJsonResponseHandler with experimental_binaryFields memory regression::preserves many empty and short matched strings within a ${maxOldSpaceMiB} MiB heap",
    "packages/provider-utils/src/transcription-stream-envelope.test.ts::serializeTranscriptionStreamPart::should serialize cross-realm Error payloads with their name and message",
    "packages/provider-utils/src/transcription-stream-envelope.test.ts::serializeTranscriptionStreamPart::should return undefined for parts carrying %s (envelope rule 4)",
    "packages/provider-utils/src/uint8-utils.node.test.ts::convertUint8ArrayToBase64 memory regression::encodes the reproduction-size array within a 128 MiB heap",
    "packages/provider-utils/src/uint8-utils.node.test.ts::convertBase64ToUint8Array memory regression::decodes the reproduction-size base64 within a 128 MiB heap",
    "packages/ai/src/prompt/standardize-prompt.test.ts::standardizePrompt::should throw InvalidPromptError when an allowed system message has parts",
}


# Upstream cases about browser-only APIs. `convertFileListToFileUIParts` reads a DOM `FileList`
# with `FileReader`. .NET has no such type and a typed port would need `object`, which the repo
# rules forbid, so it is not ported (issue #2086).
TESTS_BROWSER_ONLY = {
    "packages/ai/src/ui/convert-file-list-to-file-ui-parts.test.ts::convertFileListToFileUIParts::should throw UnsupportedFunctionalityError when FileList is unavailable",
}


# Upstream cases that test `RegExp.lastIndex`, a JavaScript-only mutable match state. A .NET
# `Regex` is immutable and has no `lastIndex`, and `isUrlSupported` cannot observe or restore
# it. The four other stateful-regexp cases stay in scope as Partial (issue #2190).
TESTS_JS_ONLY = {
    "packages/provider-utils/src/is-url-supported.test.ts::isUrlSupported > stateful regular expressions::does not depend on or mutate caller-owned lastIndex",
    "packages/provider-utils/src/is-url-supported.test.ts::isUrlSupported > stateful regular expressions::restores caller-owned state when evaluation throws",
    # A C# `new` cannot reach a provider function: the provider is a class, not a callable.
    "packages/amazon-bedrock/src/amazon-bedrock-provider.test.ts::AmazonBedrockProvider > createAmazonBedrock::should throw error when called with new keyword",
    # TypeScript declaration merging of `globalThis.AI_SDK_*` across installed SDK versions. .NET has no
    # ambient globals and no compiler API to check type declarations against.
    "packages/ai/src/global.test.ts::global declaration compatibility::type-checks alongside patched versions $versions",
}


# Upstream cases that convert a V2 or V3 provider or model to V4. The port is V4 only and has
# no V2/V3 types, so nothing can be converted (COMPATIBILITY.md, issue #1879). The three
# "decision registry" cases stay in scope as Partial: their linked tests check the V4 parts.
TESTS_NOT_PORTED_V4_ONLY = {
    "packages/ai/src/registry/custom-provider.test.ts::languageModel::should convert v2 and v3 language models to v4 on demand",
    "packages/ai/src/registry/custom-provider.test.ts::languageModel::should convert v2 fallback provider language models to v4",
    "packages/ai/src/registry/custom-provider.test.ts::languageModel::should convert v3 fallback provider language models to v4",
    "packages/ai/src/registry/custom-provider.test.ts::embeddingModel::should convert v2 and v3 embedding models to v4 on demand",
    "packages/ai/src/registry/custom-provider.test.ts::imageModel::should convert v2 and v3 image models to v4 on demand",
    "packages/ai/src/registry/custom-provider.test.ts::transcriptionModel::should convert v2 and v3 transcription models to v4 on demand",
    "packages/ai/src/registry/custom-provider.test.ts::speechModel::should convert v2 and v3 speech models to v4 on demand",
    "packages/ai/src/registry/custom-provider.test.ts::rerankingModel::should convert v3 reranking models to v4 on demand",
    "packages/ai/src/registry/custom-provider.test.ts::videoModel::should convert v3 video models to v4 on demand",
    "packages/ai/src/registry/custom-provider.test.ts::videoModel::should convert v3 fallback provider video models to v4",
    "packages/ai/src/registry/decision-model.test.ts::custom decision models::preserves experimental capabilities when adapting a legacy fallback",
    "packages/ai/src/registry/provider-registry.test.ts::videoModel::should convert v3 video models to v4 on demand",
    "packages/ai/src/registry/provider-registry.test.ts::ProviderV3 compatibility::should adapt ProviderV3 models to ProviderV4 models",
}


# Upstream cases for a deprecated alias of a renamed export. The port is v0, so a rename keeps no
# alias (COMPATIBILITY.md, issues #3004, #3058 and #3113).
TESTS_NOT_PORTED_NO_DEPRECATED_ALIAS = {
    "packages/ai/src/transcribe/stream-transcribe.test.ts::experimental_streamTranscribe::should log a deprecation warning and delegate to streamTranscription",
    "packages/anthropic/src/anthropic-decision.test.ts::preserves the deprecated factory and direct model method",
    "packages/gateway/src/gateway-decision-model.test.ts::GatewayDecisionModel::routes the deprecated factory and model method through the decision protocol",
    "packages/google/src/google-decision.test.ts::preserves the deprecated factory and direct model method",
    "packages/openai/src/openai-decision.test.ts::keeps the deprecated evaluation factory and method backed by Decisions",
    "packages/typesafe-ai/src/typesafe-ai-provider.test.ts::TypeSafe provider::retains the deprecated factory alias",
    "packages/ai/src/generate-text/generate-text.test.ts::generateText > options.onEnd::should support onFinish as a deprecated alias",
    "packages/ai/src/generate-text/generate-text.test.ts::generateText > options.onEnd::should prefer onEnd over onFinish",
    "packages/ai/src/generate-text/stream-text.test.ts::streamText > result.responseMessages::should support onFinish as a deprecated alias",
    "packages/ai/src/generate-text/stream-text.test.ts::streamText > result.responseMessages::should prefer onEnd over onFinish",
    "packages/ai/src/generate-text/generate-text.test.ts::generateText > options.onToolExecutionEnd::should use experimental_onToolCallFinish as a fallback",
    "packages/ai/src/generate-text/generate-text.test.ts::generateText > options.onToolExecutionEnd::should prefer onToolExecutionEnd over experimental_onToolCallFinish",
    "packages/ai/src/generate-text/generate-text.test.ts::generateText > options.onToolExecutionStart::should use experimental_onToolCallStart as a fallback",
    "packages/ai/src/generate-text/generate-text.test.ts::generateText > options.onToolExecutionStart::should prefer onToolExecutionStart over experimental_onToolCallStart",
    "packages/ai/src/generate-text/stream-text.test.ts::streamText > options.onToolExecutionEnd::should use experimental_onToolCallFinish as a fallback",
    "packages/ai/src/generate-text/stream-text.test.ts::streamText > options.onToolExecutionEnd::should prefer onToolExecutionEnd over experimental_onToolCallFinish",
    "packages/ai/src/generate-text/stream-text.test.ts::streamText > options.onToolExecutionStart::should use experimental_onToolCallStart as a fallback",
    "packages/ai/src/generate-text/stream-text.test.ts::streamText > options.onToolExecutionStart::should prefer onToolExecutionStart over experimental_onToolCallStart",
    "packages/ai/src/generate-text/generate-text.test.ts::generateText > options.repairToolCall::should support the deprecated experimental_repairToolCall option",
    "packages/ai/src/generate-text/generate-text.test.ts::generateText > result.request::should accept deprecated experimental_include as an alias for include",
    "packages/ai/src/generate-text/generate-text.test.ts::generateText > result.request::should prefer include over deprecated experimental_include",
    "packages/ai/src/generate-text/stream-text.test.ts::streamText > result.request::should accept deprecated experimental_include as an alias for include",
    "packages/ai/src/generate-text/stream-text.test.ts::streamText > result.request::should prefer include over deprecated experimental_include",
    "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should support deprecated client name for MCP tool metadata",
    "packages/mcp/src/tool/mcp-client.test.ts::MCPClient::should prefer clientName over deprecated name for client info",
    "packages/ai/src/generate-text/stream-text.test.ts::streamText > options.transform > with transformation that aborts stream::options.onStepEnd should be preferred over deprecated onStepFinish",
    "packages/ai/src/generate-text/stream-text.test.ts::streamText > options.transform > with transformation that aborts stream::options.onStepFinish should be called",
    "packages/ai/src/ui-message-stream/to-ui-message-stream.test.ts::toUIMessageStream::resolves the deprecated step callback alias (onStepEnd provided: %s)",
    "packages/ai/src/agent/tool-loop-agent.test.ts::ToolLoopAgent > onStepFinish > generate::should prefer onStepEnd over deprecated onStepFinish",
    "packages/google/src/google-provider.test.ts::google-provider::should support deprecated methods",
    "packages/minimax/src/minimax-provider.test.ts::MiniMaxProvider > unsupported model types::should throw NoSuchModelError for textEmbeddingModel",
    "packages/tool-web-fetch/src/index.test.ts::exports::keeps experimental_createWebFetchTool as a deprecated alias of createWebFetchTool",
    "packages/ai/src/ui-message-stream/handle-ui-message-stream-finish.test.ts::handleUIMessageStreamFinish > stream processing with onFinish callback::should prefer onEnd over deprecated onFinish",
    "packages/ai/src/ui-message-stream/handle-ui-message-stream-finish.test.ts::handleUIMessageStreamFinish > onStepFinish callback::should prefer onStepEnd over deprecated onStepFinish",
    "packages/ai/src/decide/deprecated-aliases.test.ts::keeps the function alias and accepts existing model implementations",
    "packages/ai/src/decide/deprecated-aliases.test.ts::resolves deprecated provider factories through default, custom, and registry access",
    "packages/ai/src/decide/deprecated-aliases.test.ts::prefers new model maps and factories and supports direct deprecated model calls",
    "packages/ai/src/decide/deprecated-aliases.test.ts::dispatches deprecated telemetry callbacks once with decision operation names",
    "packages/ai/src/decide/deprecated-aliases.test.ts::prefers each decision telemetry callback over its deprecated alias",
    "packages/ai/src/registry/decision-model.test.ts::decision registry::preserves deprecated factories when adapting a v3 provider",
    "packages/ai/src/registry/decision-model.test.ts::decision registry::preserves deprecated factory receivers when adapting video models",
    "packages/ai/src/telemetry/create-telemetry-dispatcher.test.ts::createTelemetryDispatcher::fans out step-end events to deprecated onStepFinish integrations",
    "packages/ai/internal/index.test.ts::prepareCallSettings (deprecated alias)::should behave identically to prepareLanguageModelCallOptions",
    "packages/ai/internal/index.test.ts::prepareCallSettings (deprecated alias)::should throw the same errors as prepareLanguageModelCallOptions",
    "packages/ai/src/embed/embed.test.ts::options.onStart::should accept deprecated experimental_telemetry as an alias for telemetry",
    "packages/ai/src/embed/embed-many.test.ts::options.onStart::should accept deprecated experimental_telemetry as an alias for telemetry",
    "packages/ai/src/rerank/rerank.test.ts::rerank > options.onStart::should accept deprecated experimental_telemetry as an alias for telemetry",
    "packages/ai/src/generate-text/generate-text.test.ts::generateText > options.onStart::should accept deprecated experimental_telemetry as an alias for telemetry",
    "packages/ai/src/generate-text/stream-text.test.ts::streamText > options.onStart::should accept deprecated experimental_telemetry as an alias for telemetry",
    "packages/ai/src/generate-object/generate-object.test.ts::generateObject > callbacks > onStart::should accept deprecated experimental_telemetry as an alias for telemetry",
    "packages/ai/src/generate-object/stream-object.test.ts::streamObject > callbacks > onStart::should accept deprecated experimental_telemetry as an alias for telemetry",
    "packages/ai/src/generate-object/generate-object.test.ts::generateObject > output = \"object\" > options.repairText::should support the deprecated experimental_repairText option",
    "packages/ai/src/generate-object/generate-object.test.ts::generateObject > output = \"object\" > options.repairText::should prefer repairText over experimental_repairText",
    "packages/ai/src/generate-object/stream-object.test.ts::streamObject > options.repairText::should support the deprecated experimental_repairText option",
    "packages/ai/src/generate-object/stream-object.test.ts::streamObject > options.repairText::should prefer repairText over experimental_repairText",
    "packages/ai/src/prompt/standardize-prompt.test.ts::standardizePrompt::should fall back to system when instructions is not defined",
    "packages/ai/src/prompt/standardize-prompt.test.ts::standardizePrompt::should prefer instructions over system",
}


# Upstream files that test the V2/V3 -> V4 model adapters (`asImageModelV4` and the like).
# The port is V4 only and has no adapter, so every case in these files is out of scope.
FILES_NOT_PORTED_V4_ONLY = re.compile(r"^packages/ai/src/model/as-[a-z]+-model-v[34]\.test\.ts$")

# Upstream `lazy-schemas.test.ts` files mock `zod/v4` and count schema constructions.
# The port has no Zod and builds no runtime schema DSL (COMPATIBILITY.md, #1982), so every case is out of scope.
FILES_NOT_PORTED_ZOD_ONLY = re.compile(r"^packages/[a-z0-9-]+/src/lazy-schemas\.test\.ts$")


def scope_for(package: str) -> tuple[str, str | None, str | None]:
    if not_ported(package):
        return "out-of-scope", "package-not-ported", None
    project = DOTNET_PROJECTS.get(package)
    if project is None:
        return "out-of-scope", "no-dotnet-project", None
    return "in-scope", None, project


def is_excluded_file(path: Path) -> str | None:
    name = path.name
    if name.endswith(".integration.test.ts") or ".integration.test." in name:
        return "integration"
    if name.endswith(".e2e.test.ts") or ".e2e.test." in name:
        return "e2e"
    if "/e2e/" in path.as_posix():
        return "e2e"
    return None


def collect(checkout: Path) -> tuple[list[dict[str, object]], dict[str, object]]:
    packages = checkout / "packages"
    if not packages.is_dir():
        raise SystemExit(f"No packages directory at {packages}")
    commit = (checkout / ".git")
    sha = _rev_parse(checkout)
    rows: list[dict[str, object]] = []
    excluded: list[dict[str, str]] = []
    seen: dict[str, int] = {}
    files = sorted(
        p
        for p in packages.rglob("*")
        if p.is_file() and (p.name.endswith(".test.ts") or p.name.endswith(".test.tsx"))
    )
    for path in files:
        reason = is_excluded_file(path)
        relative = path.relative_to(checkout).as_posix()
        if reason:
            excluded.append({"file": relative, "reason": reason})
            continue
        package = relative.split("/")[1]
        text = path.read_text(encoding="utf-8", errors="replace")
        runtime = "node" if path.name.endswith(".node.test.ts") else None
        scope, scope_reason, dotnet = scope_for(package)
        for test in extract_tests(text):
            suite = test["suite"]
            assert isinstance(suite, list)
            title = str(test["title"])
            suite_path = " > ".join(str(part) for part in suite)
            base = f"{relative}::{suite_path}::{title}" if suite_path else f"{relative}::{title}"
            seen[base] = seen.get(base, 0) + 1
            test_id = base if seen[base] == 1 else f"{base} #{seen[base]}"
            modifiers = test["modifiers"]
            assert isinstance(modifiers, list)
            feature = feature_for(package, relative)
            row_scope, row_reason, row_dotnet = scope, scope_reason, dotnet
            if feature in FEATURES_WITHOUT_DOTNET_COUNTERPART:
                row_scope = "out-of-scope"
                row_reason = FEATURES_WITHOUT_DOTNET_COUNTERPART[feature]
                row_dotnet = None
            if test_id in TESTS_REJECTED_BY_TYPES:
                row_scope = "out-of-scope"
                row_reason = "rejected-by-types"
                row_dotnet = None
            if test_id in TESTS_BROWSER_ONLY:
                row_scope = "out-of-scope"
                row_reason = "browser-only"
                row_dotnet = None
            if test_id in TESTS_JS_ONLY:
                row_scope = "out-of-scope"
                row_reason = "js-only"
                row_dotnet = None
            if test_id in TESTS_NOT_PORTED_V4_ONLY or FILES_NOT_PORTED_V4_ONLY.match(relative):
                row_scope = "out-of-scope"
                row_reason = "v4-only"
                row_dotnet = None
            if test_id in TESTS_NOT_PORTED_NO_DEPRECATED_ALIAS:
                row_scope = "out-of-scope"
                row_reason = "no-deprecated-alias"
                row_dotnet = None
            if FILES_NOT_PORTED_ZOD_ONLY.match(relative):
                row_scope = "out-of-scope"
                row_reason = "zod-only"
                row_dotnet = None
            row: dict[str, object] = {
                "id": test_id,
                "package": package,
                "feature": feature,
                "file": relative,
                "line": test["line"],
                "title": title,
                "kind": test["kind"],
                "scope": row_scope,
            }
            if suite_path:
                row["suite"] = suite_path
            if modifiers:
                row["modifiers"] = modifiers
            if runtime:
                row["runtime"] = runtime
            if row_reason:
                row["scopeReason"] = row_reason
            if row_dotnet:
                row["dotnetProject"] = row_dotnet
            rows.append(row)
    rows.sort(key=lambda row: (str(row["file"]), int(row["line"]), str(row["id"])))
    manifest: dict[str, object] = {
        "upstreamRepo": "https://github.com/vercel/ai",
        "upstreamCommit": sha,
        "excludedFiles": excluded,
        "dotnetProjects": DOTNET_PROJECTS,
        "notPortedPackages": sorted(NOT_PORTED),
    }
    return rows, manifest


def _rev_parse(checkout: Path) -> str:
    head = checkout / ".git"
    git_dir = head
    if head.is_file():
        line = head.read_text(encoding="utf-8").strip()
        if line.startswith("gitdir:"):
            git_dir = Path(line.split(":", 1)[1].strip())
            if not git_dir.is_absolute():
                git_dir = (checkout / git_dir).resolve()
    head_file = git_dir / "HEAD"
    if not head_file.is_file():
        raise SystemExit(f"Cannot read HEAD for {checkout}")
    value = head_file.read_text(encoding="utf-8").strip()
    if value.startswith("ref:"):
        ref = git_dir / value.split(":", 1)[1].strip()
        return ref.read_text(encoding="utf-8").strip()
    return value


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("checkout", type=Path, help="Path to a vercel/ai checkout")
    parser.add_argument(
        "--out",
        type=Path,
        default=Path(__file__).resolve().parents[1] / "tests" / "parity",
    )
    args = parser.parse_args()
    rows, manifest = collect(args.checkout.resolve())
    args.out.mkdir(parents=True, exist_ok=True)
    catalog = args.out / "upstream-unit-tests.jsonl"
    with catalog.open("w", encoding="utf-8", newline="\n") as handle:
        for row in rows:
            handle.write(json.dumps(row, ensure_ascii=False, separators=(",", ":")))
            handle.write("\n")
    (args.out / "manifest.json").write_text(
        json.dumps(manifest, indent=2, ensure_ascii=False) + "\n",
        encoding="utf-8",
    )
    print(
        f"Wrote {len(rows)} unit tests "
        f"({sum(1 for row in rows if row['scope'] == 'in-scope')} in scope, "
        f"{sum(1 for row in rows if row['scope'] == 'out-of-scope')} out of scope) "
        f"from {manifest['upstreamCommit']}"
    )


if __name__ == "__main__":
    main()
