// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Tests.MoreProviders;
using static Vercel.AI.Tests.Upstream.Xai.XaiImageModel.XaiImageTestSupport;

namespace Vercel.AI.Tests.Upstream.Xai.XaiImageModel;

/// <summary>Port of <c>xai-image-model.test.ts</c> &gt; <c>XaiImageModel</c> &gt; <c>doGenerate</c> &gt; <c>storageOptions</c>.</summary>
public sealed class DoGenerateStorageOptionsTests
{
    private const string Id =
        "packages/xai/src/xai-image-model.test.ts::XaiImageModel > doGenerate > storageOptions::";

    private const string FileOutput =
        "{\"file_id\":\"file_123\",\"filename\":\"otter.jpg\",\"expires_at\":1800003600,\"public_url\":\"https://files-cdn.example.com/token/file_123.jpg\",\"public_url_expires_at\":1800003600}";

    [Theory]
    [InlineData("b64_json")]
    [InlineData("url")]
    [UpstreamTest(
        Id + "should send storage_options and return fileOutput with %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = UpstreamCommit
    )]
    public async Task Should_send_storage_options_and_return_fileOutput(string responseFormat)
    {
        var isUrl = responseFormat == "url";
        var handler = ServerWithImages(_ =>
            "{\"data\":[{"
            + (isUrl ? "\"url\":\"" + ImageUrl + "\"" : "\"b64_json\":\"dGVzdA==\"")
            + ",\"file_output\":"
            + FileOutput
            + "}]}"
        );

        var result = await CreateModel(handler)
            .DoGenerateAsync(
                Call(
                    xai: "{\"responseFormat\":\""
                        + responseFormat
                        + "\",\"storageOptions\":{\"filename\":\"otter.jpg\",\"expiresAfter\":3600,\"publicUrl\":true}}"
                ),
                CancellationToken.None
            );

        AssertJson(
            "{\"model\":\"grok-imagine-image\",\"prompt\":\"A cute baby sea otter\",\"n\":1,\"response_format\":\""
                + responseFormat
                + "\",\"storage_options\":{\"filename\":\"otter.jpg\",\"expires_after\":3600,\"public_url\":true}}",
            Body(handler.Calls[0])
        );
        if (isUrl)
        {
            Assert.Equal(
                [System.Text.Encoding.UTF8.GetBytes("first-image")],
                result.Images.Select(image => (byte[])image!).ToArray()
            );
        }
        else
        {
            Assert.Equal(new object?[] { "dGVzdA==" }, result.Images);
        }

        AssertJson(
            "{\"xai\":{\"images\":[{"
                + (isUrl ? "\"url\":\"" + ImageUrl + "\"," : "")
                + "\"fileOutput\":{\"fileId\":\"file_123\",\"filename\":\"otter.jpg\",\"expiresAt\":1800003600,\"publicUrl\":\"https://files-cdn.example.com/token/file_123.jpg\",\"publicUrlExpiresAt\":1800003600}}]}}",
            JsonNode.Parse(result.ProviderMetadata!.Value.GetRawText())
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should send storage_options for editing and return one fileOutput per image",
        Coverage = UpstreamCoverage.Covered,
        Commit = UpstreamCommit
    )]
    public async Task Should_send_storage_options_for_editing_and_return_one_fileOutput_per_image()
    {
        var handler = Server(
            "{\"data\":[{\"b64_json\":\"dGVzdA==\",\"file_output\":{\"file_id\":\"file_1\",\"filename\":\"dog.png\"}},{\"b64_json\":\"dGVzdA==\",\"file_output\":{\"file_id\":\"file_2\",\"filename\":\"dog.png\",\"public_url_error\":\"Failed to create public URL: quota\"}}]}"
        );

        var result = await CreateModel(handler)
            .DoGenerateAsync(
                Call(
                    "Turn the cat into a dog",
                    files: [ImageModelFile.FromUrl("https://example.com/input.png")],
                    xai: "{\"storageOptions\":{\"filename\":\"dog.png\",\"publicUrl\":{\"expiresAfter\":86400}}}",
                    n: 2
                ),
                CancellationToken.None
            );

        AssertJson(
            "{\"model\":\"grok-imagine-image\",\"prompt\":\"Turn the cat into a dog\",\"n\":2,\"response_format\":\"b64_json\",\"storage_options\":{\"filename\":\"dog.png\",\"public_url\":{\"expires_after\":86400}},\"image\":{\"url\":\"https://example.com/input.png\",\"type\":\"image_url\"}}",
            Body(Assert.Single(handler.Calls))
        );
        AssertJson(
            "{\"xai\":{\"images\":[{\"fileOutput\":{\"fileId\":\"file_1\",\"filename\":\"dog.png\"}},{\"fileOutput\":{\"fileId\":\"file_2\",\"filename\":\"dog.png\",\"publicUrlError\":\"Failed to create public URL: quota\"}}]}}",
            JsonNode.Parse(result.ProviderMetadata!.Value.GetRawText())
        );
    }

