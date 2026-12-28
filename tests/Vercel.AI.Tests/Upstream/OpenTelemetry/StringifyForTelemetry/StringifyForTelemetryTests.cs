// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;
using Stringify = Vercel.AI.OpenTelemetry.StringifyForTelemetry;

namespace Vercel.AI.Tests.Upstream.OpenTelemetry.StringifyForTelemetry;

/// <summary>Port of <c>stringify-for-telemetry.test.ts</c> &gt; <c>stringifyForTelemetry</c>.</summary>
public sealed class StringifyForTelemetryTests
{
    private const string Test =
        "packages/otel/src/stringify-for-telemetry.test.ts::stringifyForTelemetry::";

    private static readonly byte[] Png = [0x89, 0x50, 0x4e, 0x47, 0xff, 0xff];

    [Fact]
    [UpstreamTest(
        Test + "should stringify a prompt with text parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_stringify_a_prompt_with_text_parts()
    {
        var result = Stringify.StringifyForTelemetryPrompt([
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
        Test + "should convert Uint8Array images to base64 strings",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_Uint8Array_images_to_base64_strings()
    {
        var result = Stringify.StringifyForTelemetryPrompt([
            new UserModelMessage([new FileContentPart("image/png", null, Png, null)]),
        ]);

        Assert.Equal(
            """[{"role":"user","content":[{"type":"file","data":"iVBOR///","mediaType":"image/png"}]}]""",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        Test + "should preserve the file name and provider options",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_preserve_the_file_name_and_provider_options()
    {
        var result = Stringify.StringifyForTelemetryPrompt([
            new UserModelMessage([
                new FileContentPart("image/png", null, Png, "image.png")
                {
                    ProviderOptions = new Dictionary<string, JsonElement>
                    {
                        ["anthropic"] = JsonDocument
                            .Parse("""{"key":"value"}""")
                            .RootElement.Clone(),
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
    [UpstreamTest(Test + "should keep URL images as is", Coverage = UpstreamCoverage.Covered)]
    public void Should_keep_URL_images_as_is()
    {
        var result = Stringify.StringifyForTelemetryPrompt([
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
        Test + "should handle a mixed prompt with various content types",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_a_mixed_prompt_with_various_content_types()
    {
        var result = Stringify.StringifyForTelemetryPrompt([
            new SystemModelMessage("You are a helpful assistant."),
            new UserModelMessage([
                new FileContentPart("image/png", null, Png, null),
                new FileContentPart("image/jpeg", "https://example.com/image.jpg", null, null),
            ]),
            new AssistantModelMessage("I see the images!", [], null, null),
        ]);

        Assert.Equal(
            """[{"role":"system","content":"You are a helpful assistant."},{"role":"user","content":[{"type":"file","data":"iVBOR///","mediaType":"image/png"},{"type":"file","data":"https://example.com/image.jpg","mediaType":"image/jpeg"}]},{"role":"assistant","content":[{"type":"text","text":"I see the images!"}]}]""",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        Test
            + "should convert Uint8Array files inside tool-result content outputs to base64 strings",
        Coverage = UpstreamCoverage.Covered,
        Commit = "d367b8cf407a93857f003cd4ec048e6720c71233"
    )]
    public void Should_convert_Uint8Array_files_inside_tool_result_content_outputs_to_base64_strings()
    {
        var result = Stringify.StringifyForTelemetryPrompt([
            new ToolModelMessage(
                "call_1",
                "viewImage",
                [new TextContentPart("See file"), new FileContentPart("image/png", null, Png, null)]
            ),
        ]);

        Assert.Equal(
            """[{"role":"tool","content":[{"type":"tool-result","toolCallId":"call_1","toolName":"viewImage","output":{"type":"content","value":[{"type":"text","text":"See file"},{"type":"file","mediaType":"image/png","data":{"type":"data","data":"iVBOR///"}}]}}]}]""",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        Test + "should keep tool-result content files that are not binary as they are",
        Coverage = UpstreamCoverage.Covered,
        Commit = "d367b8cf407a93857f003cd4ec048e6720c71233"
    )]
    public void Should_keep_tool_result_content_files_that_are_not_binary_as_they_are()
    {
        var result = Stringify.StringifyForTelemetryPrompt([
            new ToolModelMessage(
                "call_1",
                "viewFiles",
                [
                    FileContentPart.FromBase64("image/png", "iVBOR///"),
                    new FileContentPart("image/jpeg", "https://example.com/image.jpg", null, null),
                    FileContentPart.FromText("text/plain", "hello"),
                ]
            ),
        ]);

        Assert.Equal(
            """[{"role":"tool","content":[{"type":"tool-result","toolCallId":"call_1","toolName":"viewFiles","output":{"type":"content","value":[{"type":"file","mediaType":"image/png","data":{"type":"data","data":"iVBOR///"}},{"type":"file","mediaType":"image/jpeg","data":{"type":"url","url":"https://example.com/image.jpg"}},{"type":"file","mediaType":"text/plain","data":{"type":"text","text":"hello"}}]}}]}]""",
            result
        );
    }
}
