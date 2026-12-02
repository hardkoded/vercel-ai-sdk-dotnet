// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.GmiCloud;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.GmiCloudTestSupport;

namespace Vercel.AI.Tests.GmiCloudErrorTests;

/// <summary>Port of <c>gmicloud-error.test.ts</c> &gt; <c>gmicloudErrorStructure</c>.</summary>
public sealed class GmicloudErrorStructureTests
{
    [Fact]
    [UpstreamTest(
        "packages/gmicloud/src/gmicloud-error.test.ts::gmicloudErrorStructure::unwraps the engine diagnostic from error.details (max_tokens)",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Max_tokens_details_are_unwrapped()
    {
        Assert.Equal(
            "The request is invalid: Invalid max_tokens value, the valid range of max_tokens is [1, 393216]. Please check the request body, required fields, and request format.",
            OpenAICompatibleTransforms.GmiCloudError(MaxTokensBody)
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/gmicloud/src/gmicloud-error.test.ts::gmicloudErrorStructure::unwraps the engine diagnostic from error.details (thinking tool_choice)",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Thinking_tool_choice_details_are_unwrapped()
    {
        Assert.Equal(
            "The request is invalid: Thinking mode does not support this tool_choice. Please check the request body, required fields, and request format.",
            OpenAICompatibleTransforms.GmiCloudError(ThinkingBody)
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/gmicloud/src/gmicloud-error.test.ts::gmicloudErrorStructure::unwraps the engine diagnostic from error.details (image input)",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Image_input_details_are_unwrapped()
    {
        Assert.Equal(
            "The request is invalid: Failed to deserialize the JSON body into the target type: messages[0]: unknown variant `image_url`, expected `text` at line 1 column 265. Please check the request body, required fields, and request format.",
            OpenAICompatibleTransforms.GmiCloudError(ImageBody)
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/gmicloud/src/gmicloud-error.test.ts::gmicloudErrorStructure::falls back to the outer message when details is absent",
        Coverage = UpstreamCoverage.Covered
    )]
    public void A_missing_details_field_uses_the_outer_message()
    {
        Assert.Equal(
            "Backend request failed with status 400",
            OpenAICompatibleTransforms.GmiCloudError(
                "{\"error\":{\"message\":\"Backend request failed with status 400\"}}"
            )
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/gmicloud/src/gmicloud-error.test.ts::gmicloudErrorStructure::falls back to the outer message when details is not JSON",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Non_json_details_use_the_outer_message()
    {
        Assert.Equal(
            "banner",
            OpenAICompatibleTransforms.GmiCloudError(
                "{\"error\":{\"message\":\"banner\",\"details\":\"<html>nginx</html>\"}}"
            )
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/gmicloud/src/gmicloud-error.test.ts::gmicloudErrorStructure::falls back to the outer message when details has no inner message",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Details_without_an_inner_message_use_the_outer_message()
    {
        Assert.Equal(
            "banner",
            OpenAICompatibleTransforms.GmiCloudError(
                "{\"error\":{\"message\":\"banner\",\"details\":\"{\\\"error\\\":{\\\"code\\\":\\\"500\\\"}}\"}}"
            )
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/gmicloud/src/gmicloud-error.test.ts::gmicloudErrorStructure::rejects GMI’s plain-text 404 body, deferring to status text",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Plain_text_is_not_a_gmi_error_document()
    {
        Assert.Null(
            OpenAICompatibleTransforms.GmiCloudError(
                "No matching target server found for model foo"
            )
        );
    }
}
