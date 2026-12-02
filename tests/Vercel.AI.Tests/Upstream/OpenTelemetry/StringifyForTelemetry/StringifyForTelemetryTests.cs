// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;
using Stringify = Vercel.AI.OpenTelemetry.StringifyForTelemetry;

namespace Vercel.AI.Tests.Upstream.OpenTelemetry.StringifyForTelemetry;

/// <summary>
/// Port of <c>stringify-for-telemetry.test.ts</c> &gt; <c>stringifyForTelemetry</c>. The function is <c>StringifyPrompt</c> in the port,
/// because a member cannot share the name of its type.
/// </summary>
public sealed class StringifyForTelemetryTests
{
    private const string Suite =
        "packages/otel/src/stringify-for-telemetry.test.ts::stringifyForTelemetry::";

    private static readonly byte[] PngBytes = [0x89, 0x50, 0x4e, 0x47, 0xff, 0xff];

    [Fact]
    [UpstreamTest(
        Suite + "should stringify a prompt with text parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_stringify_a_prompt_with_text_parts()
    {
        var result = Stringify.StringifyPrompt([
            new SystemModelMessage("You are a helpful assistant."),
            new UserModelMessage("Hello!"),
        ]);

        Assert.Equal(
            """[{"role":"system","content":"You are a helpful assistant."},{"role":"user","content":[{"type":"text","text":"Hello!"}]}]""",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert Uint8Array images to base64 strings",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_Uint8Array_images_to_base64_strings()
    {
        var result = Stringify.StringifyPrompt([
            new UserModelMessage([new FileContentPart("image/png", null, PngBytes, null)]),
        ]);

        Assert.Equal(
            """[{"role":"user","content":[{"type":"file","data":"iVBOR///","mediaType":"image/png"}]}]""",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should preserve the file name and provider options",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_preserve_the_file_name_and_provider_options()
    {
        var result = Stringify.StringifyPrompt([
            new UserModelMessage([
                new FileContentPart("image/png", null, PngBytes, "image.png")
                {
                    ProviderOptions = new Dictionary<string, JsonElement>
                    {
                        ["anthropic"] = JsonDocument.Parse("""{"key":"value"}""").RootElement,
                    },
                },
            ]),
        ]);

        Assert.Equal(
            """[{"role":"user","content":[{"type":"file","filename":"image.png","data":"iVBOR///","mediaType":"image/png","providerOptions":{"anthropic":{"key":"value"}}}]}]""",
            result
        );
    }

    [Fact]
    [UpstreamTest(Suite + "should keep URL images as is", Coverage = UpstreamCoverage.Covered)]
    public void Should_keep_URL_images_as_is()
    {
        var result = Stringify.StringifyPrompt([
            new UserModelMessage([
                new TextContentPart("Check this image:"),
                new FileContentPart("image/jpeg", "https://example.com/image.jpg", null, null),
            ]),
        ]);

        Assert.Equal(
            """[{"role":"user","content":[{"type":"text","text":"Check this image:"},{"type":"file","data":"https://example.com/image.jpg","mediaType":"image/jpeg"}]}]""",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should handle a mixed prompt with various content types",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_a_mixed_prompt_with_various_content_types()
    {
        var result = Stringify.StringifyPrompt([
            new SystemModelMessage("You are a helpful assistant."),
            new UserModelMessage([
                new FileContentPart("image/png", null, PngBytes, null),
                new FileContentPart("image/jpeg", "https://example.com/image.jpg", null, null),
            ]),
            new AssistantModelMessage("I see the images!", null, null),
        ]);

        Assert.Equal(
            """[{"role":"system","content":"You are a helpful assistant."},{"role":"user","content":[{"type":"file","data":"iVBOR///","mediaType":"image/png"},{"type":"file","data":"https://example.com/image.jpg","mediaType":"image/jpeg"}]},{"role":"assistant","content":[{"type":"text","text":"I see the images!"}]}]""",
            result
        );
    }
}