    [Theory]
    [InlineData("false", "false")]
    [InlineData("{}", "{}")]
    [InlineData("{\"expiresAfter\":3600}", "{\"expires_after\":3600}")]
    [UpstreamTest(
        Id + "should send publicUrl %j as public_url %j",
        Coverage = UpstreamCoverage.Covered,
        Commit = UpstreamCommit
    )]
    public async Task Should_send_publicUrl_as_public_url(string publicUrl, string snakePublicUrl)
    {
        var handler = Server();

        await CreateModel(handler)
            .DoGenerateAsync(
                Call(
                    xai: "{\"storageOptions\":{\"filename\":\"otter.jpg\",\"publicUrl\":"
                        + publicUrl
                        + "}}"
                ),
                CancellationToken.None
            );

        AssertJson(
            "{\"model\":\"grok-imagine-image\",\"prompt\":\"A cute baby sea otter\",\"n\":1,\"response_format\":\"b64_json\",\"storage_options\":{\"filename\":\"otter.jpg\",\"public_url\":"
                + snakePublicUrl
                + "}}",
            Body(Assert.Single(handler.Calls))
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should return storageError when xAI could not store the image",
        Coverage = UpstreamCoverage.Covered,
        Commit = UpstreamCommit
    )]
    public async Task Should_return_storageError_when_xAI_could_not_store_the_image()
    {
        var handler = Server(
            "{\"data\":[{\"b64_json\":\"dGVzdA==\",\"storage_error\":\"Failed to store file\"}]}"
        );

        var result = await CreateModel(handler)
            .DoGenerateAsync(
                Call(xai: "{\"storageOptions\":{\"filename\":\"otter.jpg\"}}"),
                CancellationToken.None
            );

        Assert.Equal(new object?[] { "dGVzdA==" }, result.Images);
        AssertJson(
            "{\"xai\":{\"images\":[{\"storageError\":\"Failed to store file\"}]}}",
            JsonNode.Parse(result.ProviderMetadata!.Value.GetRawText())
        );
    }

    [Theory]
    [InlineData("a missing filename", "{}")]
    [InlineData("an empty filename", "{\"filename\":\"\"}")]
    [InlineData(
        "expiresAfter under one hour",
        "{\"filename\":\"otter.jpg\",\"expiresAfter\":3599}"
    )]
    [InlineData(
        "expiresAfter over 30 days",
        "{\"filename\":\"otter.jpg\",\"expiresAfter\":2592001}"
    )]
    [InlineData(
        "publicUrl.expiresAfter under one hour",
        "{\"filename\":\"otter.jpg\",\"publicUrl\":{\"expiresAfter\":3599}}"
    )]
    [InlineData(
        "a publicUrl that is not a boolean or object",
        "{\"filename\":\"otter.jpg\",\"publicUrl\":\"yes\"}"
    )]
    [UpstreamTest(
        Id + "should reject storageOptions with %s before HTTP",
        Coverage = UpstreamCoverage.Covered,
        Commit = UpstreamCommit
    )]
    public async Task Should_reject_storageOptions_before_HTTP(string _, string storageOptions)
    {
        var handler = Server();

        var error = await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            CreateModel(handler)
                .DoGenerateAsync(
                    Call(xai: "{\"storageOptions\":" + storageOptions + "}"),
                    CancellationToken.None
                )
        );

        Assert.Contains("invalid xai provider options", error.Message);
        Assert.Empty(handler.Calls);
    }
}
