// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Ui;
using static Vercel.AI.Tests.Upstream.Chat.AddToolTestHelpers;
using static Vercel.AI.Tests.Upstream.Chat.ChatTestHelpers;

namespace Vercel.AI.Tests.Upstream.Chat;

public sealed class ClearErrorTests
{
    private const string SuitePrefix = Prefix + "clearError::";

    [Fact]
    [UpstreamTest(
        SuitePrefix + "should clear the error and set the status to ready",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_clear_the_error_and_set_the_status_to_ready()
    {
        var server = new ChatTestServer();
        server.StreamChunks(
            Chunk("""{"type":"start"}"""),
            Chunk("""{"type":"error","errorText":"test-error"}""")
        );

        var errorPromise = new ResolvablePromise<bool>();

        var chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = MockId(),
                Transport = server.Transport(),
                OnError = _ => errorPromise.Resolve(true),
            }
        );

        _ = chat.SendMessageAsync(new SendMessageInput { Text = "Hello, world!" });

        await WithTimeout(errorPromise.Promise);

        Assert.Equal("test-error", chat.Error?.Message);
        Assert.Equal(ChatStatus.Error, chat.Status);

        chat.ClearError();

        Assert.Null(chat.Error);
        Assert.Equal(ChatStatus.Ready, chat.Status);
    }
}
