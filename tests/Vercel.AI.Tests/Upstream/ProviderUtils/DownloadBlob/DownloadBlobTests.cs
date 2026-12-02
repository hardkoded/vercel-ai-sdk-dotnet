// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Net.Http;
using System.Text;
using Vercel.AI.OpenAI;
using Vercel.AI.Util;

namespace Vercel.AI.Tests.Upstream.ProviderUtils.DownloadBlob;

/// <summary>Port of <c>download-blob.test.ts</c> &gt; <c>downloadBlob()</c>. The port's <c>downloadBlob</c> is <c>Download.GetAsync</c>, except where a test builds an <c>OpenAIProvider</c> for <c>ImageFileDownload.DownloadBlobAsync</c>.</summary>
[Collection("DownloadFetch")]
public sealed class DownloadBlobTests
{
    [Fact]
    [UpstreamTest(
        "packages/provider-utils/src/download-blob.test.ts::downloadBlob()::uses an injected transport while retaining URL and redirect checks",
        Coverage = UpstreamCoverage.Covered,
        Note = "Upstream also checks signal is undefined. HttpClient always wraps the caller token with its own timeout token, so the port cannot assert an absent signal.",
        Commit = "2ebc78b65435926718879f85a1a85687b053c542"
    )]
    public async Task Uses_an_injected_transport_while_retaining_url_and_redirect_checks()
    {
        // The injected transport is the download client. Its request init is the DownloadRequest handed to Download.Fetch.
        var requests = new List<(string Url, string Redirect)>();
        var runtime = new Handler(_ => new HttpResponseMessage(HttpStatusCode.OK));
        var previous = Download.Fetch;
        try
        {
            Download.Fetch = (url, request) =>
            {
                requests.Add((url, request.Redirect));
                return Task.FromResult(DownloadResponse.Text("content"));
            };
            var options = new OpenAIOptions
            {
                ApiKey = "test-api-key",
                DownloadHttpClient = new HttpClient(
                    new GlobalFetchHandler(allowAutoRedirect: false)
                ),
            };
            var provider = OpenAIProvider.Create(options, runtime);

            var blob = await ImageFileDownload.DownloadBlobAsync(
                provider,
                new Dictionary<string, string?>(),
                "https://files.example.com/file",
                CancellationToken.None
            );
            Assert.Equal("content", Encoding.UTF8.GetString(blob.Data));
            Assert.Equal(new[] { ("https://files.example.com/file", "manual") }, requests);

            await Assert.ThrowsAsync<Vercel.AI.GenerateText.DownloadException>(() =>
                ImageFileDownload.DownloadBlobAsync(
                    provider,
                    new Dictionary<string, string?>(),
                    "http://127.0.0.1/file",
                    CancellationToken.None
                )
            );
            Assert.Single(requests);
            Assert.Equal(0, runtime.Calls);
        }
        finally
        {
            Download.Fetch = previous;
        }
    }

    [Fact]
    [UpstreamTest(
        "packages/provider-utils/src/download-blob.test.ts::downloadBlob()::should download a blob successfully",
        Coverage = UpstreamCoverage.Covered,
        Note = "The port's downloadBlob is Download.GetAsync, which returns the bytes and the Content-Type instead of a Blob."
    )]
    public async Task Should_download_a_blob_successfully()
    {
        var content = Encoding.UTF8.GetBytes("test content");
        var calls = new List<(string Url, string Redirect, CancellationToken Signal)>();
        var result = await Download.GetAsync(
            new Uri("https://example.com/image.png"),
            fetch: (url, request) =>
            {
                calls.Add((url, request.Redirect, request.AbortSignal));
                return Task.FromResult(DownloadResponse.Bytes(content, "image/png"));
            }
        );

        Assert.Equal("image/png", result.MediaType);
        Assert.Equal(content, result.Data);
        var call = Assert.Single(calls);
        Assert.Equal("https://example.com/image.png", call.Url);
        Assert.Equal("manual", call.Redirect);
    }

