// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text;

namespace Vercel.AI.Tests.VercelOidc;

/// <summary>Stands in for upstream's <c>fetch</c> mock: queued answers (<c>mockResolvedValueOnce</c>), then a default one.</summary>
internal sealed class FetchMock : HttpMessageHandler
{
    private readonly Queue<Func<CancellationToken, Task<HttpResponseMessage>>> _once = new();
    private readonly List<(HttpRequestMessage Request, string Body)> _calls = [];

    public Func<CancellationToken, Task<HttpResponseMessage>>? Always { get; set; }

    public IReadOnlyList<(HttpRequestMessage Request, string Body)> Calls
    {
        get
        {
            lock (_calls)
            {
                return _calls.ToArray();
            }
        }
    }

    public void Once(Func<CancellationToken, Task<HttpResponseMessage>> answer) =>
        _once.Enqueue(answer);

    public void Once(Func<HttpResponseMessage> answer) => Once(_ => Task.FromResult(answer()));

    public void Returns(Func<HttpResponseMessage> answer) =>
        Always = _ => Task.FromResult(answer());

    public static HttpResponseMessage Json(string json, int status = 200, string? retryAfter = null)
    {
        var response = new HttpResponseMessage((HttpStatusCode)status)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json"),
        };
        if (retryAfter is not null)
        {
            response.Headers.TryAddWithoutValidation("Retry-After", retryAfter);
        }

        return response;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        var body = request.Content is null
            ? ""
            : await request.Content.ReadAsStringAsync(cancellationToken);
        Func<CancellationToken, Task<HttpResponseMessage>> answer;
        lock (_calls)
        {
            _calls.Add((request, body));
            answer = _once.Count > 0 ? _once.Dequeue() : Always!;
        }

        return await answer(cancellationToken);
    }
}
