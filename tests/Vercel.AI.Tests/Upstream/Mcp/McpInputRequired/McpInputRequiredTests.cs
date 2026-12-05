// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Mcp;
using Client = Vercel.AI.Mcp.McpClient;

namespace Vercel.AI.Tests.Upstream.Mcp.McpInputRequired;

/// <summary>Port of <c>mcp-input-required.test.ts</c>.</summary>
public sealed class McpInputRequiredTests
{
    private const string Prefix = "packages/mcp/src/tool/mcp-input-required.test.ts::";

    private const string Elicitation =
        "{\"method\":\"elicitation/create\",\"params\":{\"message\":\"Proceed?\",\"requestedSchema\":{\"type\":\"object\"}}}";

    private const string Complete =
        "{\"resultType\":\"complete\",\"content\":[],\"contents\":[],\"messages\":[]}";

    [Theory]
    [InlineData("tool")]
    [InlineData("resource")]
    [InlineData("prompt")]
    [UpstreamTest(
        Prefix + "continues a %s request with fresh IDs and only the latest answers/state",
        Note = "JSON-RPC ids belong to the transport in the port, so the fresh-ID assertion has no counterpart.",
        Commit = "2052b77ab22e6a6f86389752557e260db939d152"
    )]
    public async Task ContinuesARequestWithFreshIdsAndOnlyTheLatestAnswersState(string kind)
    {
        var (client, transport) = await Setup(
            "{\"resultType\":\"input_required\",\"inputRequests\":{\"confirm\":"
                + Elicitation
                + "},\"requestState\":\" opaque state\\n\"}",
            "{\"resultType\":\"input_required\",\"inputRequests\":{\"again\":" + Elicitation + "}}",
            Complete
        );
        var received = new List<McpElicitationRequest>();
        var answers = new Queue<McpElicitResult>([
            new McpElicitResult("accept")
            {
                Content = new Dictionary<string, JsonElement> { ["ok"] = ParseElement("true") },
            },
            new McpElicitResult("decline"),
        ]);
        client.OnElicitationRequest(request =>
        {
            received.Add(request);
            return Task.FromResult(answers.Dequeue());
        });

        switch (kind)
        {
            case "tool":
                await client.CallToolAsync("deploy", ParseElement("{\"target\":\"demo\"}"));
                break;
            case "resource":
                await client.ReadResourceAsync("file:///demo");
                break;
            default:
                await client.GetPromptAsync(
                    "deploy",
                    new Dictionary<string, JsonElement> { ["target"] = ParseElement("\"demo\"") }
                );
                break;
        }

        Assert.Equal(2, received.Count);
        Assert.All(received, request =>
        {
            Assert.Equal("Proceed?", request.Message);
            Assert.True(
                JsonNode.DeepEquals(
                    JsonNode.Parse("{\"type\":\"object\"}"),
                    JsonNode.Parse(request.RequestedSchema.GetRawText())
                )
            );
        });
        Assert.Equal(3, transport.Requests.Count);
        Assert.Equal(transport.Requests[0].Method, transport.Requests[1].Method);
        var second = JsonNode.Parse(transport.Requests[0].Parameters)!.AsObject();
        second["inputResponses"] = JsonNode.Parse(
            "{\"confirm\":{\"action\":\"accept\",\"content\":{\"ok\":true}}}"
        );
        second["requestState"] = " opaque state\n";
        Assert.True(
            JsonNode.DeepEquals(second, JsonNode.Parse(transport.Requests[1].Parameters)),
            transport.Requests[1].Parameters
        );
        var third = JsonNode.Parse(transport.Requests[0].Parameters)!.AsObject();
        third["inputResponses"] = JsonNode.Parse("{\"again\":{\"action\":\"decline\"}}");
        Assert.True(
            JsonNode.DeepEquals(third, JsonNode.Parse(transport.Requests[2].Parameters)),
            transport.Requests[2].Parameters
        );
    }

