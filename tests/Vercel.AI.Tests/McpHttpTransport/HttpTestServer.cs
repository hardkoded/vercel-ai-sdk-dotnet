// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Net.Http.Headers;
using System.Text;
using Vercel.AI.Tests.Upstream.Mcp.McpSseTransport;

namespace Vercel.AI.Tests.McpHttpTransport;

/// <summary>
/// Stands in for upstream's <c>createTestServer</c> on <c>http://localhost:4000/mcp</c>. Every request, GET or POST or DELETE,
/// goes to <see cref="Response"/> with its call number.
/// </summary>
internal sealed class HttpTestServer : HttpMessageHandler
{
    public const string Url = "http://localhost:4000/mcp";

    public List<RecordedCall> Calls { get; } = [];

    /// <summary>Builds the response to a request from its call number.</summary>
    public Func<
        int,
        HttpRequestMessage,
        CancellationToken,
        Task<HttpResponseMessage>
    > Response { get; set; } =
        (_, _, _) =>
            Task.FromResult(Json("{\"jsonrpc\":\"2.0\",\"id\":1,\"result\":{\"ok\":true}}"));

    public void Respond(Func<int, HttpResponseMessage> respond)
    {
        Response = (callNumber, _, _) => Task.FromResult(respond(callNumber));
    }

    public static HttpResponseMessage Json(
        string body,
        params (string Name, string Value)[] headers
    )
    {
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        };
        foreach (var (name, value) in headers)
        {
            response.Headers.TryAddWithoutValidation(name, value);
        }

        return response;
    }

    public static HttpResponseMessage Empty(HttpStatusCode status) => new(status);

    public static HttpResponseMessage Error(HttpStatusCode status, string body) =>
        new(status) { Content = new StringContent(body, Encoding.UTF8, "text/plain") };

    public static HttpResponseMessage Controlled(TestResponseController controller)
    {
        var content = new StreamContent(controller.Stream);
        content.Headers.ContentType = MediaTypeHeaderValue.Parse("text/event-stream");
        return new HttpResponseMessage(HttpStatusCode.OK) { Content = content };
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var header in request.Headers)
        {
            headers[header.Key] = string.Join(", ", header.Value);
        }

        var body = string.Empty;
        if (request.Content != null)
        {
            foreach (var header in request.Content.Headers)
            {
                headers[header.Key] = string.Join(", ", header.Value);
            }

            body = await request.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        }

        int callNumber;
        lock (Calls)
        {
            callNumber = Calls.Count;
            Calls.Add(
                new RecordedCall(
                    request.Method.Method,
                    request.RequestUri!.AbsoluteUri,
                    headers,
                    body
                )
            );
        }

        return await Response(callNumber, request, cancellationToken).ConfigureAwait(false);
    }

    public async Task WaitForCallAsync(int index)
    {
        for (var attempt = 0; attempt < 500; attempt++)
        {
            lock (Calls)
            {
                if (Calls.Count > index)
                {
                    return;
                }
            }

            await Task.Delay(10).ConfigureAwait(false);
        }

        throw new TimeoutException("Call " + index + " never arrived.");
    }
}
