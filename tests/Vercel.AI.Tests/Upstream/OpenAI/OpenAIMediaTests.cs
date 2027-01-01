// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Tests;

/// <summary>Embeddings, images, speech, transcription, files, skills, completions, and realtime client secrets.</summary>
public sealed class OpenAIMediaTests
{
    private const string EmbeddingFixtureJson =
        "{\"object\":\"list\",\"data\":[{\"object\":\"embedding\",\"index\":0,\"embedding\":[0.0057293195,-0.012727811,0.020042092,-0.013437585,0.022833068]},{\"object\":\"embedding\",\"index\":1,\"embedding\":[-0.037104916,-0.05178114,-0.008340587,0.001164541,-0.0035253682]}],\"model\":\"text-embedding-3-small\",\"usage\":{\"prompt_tokens\":12,\"total_tokens\":12}}";

    private const string SkillCreateJson =
        "{\"id\":\"skill_699fc58f408c8191825d8d06ae75fd5c06de7b381a5db7f5\",\"object\":\"skill\",\"name\":\"test-capture-skill\",\"description\":\"A test skill for fixture capture\",\"default_version\":\"1\",\"latest_version\":\"1\",\"created_at\":1772078479}";

    private const string ImageTests = "packages/openai/src/image/openai-image-model.test.ts::";

    private static readonly string[] EmbeddingValues =
    {
        "sunny day at the beach",
        "rainy day in the city",
    };

