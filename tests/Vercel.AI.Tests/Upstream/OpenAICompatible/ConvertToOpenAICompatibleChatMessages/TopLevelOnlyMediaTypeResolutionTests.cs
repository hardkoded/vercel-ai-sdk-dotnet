// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.OpenAICompatible.ConvertToOpenAICompatibleChatMessages.ConvertMessagesSupport;

namespace Vercel.AI.Tests.Upstream.OpenAICompatible.ConvertToOpenAICompatibleChatMessages;

/// <summary>Port of <c>convert-to-openai-compatible-chat-messages.test.ts</c> &gt; <c>top-level-only media type resolution</c>.</summary>
public sealed class TopLevelOnlyMediaTypeResolutionTests
{
    private const string Suite = Prefix + "top-level-only media type resolution::";

    private const string PngBase64 = "iVBORw0KGgo=";

    private static readonly byte[] s_png = System.Convert.FromBase64String(PngBase64);

    [Fact]
    [UpstreamTest(
        Suite + "passes full image/png through unchanged for inline data",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Passes_full_image_png_through_unchanged_for_inline_data()
    {
        var result = Convert(new ModelMessage[] { User(DataFile("image/png", s_png)) });

        Equal(
            result[0]!["content"]![0],
            """{"type":"image_url","image_url":{"url":"data:image/png;base64,iVBORw0KGgo="}}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "detects image subtype from inline bytes for top-level \"image\"",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Detects_image_subtype_from_inline_bytes_for_top_level_image()
    {
        var result = Convert(new ModelMessage[] { User(DataFile("image", s_png)) });

        Equal(
            result[0]!["content"]![0],
            """{"type":"image_url","image_url":{"url":"data:image/png;base64,iVBORw0KGgo="}}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "passes through URL source for top-level-only image (provider accepts raw URL)",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Passes_through_URL_source_for_top_level_only_image_provider_accepts_raw_URL()
    {
        var result = Convert(
            new ModelMessage[] { User(UrlFile("image", "https://example.com/x.png")) }
        );

        Equal(
            result[0]!["content"]![0],
            """{"type":"image_url","image_url":{"url":"https://example.com/x.png"}}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "normalizes image/* wildcard via detection",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Normalizes_image_wildcard_via_detection()
    {
        var result = Convert(new ModelMessage[] { User(DataFile("image/*", s_png)) });

        Equal(
            result[0]!["content"]![0],
            """{"type":"image_url","image_url":{"url":"data:image/png;base64,iVBORw0KGgo="}}"""
        );
    }
}
