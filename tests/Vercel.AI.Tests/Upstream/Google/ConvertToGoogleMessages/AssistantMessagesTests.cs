// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;
using static Vercel.AI.Tests.ConvertToGoogleMessages.ConvertSupport;

namespace Vercel.AI.Tests.ConvertToGoogleMessages;

/// <summary>Port of <c>convert-to-google-messages.test.ts</c> &gt; <c>assistant messages</c>.</summary>
public sealed class AssistantMessagesTests
{
    private const string Suite = TestFile + "assistant messages::";
    private const string Ref = "https://generativelanguage.googleapis.com/v1beta/files/abc123";

    private static GoogleFileAssistantPart Data(
        string mediaType,
        byte[] data,
        bool reasoning = false,
        string? providerOptions = null
    ) =>
        new(mediaType, "data", reasoning)
        {
            Data = data,
            ProviderOptions =
                providerOptions == null ? null : GoogleTestSupport.ProviderOptions(providerOptions),
        };

    private static GoogleFileAssistantPart Reference(string json, string? providerOptions = null) =>
        new("image/png", "reference", false)
        {
            Reference = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(
                json
            )!,
            ProviderOptions =
                providerOptions == null ? null : GoogleTestSupport.ProviderOptions(providerOptions),
        };

    private static GooglePrompt Run(params GoogleAssistantPart[] parts) =>
        Convert(new GoogleMessageOptions(), Assistant(parts));