    [Fact]
    [UpstreamTest(
        "packages/provider-utils/src/download-blob.test.ts::downloadBlob()::should throw DownloadError on non-ok response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_throw_DownloadError_on_non_ok_response()
    {
        DownloadFetch fetch = (_, _) =>
            Task.FromResult(new DownloadResponse(404, "Not Found", new HeaderCollection(), null));
        await Assert.ThrowsAsync<DownloadError>(() =>
            Download.GetAsync(new Uri("https://example.com/not-found.png"), fetch: fetch)
        );

        var error = await Assert.ThrowsAsync<DownloadError>(() =>
            Download.GetAsync(new Uri("https://example.com/not-found.png"), fetch: fetch)
        );
        Assert.True(DownloadError.IsInstance(error));
        Assert.Equal("https://example.com/not-found.png", error.Url);
        Assert.Equal(404, error.StatusCode);
        Assert.Equal("Not Found", error.StatusText);
        Assert.Equal(
            "Failed to download https://example.com/not-found.png: 404 Not Found",
            error.Message
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/provider-utils/src/download-blob.test.ts::downloadBlob()::should throw DownloadError on network error",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_throw_DownloadError_on_network_error()
    {
        var networkError = new InvalidOperationException("Network error");
        DownloadFetch fetch = (_, _) => throw networkError;
        await Assert.ThrowsAsync<DownloadError>(() =>
            Download.GetAsync(new Uri("https://example.com/network-error.png"), fetch: fetch)
        );

        var error = await Assert.ThrowsAsync<DownloadError>(() =>
            Download.GetAsync(new Uri("https://example.com/network-error.png"), fetch: fetch)
        );
        Assert.True(DownloadError.IsInstance(error));
        Assert.Equal("https://example.com/network-error.png", error.Url);
        Assert.Same(networkError, error.InnerException);
        Assert.Contains("Network error", error.Message);
    }

    [Fact]
    [UpstreamTest(
        "packages/provider-utils/src/download-blob.test.ts::downloadBlob()::should re-throw DownloadError without wrapping",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_re_throw_DownloadError_without_wrapping()
    {
        var originalError = DownloadError.FromStatus(
            "https://example.com/original.png",
            500,
            "Internal Server Error"
        );

        var error = await Assert.ThrowsAsync<DownloadError>(() =>
            Download.GetAsync(new Uri("https://example.com/test.png"), fetch: (_, _) =>
                throw originalError
            )
        );

        Assert.Same(originalError, error);
        Assert.True(DownloadError.IsInstance(error));
        Assert.Equal("https://example.com/original.png", error.Url);
        Assert.Equal(500, error.StatusCode);
    }

    [Fact]
    [UpstreamTest(
        "packages/provider-utils/src/download-blob.test.ts::downloadBlob()::should cancel the body on non-ok response (prevents socket leak)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_cancel_the_body_on_non_ok_response()
    {
        var cancelled = false;
        var response = new DownloadResponse(404, "Not Found", new HeaderCollection(), new byte[10])
        {
            OnCancel = () => cancelled = true,
        };

        await Assert.ThrowsAsync<DownloadError>(() =>
            Download.GetAsync(new Uri("https://example.com/not-found.png"), fetch: (_, _) =>
                Task.FromResult(response)
            )
        );

        Assert.True(cancelled);
    }

    [Fact]
    [UpstreamTest(
        "packages/provider-utils/src/download-blob.test.ts::downloadBlob()::should cancel the body when Content-Length exceeds limit (prevents socket leak)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_cancel_the_body_when_Content_Length_exceeds_limit()
    {
        var cancelled = false;
        var headers = new HeaderCollection();
        headers.Add("content-length", (3L * 1024 * 1024 * 1024).ToString());
        var response = new DownloadResponse(200, "OK", headers, new byte[10])
        {
            OnCancel = () => cancelled = true,
        };

        await Assert.ThrowsAsync<DownloadError>(() =>
            Download.GetAsync(new Uri("https://example.com/huge.bin"), fetch: (_, _) =>
                Task.FromResult(response)
            )
        );

        Assert.True(cancelled);
    }

    [Fact]
    [UpstreamTest(
        "packages/provider-utils/src/download-blob.test.ts::downloadBlob()::should abort when response exceeds default size limit",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_abort_when_response_exceeds_default_size_limit()
    {
        var headers = new HeaderCollection();
        headers.Add("content-length", (3L * 1024 * 1024 * 1024).ToString());

        var error = await Assert.ThrowsAsync<DownloadError>(() =>
            Download.GetAsync(new Uri("https://example.com/huge.bin"), fetch: (_, _) =>
                Task.FromResult(new DownloadResponse(200, "OK", headers, new byte[10]))
            )
        );

        Assert.True(DownloadError.IsInstance(error));
        Assert.Contains("exceeded maximum size", error.Message);
    }

    [Fact]
    [UpstreamTest(
        "packages/provider-utils/src/download-blob.test.ts::downloadBlob()::should pass abortSignal to fetch",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_abortSignal_to_fetch()
    {
        using var source = new CancellationTokenSource();
        source.Cancel();
        var calls = new List<(string Url, string Redirect, CancellationToken Signal)>();

        var error = await Assert.ThrowsAsync<DownloadError>(() =>
            Download.GetAsync(
                new Uri("https://example.com/file.bin"),
                abortSignal: source.Token,
                fetch: (url, request) =>
                {
                    calls.Add((url, request.Redirect, request.AbortSignal));
                    throw new OperationCanceledException("The operation was aborted.");
                }
            )
        );

        Assert.True(DownloadError.IsInstance(error));
        var call = Assert.Single(calls);
        Assert.Equal("https://example.com/file.bin", call.Url);
        Assert.Equal(source.Token, call.Signal);
        Assert.Equal("manual", call.Redirect);
    }

    private sealed class Handler(Func<HttpRequestMessage, HttpResponseMessage> respond)
        : HttpMessageHandler
    {
        public int Calls { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            Calls++;
            return Task.FromResult(respond(request));
        }
    }
}
