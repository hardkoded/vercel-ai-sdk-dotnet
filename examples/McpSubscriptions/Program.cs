// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using Vercel.AI.Mcp;

var port = int.Parse(Environment.GetEnvironmentVariable("PORT") ?? "3003");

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

        var received = new List<McpSubscriptionNotification>();
        var subscription = await client.SubscribeAsync(
            new McpSubscriptionFilter
            {
                ToolsListChanged = true,
                ResourceSubscriptions = ["file:///status.json", "file:///unknown.txt"],
            },
            notification =>
            {
                received.Add(notification);
                var parameters = notification.Params is null
                    ? "null"
                    : string.Join(
                        ", ",
                        notification.Params.Fields.Select(f => $"{f.Key}={f.Value}")
                    );
                Console.WriteLine($"notification: {notification.Method} ({parameters})");
                return Task.CompletedTask;
            },
            new McpRequestOptions { Timeout = 2000 }
        );

        Console.WriteLine(
            $"acknowledged: id={subscription.Id}, toolsListChanged={subscription.Notifications.ToolsListChanged}, "
                + $"resourceSubscriptions=[{string.Join(", ", subscription.Notifications.ResourceSubscriptions ?? [])}]"
        );

        var closeResult = await subscription.Closed;
        Console.WriteLine(
            $"closed: graceful={closeResult.Graceful}, reason={closeResult.Reason}, error={closeResult.Error?.Message}"
        );
        Console.WriteLine($"received count: {received.Count}");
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
