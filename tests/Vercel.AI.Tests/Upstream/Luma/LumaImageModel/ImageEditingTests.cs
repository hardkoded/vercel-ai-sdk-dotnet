// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json.Nodes;
using Vercel.AI.Luma;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.MoreProviders;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.Luma.LumaFixture;
using LumaImageModelType = Vercel.AI.Luma.LumaImageModel;
using LumaProviderType = Vercel.AI.Luma.LumaProvider;

namespace Vercel.AI.Tests.Upstream.Luma.LumaImageModel;

/// <summary>Port of <c>luma-image-model.test.ts</c> &gt; <c>LumaImageModel</c> &gt; <c>Image Editing</c>.</summary>
public sealed class ImageEditingTests
{
    private const string Prefix =
        "packages/luma/src/luma-image-model.test.ts::LumaImageModel > Image Editing::";

    [Fact]
    [UpstreamTest(
        Prefix + "should send image by default when URL file is provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_image_by_default_when_URL_file_is_provided()
    {
        var handler = Server();
        await Generate(
            handler,
            new LumaImageRequest("A warrior with sunglasses")
            {
                Files = Urls("https://example.com/input.jpg"),
            }
        );
        JsonAssert.Equal(
            JsonNode.Parse(handler.Calls[0].Text),
            "{\"image\":[{\"url\":\"https://example.com/input.jpg\",\"weight\":0.85}],\"model\":\"test-model\",\"prompt\":\"A warrior with sunglasses\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send modify_image when referenceType is set",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_modify_image_when_referenceType_is_set()
    {
        var handler = Server();
        await Generate(
            handler,
            new LumaImageRequest("Transform flowers to sunflowers")
            {
                Files = Urls("https://example.com/input.jpg"),
                ProviderOptions = OperationJson.ToDictionary(
                    Options("{\"referenceType\":\"modify_image\"}")
                ),
            }
        );
        JsonAssert.Equal(
            JsonNode.Parse(handler.Calls[0].Text),
            "{\"model\":\"test-model\",\"modify_image\":{\"url\":\"https://example.com/input.jpg\",\"weight\":1},\"prompt\":\"Transform flowers to sunflowers\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send style when referenceType is style",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_style_when_referenceType_is_style()
    {
        var handler = Server();
        await Generate(
            handler,
            new LumaImageRequest("A dog in this style")
            {
                Files = Urls("https://example.com/style.jpg"),
                ProviderOptions = OperationJson.ToDictionary(
                    Options("{\"referenceType\":\"style\"}")
                ),
            }
        );
        JsonAssert.Equal(
            JsonNode.Parse(handler.Calls[0].Text),
            "{\"model\":\"test-model\",\"prompt\":\"A dog in this style\",\"style\":[{\"url\":\"https://example.com/style.jpg\",\"weight\":0.8}]}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send character when referenceType is character",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_character_when_referenceType_is_character()
    {
        var handler = Server();
        await Generate(
            handler,
            new LumaImageRequest("A warrior")
            {
                Files = Urls("https://example.com/person1.jpg", "https://example.com/person2.jpg"),
                ProviderOptions = OperationJson.ToDictionary(
                    Options("{\"referenceType\":\"character\"}")
                ),
            }
        );
        JsonAssert.Equal(
            JsonNode.Parse(handler.Calls[0].Text),
            "{\"character\":{\"identity0\":{\"images\":[\"https://example.com/person1.jpg\",\"https://example.com/person2.jpg\"]}},\"model\":\"test-model\",\"prompt\":\"A warrior\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send character with custom identity id from images config",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_character_with_custom_identity_id_from_images_config()
    {
        var handler = Server();
        await Generate(
            handler,
            new LumaImageRequest("A woman with a cat")
            {
                Files = Urls("https://example.com/person.jpg"),
                ProviderOptions = OperationJson.ToDictionary(
                    Options("{\"referenceType\":\"character\",\"images\":[{\"id\":\"identity0\"}]}")
                ),
            }
        );
        JsonAssert.Equal(
            JsonNode.Parse(handler.Calls[0].Text),
            "{\"character\":{\"identity0\":{\"images\":[\"https://example.com/person.jpg\"]}},\"model\":\"test-model\",\"prompt\":\"A woman with a cat\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send character with multiple identities from images config",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_character_with_multiple_identities_from_images_config()
    {
        var handler = Server();
        await Generate(
            handler,
            new LumaImageRequest("Two people talking")
            {
                Files = Urls("https://example.com/person1.jpg", "https://example.com/person2.jpg"),
                ProviderOptions = OperationJson.ToDictionary(
                    Options(
                        "{\"referenceType\":\"character\",\"images\":[{\"id\":\"identity0\"},{\"id\":\"identity1\"}]}"
                    )
                ),
            }
        );
        JsonAssert.Equal(
            JsonNode.Parse(handler.Calls[0].Text),
            "{\"character\":{\"identity0\":{\"images\":[\"https://example.com/person1.jpg\"]},\"identity1\":{\"images\":[\"https://example.com/person2.jpg\"]}},\"model\":\"test-model\",\"prompt\":\"Two people talking\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should support multiple images for image",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_support_multiple_images_for_image()
    {
        var handler = Server();
        await Generate(
            handler,
            new LumaImageRequest("Combine these concepts")
            {
                Files = Urls("https://example.com/input1.jpg", "https://example.com/input2.jpg"),
            }
        );
        JsonAssert.Equal(
            JsonNode.Parse(handler.Calls[0].Text),
            "{\"image\":[{\"url\":\"https://example.com/input1.jpg\",\"weight\":0.85},{\"url\":\"https://example.com/input2.jpg\",\"weight\":0.85}],\"model\":\"test-model\",\"prompt\":\"Combine these concepts\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use custom weights from images config",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_custom_weights_from_images_config()
    {
        var handler = Server();
        await Generate(
            handler,
            new LumaImageRequest("Styled image")
            {
                Files = Urls("https://example.com/input.jpg"),
                ProviderOptions = OperationJson.ToDictionary(
                    Options("{\"images\":[{\"weight\":0.5}]}")
                ),
            }
        );
        JsonAssert.Equal(
            JsonNode.Parse(handler.Calls[0].Text),
            "{\"image\":[{\"url\":\"https://example.com/input.jpg\",\"weight\":0.5}],\"model\":\"test-model\",\"prompt\":\"Styled image\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should throw error when mask is provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_throw_error_when_mask_is_provided()
    {
        var request = new LumaImageRequest("Replace sky with sunset")
        {
            Files = Urls("https://example.com/input.jpg"),
            Mask = Urls("https://example.com/mask.png")[0],
        };
        var error = await Assert.ThrowsAsync<AiSdkException>(() => Generate(Server(), request));
        Assert.StartsWith(
            "Luma AI does not support mask-based image editing",
            error.Message,
            StringComparison.Ordinal
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should throw error when base64 file data is provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_throw_error_when_base64_file_data_is_provided()
    {
        var request = new LumaImageRequest("Edit this image")
        {
            Files = new[] { ImageModelFile.FromFile(new byte[] { 137, 80, 78, 71 }, "image/png") },
        };
        var error = await Assert.ThrowsAsync<AiSdkException>(() => Generate(Server(), request));
        Assert.StartsWith(
            "Luma AI only supports URL-based images",
            error.Message,
            StringComparison.Ordinal
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should throw error when base64 mask data is provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_throw_error_when_base64_mask_data_is_provided()
    {
        var request = new LumaImageRequest("Edit with mask")
        {
            Files = Urls("https://example.com/input.jpg"),
            Mask = ImageModelFile.FromFile(new byte[] { 255, 255, 255, 0 }, "image/png"),
        };
        var error = await Assert.ThrowsAsync<AiSdkException>(() => Generate(Server(), request));
        Assert.StartsWith(
            "Luma AI does not support mask-based image editing",
            error.Message,
            StringComparison.Ordinal
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should throw error when more than 4 images for image",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_throw_error_when_more_than_4_images_for_image()
    {
        var request = new LumaImageRequest("Too many images")
        {
            Files = Urls(
                "https://example.com/1.jpg",
                "https://example.com/2.jpg",
                "https://example.com/3.jpg",
                "https://example.com/4.jpg",
                "https://example.com/5.jpg"
            ),
        };
        var error = await Assert.ThrowsAsync<AiSdkException>(() => Generate(Server(), request));
        Assert.StartsWith(
            "Luma AI image supports up to 4 reference images",
            error.Message,
            StringComparison.Ordinal
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should throw error when multiple files for modify_image",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_throw_error_when_multiple_files_for_modify_image()
    {
        var request = new LumaImageRequest("Edit multiple images")
        {
            Files = Urls("https://example.com/input1.jpg", "https://example.com/input2.jpg"),
            ProviderOptions = OperationJson.ToDictionary(
                Options("{\"referenceType\":\"modify_image\"}")
            ),
        };
        var error = await Assert.ThrowsAsync<AiSdkException>(() => Generate(Server(), request));
        Assert.StartsWith(
            "Luma AI modify_image only supports a single input image",
            error.Message,
            StringComparison.Ordinal
        );
    }
}
