// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.GenerateObject;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.GenerateObject.GenerateObject.GenerateObjectTestSupport;

namespace Vercel.AI.Tests.Upstream.GenerateObject.GenerateObject;

/// <summary>Port of <c>generate-object.test.ts</c> &gt; <c>generateObject &gt; output = "object" &gt; zod schema</c>.</summary>
[Collection("LogWarnings")]
public sealed class OutputObjectZodSchemaTests
{
    private const string Id =
        "packages/ai/src/generate-object/generate-object.test.ts::generateObject > output = \"object\" > zod schema::";

    private sealed class NumberResult
    {
        public int Content { get; set; }
    }

    [Fact]
    [UpstreamTest(
        Id + "should generate object when using zod transform",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_generate_object_when_using_zod_transform()
    {
        var model = new GenerateObjectTestModel();

        var result = await Client()
            .GenerateObjectAsync(
                new GenerateObjectOptions<NumberResult>
                {
                    Model = model,
                    Schema = ContentSchema,
                    Prompt = "prompt",
                    Transform = value =>
                        JsonSerializer.SerializeToElement(
                            new { content = value.GetProperty("content").GetString()!.Length }
                        ),
                    SerializerOptions = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                    },
                }
            );

        Assert.Equal(13, result.Object.Content);
        var prompt = Assert.IsType<UserModelMessage>(Assert.Single(model.Calls[0].Prompt));
        Assert.Equal("prompt", Assert.IsType<TextContentPart>(Assert.Single(prompt.Content)).Text);
        Assert.True(
            System.Text.Json.Nodes.JsonNode.DeepEquals(
                System.Text.Json.Nodes.JsonNode.Parse(ContentSchema),
                System.Text.Json.Nodes.JsonNode.Parse(model.Calls[0].JsonSchema!.Value.GetRawText())
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should generate object when using zod prePreprocess",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_generate_object_when_using_zod_prePreprocess()
    {
        var model = new GenerateObjectTestModel();
        var options = ObjectOptions(model);
        options.Transform = value =>
            value.GetProperty("content").ValueKind == JsonValueKind.Number
                ? JsonSerializer.SerializeToElement(
                    new { content = value.GetProperty("content").GetRawText() }
                )
                : value;

        var result = await Client().GenerateObjectAsync(options);

        Assert.Equal("Hello, world!", result.Object.Content);
        var prompt = Assert.IsType<UserModelMessage>(Assert.Single(model.Calls[0].Prompt));
        Assert.Equal("prompt", Assert.IsType<TextContentPart>(Assert.Single(prompt.Content)).Text);
        Assert.True(
            System.Text.Json.Nodes.JsonNode.DeepEquals(
                System.Text.Json.Nodes.JsonNode.Parse(ContentSchema),
                System.Text.Json.Nodes.JsonNode.Parse(model.Calls[0].JsonSchema!.Value.GetRawText())
            )
        );
    }
}
