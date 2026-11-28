// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.OpenAI;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using static Vercel.AI.Tests.ConvertToOpenAIResponsesInput.ConvertUserAndReasoningSupport;

namespace Vercel.AI.Tests.ConvertToOpenAIResponsesInput;

/// <summary>Port of <c>convert-to-openai-responses-input.test.ts</c> &gt; <c>convertToOpenAIResponsesInput &gt; user messages &gt; provider reference support</c>.</summary>
public sealed class ProviderReferenceSupportTests
{
    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > user messages > provider reference support::should resolve provider reference for a different providerOptionsName",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_resolve_provider_reference_for_a_different_providerOptionsName()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                User(
                    FileContentPart.FromProviderReference(
                        "image/png",
                        new Dictionary<string, string> { ["azure"] = "assistant-img-abc123" }
                    )
                ),
            },
            providerOptionsName: "azure"
        );

        AssertInput(
            """[{"role":"user","content":[{"type":"input_image","file_id":"assistant-img-abc123"}]}]""",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > user messages > provider reference support::should resolve provider reference for PDF parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_resolve_provider_reference_for_PDF_parts()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                User(
                    FileContentPart.FromProviderReference(
                        "application/pdf",
                        new Dictionary<string, string> { ["openai"] = "file-pdf-abc123" }
                    )
                ),
            }
        );

        AssertInput(
            """[{"role":"user","content":[{"type":"input_file","file_id":"file-pdf-abc123"}]}]""",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > user messages > provider reference support::should handle multiple provider references in one message",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_multiple_provider_references_in_one_message()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                User(
                    FileContentPart.FromProviderReference(
                        "image/png",
                        new Dictionary<string, string>
                        {
                            ["openai"] = "file-img-abc123",
                            ["anthropic"] = "img-xyz",
                        }
                    ),
                    FileContentPart.FromProviderReference(
                        "application/pdf",
                        new Dictionary<string, string>
                        {
                            ["openai"] = "file-pdf-xyz789",
                            ["google"] = "doc-123",
                        }
                    )
                ),
            }
        );

        AssertInput(
            """
            [{"role":"user","content":[
              {"type":"input_image","file_id":"file-img-abc123"},
              {"type":"input_file","file_id":"file-pdf-xyz789"}
            ]}]
            """,
            result
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > user messages > provider reference support::should throw when provider is not in the reference",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_throw_when_provider_is_not_in_the_reference()
    {
        var error = Assert.Throws<NoSuchProviderReferenceError>(() =>
            ConvertPrompt(
                new ModelMessage[]
                {
                    User(
                        FileContentPart.FromProviderReference(
                            "image/png",
                            new Dictionary<string, string> { ["anthropic"] = "file-xyz" }
                        )
                    ),
                }
            )
        );

        Assert.Contains(
            "No provider reference found for provider 'openai'. Available providers: anthropic",
            error.Message
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > user messages > provider reference support::should treat plain strings as base64 data",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_treat_plain_strings_as_base64_data()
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
}
