// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;
using static Vercel.AI.Tests.ConvertToGoogleMessages.ConvertSupport;

namespace Vercel.AI.Tests.ConvertToGoogleMessages;

/// <summary>Port of <c>convert-to-google-messages.test.ts</c> &gt; <c>system messages</c>.</summary>
public sealed class SystemMessagesTests
{
    [Fact]
    [UpstreamTest(
        TestFile + "system messages::should store system message in system instruction",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_store_system_message_in_system_instruction()
    {
        var prompt = Convert(
            new GoogleMessageOptions(),
            new GoogleSystemTurn("Test"),
            User("Hello")
        );

        GoogleTestSupport.JsonEqual(prompt.SystemInstruction, "{\"parts\":[{\"text\":\"Test\"}]}");
        GoogleTestSupport.JsonEqual(
            prompt.Contents,
            "[{\"role\":\"user\",\"parts\":[{\"text\":\"Hello\"}]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        TestFile + "system messages::should throw error when there was already a user message",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_throw_error_when_there_was_already_a_user_message()
    {
        var error = Assert.Throws<InvalidOperationException>(() =>
            Convert(new GoogleMessageOptions(), User("Hello"), new GoogleSystemTurn("late"))
        );

        Assert.Equal(
            "system messages are only supported at the beginning of the conversation",
            error.Message
        );
    }
}
