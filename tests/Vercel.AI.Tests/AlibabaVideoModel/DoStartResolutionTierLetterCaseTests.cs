// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using static Vercel.AI.Tests.AlibabaVideoModel.AlibabaVideoModelFixture;

namespace Vercel.AI.Tests.AlibabaVideoModel;

/// <summary>Port of <c>alibaba-video-model.test.ts</c> &gt; <c>AlibabaVideoModel</c> &gt; <c>doStart</c> &gt; <c>resolution tier letter case</c>.</summary>
public sealed class DoStartResolutionTierLetterCaseTests
{
    private const string Id =
        "packages/alibaba/src/alibaba-video-model.test.ts::AlibabaVideoModel > doStart > resolution tier letter case::";

    [Theory]
    [InlineData("wan2.6-i2v", "720p", "720P")]
    [InlineData("wan2.6-i2v", "1080p", "1080P")]
    [InlineData("wan2.7-t2v", "720p", "720P")]
    [InlineData("wan2.7-t2v", "1080p", "1080P")]
    [InlineData("wan3.0-video", "480p", "480P")]
    [InlineData("wan3.0-video", "720p", "720P")]
    [InlineData("wan3.0-video", "1080p", "1080P")]
    [UpstreamTest(Id + "should send %s tier %s exactly as %s", Coverage = UpstreamCoverage.Covered)]
    public async Task ShouldSendTierExactlyAs(string modelId, string lowercase, string uppercase)
    {
        var server = new AlibabaVideoServer();
        var model = CreateModel(server, modelId);

        var lowercaseResult = await Start(model, Call(resolution: lowercase));
        var uppercaseResult = await Start(model, Call(resolution: uppercase));

        var lowercaseBody = JsonNode.Parse(server.Calls[0].Body)!;
        var uppercaseBody = JsonNode.Parse(server.Calls[1].Body)!;
        Assert.Equal(uppercase, (string?)lowercaseBody["parameters"]!["resolution"]);
        AssertJson(uppercaseBody.ToJsonString(), lowercaseBody);
        Assert.Equal(
            uppercaseResult.Warnings.Select(w => (w.Type, w.Feature, w.Details)),
            lowercaseResult.Warnings.Select(w => (w.Type, w.Feature, w.Details))
        );
        Assert.False(HasFeature(lowercaseResult.Warnings, "resolution"));
    }

    [Theory]
    [InlineData("wan2.7-t2v", "480p")]
    [InlineData("wan2.7-t2v", "4k")]
    [InlineData("wan2.7-t2v", "832x480")]
    [InlineData("wan3.0-video", "4k")]
    [UpstreamTest(
        Id + "should still warn on and drop the unsupported %s resolution %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldStillWarnOnAndDropTheUnsupportedResolution(
        string modelId,
        string resolution
    )
    {
        var server = new AlibabaVideoServer();

        var result = await Start(CreateModel(server, modelId), Call(resolution: resolution));

        AssertNoProperty("resolution", RequestBody(server)["parameters"]);
        Assert.Contains(result.Warnings, w =>
            w.Type == "unsupported"
            && w.Feature == "resolution"
            && w.Details!.Contains("The resolution \"" + resolution + "\" was ignored.")
        );
    }

    [Theory]
    [InlineData("480p")]
    [InlineData("4k")]
    [UpstreamTest(
        Id + "should send the unsupported I2V resolution %s as given",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldSendTheUnsupportedI2VResolutionAsGiven(string resolution)
    {
        var server = new AlibabaVideoServer();

        await Start(CreateModel(server, "wan2.6-i2v"), Call(resolution: resolution));

        AssertMatches("{\"resolution\":\"" + resolution + "\"}", RequestBody(server)["parameters"]);
    }

    [Theory]
    [InlineData("constructor")]
    [InlineData("toString")]
    [InlineData("__proto__")]
    [InlineData("720")]
    [UpstreamTest(
        Id + "should leave the non-tier I2V resolution %s as before",
        Coverage = UpstreamCoverage.Partial,
        Note = "Divergence: upstream finds inherited members of the tier map for constructor, toString and __proto__ (a function or an object), so it sends no resolution (or an object); C# has no such inheritance, so these inputs are sent as the literal string. The numeric 720 is sent as \"720\" because Resolution is a string in C#. See #2318."
    )]
    public async Task ShouldLeaveTheNonTierI2VResolutionAsBefore(string resolution)
    {
        var server = new AlibabaVideoServer();

        var result = await Start(
            CreateModel(server, "wan2.6-i2v"),
            Call(image: Url("https://example.com/image.jpg"), resolution: resolution)
        );

        AssertJson("{\"resolution\":\"" + resolution + "\"}", RequestBody(server)["parameters"]);
        Assert.Empty(result.Warnings);
    }

    [Theory]
    [InlineData("wan2.7-t2v", "constructor", "wan2.7 models only support the 720P, 1080P")]
    [InlineData("wan2.7-t2v", "toString", "wan2.7 models only support the 720P, 1080P")]
    [InlineData("wan2.7-t2v", "__proto__", "wan2.7 models only support the 720P, 1080P")]
    [InlineData("wan2.7-i2v", "720", "wan2.7 models only support the 720P, 1080P")]
    [InlineData("wan3.0-video", "constructor", "wan3 models only support the 480P, 720P, 1080P")]
    [InlineData("wan3.0-video", "__proto__", "wan3 models only support the 480P, 720P, 1080P")]
    [UpstreamTest(
        Id + "should still warn on and drop the non-tier %s resolution %s",
        Coverage = UpstreamCoverage.Partial,
        Note = "Resolution is a string in C#, so the numeric 720 of upstream is passed as \"720\"."
    )]
    public async Task ShouldStillWarnOnAndDropTheNonTierResolution(
        string modelId,
        string resolution,
        string supported
    )
    {
        var server = new AlibabaVideoServer();

        var result = await Start(
            CreateModel(server, modelId),
            Call(
                image: modelId.Contains("-i2v") ? Url("https://example.com/image.jpg") : null,
                resolution: resolution
            )
        );

        AssertJson("{}", RequestBody(server)["parameters"]);
        var warning = Assert.Single(result.Warnings);
        Assert.Equal("unsupported", warning.Type);
        Assert.Equal("resolution", warning.Feature);
        Assert.Equal(
            supported + " resolution tiers. The resolution \"" + resolution + "\" was ignored.",
            warning.Details
        );
    }
}
