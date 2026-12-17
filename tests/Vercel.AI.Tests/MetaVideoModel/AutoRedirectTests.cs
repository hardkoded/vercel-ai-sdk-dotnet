// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using Vercel.AI.OpenAICompatible;
using static Vercel.AI.Tests.MetaVideoModel.MetaVideoModelTestSupport;
using MetaProviderType = Vercel.AI.Meta.MetaProvider;

namespace Vercel.AI.Tests.MetaVideoModel;

/// <summary>.NET-only: a supplied handler that follows redirects by itself must not forward custom headers off the API origin.</summary>
public sealed class AutoRedirectTests
{
    [Fact]
    public async Task A_supplied_auto_following_handler_does_not_forward_custom_headers_to_the_cdn()
    {
        var sent = new List<(string Url, string? Custom)>();
        var handler = new FollowingHandler(request =>
        {
            var url = request.RequestUri!.AbsoluteUri;
            sent.Add(
                (url, request.Headers.TryGetValues("x-custom-header", out var v) ? v.First() : null)
            );
            if (url == ContentUrl)
            {
                var redirect = new HttpResponseMessage(HttpStatusCode.Found);
                redirect.Headers.Location = new Uri(CdnUrl);
                return redirect;
            }

            if (url == CdnUrl)
            {
                return Vercel.AI.Tests.MoreProviders.ParityHandler.Bytes(Mp4Bytes, "video/mp4");
            }

            return Vercel.AI.Tests.MoreProviders.ParityHandler.Json(
                CompletedTextOnlyJob().ToJsonString()
            );
        });
        var provider = MetaProviderType.Create(
            new OpenAICompatibleOptions
            {
                ApiKey = "test-api-key",
                DownloadHttpClient = new HttpClient(handler, disposeHandler: false),
            },
            handler
        );

        var result = await provider
            .Video("muse-video-2.0")
            .DoStatusAsync(
                StatusCall(BaseOperation, Headers("x-custom-header", "secret-header")),
                CancellationToken.None
            );

        Assert.Equal("completed", result.Status);
        Assert.False(handler.AllowAutoRedirect);
        Assert.Equal(("https://cdn.example.com/videos/video_abc123.mp4", (string?)null), sent[^1]);
        Assert.Equal("secret-header", sent.First(call => call.Url == ContentUrl).Custom);
    }

    /// <summary>Follows redirects itself while <see cref="AllowAutoRedirect"/> is on, and forwards the request headers.</summary>
    private sealed class FollowingHandler(Func<HttpRequestMessage, HttpResponseMessage> respond)
        : HttpMessageHandler
    {
        public bool AllowAutoRedirect { get; set; } = true;

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            var response = respond(request);
            if (AllowAutoRedirect && response.Headers.Location is { } location)
            {
                using var next = new HttpRequestMessage(HttpMethod.Get, location);
                foreach (var header in request.Headers)
                {
                    next.Headers.TryAddWithoutValidation(header.Key, header.Value);
                }

                return Task.FromResult(respond(next));
            }

            return Task.FromResult(response);
        }
    }
}
