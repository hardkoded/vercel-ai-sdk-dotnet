// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;

namespace Vercel.AI.Tests.Upstream.Anthropic.AnthropicAwsProvider;

/// <summary>Port of <c>anthropic-aws-provider.test.ts</c> &gt; <c>anthropicAws provider - model identity</c>.</summary>
[Collection("AnthropicParity")]
public sealed class AnthropicAwsProviderModelIdentityTests
{
    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - model identity::sets the provider name to anthropic-aws.messages on the model",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task SetsTheProviderNameToAnthropicAwsMessagesOnTheModel()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - model identity::sets the provider name to anthropic-aws.messages on the model"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - model identity::throws NoSuchModelError when embeddingModel is invoked",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ThrowsNoSuchModelErrorWhenEmbeddingModelIsInvoked()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - model identity::throws NoSuchModelError when embeddingModel is invoked"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - model identity::throws NoSuchModelError when imageModel is invoked",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ThrowsNoSuchModelErrorWhenImageModelIsInvoked()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - model identity::throws NoSuchModelError when imageModel is invoked"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - model identity::exposes files() returning an AnthropicFiles instance",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ExposesFilesReturningAnAnthropicFilesInstance()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - model identity::exposes files() returning an AnthropicFiles instance"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - model identity::exposes skills() returning an AnthropicSkills instance",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ExposesSkillsReturningAnAnthropicSkillsInstance()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - model identity::exposes skills() returning an AnthropicSkills instance"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - model identity::throws if the provider function is called with new",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ThrowsIfTheProviderFunctionIsCalledWithNew()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic-aws/src/anthropic-aws-provider.test.ts::anthropicAws provider - model identity::throws if the provider function is called with new"
            )
            .ConfigureAwait(false);
    }
}
