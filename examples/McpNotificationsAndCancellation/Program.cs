// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using Vercel.AI;
using Vercel.AI.Mcp;

var port = int.Parse(Environment.GetEnvironmentVariable("PORT") ?? "3004");

// The example server (server.mjs) is started here so the example runs on its own.
// Start it yourself with `node server.mjs` and set PORT to use a running server.
var startInfo = new ProcessStartInfo("node")
{
    RedirectStandardOutput = true,
    UseShellExecute = false,
};
startInfo.ArgumentList.Add(Path.Combine(AppContext.BaseDirectory, "server.mjs"));
startInfo.Environment["PORT"] = port.ToString();
using var server = Process.Start(startInfo)!;
try
{
    await server.StandardOutput.ReadLineAsync(); // "... listening on ..."

    using var http = new HttpClient();
    var transport = new HttpMcpTransport(http, new Uri($"http://localhost:{port}/mcp"));
    var client = await McpClient.CreateAsync(transport, new McpClientOptions());

    try
    {
        Console.WriteLine($"serverInfo: {client.ServerInfo.Name} {client.ServerInfo.Version}");

        // 1. Receive an in-band notification during an SSE tool call
        var receivedNotifications = new List<string>();
        using var subscription = client.OnNotification(notification =>
        {
            var parameters = notification.Params is null
                ? "null"
                : string.Join(", ", notification.Params.Fields.Select(f => $"{f.Key}={f.Value}"));
            receivedNotifications.Add($"{notification.Method} ({parameters})");
            return Task.CompletedTask;
        });

        var toolResult = await client.CallToolAsync("notify-demo");
        subscription.Dispose();

        Console.WriteLine("received notifications:");
        foreach (var notification in receivedNotifications)
        {
            Console.WriteLine($"  - {notification}");
        }
        Console.WriteLine($"tool result: {toolResult}");

        // 2. Cancel an in-flight SSE request with a CancellationToken
        using var cancellation = new CancellationTokenSource();
        cancellation.CancelAfter(50);

        try
        {
            await client.CallToolAsync(
                "slow-demo",
                options: new McpRequestOptions { CancellationToken = cancellation.Token }
            );
            throw new InvalidOperationException("Expected slow-demo tool call to be aborted");
        }
        catch (MCPClientError error)
        {
            Console.WriteLine(
                $"cancellation outcome: message=\"{error.Message}\", cause=\"{error.InnerException?.Message}\""
            );
        }
    }
    finally
    {
        await client.CloseAsync();
    }
}
finally
{
    server.Kill(entireProcessTree: true);
}
