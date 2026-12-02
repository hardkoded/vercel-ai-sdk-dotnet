// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;

namespace Vercel.AI.Tests.AnthropicMessageLifecycleTests;

/// <summary>Port of <c>anthropic-message-lifecycle.test.ts</c> &gt; <c>Anthropic message lifecycle</c>.</summary>
[Collection("AnthropicParity")]
public sealed class AnthropicMessageLifecycleTests
{
    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-message-lifecycle.test.ts::Anthropic message lifecycle::fails when a different message starts while the previous message is open",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task FailsWhenADifferentMessageStartsWhileThePreviousMessageIsOpen()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-message-lifecycle.test.ts::Anthropic message lifecycle::fails when a different message starts while the previous message is open"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-message-lifecycle.test.ts::Anthropic message lifecycle::ignores a duplicate message_start for the already-open message",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task IgnoresADuplicateMessageStartForTheAlreadyOpenMessage()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-message-lifecycle.test.ts::Anthropic message lifecycle::ignores a duplicate message_start for the already-open message"
            )
            .ConfigureAwait(false);
    }
}
