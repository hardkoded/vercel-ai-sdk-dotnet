// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.OpenAI;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.ConvertToOpenAIResponsesInput.ConvertUserAndReasoningSupport;

namespace Vercel.AI.Tests.ConvertToOpenAIResponsesInput;

/// <summary>Port of <c>convert-to-openai-responses-input.test.ts</c> &gt; <c>convertToOpenAIResponsesInput &gt; user messages &gt; deprecated fileIdPrefixes support</c>.</summary>
public sealed class DeprecatedFileIdPrefixesSupportTests
{
    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > user messages > deprecated fileIdPrefixes support::should convert image parts with custom prefix",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_image_parts_with_custom_prefix()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                User(FileContentPart.FromBase64("image/png", "assistant-img-abc123")),
            },
            fileIdPrefixes: new[] { "assistant-" }
        );

        AssertInput(
            """[{"role":"user","content":[{"type":"input_image","file_id":"assistant-img-abc123"}]}]""",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > user messages > deprecated fileIdPrefixes support::should convert PDF parts with custom prefix",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_PDF_parts_with_custom_prefix()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                User(FileContentPart.FromBase64("application/pdf", "assistant-pdf-abc123")),
            },
            fileIdPrefixes: new[] { "assistant-" }
        );

        AssertInput(
            """[{"role":"user","content":[{"type":"input_file","file_id":"assistant-pdf-abc123"}]}]""",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > user messages > deprecated fileIdPrefixes support::should support multiple file ID prefixes",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_support_multiple_file_ID_prefixes()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                User(
                    FileContentPart.FromBase64("image/png", "assistant-img-abc123"),
                    FileContentPart.FromBase64("application/pdf", "file-pdf-xyz789")
                ),
            },
            fileIdPrefixes: new[] { "assistant-", "file-" }
        );

        AssertInput(
            """
            [{"role":"user","content":[
              {"type":"input_image","file_id":"assistant-img-abc123"},
              {"type":"input_file","file_id":"file-pdf-xyz789"}
            ]}]
            """,
            result
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > user messages > deprecated fileIdPrefixes support::should treat all file data as base64 when fileIdPrefixes is undefined",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_treat_all_file_data_as_base64_when_fileIdPrefixes_is_undefined()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                User(
                    FileContentPart.FromBase64("image/png", "file-12345"),
                    FileContentPart.FromBase64("application/pdf", "assistant-abc123", "test.pdf")
                ),
            }
        );

        AssertInput(
            """
            [{"role":"user","content":[
              {"type":"input_image","image_url":"data:image/png;base64,file-12345"},
              {"type":"input_file","filename":"test.pdf","file_data":"data:application/pdf;base64,assistant-abc123"}
            ]}]
            """,
            result
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > user messages > deprecated fileIdPrefixes support::should handle empty fileIdPrefixes array",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_empty_fileIdPrefixes_array()
    {
        var result = ConvertPrompt(
            new ModelMessage[] { User(FileContentPart.FromBase64("image/png", "file-12345")) },
            fileIdPrefixes: Array.Empty<string>()
        );

        AssertInput(
            """[{"role":"user","content":[{"type":"input_image","image_url":"data:image/png;base64,file-12345"}]}]""",
            result
        );
    }
}
