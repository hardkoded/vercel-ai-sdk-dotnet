// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenAI;

namespace Vercel.AI.Tests.Upstream.OpenAI.OpenAIImageModel;

/// <summary>Port of <c>openai-image-model.test.ts</c> &gt; <c>doGenerate - GPT Image 2.6 options</c>.</summary>
public sealed class DoGenerateGptImage26OptionsTests
{
    private const string Id =
        "packages/openai/src/image/openai-image-model.test.ts::doGenerate - GPT Image 2.6 options::";

    private static Task<Vercel.AI.Operations.ImageModelResult> DoGenerateAsync(
        Vercel.AI.OpenAI.OpenAIImageModel model,
        string outputFormat
    ) =>
        model.DoGenerateAsync(
            new Vercel.AI.Operations.ImageModelCall(
                "A cute baby sea otter",
                null,
                null,
                1,
                "1024x1024",
                null,
                null,
                Vercel.AI.Operations.OperationJson.ToDictionary(
                    OpenAITestSupport.Json(
                        "{\"openai\":{\"outputFormat\":\"" + outputFormat + "\"}}"
                    )
                ),
                new Dictionary<string, string>(),
                CancellationToken.None
            ),
            CancellationToken.None
        );

    [Fact]
    [UpstreamTest(
        Id + "should map complexity, gif and safety options for /images/generations",
        Coverage = UpstreamCoverage.Covered,
        Commit = "6549344e0a446c3b87c7c41fc13ab350af776a26"
    )]
    public async Task Should_map_complexity_gif_and_safety_options_for_images_generations()
    {
        var capture = new OpenAICapture { ResponseJson = "{\"data\":[{\"b64_json\":\"AQID\"}]}" };
        var model = new Vercel.AI.OpenAI.OpenAIImageModel(
            OpenAITestSupport.Provider(capture),
            "gpt-image-2.6-flare"
        );

        await model.GenerateAsync(
            new OpenAIImageCall("A cute baby sea otter")
            {
                Count = 1,
                Size = "1024x1024",
                ProviderOptions = Vercel.AI.Operations.OperationJson.ToDictionary(
                    OpenAITestSupport.Json(
                        "{\"openai\":{\"complexity\":\"low\",\"outputFormat\":\"gif\",\"frameCount\":12,\"frameDurationMs\":100,\"safetyIdentifier\":\"hashed-user\"}}"
                    )
                ),
            },
            CancellationToken.None
        );

        OpenAITestSupport.Equal(
            System.Text.Json.Nodes.JsonNode.Parse(capture.Body),
            "{\"model\":\"gpt-image-2.6-flare\",\"prompt\":\"A cute baby sea otter\",\"n\":1,\"size\":\"1024x1024\",\"complexity\":\"low\",\"output_format\":\"gif\",\"frame_count\":12,\"frame_duration_ms\":100,\"safety_identifier\":\"hashed-user\"}"
        );
    }

    private const string SvgCommit = "9d973196b3c4eb556407716a9b1695959edf9d5e";

