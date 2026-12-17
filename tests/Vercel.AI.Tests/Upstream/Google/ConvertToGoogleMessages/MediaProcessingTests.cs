// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Google;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.ConvertToGoogleMessages;

/// <summary>Port of <c>convert-to-google-messages.test.ts</c> &gt; <c>user messages</c> &gt; <c>mediaProcessing</c>.</summary>
public sealed class MediaProcessingTests
{
    private const string FileUri = "https://generativelanguage.googleapis.com/v1beta/files/video";

    public static TheoryData<string, GoogleFileUserPart, string, string> FileParts =>
        new()
        {
            {
                "YouTube URL with AGENTIC",
                File("url", url: "https://www.youtube.com/watch?v=example"),
                "AGENTIC",
                """{"fileData":{"mimeType":"video/mp4","fileUri":"https://www.youtube.com/watch?v=example"}}"""
            },
            {
                "uploaded file reference with AGENTIC",
                File(
                    "reference",
                    reference: new Dictionary<string, string> { ["google"] = FileUri }
                ),
                "AGENTIC",
                """{"fileData":{"mimeType":"video/mp4","fileUri":"https://generativelanguage.googleapis.com/v1beta/files/video"}}"""
            },
            {
                "binary data with STATIC",
                File("data", data: new byte[] { 0, 1, 2, 3 }),
                "STATIC",
                """{"inlineData":{"mimeType":"video/mp4","data":"AAECAw=="}}"""
            },
        };

    [Theory]
    [MemberData(nameof(FileParts))]
    [UpstreamTest(
        "packages/google/src/convert-to-google-messages.test.ts::user messages > mediaProcessing::should include mediaProcessing for $name",
        Coverage = UpstreamCoverage.Covered,
        Commit = "688b0f50a1a1de7a980adfb18247fff98949f0a2"
    )]
    public void Should_include_mediaProcessing_for_name(
        string name,
        GoogleFileUserPart file,
        string mediaProcessing,
        string expected
    )
    {
        _ = name;
        file.ProviderOptions = GoogleTestSupport.ProviderOptions(
            "{\"google\":{\"mediaProcessing\":\"" + mediaProcessing + "\"}}"
        );

        var part = Convert(file);

        var expectedNode = JsonNode.Parse(expected)!.AsObject();
        expectedNode["mediaProcessing"] = mediaProcessing;
        GoogleTestSupport.JsonEqual(part, expectedNode.ToJsonString());
    }

    [Theory]
    [InlineData("google", "google")]
    [InlineData("googleVertex,vertex", "googleVertex")]
    [InlineData("googleVertex,vertex", "vertex")]
    [InlineData("googleVertex,vertex", "google")]
    [UpstreamTest(
        "packages/google/src/convert-to-google-messages.test.ts::user messages > mediaProcessing::should resolve $namespace mediaProcessing with $providerOptionsNames",
        Coverage = UpstreamCoverage.Covered,
        Commit = "688b0f50a1a1de7a980adfb18247fff98949f0a2"
    )]
    public void Should_resolve_namespace_mediaProcessing_with_providerOptionsNames(
        string providerOptionNames,
        string providerNamespace
    )
    {
        var file = File("url", url: "https://storage.googleapis.com/bucket/video.mp4");
        file.ProviderOptions = GoogleTestSupport.ProviderOptions(
            "{\"" + providerNamespace + "\":{\"mediaProcessing\":\"AGENTIC\"}}"
        );

        var part = Convert(file, providerOptionNames.Split(','));

        GoogleTestSupport.JsonEqual(
            part,
            """{"fileData":{"mimeType":"video/mp4","fileUri":"https://storage.googleapis.com/bucket/video.mp4"},"mediaProcessing":"AGENTIC"}"""
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/convert-to-google-messages.test.ts::user messages > mediaProcessing::should include mediaProcessing on tool-result file parts",
        Coverage = UpstreamCoverage.Covered,
        Commit = "688b0f50a1a1de7a980adfb18247fff98949f0a2"
    )]
    public void Should_include_mediaProcessing_on_tool_result_file_parts()
    {
        var file = FileContentPart.FromBase64(
            "video/mp4",
            "AAECAw==",
            null,
            GoogleTestSupport.ProviderOptions("""{"google":{"mediaProcessing":"AGENTIC"}}""")
        );

        var result = GoogleMessages.Convert([
            new ToolModelMessage("call-1", "load_video", new UserContentPart[] { file }),
        ]);

        GoogleTestSupport.JsonEqual(
            result.Contents[0]!["parts"]![0]!,
            """{"functionResponse":{"id":"call-1","name":"load_video","response":{"name":"load_video","content":"Tool executed successfully."},"parts":[{"inlineData":{"mimeType":"video/mp4","data":"AAECAw=="},"mediaProcessing":"AGENTIC"}]}}"""
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/convert-to-google-messages.test.ts::user messages > mediaProcessing::should reject invalid mediaProcessing values",
        Coverage = UpstreamCoverage.Covered,
        Commit = "688b0f50a1a1de7a980adfb18247fff98949f0a2"
    )]
    public void Should_reject_invalid_mediaProcessing_values()
    {
        var file = File("data", base64: "AAECAw==");
        file.ProviderOptions = GoogleTestSupport.ProviderOptions(
            """{"google":{"mediaProcessing":"INVALID"}}"""
        );

        Assert.Throws<InvalidArgumentException>(() => Convert(file));
    }

    private static GoogleFileUserPart File(
        string kind,
        string? url = null,
        byte[]? data = null,
        string? base64 = null,
        IReadOnlyDictionary<string, string>? reference = null
    )
    {
        return new GoogleFileUserPart("video/mp4", kind)
        {
            Url = url,
            Data = data,
            Base64 = base64,
            Reference = reference,
        };
    }

    private static JsonNode Convert(
        GoogleFileUserPart file,
        IReadOnlyList<string>? providerOptionNames = null
    )
    {
        var prompt = GoogleMessages.Convert(
            new GoogleTurn[] { new GoogleUserTurn(new GoogleUserPart[] { file }) },
            new GoogleMessageOptions
            {
                ProviderOptionNames = providerOptionNames ?? new[] { "google" },
            }
        );
        return prompt.Contents[0]!["parts"]![0]!;
    }
}
