// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Tests;

public sealed class ProviderHttpToFetchFunctionTimeoutTests
{
    [Fact]
    public async Task ToFetchFunction_waits_for_the_response_body()
    {
        var handler = new DelayedBodyHandler(TimeSpan.FromMilliseconds(500));
        var http = new ProviderHttp(new HttpClient(handler));
        var fetch = http.ToFetchFunction();
        var init = new FetchRequestInit { Method = "GET", Signal = CancellationToken.None };
        var task = fetch("http://example.test/", init);
        var stopwatch = Stopwatch.StartNew();
        var response = await task;
        stopwatch.Stop();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(
            stopwatch.ElapsedMilliseconds >= 400,
            "the fetch function returned before the response body was read: "
                + stopwatch.ElapsedMilliseconds
        );
    }

    private sealed class DelayedBodyHandler(TimeSpan delay) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK);
            response.Content = new DelayedContent(delay);
            return Task.FromResult(response);
        }
    }

    private sealed class DelayedContent(TimeSpan delay) : HttpContent
    {
        protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context)
        {
            return Task.Delay(delay);
        }

        protected override bool TryComputeLength(out long length)
        {
            length = -1;
            return false;
        }
    }
}