    private static string SvgBase64(string svg) =>
        Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(svg));

    private static OpenAIImageFile PngFile() =>
        new(new byte[] { 137, 80, 78, 71 }, "image/png", "image.png");

    [Fact]
    [UpstreamTest(
        Id
            + "should map svg outputFormat and svg options for /images/generations and return image/svg+xml mediaTypes and svgUsage",
        Coverage = UpstreamCoverage.Covered,
        Commit = SvgCommit
    )]
    public async Task Should_map_svg_outputFormat_and_svg_options_for_images_generations_and_return_svg_media_types_and_svgUsage()
    {
        var svgBase64 = SvgBase64(
            "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 10 10\"><rect width=\"10\" height=\"10\"/></svg>"
        );
        var capture = new OpenAICapture
        {
            ResponseJson =
                "{\"created\":1770935200,\"data\":[{\"b64_json\":\""
                + svgBase64
                + "\"}],\"output_format\":\"svg\",\"svg_usage\":{\"model\":\"gpt-5.4\",\"input_tokens\":120,\"output_tokens\":450,\"reasoning_tokens\":50,\"total_tokens\":570}}",
        };
        var model = new Vercel.AI.OpenAI.OpenAIImageModel(
            OpenAITestSupport.Provider(capture),
            "gpt-image-2.6-flare"
        );

        var result = await model.GenerateAsync(
            new OpenAIImageCall("A cute baby sea otter")
            {
                Count = 1,
                Size = "1024x1024",
                ProviderOptions = Vercel.AI.Operations.OperationJson.ToDictionary(
                    OpenAITestSupport.Json(
                        "{\"openai\":{\"outputFormat\":\"svg\",\"svg\":{\"model\":\"gpt-5.4\",\"reasoning\":{\"effort\":\"low\"}}}}"
                    )
                ),
            },
            CancellationToken.None
        );

        OpenAITestSupport.Equal(
            System.Text.Json.Nodes.JsonNode.Parse(capture.Body),
            "{\"model\":\"gpt-image-2.6-flare\",\"prompt\":\"A cute baby sea otter\",\"n\":1,\"size\":\"1024x1024\",\"output_format\":\"svg\",\"svg\":{\"model\":\"gpt-5.4\",\"reasoning\":{\"effort\":\"low\"}}}"
        );
        Assert.Equal(svgBase64, Convert.ToBase64String(Assert.Single(result.Images).Data!));
        Assert.Equal("image/svg+xml", Assert.Single(result.Images).MediaType);
        var metadata = result.ProviderMetadata.GetProperty("openai").GetProperty("images")[0];
        Assert.Equal("svg", metadata.GetProperty("outputFormat").GetString());
        var svgUsage = metadata.GetProperty("svgUsage");
        Assert.Equal("gpt-5.4", svgUsage.GetProperty("model").GetString());
        Assert.Equal(120, svgUsage.GetProperty("inputTokens").GetInt32());
        Assert.Equal(450, svgUsage.GetProperty("outputTokens").GetInt32());
        Assert.Equal(50, svgUsage.GetProperty("reasoningTokens").GetInt32());
        Assert.Equal(570, svgUsage.GetProperty("totalTokens").GetInt32());
    }

    [Fact]
    [UpstreamTest(
        Id + "should map svg outputFormat and svg multipart fields for /images/edits",
        Coverage = UpstreamCoverage.Covered,
        Commit = SvgCommit
    )]
    public async Task Should_map_svg_outputFormat_and_svg_multipart_fields_for_images_edits()
    {
        var svgBase64 = SvgBase64(
            "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 10 10\"><circle cx=\"5\" cy=\"5\" r=\"4\"/></svg>"
        );
        var capture = new OpenAICapture
        {
            ResponseJson =
                "{\"created\":1770935200,\"data\":[{\"b64_json\":\""
                + svgBase64
                + "\"}],\"output_format\":\"svg\"}",
        };
        var model = new Vercel.AI.OpenAI.OpenAIImageModel(
            OpenAITestSupport.Provider(capture),
            "gpt-image-2.6-flare"
        );

        var result = await model.GenerateAsync(
            new OpenAIImageCall("edit")
            {
                Files = new[] { PngFile() },
                Count = 1,
                Size = "1024x1024",
                ProviderOptions = Vercel.AI.Operations.OperationJson.ToDictionary(
                    OpenAITestSupport.Json(
                        "{\"openai\":{\"outputFormat\":\"svg\",\"svg\":{\"model\":\"gpt-5.4\",\"reasoning\":{\"effort\":\"medium\"}}}}"
                    )
                ),
            },
            CancellationToken.None
        );

        var fields = capture
            .Parts.Where(part => part.FileName == null)
            .ToDictionary(
                part => part.Name,
                part => System.Text.Encoding.UTF8.GetString(part.Data)
            );
        Assert.Equal("svg", fields["output_format"]);
        Assert.Equal("gpt-5.4", fields["svg[model]"]);
        Assert.Equal("medium", fields["svg[reasoning][effort]"]);
        Assert.Equal(svgBase64, Convert.ToBase64String(Assert.Single(result.Images).Data!));
        Assert.Equal("image/svg+xml", Assert.Single(result.Images).MediaType);
    }

    [Fact]
    [UpstreamTest(
        Id
            + "should omit mediaTypes for raster formats when response omits output_format, but still return image/svg+xml for svg",
        Coverage = UpstreamCoverage.Covered,
        Commit = SvgCommit
    )]
    public async Task Should_omit_mediaTypes_for_raster_formats_when_response_omits_output_format_but_still_return_image_svg_xml_for_svg()
    {
        var capture = new OpenAICapture
        {
            ResponseJson = "{\"data\":[{\"b64_json\":\"AQID\"},{\"b64_json\":\"AQID\"}]}",
        };
        var model = new Vercel.AI.OpenAI.OpenAIImageModel(
            OpenAITestSupport.Provider(capture),
            "gpt-image-2.6-flare"
        );

        var rasterResult = await model.GenerateAsync(
            new OpenAIImageCall("A cute baby sea otter")
            {
                Count = 1,
                Size = "1024x1024",
                ProviderOptions = Vercel.AI.Operations.OperationJson.ToDictionary(
                    OpenAITestSupport.Json("{\"openai\":{\"outputFormat\":\"webp\"}}")
                ),
            },
            CancellationToken.None
        );
        Assert.All(rasterResult.Images, image => Assert.Null(image.MediaType));

        var svgResult = await model.GenerateAsync(
            new OpenAIImageCall("A cute baby sea otter")
            {
                Count = 1,
                Size = "1024x1024",
                ProviderOptions = Vercel.AI.Operations.OperationJson.ToDictionary(
                    OpenAITestSupport.Json("{\"openai\":{\"outputFormat\":\"svg\"}}")
                ),
            },
            CancellationToken.None
        );
        Assert.Equal(
            new[] { "image/svg+xml", "image/svg+xml" },
            svgResult.Images.Select(image => image.MediaType)
        );

        // doGenerate, which generateImage calls, reports the same media types.
        Assert.Null((await DoGenerateAsync(model, "webp")).MediaTypes);
        Assert.Equal(
            new[] { "image/svg+xml", "image/svg+xml" },
            (await DoGenerateAsync(model, "svg")).MediaTypes
        );
    }

    [Fact]
    [UpstreamTest(
        Id
            + "should omit mediaTypes for raster edits when response omits output_format, but still return image/svg+xml for svg edits",
        Coverage = UpstreamCoverage.Covered,
        Commit = SvgCommit
    )]
    public async Task Should_omit_mediaTypes_for_raster_edits_when_response_omits_output_format_but_still_return_image_svg_xml_for_svg_edits()
    {
        var capture = new OpenAICapture
        {
            ResponseJson = "{\"created\":1770935200,\"data\":[{\"b64_json\":\"iVBORw0KGgo=\"}]}",
        };
        var model = new Vercel.AI.OpenAI.OpenAIImageModel(
            OpenAITestSupport.Provider(capture),
            "gpt-image-2.6-flare"
        );

        var rasterResult = await model.GenerateAsync(
            new OpenAIImageCall("edit")
            {
                Files = new[] { PngFile() },
                Count = 1,
                Size = "1024x1024",
                ProviderOptions = Vercel.AI.Operations.OperationJson.ToDictionary(
                    OpenAITestSupport.Json("{\"openai\":{\"outputFormat\":\"webp\"}}")
                ),
            },
            CancellationToken.None
        );
        Assert.Null(Assert.Single(rasterResult.Images).MediaType);

        var svgResult = await model.GenerateAsync(
            new OpenAIImageCall("edit")
            {
                Files = new[] { PngFile() },
                Count = 1,
                Size = "1024x1024",
                ProviderOptions = Vercel.AI.Operations.OperationJson.ToDictionary(
                    OpenAITestSupport.Json("{\"openai\":{\"outputFormat\":\"svg\"}}")
                ),
            },
            CancellationToken.None
        );
        Assert.Equal("image/svg+xml", Assert.Single(svgResult.Images).MediaType);
    }

    [Fact]
    [UpstreamTest(
        Id + "should reject svg for n > 1 on generations before sending a request",
        Coverage = UpstreamCoverage.Covered,
        Commit = SvgCommit
    )]
    public async Task Should_reject_svg_for_n_greater_than_1_on_generations_before_sending_a_request()
    {
        var capture = new OpenAICapture();
        var model = new Vercel.AI.OpenAI.OpenAIImageModel(
            OpenAITestSupport.Provider(capture),
            "gpt-image-2.6-flare"
        );

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            model.GenerateAsync(
                new OpenAIImageCall("A cute baby sea otter")
                {
                    Count = 2,
                    Size = "1024x1024",
                    ProviderOptions = Vercel.AI.Operations.OperationJson.ToDictionary(
                        OpenAITestSupport.Json("{\"openai\":{\"outputFormat\":\"svg\"}}")
                    ),
                },
                CancellationToken.None
            )
        );

        Assert.IsType<Vercel.AI.Operations.InvalidArgumentException>(error);
        Assert.Contains("OpenAI SVG output only supports `n: 1` per request", error.Message);
        Assert.Equal(0, capture.Calls);
    }

    [Fact]
    [UpstreamTest(
        Id + "should reject svg for n > 1 on edits before sending a request",
        Coverage = UpstreamCoverage.Covered,
        Commit = SvgCommit
    )]
    public async Task Should_reject_svg_for_n_greater_than_1_on_edits_before_sending_a_request()
    {
        var capture = new OpenAICapture();
        var model = new Vercel.AI.OpenAI.OpenAIImageModel(
            OpenAITestSupport.Provider(capture),
            "gpt-image-2.6-flare"
        );

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            model.GenerateAsync(
                new OpenAIImageCall("edit")
                {
                    Files = new[] { PngFile() },
                    Count = 2,
                    Size = "1024x1024",
                    ProviderOptions = Vercel.AI.Operations.OperationJson.ToDictionary(
                        OpenAITestSupport.Json("{\"openai\":{\"outputFormat\":\"svg\"}}")
                    ),
                },
                CancellationToken.None
            )
        );

        Assert.IsType<Vercel.AI.Operations.InvalidArgumentException>(error);
        Assert.Contains("OpenAI SVG output only supports `n: 1` per request", error.Message);
        Assert.Equal(0, capture.Calls);
    }

    [Fact]
    [UpstreamTest(
        Id + "should reject gif for edits",
        Coverage = UpstreamCoverage.Covered,
        Commit = "6549344e0a446c3b87c7c41fc13ab350af776a26"
    )]
    public async Task Should_reject_gif_for_edits()
    {
        var model = new Vercel.AI.OpenAI.OpenAIImageModel(
            OpenAITestSupport.Provider(new OpenAICapture()),
            "gpt-image-2.6-flare"
        );

        await Assert.ThrowsAnyAsync<Exception>(() =>
            model.GenerateAsync(
                new OpenAIImageCall("edit")
                {
                    Files = new[]
                    {
                        new OpenAIImageFile(
                            new byte[] { 137, 80, 78, 71 },
                            "image/png",
                            "image.png"
                        ),
                    },
                    Size = "1024x1024",
                    ProviderOptions = Vercel.AI.Operations.OperationJson.ToDictionary(
                        OpenAITestSupport.Json("{\"openai\":{\"outputFormat\":\"gif\"}}")
                    ),
                },
                CancellationToken.None
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should send complexity, safety identifier and markup for /images/edits",
        Coverage = UpstreamCoverage.Covered,
        Commit = "6549344e0a446c3b87c7c41fc13ab350af776a26"
    )]
    public async Task Should_send_complexity_safety_identifier_and_markup_for_images_edits()
    {
        var capture = new OpenAICapture { ResponseJson = "{\"data\":[{\"b64_json\":\"AQID\"}]}" };
        var model = new Vercel.AI.OpenAI.OpenAIImageModel(
            OpenAITestSupport.Provider(capture),
            "gpt-image-2.6-flare"
        );

        await model.GenerateAsync(
            new OpenAIImageCall("edit")
            {
                Files = new[]
                {
                    new OpenAIImageFile(new byte[] { 137, 80, 78, 71 }, "image/png", "image.png"),
                },
                Size = "1024x1024",
                ProviderOptions = Vercel.AI.Operations.OperationJson.ToDictionary(
                    OpenAITestSupport.Json(
                        "{\"openai\":{\"complexity\":\"medium\",\"safetyIdentifier\":\"hashed-user\",\"markup\":\"data:image/png;base64,"
                            + Convert.ToBase64String(new byte[] { 137, 80, 78, 71 })
                            + "\"}}"
                    )
                ),
            },
            CancellationToken.None
        );

        var fields = capture
            .Parts.Where(part => part.FileName == null)
            .ToDictionary(
                part => part.Name,
                part => System.Text.Encoding.UTF8.GetString(part.Data)
            );
        Assert.Equal("medium", fields["complexity"]);
        Assert.Equal("hashed-user", fields["safety_identifier"]);
        var markup = Assert.Single(capture.Parts, part => part.Name == "markup");
        Assert.Equal("blob", markup.FileName);
        Assert.Equal("image/png", markup.MediaType);
        Assert.Equal(new byte[] { 137, 80, 78, 71 }, markup.Data);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/image/openai-image-model.test.ts::doGenerate - GPT Image 2.6 options::should throw when markup and mask are both provided",
        Coverage = UpstreamCoverage.Covered,
        Commit = "2ebc78b65435926718879f85a1a85687b053c542"
    )]
    public async Task Should_throw_when_markup_and_mask_are_both_provided()
    {
        var capture = new OpenAICapture();
        var file = new OpenAIImageFile(new byte[] { 137, 80, 78, 71 }, "image/png", "image.png");
        var model = new Vercel.AI.OpenAI.OpenAIImageModel(
            OpenAITestSupport.Provider(capture),
            "gpt-image-2.6-flare"
        );

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            model.GenerateAsync(
                new OpenAIImageCall("edit")
                {
                    Files = new[] { file },
                    Mask = file,
                    Size = "1024x1024",
                    ProviderOptions = Vercel.AI.Operations.OperationJson.ToDictionary(
                        OpenAITestSupport.Json(
                            "{\"openai\":{\"markup\":\"data:image/png;base64,iVBORw0KGgo=\"}}"
                        )
                    ),
                },
                CancellationToken.None
            )
        );

        Assert.Contains("`markup` cannot be combined with `mask`.", error.Message);
        Assert.Equal(0, capture.Calls);
    }
}
