// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using Vercel.AI.OpenAI;
using Vercel.AI.Operations;

namespace Vercel.AI.Tests.OpenAISkillsTests;

/// <summary>Port of <c>openai-skills.test.ts</c> &gt; <c>OpenAISkills</c> &gt; <c>uploadSkill</c>.</summary>
public sealed class UploadSkillTests
{
    private const string Suite =
        "packages/openai/src/skills/openai-skills.test.ts::OpenAISkills > uploadSkill::";

    private const string SkillId = "skill_699fc58f408c8191825d8d06ae75fd5c06de7b381a5db7f5";

    private static readonly byte[] s_testFileContent = Encoding.UTF8.GetBytes(
        "console.log(\"hello\")"
    );

    [Fact]
    [UpstreamTest(
        Suite + "should send files as multipart form data",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldSendFilesAsMultipartFormData()
    {
        var capture = SkillFixture();

        await UploadAsync(capture);

        Assert.Contains("/skills", capture.Uri, StringComparison.Ordinal);
        var part = Assert.Single(capture.Parts, part => part.Name == "files[]");
        Assert.Equal("index.ts", part.FileName);
        Assert.Equal("application/octet-stream", part.MediaType);
        Assert.Equal(s_testFileContent, part.Data);

        // a quote, non-ASCII text and an empty name are written as FormData writes them
        await new OpenAISkills(OpenAITestSupport.Provider(capture)).UploadSkillAsync(
            new UploadSkillCall(
                [
                    new SkillFilePayload("caf\u00e9 \"x\".md", new UploadData("text", "a")),
                    new SkillFilePayload(string.Empty, new UploadData("text", "b")),
                ],
                null,
                null
            ),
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
    [UpstreamTest(Suite + "should pass authorization headers", Coverage = UpstreamCoverage.Covered)]
    public async Task ShouldPassAuthorizationHeaders()
    {
        var capture = SkillFixture();

        await UploadAsync(capture);

        Assert.Equal("Bearer test-api-key", OpenAITestSupport.Header(capture, "Authorization"));
    }

    [Fact]
    [UpstreamTest(
        Suite + "should map response to providerReference",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldMapResponseToProviderReference()
    {
        var result = await UploadAsync(SkillFixture());

        Assert.Equal(
            new Dictionary<string, string> { ["openai"] = SkillId },
            result.ProviderReference
        );
        Assert.Equal("test-capture-skill", result.Name);
        Assert.Equal("A test skill for fixture capture", result.Description);
        Assert.Equal("1", result.LatestVersion);
        Assert.Equal(
            "{\"openai\":{\"defaultVersion\":\"1\",\"createdAt\":1772078479}}",
            result.ProviderMetadata!.Value.GetRawText()
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should emit unsupported warning for displayTitle",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldEmitUnsupportedWarningForDisplayTitle()
    {
        var result = await UploadAsync(SkillFixture(), "My Skill");

        var warning = Assert.Single(result.Warnings);
        Assert.Equal("unsupported", warning.Type);
        Assert.Equal("displayTitle", warning.Feature);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should return no warnings when displayTitle is not set",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldReturnNoWarningsWhenDisplayTitleIsNotSet()
    {
        var result = await UploadAsync(SkillFixture());

        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should handle Uint8Array file content",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldHandleUint8ArrayFileContent()
    {
        var capture = SkillFixture();
        byte[] bytes = [0x48, 0x65, 0x6c, 0x6c, 0x6f];

        var result = await new OpenAISkills(OpenAITestSupport.Provider(capture)).UploadSkillAsync(
            new UploadSkillCall(
                [new SkillFilePayload("data.bin", new UploadData("data", bytes))],
                null,
                null
            ),
            CancellationToken.None
        );

        Assert.Equal(SkillId, result.ProviderReference["openai"]);
        var part = Assert.Single(capture.Parts, part => part.Name == "files[]");
        Assert.Equal("data.bin", part.FileName);
        Assert.Equal(bytes, part.Data);
    }

    private static Task<UploadSkillResult> UploadAsync(
        OpenAICapture capture,
        string? displayTitle = null
    ) =>
        OpenAITestSupport
            .Provider(capture)
            .Skills()
            .UploadSkillAsync(
                new UploadSkillCall(
                    [
                        new SkillFilePayload(
                            "index.ts",
                            new UploadData("data", Convert.ToBase64String(s_testFileContent))
                        ),
                    ],
                    displayTitle,
                    null
                ),
                CancellationToken.None
            );

    private static OpenAICapture SkillFixture() =>
        new()
        {
            ResponseBytes = File.ReadAllBytes(
                Path.Combine(AppContext.BaseDirectory, "Fixtures", "openai-skill-create.json")
            ),
            ResponseMediaType = "application/json",
        };
}