    [Fact]
    [UpstreamTest(
        "packages/openai/src/embedding/openai-embedding-model.test.ts::model limits::should expose the aggregate token limit",
        Coverage = UpstreamCoverage.Covered
    )]
    public void ExposesEmbeddingByteLimit()
    {
        Assert.Equal(
            300000,
            new OpenAIEmbeddingModel(
                OpenAITestSupport.Provider(new OpenAICapture()),
                "text-embedding-3-large"
            ).MaxInputBytesPerCall
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/embedding/openai-embedding-model.test.ts::doEmbed::should extract embedding",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ExtractsEmbeddings()
    {
        const string json =
            "{\"data\":[{\"embedding\":[0.0057293195,-0.012727811,0.020042092,-0.013437585,0.022833068]},{\"embedding\":[-0.037104916,-0.05178114,-0.008340587,0.001164541,-0.0035253682]}],\"usage\":{\"prompt_tokens\":12}}";
        var result = await Embed(
            json,
            "text-embedding-3-large",
            new[] { "sunny day at the beach", "rainy day in the city" }
        );
        Assert.Equal(2, result.Result.Embeddings.Count);
        var root = JsonNode.Parse(json)!;
        Assert.Equal(
            root["data"]![0]!["embedding"]![0]!.GetValue<float>(),
            result.Result.Embeddings[0][0]
        );
        Assert.Equal(
            root["data"]![1]!["embedding"]![4]!.GetValue<float>(),
            result.Result.Embeddings[1][4]
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/embedding/openai-embedding-model.test.ts::doEmbed::should extract usage",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ExtractsEmbeddingUsage()
    {
        var result = await Embed(
            "{\"data\":[{\"embedding\":[0.5]}],\"usage\":{\"prompt_tokens\":12}}",
            "text-embedding-3-large",
            new[] { "sunny day at the beach" }
        );
        Assert.Equal(12, result.Result.Tokens);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/embedding/openai-embedding-model.test.ts::doEmbed::should pass the model and the values",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PassesEmbeddingModelAndValues()
    {
        var capture = new OpenAICapture
        {
            ResponseJson =
                "{\"data\":[{\"embedding\":[0.5]},{\"embedding\":[0.25]}],\"usage\":{\"prompt_tokens\":12}}",
        };
        await new OpenAIEmbeddingModel(
            OpenAITestSupport.Provider(capture),
            "text-embedding-3-large"
        ).EmbedAsync(
            new[] { "sunny day at the beach", "rainy day in the city" },
            null,
            null,
            null,
            CancellationToken.None
        );
        OpenAITestSupport.Equal(
            JsonNode.Parse(capture.Body),
            "{\"model\":\"text-embedding-3-large\",\"input\":[\"sunny day at the beach\",\"rainy day in the city\"],\"encoding_format\":\"float\"}"
        );
        Assert.EndsWith("/embeddings", capture.Uri, StringComparison.Ordinal);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/embedding/openai-embedding-model.test.ts::doEmbed::should pass the dimensions setting",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PassesEmbeddingDimensions()
    {
        var capture = new OpenAICapture
        {
            ResponseJson = "{\"data\":[{\"embedding\":[0.5]}],\"usage\":{\"prompt_tokens\":1}}",
        };
        await new OpenAIEmbeddingModel(
            OpenAITestSupport.Provider(capture),
            "text-embedding-3-large"
        ).EmbedAsync(new[] { "hello" }, 64, "user-1", null, CancellationToken.None);
        var body = JsonNode.Parse(capture.Body)!;
        Assert.Equal(64, body["dimensions"]!.GetValue<int>());
        Assert.Equal("user-1", body["user"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/image/openai-image-model.test.ts::doGenerate > %s quality::should pass %s quality",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PassesGptImageQualities()
    {
        foreach (var modelId in new[] { "gpt-image-2.5-flare", "gpt-image-2.5-sunburst" })
        {
            foreach (var quality in new[] { "xhigh", "max" })
            {
                var capture = await Image(
                    modelId,
                    new OpenAIImageCall("A cute baby sea otter")
                    {
                        Count = 1,
                        Size = "1024x1024",
                        ProviderOptions = OperationJson.ToDictionary(
                            OpenAITestSupport.Json("{\"openai\":{\"quality\":\"" + quality + "\"}}")
                        ),
                    }
                );
                OpenAITestSupport.Equal(
                    JsonNode.Parse(capture.Body),
                    "{\"model\":\""
                        + modelId
                        + "\",\"prompt\":\"A cute baby sea otter\",\"n\":1,\"size\":\"1024x1024\",\"quality\":\""
                        + quality
                        + "\"}"
                );
            }
        }
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/image/openai-image-model.test.ts::doGenerate::should pass the model and the settings",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PassesDallESettings()
    {
        var capture = await Image(
            "dall-e-3",
            new OpenAIImageCall("A cute baby sea otter")
            {
                Count = 1,
                Size = "1024x1024",
                ProviderOptions = OperationJson.ToDictionary(
                    OpenAITestSupport.Json("{\"openai\":{\"style\":\"vivid\"}}")
                ),
            }
        );
        OpenAITestSupport.Equal(
            JsonNode.Parse(capture.Body),
            "{\"model\":\"dall-e-3\",\"prompt\":\"A cute baby sea otter\",\"n\":1,\"size\":\"1024x1024\",\"style\":\"vivid\",\"response_format\":\"b64_json\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/image/openai-image-model.test.ts::doGenerate::should map provider options to snake_case for /images/generations",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task MapsImageProviderOptions()
    {
        var capture = await Image(
            "gpt-image-1",
            new OpenAIImageCall("A cute baby sea otter")
            {
                Count = 1,
                Size = "1024x1024",
                ProviderOptions = OperationJson.ToDictionary(
                    OpenAITestSupport.Json(
                        "{\"quality\":\"high\",\"background\":\"transparent\",\"moderation\":\"low\",\"outputFormat\":\"webp\",\"outputCompression\":80,\"user\":\"user-123\"}"
                    )
                ),
            }
        );
        var body = JsonNode.Parse(capture.Body)!;
        Assert.Equal("high", body["quality"]!.GetValue<string>());
        Assert.Equal("transparent", body["background"]!.GetValue<string>());
        Assert.Equal("low", body["moderation"]!.GetValue<string>());
        Assert.Equal("webp", body["output_format"]!.GetValue<string>());
        Assert.Equal(80, body["output_compression"]!.GetValue<int>());
        Assert.Equal("user-123", body["user"]!.GetValue<string>());
        Assert.Null(body["response_format"]);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/image/openai-image-model.test.ts::doGenerate::should extract the generated images",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ExtractsGeneratedImages()
    {
        var capture = new OpenAICapture
        {
            ResponseJson = "{\"data\":[{\"b64_json\":\"AQID\"},{\"b64_json\":\"BAUG\"}]}",
        };
        var result = await new OpenAIImageModel(
            OpenAITestSupport.Provider(capture),
            "dall-e-3"
        ).GenerateAsync(new OpenAIImageCall("A cute baby sea otter"), CancellationToken.None);
        Assert.Equal(new byte[] { 1, 2, 3 }, result.Images[0].Data!);
        Assert.Equal(new byte[] { 4, 5, 6 }, result.Images[1].Data!);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/image/openai-image-model.test.ts::doGenerate::should return warnings for unsupported settings",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task WarnsForImageAspectRatioAndSeed()
    {
        var capture = new OpenAICapture { ResponseJson = "{\"data\":[{\"b64_json\":\"AQID\"}]}" };
        var result = await new OpenAIImageModel(
            OpenAITestSupport.Provider(capture),
            "dall-e-3"
        ).GenerateAsync(
            new OpenAIImageCall("A cute baby sea otter")
            {
                Size = "1024x1024",
                AspectRatio = "1:1",
                Seed = 123,
            },
            CancellationToken.None
        );
        Assert.Equal("aspectRatio", result.Warnings[0].Feature);
        Assert.Equal(
            "This model does not support aspect ratio. Use `size` instead.",
            result.Warnings[0].Details
        );
        Assert.Equal("seed", result.Warnings[1].Feature);
        Assert.Null(result.Warnings[1].Details);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/image/openai-image-model.test.ts::doGenerate::should respect maxImagesPerCall setting",
        Coverage = UpstreamCoverage.Covered
    )]
    public void RespectsMaxImages()
    {
        var provider = OpenAITestSupport.Provider(new OpenAICapture());
        Assert.Equal(10, new OpenAIImageModel(provider, "dall-e-2").MaxImagesPerCall);
        Assert.Equal(10, new OpenAIImageModel(provider, "gpt-image-99").MaxImagesPerCall);
        Assert.Equal(1, new OpenAIImageModel(provider, "unknown-model").MaxImagesPerCall);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/image/openai-image-model.test.ts::doGenerate::should not include response_format for gpt-image-1",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task OmitsResponseFormatForGptImage1()
    {
        await AssertNoResponseFormat("gpt-image-1");
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/image/openai-image-model.test.ts::doGenerate::should not include response_format for gpt-image-2",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task OmitsResponseFormatForGptImage2()
    {
        await AssertNoResponseFormat("gpt-image-2");
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/image/openai-image-model.test.ts::doGenerate::should not include response_format for chatgpt-image-latest",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task OmitsResponseFormatForChatgptImage()
    {
        await AssertNoResponseFormat("chatgpt-image-latest");
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/image/openai-image-model.test.ts::doGenerate::should include response_format for dall-e-3",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task IncludesResponseFormatForDallE3()
    {
        var capture = await Image(
            "dall-e-3",
            new OpenAIImageCall("A cute baby sea otter") { Count = 1, Size = "1024x1024" }
        );
        Assert.Equal(
            "b64_json",
            JsonNode.Parse(capture.Body)!["response_format"]!.GetValue<string>()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/image/openai-image-model.test.ts::doGenerate::should distribute input token details evenly across images",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task DistributesImageTokens()
    {
        var capture = new OpenAICapture
        {
            ResponseJson =
                "{\"data\":[{\"b64_json\":\"AQID\"},{\"b64_json\":\"AQID\"},{\"b64_json\":\"AQID\"}],\"usage\":{\"input_tokens\":222,\"output_tokens\":10,\"total_tokens\":232,\"input_tokens_details\":{\"image_tokens\":194,\"text_tokens\":28}}}",
        };
        var result = await new OpenAIImageModel(
            OpenAITestSupport.Provider(capture),
            "gpt-image-1"
        ).GenerateAsync(new OpenAIImageCall("otter") { Count = 3 }, CancellationToken.None);
        var images = result.ProviderMetadata.GetProperty("openai").GetProperty("images");
        Assert.Equal(64, images[0].GetProperty("imageTokens").GetInt32());
        Assert.Equal(64, images[1].GetProperty("imageTokens").GetInt32());
        Assert.Equal(66, images[2].GetProperty("imageTokens").GetInt32());
        Assert.Equal(9, images[0].GetProperty("textTokens").GetInt32());
        Assert.Equal(9, images[1].GetProperty("textTokens").GetInt32());
        Assert.Equal(10, images[2].GetProperty("textTokens").GetInt32());
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/image/openai-image-model.test.ts::doGenerate - image editing::should call /images/edits endpoint when files are provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task CallsImageEdits()
    {
        var capture = new OpenAICapture { ResponseJson = "{\"data\":[{\"b64_json\":\"AQID\"}]}" };
        await new OpenAIImageModel(
            OpenAITestSupport.Provider(capture),
            "gpt-image-1"
        ).GenerateAsync(
            new OpenAIImageCall("edit")
            {
                Files = new[]
                {
                    new OpenAIImageFile(new byte[] { 1, 2, 3 }, "image/png", "otter.png"),
                },
            },
            CancellationToken.None
        );
        Assert.Contains("/images/edits", capture.Uri, StringComparison.Ordinal);
        Assert.Contains(capture.Parts, part => part.Name == "image" && part.FileName == "blob");
        Assert.Contains(capture.Parts, part =>
            part.Name == "prompt" && Encoding.UTF8.GetString(part.Data) == "edit"
        );
    }

    [Fact]
    [UpstreamTest(
        ImageTests + "doGenerate::should pass headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PassesImageHeaders()
    {
        var capture = new OpenAICapture { ResponseJson = "{\"data\":[{\"b64_json\":\"AQID\"}]}" };
        await new OpenAIImageModel(StandardProvider(capture), "dall-e-3").GenerateAsync(
            new OpenAIImageCall("A cute baby sea otter")
            {
                Size = "1024x1024",
                ProviderOptions = OperationJson.ToDictionary(
                    OpenAITestSupport.Json("{\"openai\":{\"style\":\"vivid\"}}")
                ),
                Headers = new Dictionary<string, string?>
                {
                    ["Custom-Request-Header"] = "request-header-value",
                },
            },
            CancellationToken.None
        );
        // HttpClient adds Content-Length and a UTF-8 charset; the upstream test server reports neither.
        var headers = capture
            .Headers.Where(pair =>
                !pair.Key.Equals("User-Agent", StringComparison.OrdinalIgnoreCase)
                && !pair.Key.Equals("Content-Length", StringComparison.OrdinalIgnoreCase)
            )
            .ToDictionary(pair => pair.Key.ToLowerInvariant(), pair => pair.Value);
        headers["content-type"] = MediaTypeHeaderValue.Parse(headers["content-type"]).MediaType!;
        Assert.Equal(
            new Dictionary<string, string>
            {
                ["authorization"] = "Bearer test-api-key",
                ["content-type"] = "application/json",
                ["custom-provider-header"] = "provider-header-value",
                ["custom-request-header"] = "request-header-value",
                ["openai-organization"] = "test-organization",
                ["openai-project"] = "test-project",
            },
            headers
        );
        Assert.Contains(
            "ai-sdk-openai/",
            OpenAITestSupport.Header(capture, "user-agent"),
            StringComparison.Ordinal
        );
    }

    [Fact]
    [UpstreamTest(
        ImageTests + "doGenerate::should use real date when no custom date provider is specified",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task UsesTheCurrentTimeForImages()
    {
        var before = DateTimeOffset.UtcNow;
        var result = await ImageResult(
            "dall-e-3",
            "{\"data\":[{\"b64_json\":\"AQID\"}]}",
            new OpenAIImageCall("A cute baby sea otter") { Size = "1024x1024" }
        );
        Assert.InRange(result.Timestamp, before, DateTimeOffset.UtcNow);
        Assert.Equal("dall-e-3", result.ModelId);
    }

    [Fact]
    [UpstreamTest(
        ImageTests + "doGenerate::should handle null revised_prompt responses",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task IgnoresNullRevisedPrompts()
    {
        var result = await ImageResult(
            "gpt-image-1",
            "{\"created\":1733837122,\"data\":[{\"revised_prompt\":null,\"b64_json\":\"AQID\"}]}",
            new OpenAIImageCall("A cute baby sea otter") { Size = "1024x1024" }
        );
        Assert.Equal(new byte[] { 1, 2, 3 }, result.Images.Single().Data!);
        Assert.Empty(result.Warnings);
        OpenAITestSupport.Equal(
            JsonNode.Parse(result.ProviderMetadata.GetRawText()),
            "{\"openai\":{\"images\":[{\"created\":1733837122}]}}"
        );
    }

    [Fact]
    [UpstreamTest(
        ImageTests + "doGenerate::should return image meta data",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ReturnsImageMetadata()
    {
        const string json =
            "{\"created\":1770935200,\"size\":\"1024x1024\",\"quality\":\"high\",\"background\":\"opaque\",\"output_format\":\"png\",\"data\":[{\"revised_prompt\":\"A small and adorable baby sea otter.\",\"b64_json\":\"AQID\"},{\"b64_json\":\"BAUG\"}]}";
        var result = await ImageResult(
            "dall-e-3",
            json,
            new OpenAIImageCall("A cute baby sea otter")
            {
                Size = "1024x1024",
                ProviderOptions = OperationJson.ToDictionary(
                    OpenAITestSupport.Json("{\"openai\":{\"style\":\"vivid\"}}")
                ),
            }
        );
        OpenAITestSupport.Equal(
            JsonNode.Parse(result.ProviderMetadata.GetRawText()),
            "{\"openai\":{\"images\":["
                + "{\"revisedPrompt\":\"A small and adorable baby sea otter.\",\"created\":1770935200,\"size\":\"1024x1024\",\"quality\":\"high\",\"background\":\"opaque\",\"outputFormat\":\"png\"},"
                + "{\"created\":1770935200,\"size\":\"1024x1024\",\"quality\":\"high\",\"background\":\"opaque\",\"outputFormat\":\"png\"}]}}"
        );
    }

    [Fact]
    [UpstreamTest(
        ImageTests + "doGenerate::should map OpenAI usage to usage",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task MapsImageUsage()
    {
        var result = await ImageResult(
            "gpt-image-1",
            "{\"created\":1733837122,\"data\":[{\"b64_json\":\"AQID\"}],\"usage\":{\"input_tokens\":12,\"output_tokens\":0,\"total_tokens\":12,\"input_tokens_details\":{\"image_tokens\":7,\"text_tokens\":5}}}",
            new OpenAIImageCall("A cute baby sea otter") { Size = "1024x1024" }
        );
        Assert.Equal(12, result.InputTokens);
        Assert.Equal(0, result.OutputTokens);
        Assert.Equal(12, result.TotalTokens);
        var image = result.ProviderMetadata.GetProperty("openai").GetProperty("images")[0];
        Assert.Equal(7, image.GetProperty("imageTokens").GetInt32());
        Assert.Equal(5, image.GetProperty("textTokens").GetInt32());

        var generated = await new OpenAIImageModel(
            OpenAITestSupport.Provider(
                new OpenAICapture
                {
                    ResponseJson =
                        "{\"created\":1733837122,\"data\":[{\"b64_json\":\"AQID\"}],\"usage\":{\"input_tokens\":12,\"output_tokens\":0,\"total_tokens\":12}}",
                }
            ),
            "gpt-image-1"
        ).DoGenerateAsync(
            new ImageCallOptions("A cute baby sea otter") { Size = "1024x1024" },
            CancellationToken.None
        );
        Assert.Equal(12, generated.Usage!.InputTokens);
        Assert.Equal(0, generated.Usage.OutputTokens);
        Assert.Equal(12, generated.Usage.TotalTokens);
    }

    [Fact]
    [UpstreamTest(
        ImageTests + "doGenerate - image editing > %s quality::should pass %s quality",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PassesGptImageEditQualities()
    {
        foreach (var modelId in new[] { "gpt-image-2.5-flare", "gpt-image-2.5-sunburst" })
        {
            foreach (var quality in new[] { "xhigh", "max" })
            {
                var fields = await EditFields(
                    modelId,
                    new OpenAIImageCall("A cute baby sea otter")
                    {
                        Size = "1024x1024",
                        Files = new[] { Png() },
                        ProviderOptions = OperationJson.ToDictionary(
                            OpenAITestSupport.Json("{\"openai\":{\"quality\":\"" + quality + "\"}}")
                        ),
                    }
                );
                Assert.Equal(modelId, fields["model"]);
                Assert.Equal(quality, fields["quality"]);
            }
        }
    }

    [Fact]
    [UpstreamTest(
        ImageTests
            + "doGenerate - image editing::should send image as form data with Uint8Array input",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task SendsEditFormFields()
    {
        var capture = new OpenAICapture { ResponseJson = "{\"data\":[{\"b64_json\":\"AQID\"}]}" };
        await new OpenAIImageModel(
            OpenAITestSupport.Provider(capture),
            "gpt-image-1"
        ).GenerateAsync(
            new OpenAIImageCall("A cute baby sea otter")
            {
                Size = "1024x1024",
                Files = new[] { Png() },
            },
            CancellationToken.None
        );
        var fields = Fields(capture);
        Assert.Equal("gpt-image-1", fields["model"]);
        Assert.Equal("A cute baby sea otter", fields["prompt"]);
        Assert.Equal("1", fields["n"]);
        Assert.Equal("1024x1024", fields["size"]);
        var image = Assert.Single(capture.Parts, part => part.Name == "image");
        Assert.Equal(new byte[] { 137, 80, 78, 71 }, image.Data);
        Assert.Equal("image/png", image.MediaType);
        Assert.Equal("blob", image.FileName);
    }

    [Fact]
    [UpstreamTest(
        ImageTests + "doGenerate - image editing::should send multiple images as form data array",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task SendsSeveralEditImagesAsAnArray()
    {
        var capture = new OpenAICapture { ResponseJson = "{\"data\":[{\"b64_json\":\"AQID\"}]}" };
        await new OpenAIImageModel(
            OpenAITestSupport.Provider(capture),
            "gpt-image-1"
        ).GenerateAsync(
            new OpenAIImageCall("A cute baby sea otter")
            {
                Files = new[]
                {
                    Png(),
                    new OpenAIImageFile(
                        new byte[] { 255, 216, 255, 224 },
                        "image/jpeg",
                        "image.jpg"
                    ),
                },
            },
            CancellationToken.None
        );
        Assert.Equal(
            ["blob", "blob"],
            capture.Parts.Where(part => part.Name == "image[]").Select(part => part.FileName)
        );
        Assert.DoesNotContain(capture.Parts, part => part.Name == "image");
    }

    [Fact]
    [UpstreamTest(
        ImageTests + "doGenerate - image editing::should pass provider options in form data",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PassesEditProviderOptions()
    {
        var fields = await EditFields(
            "gpt-image-1",
            new OpenAIImageCall("A cute baby sea otter")
            {
                Size = "1024x1024",
                Files = new[] { Png() },
                ProviderOptions = OperationJson.ToDictionary(
                    OpenAITestSupport.Json(
                        "{\"openai\":{\"quality\":\"high\",\"background\":\"transparent\"}}"
                    )
                ),
            }
        );
        Assert.Equal("high", fields["quality"]);
        Assert.Equal("transparent", fields["background"]);
    }

    [Fact]
    [UpstreamTest(
        ImageTests
            + "doGenerate - image editing::should map provider options to snake_case for /images/edits",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task MapsEditProviderOptions()
    {
        var fields = await EditFields(
            "gpt-image-1",
            new OpenAIImageCall("A cute baby sea otter")
            {
                Size = "1024x1024",
                Files = new[] { Png() },
                ProviderOptions = OperationJson.ToDictionary(
                    OpenAITestSupport.Json(
                        "{\"openai\":{\"inputFidelity\":\"high\",\"outputFormat\":\"webp\",\"outputCompression\":80,\"user\":\"user-123\"}}"
                    )
                ),
            }
        );
        Assert.Equal("high", fields["input_fidelity"]);
        Assert.Equal("webp", fields["output_format"]);
        Assert.Equal("80", fields["output_compression"]);
        Assert.Equal("user-123", fields["user"]);
    }

    [Fact]
    [UpstreamTest(
        ImageTests + "doGenerate - image editing::should extract the edited images from response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ExtractsEditedImages()
    {
        var result = await ImageResult(
            "gpt-image-1",
            "{\"data\":[{\"b64_json\":\"BAUG\"}]}",
            new OpenAIImageCall("A cute baby sea otter") { Files = new[] { Png() } }
        );
        Assert.Equal(new byte[] { 4, 5, 6 }, result.Images.Single().Data!);
    }

    [Fact]
    [UpstreamTest(
        ImageTests
            + "doGenerate - image editing::should include response metadata for edited images",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RecordsEditResponseMetadata()
    {
        var capture = new OpenAICapture { ResponseJson = "{\"data\":[{\"b64_json\":\"AQID\"}]}" };
        capture.ResponseHeaders["x-request-id"] = "edit-request-id";
        var stamp = new DateTimeOffset(2024, 3, 15, 12, 0, 0, TimeSpan.Zero);
        var result = await new OpenAIImageModel(
            OpenAITestSupport.Provider(capture),
            "gpt-image-1",
            () => stamp
        ).GenerateAsync(
            new OpenAIImageCall("A cute baby sea otter") { Files = new[] { Png() } },
            CancellationToken.None
        );
        Assert.Equal(stamp, result.Timestamp);
        Assert.Equal("gpt-image-1", result.ModelId);
        Assert.Equal("edit-request-id", result.Headers["x-request-id"]);
    }

    [Fact]
    [UpstreamTest(
        ImageTests
            + "doGenerate - image editing::should return warnings for unsupported settings in edit mode",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task WarnsForEditAspectRatioAndSeed()
    {
        var result = await ImageResult(
            "gpt-image-1",
            "{\"data\":[{\"b64_json\":\"AQID\"}]}",
            new OpenAIImageCall("A cute baby sea otter")
            {
                Size = "1024x1024",
                AspectRatio = "16:9",
                Seed = 42,
                Files = new[] { Png() },
            }
        );
        Assert.Equal(2, result.Warnings.Count);
        Assert.Equal("aspectRatio", result.Warnings[0].Feature);
        Assert.Equal(
            "This model does not support aspect ratio. Use `size` instead.",
            result.Warnings[0].Details
        );
        Assert.Equal("seed", result.Warnings[1].Feature);
        Assert.Null(result.Warnings[1].Details);
    }

    [Fact]
    [UpstreamTest(
        ImageTests
            + "doGenerate - image editing::should return usage information for edited images",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task MapsEditUsage()
    {
        var result = await ImageResult(
            "gpt-image-1",
            "{\"created\":1733837122,\"data\":[{\"b64_json\":\"AQID\"}],\"usage\":{\"input_tokens\":25,\"output_tokens\":0,\"total_tokens\":25}}",
            new OpenAIImageCall("A cute baby sea otter") { Files = new[] { Png() } }
        );
        Assert.Equal(25, result.InputTokens);
        Assert.Equal(0, result.OutputTokens);
        Assert.Equal(25, result.TotalTokens);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/speech/openai-speech-model.test.ts::doGenerate::should pass the model and text",
        Coverage = UpstreamCoverage.Covered
    )]
    public void PassesSpeechModelAndText()
    {
        var prepared = OpenAISpeechModel.Prepare(
            "tts-1",
            new OpenAISpeechCall("Hello from the AI SDK!")
        );
        OpenAITestSupport.Equal(
            prepared.Body,
            "{\"model\":\"tts-1\",\"input\":\"Hello from the AI SDK!\",\"voice\":\"alloy\",\"response_format\":\"mp3\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/speech/openai-speech-model.test.ts::doGenerate::should pass options",
        Coverage = UpstreamCoverage.Covered
    )]
    public void PassesSpeechOptions()
    {
        var prepared = OpenAISpeechModel.Prepare(
            "tts-1",
            new OpenAISpeechCall("Hello from the AI SDK!")
            {
                Voice = "nova",
                Speed = 1.5,
                OutputFormat = "opus",
            }
        );
        Assert.Equal("nova", prepared.Body["voice"]!.GetValue<string>());
        Assert.Equal(1.5, prepared.Body["speed"]!.GetValue<double>());
        Assert.Equal("opus", prepared.Body["response_format"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/speech/openai-speech-model.test.ts::doGenerate::should preserve top-level options that provider options do not override",
        Coverage = UpstreamCoverage.Covered
    )]
    public void PreservesSpeechSpeed()
    {
        var prepared = OpenAISpeechModel.Prepare(
            "tts-1",
            new OpenAISpeechCall("Hello")
            {
                Speed = 1.5,
                ProviderOptions = OperationJson.ToDictionary(
                    OpenAITestSupport.Json("{\"instructions\":\"speak slowly\"}")
                ),
            }
        );
        Assert.Equal(1.5, prepared.Body["speed"]!.GetValue<double>());
        Assert.Equal("speak slowly", prepared.Body["instructions"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/speech/openai-speech-model.test.ts::doGenerate::should return audio data with correct content type",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ReturnsSpeechAudio()
    {
        var audio = new byte[100];
        var capture = new OpenAICapture { ResponseBytes = audio, ResponseMediaType = "audio/mpeg" };
        var result = await new OpenAISpeechModel(
            OpenAITestSupport.Provider(capture),
            "tts-1"
        ).GenerateAsync(new OpenAISpeechCall("Hello"), CancellationToken.None);
        Assert.Equal(audio, result.Audio);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/speech/openai-speech-model.test.ts::doGenerate::should include warnings if any are generated",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task IncludesEmptySpeechWarnings()
    {
        var capture = new OpenAICapture { ResponseBytes = new byte[] { 1 } };
        var result = await new OpenAISpeechModel(
            OpenAITestSupport.Provider(capture),
            "tts-1"
        ).GenerateAsync(new OpenAISpeechCall("Hello"), CancellationToken.None);
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/transcription/openai-transcription-model.test.ts::doGenerate::should reject gpt-realtime-whisper for non-streaming transcription",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsRealtimeWhisper()
    {
        await Assert.ThrowsAsync<UnsupportedFunctionalityException>(() =>
            new OpenAITranscriptionModel(
                OpenAITestSupport.Provider(new OpenAICapture()),
                "gpt-realtime-whisper"
            ).TranscribeAsync(
                new OpenAITranscriptionCall(new AudioInput(new byte[] { 1 }, "audio/wav", "a.wav")),
                CancellationToken.None
            )
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/transcription/openai-transcription-model.test.ts::doGenerate::should default whisper-1 to verbose_json response format",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task DefaultsWhisperVerboseJson()
    {
        var fields = await TranscriptionFields("whisper-1", null);
        Assert.Equal("whisper-1", fields["model"][0]);
        Assert.Equal("verbose_json", fields["response_format"][0]);
        Assert.Equal("segment", fields["timestamp_granularities[]"][0]);
        Assert.False(fields.ContainsKey("temperature"));
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/transcription/openai-transcription-model.test.ts::doGenerate::should pass response_format when `providerOptions.openai.timestampGranularities` is set",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PassesWhisperTimestampGranularity()
    {
        var fields = await TranscriptionFields(
            "whisper-1",
            "{\"timestampGranularities\":[\"word\"]}"
        );
        Assert.Equal("verbose_json", fields["response_format"][0]);
        Assert.Equal("0", fields["temperature"][0]);
        Assert.Equal("word", fields["timestamp_granularities[]"][0]);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/transcription/openai-transcription-model.test.ts::doGenerate::should support gpt-4o-transcribe-diarize",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task SupportsDiarizeRequest()
    {
        var fields = await TranscriptionFields("gpt-4o-transcribe-diarize", null);
        Assert.Equal("diarized_json", fields["response_format"][0]);
        Assert.Equal("auto", fields["chunking_strategy"][0]);
        Assert.False(fields.ContainsKey("temperature"));

        var capture = new OpenAICapture
        {
            ResponseJson =
                "{\"task\":\"transcribe\",\"duration\":3.2,\"text\":\"Hello from Alice. Hello from Bob.\",\"segments\":["
                + "{\"type\":\"transcript.text.segment\",\"id\":\"seg_1\",\"start\":0,\"end\":1.5,\"text\":\"Hello from Alice.\",\"speaker\":\"A\"},"
                + "{\"type\":\"transcript.text.segment\",\"id\":\"seg_2\",\"start\":1.5,\"end\":3.2,\"text\":\"Hello from Bob.\",\"speaker\":\"B\"}]}",
        };
        var call = new OpenAITranscriptionCall(
            new AudioInput(new byte[] { 1, 2, 3 }, "audio/mpeg", "audio.mp3")
        );
        var result = await new OpenAITranscriptionModel(
            OpenAITestSupport.Provider(capture),
            "gpt-4o-transcribe-diarize"
        ).TranscribeAsync(call, CancellationToken.None);
        Assert.Equal("Hello from Alice. Hello from Bob.", result.Text);
        Assert.Equal(3.2, result.DurationInSeconds);
        AssertSegments(
            result.Segments,
            ("Hello from Alice.", 0, 1.5),
            ("Hello from Bob.", 1.5, 3.2)
        );
        OpenAITestSupport.Equal(
            JsonNode.Parse(result.ProviderMetadata!.Value.GetRawText()),
            "{\"openai\":{\"segments\":[{\"text\":\"Hello from Alice.\",\"startSecond\":0,\"endSecond\":1.5,\"speaker\":\"A\"},{\"text\":\"Hello from Bob.\",\"startSecond\":1.5,\"endSecond\":3.2,\"speaker\":\"B\"}]}}"
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/transcription/openai-transcription-model.test.ts::doGenerate::should pass diarization response format and chunking strategy provider options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PassesDiarizeOptions()
    {
        var fields = await TranscriptionFields(
            "gpt-4o-transcribe-diarize",
            "{\"responseFormat\":\"json\",\"chunkingStrategy\":\"auto\"}"
        );
        Assert.Equal("json", fields["response_format"][0]);
        Assert.Equal("auto", fields["chunking_strategy"][0]);
        Assert.Equal("0", fields["temperature"][0]);
        Assert.False(fields.ContainsKey("timestamp_granularities[]"));
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/transcription/openai-transcription-model.test.ts::doGenerate::should serialize a server VAD chunking strategy",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task SerializesServerVad()
    {
        var fields = await TranscriptionFields(
            "gpt-4o-transcribe-diarize",
            "{\"chunkingStrategy\":{\"type\":\"server_vad\",\"threshold\":0.7,\"prefixPaddingMs\":400,\"silenceDurationMs\":300}}"
        );
        Assert.Equal(
            "{\"type\":\"server_vad\",\"threshold\":0.7,\"prefix_padding_ms\":400,\"silence_duration_ms\":300}",
            fields["chunking_strategy"][0]
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/transcription/openai-transcription-model.test.ts::doGenerate::should pass headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task TranscriptionPassesHeaders()
    {
        var capture = new OpenAICapture { ResponseJson = "{\"text\":\"Hello\"}" };
        var call = new OpenAITranscriptionCall(TranscriptionAudio())
        {
            Headers = new Dictionary<string, string?>
            {
                ["Custom-Request-Header"] = "request-header-value",
            },
        };
        await new OpenAITranscriptionModel(StandardProvider(capture), "whisper-1").TranscribeAsync(
            call,
            CancellationToken.None
        );
        Assert.Equal("Bearer test-api-key", capture.Headers["Authorization"]);
        Assert.StartsWith(
            "multipart/form-data; boundary=",
            capture.Headers["Content-Type"],
            StringComparison.Ordinal
        );
        Assert.Equal("provider-header-value", capture.Headers["Custom-Provider-Header"]);
        Assert.Equal("request-header-value", capture.Headers["Custom-Request-Header"]);
        Assert.Equal("test-organization", capture.Headers["OpenAI-Organization"]);
        Assert.Equal("test-project", capture.Headers["OpenAI-Project"]);
        Assert.Contains(
            OpenAIProvider.UserAgentSuffix,
            capture.Headers["User-Agent"],
            StringComparison.Ordinal
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/transcription/openai-transcription-model.test.ts::doGenerate::should include response data with timestamp, modelId and headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task TranscriptionRecordsTimestampModelAndHeaders()
    {
        var capture = new OpenAICapture { ResponseJson = "{\"text\":\"Hello\"}" };
        capture.ResponseHeaders["x-request-id"] = "test-request-id";
        capture.ResponseHeaders["x-ratelimit-remaining"] = "123";
        var result = await Transcribe(capture, null);
        Assert.Equal(DateTimeOffset.UnixEpoch, result.Response.Timestamp);
        Assert.Equal("whisper-1", result.Response.ModelId);
        Assert.StartsWith(
            "application/json",
            result.Response.Headers["content-type"],
            StringComparison.Ordinal
        );
        Assert.Equal("test-request-id", result.Response.Headers["x-request-id"]);
        Assert.Equal("123", result.Response.Headers["x-ratelimit-remaining"]);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/transcription/openai-transcription-model.test.ts::doGenerate::should use real date when no custom date provider is specified",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task TranscriptionUsesTheInjectedClock()
    {
        var result = await Transcribe(
            new OpenAICapture { ResponseJson = "{\"text\":\"Hello\"}" },
            null
        );
        Assert.Equal(DateTimeOffset.UnixEpoch, result.Response.Timestamp);
        Assert.Equal("whisper-1", result.Response.ModelId);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/transcription/openai-transcription-model.test.ts::doGenerate::should pass timestamp_granularities when specified",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PassesSegmentTimestampGranularity()
    {
        var fields = await TranscriptionFields(
            "whisper-1",
            "{\"timestampGranularities\":[\"segment\"]}"
        );
        Assert.Equal(
            new[] { "model", "response_format", "temperature", "timestamp_granularities[]" },
            fields.Keys.Where(key => key != "file").OrderBy(key => key, StringComparer.Ordinal)
        );
        Assert.Equal("whisper-1", fields["model"][0]);
        Assert.Equal("verbose_json", fields["response_format"][0]);
        Assert.Equal("0", fields["temperature"][0]);
        Assert.Equal("segment", Assert.Single(fields["timestamp_granularities[]"]));
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/transcription/openai-transcription-model.test.ts::doGenerate::should work when no words, language, or duration are returned",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task TranscriptionWorksWithOnlyText()
    {
        const string Body =
            "{\"task\":\"transcribe\",\"text\":\"Hello from the Vercel AI SDK!\",\"_request_id\":\"req_1234\"}";
        var result = await Transcribe(new OpenAICapture { ResponseJson = Body }, null);
        Assert.Equal("Hello from the Vercel AI SDK!", result.Text);
        Assert.Empty(result.Segments);
        Assert.Null(result.Language);
        Assert.Null(result.DurationInSeconds);
        Assert.Null(result.ProviderMetadata);
        Assert.Equal(Body, result.Response.Body);
        Assert.Equal(
            Encoding.UTF8.GetByteCount(Body).ToString(CultureInfo.InvariantCulture),
            result.Response.Headers["content-length"]
        );
        Assert.StartsWith(
            "application/json",
            result.Response.Headers["content-type"],
            StringComparison.Ordinal
        );
        Assert.Equal("whisper-1", result.Response.ModelId);
        Assert.Equal(DateTimeOffset.UnixEpoch, result.Response.Timestamp);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/transcription/openai-transcription-model.test.ts::doGenerate::should parse segments when provided in response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task TranscriptionParsesSegments()
    {
        var capture = new OpenAICapture
        {
            ResponseJson =
                "{\"task\":\"transcribe\",\"text\":\"Hello world. How are you?\",\"segments\":["
                + "{\"id\":0,\"seek\":0,\"start\":0.0,\"end\":2.5,\"text\":\"Hello world.\",\"tokens\":[1234,5678],\"temperature\":0.0,\"avg_logprob\":-0.5,\"compression_ratio\":1.2,\"no_speech_prob\":0.1},"
                + "{\"id\":1,\"seek\":250,\"start\":2.5,\"end\":5.0,\"text\":\" How are you?\",\"tokens\":[9012,3456],\"temperature\":0.0,\"avg_logprob\":-0.6,\"compression_ratio\":1.1,\"no_speech_prob\":0.05}],"
                + "\"language\":\"en\",\"duration\":5.0,\"_request_id\":\"req_1234\"}",
        };
        var result = await Transcribe(capture, "{\"timestampGranularities\":[\"segment\"]}");
        AssertSegments(result.Segments, ("Hello world.", 0, 2.5), (" How are you?", 2.5, 5));
        Assert.Equal("Hello world. How are you?", result.Text);
        Assert.Equal(5.0, result.DurationInSeconds);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/transcription/openai-transcription-model.test.ts::doGenerate::should fallback to words when segments are not available",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task TranscriptionFallsBackToWords()
    {
        var capture = new OpenAICapture
        {
            ResponseJson =
                "{\"task\":\"transcribe\",\"text\":\"Hello world\",\"words\":[{\"word\":\"Hello\",\"start\":0.0,\"end\":1.0},{\"word\":\"world\",\"start\":1.0,\"end\":2.0}],\"language\":\"en\",\"duration\":2.0,\"_request_id\":\"req_1234\"}",
        };
        var result = await Transcribe(capture, "{\"timestampGranularities\":[\"word\"]}");
        AssertSegments(result.Segments, ("Hello", 0, 1), ("world", 1, 2));
        AssertSegments(result.Words!, ("Hello", 0, 1), ("world", 1, 2));
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/transcription/openai-transcription-model.test.ts::doGenerate::should handle empty segments array",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task TranscriptionHandlesEmptySegments()
    {
        var capture = new OpenAICapture
        {
            ResponseJson =
                "{\"task\":\"transcribe\",\"text\":\"Hello world\",\"segments\":[],\"language\":\"en\",\"duration\":2.0,\"_request_id\":\"req_1234\"}",
        };
        var result = await Transcribe(capture, null);
        Assert.Empty(result.Segments);
        Assert.Equal("Hello world", result.Text);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/transcription/openai-transcription-model.test.ts::doGenerate::should handle segments with missing optional fields",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task TranscriptionHandlesSegmentsWithoutLanguageOrDuration()
    {
        var capture = new OpenAICapture
        {
            ResponseJson =
                "{\"task\":\"transcribe\",\"text\":\"Test\",\"segments\":[{\"id\":0,\"seek\":0,\"start\":0.0,\"end\":1.0,\"text\":\"Test\",\"tokens\":[1234],\"temperature\":0.0,\"avg_logprob\":-0.5,\"compression_ratio\":1.0,\"no_speech_prob\":0.1}],\"_request_id\":\"req_1234\"}",
        };
        var result = await Transcribe(capture, null);
        AssertSegments(result.Segments, ("Test", 0, 1));
        Assert.Null(result.Language);
        Assert.Null(result.DurationInSeconds);
    }

    [Fact]
    public async Task TranscriptionMapsKnownLanguageNames()
    {
        var result = await Transcribe(
            new OpenAICapture { ResponseJson = "{\"text\":\"Hola\",\"language\":\"spanish\"}" },
            null
        );
        Assert.Equal("es", result.Language);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/transcription/openai-transcription-model.test.ts::doGenerate::should extract the transcription text",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ExtractsTranscriptionText()
    {
        var capture = new OpenAICapture
        {
            ResponseBytes = System.Text.Encoding.UTF8.GetBytes("{\"text\":\"Hello\"}"),
            ResponseMediaType = "application/json",
        };
        var result = await new OpenAITranscriptionModel(
            OpenAITestSupport.Provider(capture),
            "whisper-1"
        ).TranscribeAsync(
            new OpenAITranscriptionCall(new AudioInput(new byte[] { 1 }, "audio/wav", "a.wav")),
            CancellationToken.None
        );
        Assert.Equal("Hello", result.Text);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/skills/openai-skills.test.ts::OpenAISkills > uploadSkill::should send files as multipart form data",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task UploadsSkillFiles()
    {
        var capture = SkillFixture();
        await new OpenAISkillStore(OpenAITestSupport.Provider(capture)).UploadAsync(
            new[]
            {
                new OpenAISkillFile(
                    "SKILL.md",
                    System.Text.Encoding.UTF8.GetBytes("# Skill"),
                    "text/markdown"
                ),
            },
            null,
            CancellationToken.None
        );
        Assert.Contains("/skills", capture.Uri, StringComparison.Ordinal);
        var part = Assert.Single(capture.Parts, part => part.Name == "files[]");
        Assert.Equal("SKILL.md", part.FileName);
        Assert.Equal("application/octet-stream", part.MediaType);

        // a quote, non-ASCII text and an empty name are written as FormData writes them
        await new OpenAISkillStore(OpenAITestSupport.Provider(capture)).UploadAsync(
            new[]
            {
                new OpenAISkillFile("caf\u00e9 \"x\".md", new byte[] { 1 }, "text/markdown"),
                new OpenAISkillFile(string.Empty, new byte[] { 2 }, "text/markdown"),
            },
            null,
            CancellationToken.None
        );
        Assert.Contains(
            "name=\"files[]\"; filename=\"caf\u00e9 %22x%22.md\"\r\n",
            capture.Body,
            StringComparison.Ordinal
        );
        Assert.Contains(
            "name=\"files[]\"; filename=\"\"\r\n",
            capture.Body,
            StringComparison.Ordinal
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/skills/openai-skills.test.ts::OpenAISkills > uploadSkill::should emit unsupported warning for displayTitle",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task WarnsForSkillDisplayTitle()
    {
        var capture = SkillFixture();
        var result = await new OpenAISkillStore(OpenAITestSupport.Provider(capture)).UploadAsync(
            new[] { new OpenAISkillFile("SKILL.md", new byte[] { 1 }, "text/markdown") },
            "Title",
            CancellationToken.None
        );
        Assert.Equal("displayTitle", result.Warnings[0].Feature);
        Assert.Equal("skill_699fc58f408c8191825d8d06ae75fd5c06de7b381a5db7f5", result.Id);
        Assert.Equal("1", result.LatestVersion);
        Assert.Equal(1772078479, result.CreatedAt);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/skills/openai-skills.test.ts::OpenAISkills > uploadSkill::should return no warnings when displayTitle is not set",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task OmitsSkillWarnings()
    {
        var capture = SkillFixture();
        var result = await new OpenAISkillStore(OpenAITestSupport.Provider(capture)).UploadAsync(
            new[] { new OpenAISkillFile("SKILL.md", new byte[] { 1 }, "text/markdown") },
            null,
            CancellationToken.None
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/skills/openai-skills.test.ts::OpenAISkills > uploadSkill::should pass authorization headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PassesSkillAuthorization()
    {
        var capture = SkillFixture();
        await new OpenAISkillStore(OpenAITestSupport.Provider(capture)).UploadAsync(
            new[] { SkillSourceFile() },
            null,
            CancellationToken.None
        );
        Assert.Equal("Bearer test-api-key", OpenAITestSupport.Header(capture, "Authorization"));
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/skills/openai-skills.test.ts::OpenAISkills > uploadSkill::should map response to providerReference",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task MapsSkillUploadResponse()
    {
        var result = await new OpenAISkillStore(
            OpenAITestSupport.Provider(SkillFixture())
        ).UploadAsync(new[] { SkillSourceFile() }, null, CancellationToken.None);
        Assert.Equal("skill_699fc58f408c8191825d8d06ae75fd5c06de7b381a5db7f5", result.Id);
        Assert.Equal("test-capture-skill", result.Name);
        Assert.Equal("A test skill for fixture capture", result.Description);
        Assert.Equal("1", result.LatestVersion);
        Assert.Equal("1", result.DefaultVersion);
        Assert.Equal(1772078479, result.CreatedAt);
        Assert.Null(result.UpdatedAt);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/skills/openai-skills.test.ts::OpenAISkills > uploadSkill::should handle Uint8Array file content",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task UploadsBinarySkillFiles()
    {
        var capture = SkillFixture();
        var result = await new OpenAISkillStore(OpenAITestSupport.Provider(capture)).UploadAsync(
            new[]
            {
                new OpenAISkillFile(
                    "data.bin",
                    new byte[] { 0x48, 0x65, 0x6c, 0x6c, 0x6f },
                    "application/octet-stream"
                ),
            },
            null,
            CancellationToken.None
        );
        Assert.Equal("skill_699fc58f408c8191825d8d06ae75fd5c06de7b381a5db7f5", result.Id);
        var part = Assert.Single(capture.Parts, part => part.Name == "files[]");
        Assert.Equal("data.bin", part.FileName);
        Assert.Equal(new byte[] { 0x48, 0x65, 0x6c, 0x6c, 0x6f }, part.Data);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/embedding/openai-embedding-model.test.ts::doEmbed::should expose the raw response headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ExposesEmbeddingResponseHeaders()
    {
        var capture = EmbeddingFixture();
        capture.ResponseHeaders["test-header"] = "test-value";
        var result = await new OpenAIEmbeddingModel(
            OpenAITestSupport.Provider(capture),
            "text-embedding-3-large"
        ).EmbedAsync(EmbeddingValues, null, null, null, CancellationToken.None);
        Assert.Equal(
            new Dictionary<string, string>
            {
                ["content-length"] = "327",
                ["content-type"] = "application/json",
                ["test-header"] = "test-value",
            },
            result.Headers.ToDictionary(pair => pair.Key.ToLowerInvariant(), pair => pair.Value)
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/embedding/openai-embedding-model.test.ts::doEmbed::should expose the raw response body",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ExposesEmbeddingResponseBody()
    {
        var result = await new OpenAIEmbeddingModel(
            OpenAITestSupport.Provider(EmbeddingFixture()),
            "text-embedding-3-large"
        ).EmbedAsync(EmbeddingValues, null, null, null, CancellationToken.None);
        OpenAITestSupport.Equal(JsonNode.Parse(result.RawBody), EmbeddingFixtureJson);
        Assert.Equal(
            new Dictionary<string, string>
            {
                ["content-length"] = "327",
                ["content-type"] = "application/json",
            },
            result.Headers.ToDictionary(pair => pair.Key.ToLowerInvariant(), pair => pair.Value)
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/embedding/openai-embedding-model.test.ts::doEmbed::should pass headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PassesEmbeddingHeaders()
    {
        var capture = EmbeddingFixture();
        await new OpenAIEmbeddingModel(
            StandardProvider(capture),
            "text-embedding-3-large"
        ).EmbedAsync(
            EmbeddingValues,
            null,
            null,
            new Dictionary<string, string?> { ["Custom-Request-Header"] = "request-header-value" },
            CancellationToken.None
        );
        // HttpClient adds Content-Length and a UTF-8 charset; the upstream test server reports neither.
        var headers = capture
            .Headers.Where(pair =>
                !pair.Key.Equals("User-Agent", StringComparison.OrdinalIgnoreCase)
                && !pair.Key.Equals("Content-Length", StringComparison.OrdinalIgnoreCase)
            )
            .ToDictionary(pair => pair.Key.ToLowerInvariant(), pair => pair.Value);
        headers["content-type"] = MediaTypeHeaderValue.Parse(headers["content-type"]).MediaType!;
        Assert.Equal(
            new Dictionary<string, string>
            {
                ["authorization"] = "Bearer test-api-key",
                ["content-type"] = "application/json",
                ["custom-provider-header"] = "provider-header-value",
                ["custom-request-header"] = "request-header-value",
                ["openai-organization"] = "test-organization",
                ["openai-project"] = "test-project",
            },
            headers
        );
        Assert.Contains(
            OpenAIProvider.UserAgentSuffix,
            OpenAITestSupport.Header(capture, "user-agent"),
            StringComparison.Ordinal
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/image/openai-image-model.test.ts::doGenerate::should not include response_format for future gpt-image models",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task OmitsResponseFormatForFutureGptImage()
    {
        var capture = await Image(
            "gpt-image-99",
            new OpenAIImageCall("A cute baby sea otter") { Count = 1, Size = "1024x1024" }
        );
        OpenAITestSupport.Equal(
            JsonNode.Parse(capture.Body),
            "{\"model\":\"gpt-image-99\",\"prompt\":\"A cute baby sea otter\",\"n\":1,\"size\":\"1024x1024\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/image/openai-image-model.test.ts::doGenerate::should not include response_format for date-suffixed gpt-image model IDs (Azure deployment names)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task OmitsResponseFormatForDatedGptImage()
    {
        var capture = await Image(
            "gpt-image-1.5-2025-12-16",
            new OpenAIImageCall("A cute baby sea otter") { Count = 1, Size = "1024x1024" }
        );
        OpenAITestSupport.Equal(
            JsonNode.Parse(capture.Body),
            "{\"model\":\"gpt-image-1.5-2025-12-16\",\"prompt\":\"A cute baby sea otter\",\"n\":1,\"size\":\"1024x1024\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/image/openai-image-model.test.ts::doGenerate::should include response data with timestamp, modelId and headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RecordsImageTimestamp()
    {
        var capture = new OpenAICapture { ResponseJson = "{\"data\":[{\"b64_json\":\"AQID\"}]}" };
        capture.ResponseHeaders["x-request-id"] = "test-request-id";
        capture.ResponseHeaders["x-ratelimit-remaining"] = "123";
        var stamp = new DateTimeOffset(2024, 3, 15, 12, 0, 0, TimeSpan.Zero);
        var model = new OpenAIImageModel(OpenAITestSupport.Provider(capture), "dall-e-3", () =>
            stamp
        );
        var result = await model.GenerateAsync(
            new OpenAIImageCall("A cute baby sea otter") { Count = 1, Size = "1024x1024" },
            CancellationToken.None
        );
        Assert.Equal(stamp, result.Timestamp);
        Assert.Equal("dall-e-3", result.ModelId);
        Assert.Contains(
            "application/json",
            result.Headers["content-type"],
            StringComparison.Ordinal
        );
        Assert.Equal("test-request-id", result.Headers["x-request-id"]);
        Assert.Equal("123", result.Headers["x-ratelimit-remaining"]);

        var generated = await model.DoGenerateAsync(
            new ImageCallOptions("A cute baby sea otter") { Size = "1024x1024" },
            CancellationToken.None
        );
        Assert.Equal(stamp, generated.Response!.Timestamp);
        Assert.Equal("dall-e-3", generated.Response.ModelId);
        Assert.Equal("test-request-id", generated.Response.Headers["x-request-id"]);
        Assert.Equal("123", generated.Response.Headers["x-ratelimit-remaining"]);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/speech/openai-speech-model.test.ts::doGenerate::should pass provider options",
        Coverage = UpstreamCoverage.Covered
    )]
    public void PassesSpeechProviderOptions()
    {
        var prepared = OpenAISpeechModel.Prepare(
            "tts-1",
            new OpenAISpeechCall("Hello from the AI SDK!")
            {
                Speed = 1.5,
                ProviderOptions = OperationJson.ToDictionary(
                    OpenAITestSupport.Json("{\"speed\":0.75,\"instructions\":\"Speak slowly.\"}")
                ),
            }
        );
        Assert.Equal(0.75, prepared.Body["speed"]!.GetValue<double>());
        Assert.Equal("Speak slowly.", prepared.Body["instructions"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/speech/openai-speech-model.test.ts::doGenerate::should pass headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PassesSpeechHeaders()
    {
        var capture = new OpenAICapture { ResponseBytes = new byte[] { 1 } };
        await new OpenAISpeechModel(StandardProvider(capture), "tts-1").GenerateAsync(
            new OpenAISpeechCall("Hello from the AI SDK!")
            {
                Headers = new Dictionary<string, string?>
                {
                    ["Custom-Request-Header"] = "request-header-value",
                },
            },
            CancellationToken.None
        );
        OpenAITestSupport.AssertStandardHeaders(capture);
        Assert.Contains(
            OpenAIProvider.UserAgentSuffix,
            OpenAITestSupport.Header(capture, "user-agent"),
            StringComparison.Ordinal
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/speech/openai-speech-model.test.ts::doGenerate::should include response data with timestamp, modelId and headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task IncludesSpeechResponseData()
    {
        var stamp = DateTimeOffset.UnixEpoch;
        var capture = new OpenAICapture
        {
            ResponseBytes = new byte[100],
            ResponseMediaType = "audio/mp3",
        };
        capture.ResponseHeaders["x-request-id"] = "test-request-id";
        capture.ResponseHeaders["x-ratelimit-remaining"] = "123";
        var result = await new OpenAISpeechModel(OpenAITestSupport.Provider(capture), "tts-1", () =>
            stamp
        ).GenerateAsync(new OpenAISpeechCall("Hello from the AI SDK!"), CancellationToken.None);
        Assert.Equal(stamp, result.Timestamp);
        Assert.Equal("tts-1", result.ModelId);
        Assert.Equal("test-request-id", result.Headers["x-request-id"]);
        Assert.Equal("123", result.Headers["x-ratelimit-remaining"]);
        Assert.Equal("audio/mp3", result.Headers["Content-Type"]);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/speech/openai-speech-model.test.ts::doGenerate::should use real date when no custom date provider is specified",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task UsesInjectedSpeechClock()
    {
        var stamp = DateTimeOffset.UnixEpoch;
        var capture = new OpenAICapture { ResponseBytes = new byte[1] };
        var result = await new OpenAISpeechModel(OpenAITestSupport.Provider(capture), "tts-1", () =>
            stamp
        ).GenerateAsync(new OpenAISpeechCall("Hello from the AI SDK!"), CancellationToken.None);
        Assert.Equal(stamp, result.Timestamp);
        Assert.Equal("tts-1", result.ModelId);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/speech/openai-speech-model.test.ts::doGenerate::should handle different audio formats",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ReturnsAudioForEachFormat()
    {
        foreach (var format in new[] { "mp3", "opus", "aac", "flac", "wav", "pcm" })
        {
            var audio = new byte[100];
            var capture = new OpenAICapture
            {
                ResponseBytes = audio,
                ResponseMediaType = "audio/" + format,
            };
            var result = await new OpenAISpeechModel(
                OpenAITestSupport.Provider(capture),
                "tts-1"
            ).GenerateAsync(
                new OpenAISpeechCall("Hello from the AI SDK!")
                {
                    ProviderOptions = OperationJson.ToDictionary(
                        OpenAITestSupport.Json("{\"response_format\":\"" + format + "\"}")
                    ),
                },
                CancellationToken.None
            );
            Assert.Equal(audio, result.Audio);
        }
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/transcription/openai-transcription-model.test.ts::doGenerate::should pass the model",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PassesTranscriptionModel()
    {
        var fields = await TranscriptionFields("whisper-1", null);
        Assert.Equal("whisper-1", fields["model"][0]);
    }

    private static OpenAICapture EmbeddingFixture()
    {
        return new OpenAICapture
        {
            ResponseBytes = Encoding.UTF8.GetBytes(EmbeddingFixtureJson),
            ResponseMediaType = "application/json",
        };
    }

    private static OpenAICapture SkillFixture()
    {
        return new OpenAICapture
        {
            ResponseBytes = Encoding.UTF8.GetBytes(SkillCreateJson),
            ResponseMediaType = "application/json",
        };
    }

    private static OpenAISkillFile SkillSourceFile()
    {
        return new OpenAISkillFile(
            "index.ts",
            Encoding.UTF8.GetBytes("console.log(\"hello\")"),
            "application/octet-stream"
        );
    }

    private static OpenAIProvider StandardProvider(OpenAICapture capture)
    {
        return OpenAITestSupport.Provider(capture, options =>
        {
            options.Organization = "test-organization";
            options.Project = "test-project";
            options.Headers["Custom-Provider-Header"] = "provider-header-value";
        });
    }

    private static async Task<OpenAIEmbeddingCallResult> Embed(
        string json,
        string modelId,
        IReadOnlyList<string> values
    )
    {
        var capture = new OpenAICapture { ResponseJson = json };
        return await new OpenAIEmbeddingModel(OpenAITestSupport.Provider(capture), modelId)
            .EmbedAsync(values, null, null, null, CancellationToken.None)
            .ConfigureAwait(false);
    }

    private static async Task<OpenAICapture> Image(string modelId, OpenAIImageCall call)
    {
        var capture = new OpenAICapture { ResponseJson = "{\"data\":[{\"b64_json\":\"AQID\"}]}" };
        await new OpenAIImageModel(OpenAITestSupport.Provider(capture), modelId)
            .GenerateAsync(call, CancellationToken.None)
            .ConfigureAwait(false);
        return capture;
    }

    private static async Task<OpenAIImageGeneration> ImageResult(
        string modelId,
        string json,
        OpenAIImageCall call
    )
    {
        var capture = new OpenAICapture { ResponseJson = json };
        return await new OpenAIImageModel(OpenAITestSupport.Provider(capture), modelId)
            .GenerateAsync(call, CancellationToken.None)
            .ConfigureAwait(false);
    }

    private static async Task<Dictionary<string, string>> EditFields(
        string modelId,
        OpenAIImageCall call
    )
    {
        var capture = await Image(modelId, call).ConfigureAwait(false);
        return Fields(capture);
    }

    private static Dictionary<string, string> Fields(OpenAICapture capture)
    {
        return capture
            .Parts.Where(part => part.FileName == null)
            .ToDictionary(part => part.Name, part => Encoding.UTF8.GetString(part.Data));
    }

    private static OpenAIImageFile Png()
    {
        return new OpenAIImageFile(new byte[] { 137, 80, 78, 71 }, "image/png", "image.png");
    }

    private static async Task AssertNoResponseFormat(string modelId)
    {
        var capture = await Image(
            modelId,
            new OpenAIImageCall("A cute baby sea otter") { Count = 1, Size = "1024x1024" }
        );
        Assert.Null(JsonNode.Parse(capture.Body)!["response_format"]);
    }

    private static AudioInput TranscriptionAudio()
    {
        return new AudioInput(new byte[] { 1, 2, 3 }, "audio/wav", "audio.wav");
    }

    private static async Task<OpenAITranscriptionResult> Transcribe(
        OpenAICapture capture,
        string? openai
    )
    {
        var call = new OpenAITranscriptionCall(TranscriptionAudio());
        if (openai != null)
        {
            call.ProviderOptions = OperationJson.ToDictionary(
                OpenAITestSupport.Json("{\"openai\":" + openai + "}")
            );
        }

        return await new OpenAITranscriptionModel(
            OpenAITestSupport.Provider(capture),
            "whisper-1",
            () => DateTimeOffset.UnixEpoch
        )
            .TranscribeAsync(call, CancellationToken.None)
            .ConfigureAwait(false);
    }

    private static void AssertSegments(
        IReadOnlyList<TranscriptSegment> actual,
        params (string Text, double Start, double End)[] expected
    )
    {
        Assert.Equal(expected.Length, actual.Count);
        for (var i = 0; i < expected.Length; i++)
        {
            Assert.Equal(expected[i].Text, actual[i].Text);
            Assert.Equal(expected[i].Start, actual[i].StartSecond);
            Assert.Equal(expected[i].End, actual[i].EndSecond);
        }
    }

    private static async Task<Dictionary<string, List<string>>> TranscriptionFields(
        string modelId,
        string? openai
    )
    {
        var model = new OpenAITranscriptionModel(
            OpenAITestSupport.Provider(new OpenAICapture()),
            modelId
        );
        var call = new OpenAITranscriptionCall(
            new AudioInput(new byte[] { 1, 2, 3 }, "audio/wav", "audio.wav")
        );
        if (openai != null)
        {
            call.ProviderOptions = OperationJson.ToDictionary(
                OpenAITestSupport.Json("{\"openai\":" + openai + "}")
            );
        }

        return await OpenAITestSupport.Fields(model.Build(call)).ConfigureAwait(false);
    }
}
