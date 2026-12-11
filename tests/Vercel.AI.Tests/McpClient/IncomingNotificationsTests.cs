// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Mcp;
using Client = Vercel.AI.Mcp.McpClient;

namespace Vercel.AI.Tests.McpClient;

public sealed class IncomingNotificationsTests
{
    private const string Prefix =
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient > incoming notifications::";

    [Fact]
    [UpstreamTest(
        Prefix
            + "should dispatch notifications to registered handlers, support unsubscribe, and ignore notifications without handlers",
        Coverage = UpstreamCoverage.Covered,
        Note = "Uses an in-memory transport instead of the mocked SSE transport.",
        Commit = "92d5878fd74f2f236e1710398b41b6439227ce9c"
    )]
    public async Task Should_dispatch_notifications_to_registered_handlers_support_unsubscribe_and_ignore_notifications_without_handlers()
    {
        var errors = new List<Exception>();
        var transport = new McpClientTests.ScriptedTransport();
        var client = await Client.CreateAsync(
            transport,
            new McpClientOptions { OnUncaughtError = errors.Add }
        );

        // Notification with no registered handlers is safely ignored
        transport.Receive(
            "{\"jsonrpc\":\"2.0\",\"method\":\"notifications/unknown\",\"params\":{\"detail\":\"ignored\"}}"
        );
        Assert.Empty(errors);

        var receivedFirst = new List<JsonRpcNotification>();
        var receivedSecond = new List<JsonRpcNotification>();
        var unsubscribeFirst = client.OnNotification(notification =>
        {
            receivedFirst.Add(notification);
            return Task.CompletedTask;
        });
        client.OnNotification(notification =>
        {
            receivedSecond.Add(notification);
            return Task.CompletedTask;
        });

        transport.Receive("{\"jsonrpc\":\"2.0\",\"method\":\"notifications/tools/list_changed\"}");
        Assert.Equal("notifications/tools/list_changed", Assert.Single(receivedFirst).Method);
        Assert.Null(receivedFirst[0].Params);
        Assert.Equal("notifications/tools/list_changed", Assert.Single(receivedSecond).Method);

        unsubscribeFirst.Dispose();

        transport.Receive(
            "{\"jsonrpc\":\"2.0\",\"method\":\"notifications/resources/updated\",\"params\":{\"uri\":\"file:///demo.txt\"}}"
        );
        Assert.Single(receivedFirst);
        Assert.Equal(2, receivedSecond.Count);
        Assert.Equal("notifications/resources/updated", receivedSecond[1].Method);
        Assert.Equal("file:///demo.txt", receivedSecond[1].Params!.Fields["uri"].GetString());
        Assert.Empty(errors);
        Assert.Equal(0, transport.SentCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should forward sync and async notification handler errors to onUncaughtError without breaking other handlers",
        Coverage = UpstreamCoverage.Covered,
        Note = "Uses an in-memory transport instead of the mocked SSE transport.",
        Commit = "92d5878fd74f2f236e1710398b41b6439227ce9c"
    )]
    public async Task Should_forward_sync_and_async_notification_handler_errors_to_onUncaughtError_without_breaking_other_handlers()
    {
        var errors = new List<Exception>();
        var transport = new McpClientTests.ScriptedTransport();
        var client = await Client.CreateAsync(
            transport,
            new McpClientOptions
            {
                OnUncaughtError = error =>
                {
                    lock (errors)
                        errors.Add(error);
                },
            }
        );

        var syncError = new InvalidOperationException("sync notification failure");
        var asyncError = new InvalidOperationException("async notification failure");
        JsonRpcNotification? healthy = null;

        client.OnNotification(_ => throw syncError);
        client.OnNotification(async _ =>
        {
            await Task.Yield();
            throw asyncError;
        });
        client.OnNotification(notification =>
        {
            healthy = notification;
            return Task.CompletedTask;
        });

        transport.Receive(
            "{\"jsonrpc\":\"2.0\",\"method\":\"notifications/message\",\"params\":{\"level\":\"info\",\"data\":\"hello\"}}"
        );

        for (var attempt = 0; attempt < 200 && errors.Count < 2; attempt++)
        {
            await Task.Delay(10);
        }

        Assert.Equal(2, errors.Count);
        Assert.Contains(syncError, errors);
        Assert.Contains(asyncError, errors);
        Assert.Equal("notifications/message", healthy!.Method);
    }
}