    [Fact]
    [UpstreamTest(
        Suite + "should add PNG image parts for base64 encoded files",
        Coverage = UpstreamCoverage.Covered,
        Note = "The file data is bytes, not base64 text. The test sends the bytes of AAECAw==."
    )]
    public void Should_add_PNG_image_parts_for_base64_encoded_files()
    {
        var prompt = Run(Data("image/png", [0, 1, 2, 3]));

        Assert.Null(prompt.SystemInstruction);
        GoogleTestSupport.JsonEqual(
            prompt.Contents,
            "[{\"role\":\"model\",\"parts\":[{\"inlineData\":{\"data\":\"AAECAw==\",\"mimeType\":\"image/png\"}}]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should include thought flag on file parts when set in providerOptions",
        Coverage = UpstreamCoverage.Covered,
        Note = "The file data is bytes, not base64 text."
    )]
    public void Should_include_thought_flag_on_file_parts_when_set_in_providerOptions()
    {
        var prompt = Run(
            Data(
                "image/png",
                [0, 1, 2, 3],
                providerOptions: "{\"google\":{\"thought\":true,\"thoughtSignature\":\"sig1\"}}"
            ),
            Data("image/jpeg", [4, 5, 6])
        );

        GoogleTestSupport.JsonEqual(
            prompt.Contents,
            "[{\"role\":\"model\",\"parts\":[{\"inlineData\":{\"data\":\"AAECAw==\",\"mimeType\":\"image/png\"},\"thought\":true,\"thoughtSignature\":\"sig1\"},{\"inlineData\":{\"data\":\"BAUG\",\"mimeType\":\"image/jpeg\"}}]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert reasoning-file parts with thought flag and signature",
        Coverage = UpstreamCoverage.Covered,
        Note = "The file data is bytes, not base64 text."
    )]
    public void Should_convert_reasoning_file_parts_with_thought_flag_and_signature()
    {
        var prompt = Run(
            Data(
                "image/png",
                [0, 1, 2, 3],
                reasoning: true,
                providerOptions: "{\"google\":{\"thoughtSignature\":\"sig_reasoning_file\"}}"
            )
        );

        GoogleTestSupport.JsonEqual(
            prompt.Contents,
            "[{\"role\":\"model\",\"parts\":[{\"inlineData\":{\"data\":\"AAECAw==\",\"mimeType\":\"image/png\"},\"thought\":true,\"thoughtSignature\":\"sig_reasoning_file\"}]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert reasoning-file parts without thoughtSignature",
        Coverage = UpstreamCoverage.Covered,
        Note = "The file data is bytes, not base64 text."
    )]
    public void Should_convert_reasoning_file_parts_without_thoughtSignature()
    {
        var prompt = Run(Data("image/jpeg", [4, 5, 6], reasoning: true));

        GoogleTestSupport.JsonEqual(
            prompt.Contents,
            "[{\"role\":\"model\",\"parts\":[{\"inlineData\":{\"data\":\"BAUG\",\"mimeType\":\"image/jpeg\"},\"thought\":true}]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should throw error for URL file data in reasoning-file assistant messages",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_throw_error_for_URL_file_data_in_reasoning_file_assistant_messages()
    {
        var error = Assert.Throws<InvalidOperationException>(() =>
            Run(
                new GoogleFileAssistantPart("image/png", "url", true)
                {
                    Url = "https://example.com/image.png",
                }
            )
        );

        Assert.Contains("File data URLs in assistant messages are not supported", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should handle mixed reasoning, reasoning-file, text, and tool-call parts",
        Coverage = UpstreamCoverage.Covered,
        Note = "The file data is bytes, not base64 text."
    )]
    public void Should_handle_mixed_reasoning_reasoning_file_text_and_tool_call_parts()
    {
        var prompt = Run(
            new GoogleReasoningAssistantPart("Thinking about this...")
            {
                ProviderOptions = GoogleTestSupport.ProviderOptions(
                    "{\"google\":{\"thoughtSignature\":\"sig1\"}}"
                ),
            },
            Data(
                "image/png",
                [0, 1, 2, 3],
                reasoning: true,
                providerOptions: "{\"google\":{\"thoughtSignature\":\"sig2\"}}"
            ),
            new GoogleTextAssistantPart("Here is my response")
            {
                ProviderOptions = GoogleTestSupport.ProviderOptions(
                    "{\"google\":{\"thoughtSignature\":\"sig3\"}}"
                ),
            }
        );

        GoogleTestSupport.JsonEqual(
            prompt.Contents,
            "[{\"role\":\"model\",\"parts\":[{\"text\":\"Thinking about this...\",\"thought\":true,\"thoughtSignature\":\"sig1\"},{\"inlineData\":{\"data\":\"AAECAw==\",\"mimeType\":\"image/png\"},\"thought\":true,\"thoughtSignature\":\"sig2\"},{\"text\":\"Here is my response\",\"thoughtSignature\":\"sig3\"}]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should throw error for URL file data in assistant messages",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_throw_error_for_URL_file_data_in_assistant_messages()
    {
        var error = Assert.Throws<InvalidOperationException>(() =>
            Run(
                new GoogleFileAssistantPart("image/png", "url", false)
                {
                    Url = "https://example.com/image.png",
                }
            )
        );

        Assert.Contains("File data URLs in assistant messages are not supported", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert assistant file parts with provider reference to fileData",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_assistant_file_parts_with_provider_reference_to_fileData()
    {
        var prompt = Run(Reference("{\"google\":\"" + Ref + "\"}"));

        Assert.Null(prompt.SystemInstruction);
        GoogleTestSupport.JsonEqual(
            prompt.Contents,
            "[{\"role\":\"model\",\"parts\":[{\"fileData\":{\"mimeType\":\"image/png\",\"fileUri\":\""
                + Ref
                + "\"}}]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert assistant file parts with provider reference and thought flag",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_assistant_file_parts_with_provider_reference_and_thought_flag()
    {
        var prompt = Run(
            Reference(
                "{\"google\":\"" + Ref + "\"}",
                "{\"google\":{\"thought\":true,\"thoughtSignature\":\"sig1\"}}"
            )
        );

        GoogleTestSupport.JsonEqual(
            prompt.Contents,
            "[{\"role\":\"model\",\"parts\":[{\"fileData\":{\"mimeType\":\"image/png\",\"fileUri\":\""
                + Ref
                + "\"},\"thought\":true,\"thoughtSignature\":\"sig1\"}]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should throw when provider reference is missing google key in assistant file part",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_throw_when_provider_reference_is_missing_google_key_in_assistant_file_part()
    {
        var error = Assert.ThrowsAny<Exception>(() =>
            Run(Reference("{\"openai\":\"file-xyz789\"}"))
        );

        Assert.Contains(
            "No provider reference found for provider 'google'. Available providers: openai",
            error.Message
        );
    }
}
