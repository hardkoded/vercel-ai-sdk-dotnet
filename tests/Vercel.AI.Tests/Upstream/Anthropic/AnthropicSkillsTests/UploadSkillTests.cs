// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Vercel.AI.Anthropic;
using Vercel.AI.Operations;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Tests.AnthropicSkillsTests;

/// <summary>Port of <c>anthropic-skills.test.ts</c> &gt; <c>AnthropicSkills</c> &gt; <c>uploadSkill</c>.</summary>
[Collection("AnthropicParity")]
public sealed class UploadSkillTests
{
    private const string Suite =
        "packages/anthropic/src/skills/anthropic-skills.test.ts::AnthropicSkills > uploadSkill::";

    private static readonly byte[] s_testFileContent = Encoding.UTF8.GetBytes(
        "console.log(\"hello\")"
    );

    [Theory]
    [InlineData(
        "skill/../../admin",
        "v1/../../admin",
        "skill%2F..%2F..%2Fadmin",
        "v1%2F..%2F..%2Fadmin"
    )]
    [InlineData(".", "version-1", "%252E", "version-1")]
    [InlineData("..", "version-1", "%252E%252E", "version-1")]
    [InlineData("skill-1", ".", "skill-1", "%252E")]
    [InlineData("skill-1", "..", "skill-1", "%252E%252E")]
    [UpstreamTest(
        Suite + "should preserve skill $skillId and version $version as URL path segments",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldPreserveSkillSkillIdAndVersionVersionAsURLPathSegments(
        string skillId,
        string version,
        string expectedSkillId,
        string expectedVersion
    )
    {
        var handler = new SkillsHandler(
            JsonStrings.Serialize(
                new
                {
                    id = skillId,
                    latest_version = version,
                    source = "custom",
                    created_at = "2026-08-24T00:00:00Z",
                    updated_at = "2026-08-24T00:00:00Z",
                }
            ),
            JsonStrings.Serialize(
                new
                {
                    type = "skill_version",
                    skill_id = skillId,
                    name = "test-skill",
                    description = "test skill",
                }
            )
        );

        await UploadAsync(handler);

        Assert.Equal(
            $"https://api.anthropic.com/v1/skills/{expectedSkillId}/versions/{expectedVersion}",
            handler.Urls[1]
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should send files as multipart form data",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldSendFilesAsMultipartFormData()
    {
        var handler = SkillsHandler.FromFixtures();

        await Provider(handler)
            .Skills()
            .UploadSkillAsync(
                new UploadSkillCall(
                    [TestFile("index.ts"), TestFile("caf\u00e9.ts", string.Empty)],
                    null,
                    null
                ),
                CancellationToken.None
            );

        Assert.Matches("name=\"?files\\[\\]\"?; filename=\"?index.ts", handler.Bodies[0]);
        // base64 data is decoded
        Assert.Contains("console.log(\"hello\")", handler.Bodies[0]);
        // the path is written as UTF-8, as FormData writes it
        Assert.Contains("filename=\"caf\u00e9.ts\"", handler.Bodies[0]);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should include anthropic-beta header",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldIncludeAnthropicBetaHeader()
    {
        var handler = SkillsHandler.FromFixtures();

        await UploadAsync(handler);

        Assert.Equal("skills-2025-10-02", handler.Headers[0]["anthropic-beta"]);
        Assert.Equal("test-api-key", handler.Headers[0]["x-api-key"]);
    }

    [Fact]
    [UpstreamTest(
        Suite
            + "resolves auth separately for upload and metadata without changing beta header precedence",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ResolvesAuthSeparatelyForUploadAndMetadataWithoutChangingBetaHeaderPrecedence()
    {
        var handler = SkillsHandler.FromFixtures();
        var tokens = new Queue<string>(["upload-token", "metadata-token"]);
        var calls = 0;
        var options = new AnthropicOptions
        {
            AuthTokenProvider = _ =>
            {
                calls++;
                return Task.FromResult(tokens.Dequeue());
            },
        };
        options.Headers["anthropic-beta"] = "provider-beta";

        await UploadAsync(handler, options: options);

        Assert.Equal(2, calls);
        Assert.Equal(
            ["Bearer upload-token", "Bearer metadata-token"],
            handler.Headers.Select(headers => headers["Authorization"])
        );
        foreach (var headers in handler.Headers)
        {
            Assert.False(headers.ContainsKey("x-api-key"));
            Assert.Equal("skills-2025-10-02", headers["anthropic-beta"]);
        }
    }

    [Fact]
    [UpstreamTest(
        Suite + "should map response to providerReference",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldMapResponseToProviderReference()
    {
        var result = await UploadAsync(SkillsHandler.FromFixtures());

        Assert.Equal(
            new Dictionary<string, string> { ["anthropic"] = "skill_01Xud7kLMsjLfc7Aa6RvigZf" },
            result.ProviderReference
        );
        Assert.Equal("Test Capture Skill", result.DisplayTitle);
        Assert.Equal("test-capture-skill", result.Name);
        Assert.Equal("An updated test skill for fixture capture", result.Description);
        Assert.Equal("1772078378207930", result.LatestVersion);
        Assert.Equal(
            "{\"anthropic\":{\"source\":\"custom\",\"createdAt\":\"2026-02-26T03:59:39.314772Z\",\"updatedAt\":\"2026-02-26T03:59:39.314772Z\"}}",
            result.ProviderMetadata!.Value.GetRawText()
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should send display_title in form data when displayTitle is provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldSendDisplayTitleInFormDataWhenDisplayTitleIsProvided()
    {
        var handler = SkillsHandler.FromFixtures();

        await UploadAsync(handler, "My Custom Title");

        Assert.Matches(DisplayTitlePart("My Custom Title"), handler.Bodies[0]);

        // an empty title is provided, so it is sent
        var empty = SkillsHandler.FromFixtures();
        await UploadAsync(empty, string.Empty);
        Assert.Matches(DisplayTitlePart(string.Empty), empty.Bodies[0]);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should not send display_title when displayTitle is not provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldNotSendDisplayTitleWhenDisplayTitleIsNotProvided()
    {
        var handler = SkillsHandler.FromFixtures();

        await UploadAsync(handler);

        Assert.DoesNotContain("display_title", handler.Bodies[0]);
    }

    [Fact]
    [UpstreamTest(Suite + "should return no warnings", Coverage = UpstreamCoverage.Covered)]
    public async Task ShouldReturnNoWarnings()
    {
        var result = await UploadAsync(SkillsHandler.FromFixtures());

        Assert.Empty(result.Warnings);
    }

    // the whole value of the part, so an empty title differs from a default one
    private static string DisplayTitlePart(string title) =>
        "name=\"?display_title\"?\r\n\r\n" + Regex.Escape(title) + "\r\n--";

    private static AnthropicProvider Provider(
        SkillsHandler handler,
        AnthropicOptions? options = null
    ) =>
        AnthropicProvider.Create(
            options
                ?? new AnthropicOptions
                {
                    ApiKey = "test-api-key",
                    BaseUrl = "https://api.anthropic.com/v1",
                },
            handler
        );

    // the file of the upstream tests: base64 data
    private static SkillFilePayload TestFile(string path, string? base64 = null) =>
        new(path, new UploadData("data", base64 ?? Convert.ToBase64String(s_testFileContent)));

    private static Task<UploadSkillResult> UploadAsync(
        SkillsHandler handler,
        string? displayTitle = null,
        AnthropicOptions? options = null
    ) =>
        Provider(handler, options)
            .Skills()
            .UploadSkillAsync(
                new UploadSkillCall([TestFile("index.ts")], displayTitle, null),
                CancellationToken.None
            );

    /// <summary>Answers the upload with one body and the version request with another, and records both.</summary>
    private sealed class SkillsHandler(string skill, string version) : HttpMessageHandler
    {
        public List<string> Urls { get; } = [];

        public List<string> Bodies { get; } = [];

        public List<Dictionary<string, string>> Headers { get; } = [];

        public static SkillsHandler FromFixtures() =>
            new(Fixture("anthropic-skill-create"), Fixture("anthropic-skill-version-create"));

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            Urls.Add(request.RequestUri!.AbsoluteUri);
            Bodies.Add(
                request.Content is null
                    ? string.Empty
                    : await request.Content.ReadAsStringAsync(cancellationToken)
            );
            Headers.Add(
                request.Headers.ToDictionary(
                    header => header.Key,
                    header => string.Join(",", header.Value),
                    StringComparer.OrdinalIgnoreCase
                )
            );
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    request.Method == HttpMethod.Post ? skill : version,
                    Encoding.UTF8,
                    "application/json"
                ),
            };
        }

        private static string Fixture(string name) =>
            File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", name + ".json"));
    }
}
