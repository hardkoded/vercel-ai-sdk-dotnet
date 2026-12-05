// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Mcp;
using Vercel.AI.Tests.Upstream.Mcp.McpSseTransport;

namespace Vercel.AI.Tests.Upstream.Mcp;

/// <summary>Port of <c>MockMCPTransport</c> for the events adapter tests.</summary>
internal class EventsMockTransport : IMcpTransport
{
    public List<(string Method, string Parameters)> Calls { get; } = [];

    public virtual Task<JsonElement> CallAsync(
        string method,
        JsonElement parameters,
        CancellationToken cancellationToken
    )
    {
        Calls.Add((method, parameters.GetRawText()));
        return Task.FromResult(Respond(method));
    }

    internal static JsonElement Respond(string method)
    {
        var json = method switch
        {
            "initialize" =>
                "{\"protocolVersion\":\"2025-11-25\",\"serverInfo\":{\"name\":\"events\",\"version\":\"1\"},\"capabilities\":{\"events\":{},\"tools\":{}}}",
            "events/list" => "{\"events\":["
                + McpEventsFixtures.EventDefinition.ToJson().ToJsonString()
                + "],\"nextCursor\":\"catalog_2\"}",
            _ => "{}",
        };
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }
}

/// <summary>
/// An HTTP handler that answers <c>initialize</c> and notifications, recording every request. It also serves the SSE
/// endpoint (see <see cref="SseTestServer"/>): a <c>GET</c> opens the event stream with an <c>endpoint</c> event, and
/// requests POSTed to that endpoint are answered as SSE <c>message</c> events with a 202 response.
/// </summary>
internal sealed class EventsHttpHandler : HttpMessageHandler
{
    private readonly TestResponseController _sse = new();

    private bool _sseStarted;

    public int Requests { get; private set; }

    /// <summary>Ends the SSE stream served to an <c>SseMcpTransport</c>.</summary>
    public void CloseEventStream()
    {
        _sse.Close();
    }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        Requests++;
        if (request.Method == HttpMethod.Get)
        {
            _sseStarted = true;
            var endpoint = new Uri(request.RequestUri!, "/messages?sessionId=events-test");
            _sse.Write("event: endpoint\ndata: " + endpoint + "\n\n");
            return Task.FromResult(SseTestServer.EventStream(_sse));
        }

        var body = request.Content?.ReadAsStringAsync().GetAwaiter().GetResult() ?? "{}";
        var message = JsonNode.Parse(body)!;
        if (message["id"] is null)
        {
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.Accepted));
        }

        var result = Respond(message["method"]!.GetValue<string>());
        var json = new JsonObject
        {
            ["jsonrpc"] = "2.0",
            ["id"] = message["id"]!.DeepClone(),
            ["result"] = JsonNode.Parse(result),
        };
        if (_sseStarted)
        {
            _sse.Write("event: message\ndata: " + json.ToJsonString() + "\n\n");
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.Accepted));
        }

        return Task.FromResult(
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json.ToJsonString(), Encoding.UTF8, "application/json"),
            }
        );
    }

    private static string Respond(string method) =>
        EventsMockTransport.Respond(method).GetRawText();
}

/// <summary>Port of the <c>createOperations</c> mock: records calls and returns fixed subscriptions.</summary>
internal sealed class RecordingOperations : IMcpEventOperations
{
    public ManagedSubscription Subscription { get; set; } =
        new()
        {
            Id = "managed_1",
            Name = "comment.created",
            Arguments = [],
            Status = ManagedSubscriptionStatus.Active,
            ExpiresAt = null,
        };

    public ManagedSubscriptionsPage Page { get; set; } = new();

    public List<ManagedSubscribeInput> SubscribeCalls { get; } = [];

    public List<string> GetCalls { get; } = [];

    public List<ManagedListSubscriptionsInput?> ListCalls { get; } = [];

    public List<string> UnsubscribeCalls { get; } = [];

    public List<CancellationToken> Tokens { get; } = [];

    public Exception? NextError { get; set; }

    public int TotalCalls =>
        SubscribeCalls.Count + GetCalls.Count + ListCalls.Count + UnsubscribeCalls.Count;

    public Task<ManagedSubscription> SubscribeAsync(
        ManagedSubscribeInput input,
        CancellationToken cancellationToken = default
    )
    {
        SubscribeCalls.Add(input);
        Tokens.Add(cancellationToken);
        return Complete(Subscription);
    }

    public Task<ManagedSubscription> GetSubscriptionAsync(
        string id,
        CancellationToken cancellationToken = default
    )
    {
        GetCalls.Add(id);
        Tokens.Add(cancellationToken);
        return Complete(Subscription);
    }

    public Task<ManagedSubscriptionsPage> ListSubscriptionsAsync(
        ManagedListSubscriptionsInput? input = null,
        CancellationToken cancellationToken = default
    )
    {
        ListCalls.Add(input);
        Tokens.Add(cancellationToken);
        return Complete(Page);
    }

    public Task<ManagedSubscription> UnsubscribeAsync(
        string id,
        CancellationToken cancellationToken = default
    )
    {
        UnsubscribeCalls.Add(id);
        Tokens.Add(cancellationToken);
        return Complete(
            new ManagedSubscription
            {
                Id = Subscription.Id,
                Name = Subscription.Name,
                Arguments = Subscription.Arguments,
                Status = ManagedSubscriptionStatus.Stopped,
                CleanupStatus = ManagedSubscriptionCleanupStatus.Pending,
            }
        );
    }

    private Task<T> Complete<T>(T value)
    {
        if (NextError is { } error)
        {
            NextError = null;
            return Task.FromException<T>(error);
        }

        return Task.FromResult(value);
    }
}

/// <summary>An adapter that records the contexts it receives.</summary>
internal sealed class RecordingAdapter(Func<McpEventAdapterContext, IMcpEventOperations> create)
    : IMcpEventAdapter
{
    public List<McpEventAdapterContext> Contexts { get; } = [];

    public IMcpEventOperations CreateAdapter(McpEventAdapterContext context)
    {
        Contexts.Add(context);
        return create(context);
    }
}
