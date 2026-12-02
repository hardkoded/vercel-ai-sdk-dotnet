// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;

namespace Vercel.AI.Tests.Upstream.Anthropic.AnthropicAwsProvider;

/// <summary>Port of <c>anthropic-aws-provider.test.ts</c> &gt; <c>anthropicAws provider - workspaceId</c>.</summary>
[Collection("AnthropicParity")]
public sealed class AnthropicAwsProviderWorkspaceIdTests
{
    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - workspaceId::sends the anthropic-version header on every request",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task SendsTheAnthropicVersionHeaderOnEveryRequest()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - workspaceId::sends the anthropic-version header on every request"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - workspaceId::sends the anthropic-workspace-id header on every request",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task SendsTheAnthropicWorkspaceIdHeaderOnEveryRequest()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - workspaceId::sends the anthropic-workspace-id header on every request"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - workspaceId::reads workspaceId from ANTHROPIC_AWS_WORKSPACE_ID when option is omitted",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ReadsWorkspaceIdFromANTHROPICAWSWORKSPACEIDWhenOptionIsOmitted()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - workspaceId::reads workspaceId from ANTHROPIC_AWS_WORKSPACE_ID when option is omitted"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - workspaceId::throws when workspaceId is not resolvable at request time",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ThrowsWhenWorkspaceIdIsNotResolvableAtRequestTime()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - workspaceId::throws when workspaceId is not resolvable at request time"
            )
            .ConfigureAwait(false);
    }
}
