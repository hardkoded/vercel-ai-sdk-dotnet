// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.Xai.ConvertToXaiResponsesInput.ConvertToXaiResponsesInputSupport;

namespace Vercel.AI.Tests.Upstream.Xai.ConvertToXaiResponsesInput;

/// <summary>Port of <c>convert-to-xai-responses-input.test.ts</c> &gt; <c>convertToXaiResponsesInput &gt; tool messages</c>.</summary>
public sealed class ToolMessagesTests
{
    private const string Prefix = TestFile + " > tool messages::";

    [Fact]
    [UpstreamTest(
        Prefix + "should convert tool-result to function_call_output with json",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_tool_result_to_function_call_output_with_json()
    {
        var input = Convert(
            new ToolModelMessage("call_123", "weather", "{\"temp\":72}", isError: false)
        );

        JsonAssert.Equal(
            input,
            """[{"call_id":"call_123","output":"{\"temp\":72}","type":"function_call_output"}]"""
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "should handle text output", Coverage = UpstreamCoverage.Covered)]
    public void Should_handle_text_output()
    {
        var input = Convert(
            new ToolModelMessage("call_123", "weather", "sunny, 72 degrees", isError: false)
        );

        JsonAssert.Equal(
            input,
            """[{"call_id":"call_123","output":"sunny, 72 degrees","type":"function_call_output"}]"""
        );

        // Approval responses are skipped without a warning.
        var warnings = new List<CallWarning>();
        var approvalOnly = Convert(
            warnings,
            new ToolModelMessage([new ToolApprovalResponseModelMessage("approval-1", true)])
        );
        Assert.Empty(approvalOnly);
        Assert.Empty(warnings);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should preserve image URLs in content output",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_preserve_image_URLs_in_content_output()
    {
        var input = Convert(
            new ToolModelMessage(
                "call_123",
                "inspectImage",
                new UserContentPart[]
                {
                    new TextContentPart("The requested image is attached."),
                    new FileContentPart("image/png", "https://example.com/image.png", null, null),
                }
            )
        );

        JsonAssert.Equal(
            input,
            """[{"call_id":"call_123","output":[{"text":"The requested image is attached.","type":"input_text"},{"image_url":"https://example.com/image.png","type":"input_image"}],"type":"function_call_output"}]"""
        );
    }
}