    [Theory]
    [InlineData("{\"inputRequests\":{\"confirm\":" + Elicitation + "}}", "OnElicitationRequest")]
    [InlineData(
        "{\"inputRequests\":{\"sample\":{\"method\":\"sampling/createMessage\"}}}",
        "Unsupported input request"
    )]
    [InlineData(
        "{\"inputRequests\":{\"confirm\":{\"method\":\"elicitation/create\",\"params\":{\"mode\":\"url\"}}}}",
        "Unsupported input request"
    )]
    [InlineData("{\"requestState\":42}", "Failed to process")]
    [InlineData("{}", "Failed to process")]
    [UpstreamTest(
        Prefix + "rejects unsupported or invalid input requirements: %j",
        Coverage = UpstreamCoverage.Covered,
        Note = "The handler hint names OnElicitationRequest instead of onElicitationRequest.",
        Commit = "2052b77ab22e6a6f86389752557e260db939d152"
    )]
    public async Task RejectsUnsupportedOrInvalidInputRequirements(string result, string message)
    {
        var node = JsonNode.Parse(result)!.AsObject();
        node["resultType"] = "input_required";
        var (client, transport) = await Setup(node.ToJsonString());

        var error = await Assert.ThrowsAsync<MCPClientError>(() => client.CallToolAsync("deploy"));

        Assert.Contains(message, error.Message);
        Assert.Single(transport.Requests);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "paces state-only retries and stops after ten rounds",
        Note = "Real timers instead of fake ones, so the pacing is checked against the 250ms delay with a margin.",
        Commit = "2052b77ab22e6a6f86389752557e260db939d152"
    )]
    public async Task PacesStateOnlyRetriesAndStopsAfterTenRounds()
    {
        var (client, transport) = await Setup(
            "{\"resultType\":\"input_required\",\"requestState\":\"\"}"
        );

        var watch = Stopwatch.StartNew();
        var rejected = Assert.ThrowsAsync<MCPClientError>(() => client.CallToolAsync("deploy"));
        await Task.Delay(150);
        Assert.Single(transport.Requests);
        var error = await rejected;

        Assert.Contains("10 rounds", error.Message);
        Assert.True(watch.ElapsedMilliseconds >= 2400, watch.ElapsedMilliseconds.ToString());
        Assert.Equal(11, transport.Requests.Count);
        var expected = JsonNode.Parse(transport.Requests[0].Parameters)!.AsObject();
        expected["requestState"] = "";
        Assert.True(
            JsonNode.DeepEquals(expected, JsonNode.Parse(transport.Requests[1].Parameters))
        );
    }

    [Theory]
    [InlineData("abort")]
    [InlineData("close")]
    [InlineData("timeout")]
    [UpstreamTest(
        Prefix + "stops while awaiting input on %s",
        Coverage = UpstreamCoverage.Covered,
        Note = "Real timers instead of fake ones.",
        Commit = "2052b77ab22e6a6f86389752557e260db939d152"
    )]
    public async Task StopsWhileAwaitingInput(string stop)
    {
        var (client, transport) = await Setup(
            "{\"resultType\":\"input_required\",\"inputRequests\":{\"confirm\":"
                + Elicitation
                + "}}"
        );
        var finish = new TaskCompletionSource<McpElicitResult>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        var entered = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        client.OnElicitationRequest(_ =>
        {
            entered.TrySetResult(true);
            return finish.Task;
        });
        using var cancellation = new CancellationTokenSource();

        var rejected = Assert.ThrowsAsync<MCPClientError>(() =>
            client.CallToolAsync(
                "deploy",
                options: new McpRequestOptions
                {
                    CancellationToken = cancellation.Token,
                    MaxTotalTimeout = 300,
                }
            )
        );
        await entered.Task.WaitAsync(TimeSpan.FromSeconds(10));
        if (stop == "abort")
        {
            cancellation.Cancel();
        }
        else if (stop == "close")
        {
            await client.CloseAsync();
        }

        var error = await rejected;
        finish.SetResult(
            new McpElicitResult("accept")
            {
                Content = new Dictionary<string, JsonElement> { ["ok"] = ParseElement("true") },
            }
        );
        await Task.Delay(400);

        var expected = stop switch
        {
            "abort" => "aborted",
            "close" => "closed",
            _ => "timed out",
        };
        Assert.Contains(expected, error.Message);
        Assert.Single(transport.Requests);
    }

    private static JsonElement ParseElement(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    private static async Task<(Client Client, ScriptedTransport Transport)> Setup(
        params string[] results
    )
    {
        var transport = new ScriptedTransport(results);
        var client = await Client.CreateAsync(
            transport,
            new McpClientOptions
            {
                Capabilities = new McpClientCapabilities
                {
                    Elicitation = new McpElicitationCapability(),
                },
            }
        );
        return (client, transport);
    }

    /// <summary>Port of the <c>setup</c> transport: a modern server that answers each request with the next scripted result.</summary>
    private sealed class ScriptedTransport(string[] results) : IMcpProtocolVersionDiscoveryTransport
    {
        private string? _protocolVersion;

        public List<(string Method, string Parameters)> Requests { get; } = [];

        public bool SupportsProtocolVersionDiscovery => true;

        public bool WaitsForProtocolVersionDiscovery => false;

        public string? ProtocolVersion => _protocolVersion;

        public void SetProtocolVersion(string version) => _protocolVersion = version;

        public Task<JsonElement> CallAsync(
            string method,
            JsonElement parameters,
            CancellationToken cancellationToken
        )
        {
            if (method == "server/discover")
            {
                return Task.FromResult(
                    ParseElement(
                        "{\"resultType\":\"complete\",\"supportedVersions\":[\""
                            + Client.LatestProtocolVersion
                            + "\"],\"capabilities\":{\"tools\":{},\"resources\":{},\"prompts\":{}}}"
                    )
                );
            }

            Requests.Add((method, parameters.GetRawText()));
            return Task.FromResult(
                ParseElement(results[Math.Min(Requests.Count - 1, results.Length - 1)])
            );
        }
    }
}
