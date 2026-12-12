// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.PrepareMetaResponsesCallOptions.Support;

namespace Vercel.AI.Tests.PrepareMetaResponsesCallOptions;

public sealed class PrepareMetaResponsesCallOptionsTests
{
    [Fact]
    [UpstreamTest(
        Prefix + "::returns messages of other roles unchanged",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Returns_messages_of_other_roles_unchanged()
    {
        ModelMessage[] prompt =
        [
            new SystemModelMessage("You are helpful."),
            UserMessage,
            new ToolModelMessage("call_1", "read", "contents", false, "text"),
        ];

        var prepared = Prepare(new LanguageModelCallOptions { Prompt = prompt }).Options.Prompt;

        Assert.Equal(prompt.Length, prepared.Count);
        for (var index = 0; index < prompt.Length; index++)
        {
            Assert.Same(prompt[index], prepared[index]);
        }
    }
}
