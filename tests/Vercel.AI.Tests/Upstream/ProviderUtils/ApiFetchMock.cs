// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Tests.Upstream.ProviderUtils;

/// <summary>Stands in for upstream's <c>vi.fn()</c> fetch: replays queued responses (the last one repeats) and records every call.</summary>
internal sealed class ApiFetchMock
{
    private readonly Queue<Func<HttpResponseMessage>> _responses;
    private Func<HttpResponseMessage>? _last;

    public ApiFetchMock(params Func<HttpResponseMessage>[] responses)
    {
        _responses = new Queue<Func<HttpResponseMessage>>(responses);
    }

    public List<(string Url, FetchRequestInit Init)> Calls { get; } = [];

    public FetchFunction Fetch =>
        (url, init) =>
        {
            Calls.Add((url, init));
            if (_responses.Count > 0)
            {
                _last = _responses.Dequeue();
            }

            return Task.FromResult(_last!());
        };

    public static Func<HttpResponseMessage> Json(object value, int status = 200) =>
        Text(
            JsonSerializer.Serialize(value, JsonSerializerOptions.Web),
            status,
            "application/json"
        );

    public static Func<HttpResponseMessage> Text(
        string body,
        int status = 200,
        string? contentType = null,
        string? reason = null
    ) =>
        () =>
        {
            var response = new HttpResponseMessage((HttpStatusCode)status)
            {
                Content = new StringContent(body, Encoding.UTF8),
                ReasonPhrase = reason,
            };
            if (contentType != null)
            {
                response.Content.Headers.ContentType =
                    new System.Net.Http.Headers.MediaTypeHeaderValue(contentType);
            }

            return response;
        };

    public static Func<HttpResponseMessage> Redirect(string location) =>
        () =>
        {
            var response = new HttpResponseMessage(HttpStatusCode.Found);
            response.Headers.TryAddWithoutValidation("location", location);
            return response;
        };

    /// <summary>The <c>{ name, value }</c> body that upstream's <c>mockResponseSchema</c> validates.</summary>
    public sealed record MockValue(string Name, double Value);

    /// <summary>Maps to <c>z.object({ name: z.string(), value: z.number() })</c>.</summary>
    public static MockValue ValidateMockValue(object? value)
    {
        if (
            value is Dictionary<string, object?> map
            && map.TryGetValue("name", out var name)
            && name is string text
            && map.TryGetValue("value", out var number)
            && number is double d
        )
        {
            return new MockValue(text, d);
        }

        throw new InvalidOperationException("Invalid mock value");
    }
}
