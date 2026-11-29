// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.ConvertToOpenAIChatMessages.ConvertToOpenAIChatMessagesSupport;

namespace Vercel.AI.Tests.ConvertToOpenAIChatMessages;

/// <summary>Port of <c>convert-to-openai-chat-messages.test.ts</c> &gt; <c>user messages &gt; file parts &gt; top-level-only media type resolution</c>.</summary>
public sealed class UserMessagesFilePartsTopLevelOnlyMediaTypeResolutionTests
{
    private const string Prefix =
        "packages/openai/src/chat/convert-to-openai-chat-messages.test.ts::";

    [Fact]
    [UpstreamTest(
        Prefix
            + "user messages > file parts > top-level-only media type resolution::detects image subtype from inline bytes for top-level \"image\"",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Detects_image_subtype_from_inline_bytes_for_top_level_image()
    {
        var result = Convert(User(Data("image", PngBase64)));

        OpenAITestSupport.Equal(
            result.Messages,
            "[{\"role\":\"user\",\"content\":[{\"type\":\"image_url\",\"image_url\":{\"url\":\"data:image/png;base64,iVBORw0KGgo=\"}}]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "user messages > file parts > top-level-only media type resolution::normalizes image/* wildcard via detection",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Normalizes_image_wildcard_via_detection()
    {
        var result = Convert(User(Data("image/*", PngBase64)));

        OpenAITestSupport.Equal(
            result.Messages,
            "[{\"role\":\"user\",\"content\":[{\"type\":\"image_url\",\"image_url\":{\"url\":\"data:image/png;base64,iVBORw0KGgo=\"}}]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "user messages > file parts > top-level-only media type resolution::passes through URL source for top-level-only image (provider accepts raw URL)",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Passes_through_URL_source_for_top_level_only_image()
    {
        var result = Convert(
            User(new FileContentPart("image", "https://example.com/x.png", null, null))
        );

        OpenAITestSupport.Equal(
            result.Messages,
            "[{\"role\":\"user\",\"content\":[{\"type\":\"image_url\",\"image_url\":{\"url\":\"https://example.com/x.png\"}}]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "user messages > file parts > top-level-only media type resolution::throws for top-level-only application (PDF requires full resolution) with URL source",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Throws_for_top_level_only_application_with_URL_source()
    {
        var error = Assert.ThrowsAny<Exception>(() =>
            Convert(
                User(new FileContentPart("application", "https://example.com/x.pdf", null, null))
            )
        );

        Assert.Matches("media type \"application\".*not passed as inline bytes", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "user messages > file parts > top-level-only media type resolution::preserves full image/png pass-through",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Preserves_full_image_png_pass_through()
    {
        var result = Convert(User(Data("image/png", PngBase64)));

        OpenAITestSupport.Equal(
            result.Messages,
            "[{\"role\":\"user\",\"content\":[{\"type\":\"image_url\",\"image_url\":{\"url\":\"data:image/png;base64,iVBORw0KGgo=\"}}]}]"
        );
    }

    private const string PngBase64 = "iVBORw0KGgo=";
}
