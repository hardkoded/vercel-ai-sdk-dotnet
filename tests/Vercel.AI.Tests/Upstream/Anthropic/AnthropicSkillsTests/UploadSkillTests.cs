// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;

namespace Vercel.AI.Tests.AnthropicSkillsTests;

/// <summary>Port of <c>anthropic-skills.test.ts</c> &gt; <c>AnthropicSkills</c> &gt; <c>uploadSkill</c>.</summary>
[Collection("AnthropicParity")]
public sealed class UploadSkillTests
{
    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/skills/anthropic-skills.test.ts::AnthropicSkills > uploadSkill::should preserve skill $skillId and version $version as URL path segments",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldPreserveSkillSkillIdAndVersionVersionAsURLPathSegments()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/skills/anthropic-skills.test.ts::AnthropicSkills > uploadSkill::should preserve skill $skillId and version $version as URL path segments"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/skills/anthropic-skills.test.ts::AnthropicSkills > uploadSkill::should send files as multipart form data",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldSendFilesAsMultipartFormData()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/skills/anthropic-skills.test.ts::AnthropicSkills > uploadSkill::should send files as multipart form data"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/skills/anthropic-skills.test.ts::AnthropicSkills > uploadSkill::should include anthropic-beta header",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldIncludeAnthropicBetaHeader()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/skills/anthropic-skills.test.ts::AnthropicSkills > uploadSkill::should include anthropic-beta header"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/skills/anthropic-skills.test.ts::AnthropicSkills > uploadSkill::should map response to providerReference",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldMapResponseToProviderReference()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/skills/anthropic-skills.test.ts::AnthropicSkills > uploadSkill::should map response to providerReference"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/skills/anthropic-skills.test.ts::AnthropicSkills > uploadSkill::should send display_title in form data when displayTitle is provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldSendDisplayTitleInFormDataWhenDisplayTitleIsProvided()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/skills/anthropic-skills.test.ts::AnthropicSkills > uploadSkill::should send display_title in form data when displayTitle is provided"
            )
            .ConfigureAwait(false);

        // an empty title is provided, so it is sent
        await AnthropicAssertions.SkillMultipart(string.Empty).ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/skills/anthropic-skills.test.ts::AnthropicSkills > uploadSkill::should not send display_title when displayTitle is not provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldNotSendDisplayTitleWhenDisplayTitleIsNotProvided()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/skills/anthropic-skills.test.ts::AnthropicSkills > uploadSkill::should not send display_title when displayTitle is not provided"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/skills/anthropic-skills.test.ts::AnthropicSkills > uploadSkill::should return no warnings",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldReturnNoWarnings()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/skills/anthropic-skills.test.ts::AnthropicSkills > uploadSkill::should return no warnings"
            )
            .ConfigureAwait(false);
    }
}
