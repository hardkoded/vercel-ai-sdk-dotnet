// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using Vercel.AI.Util;

namespace Vercel.AI.Tests.Upstream.ProviderUtils.DownloadBlob;

/// <summary>Port of <c>download-blob.test.ts</c> &gt; <c>downloadBlob() SSRF protection</c>. The port's <c>downloadBlob</c> is <c>Download.GetAsync</c>.</summary>
[Collection("DownloadFetch")]
public sealed class DownloadBlobSsrfProtectionTests
{
    [Fact]
    [UpstreamTest(
        "packages/provider-utils/src/download-blob.test.ts::downloadBlob() SSRF protection::should reject private IPv4 addresses",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_reject_private_IPv4_addresses()
    {
        await AssertBlocked("http://127.0.0.1/file");
        await AssertBlocked("http://10.0.0.1/file");
        await AssertBlocked("http://169.254.169.254/latest/meta-data/");
    }

    [Fact]
    [UpstreamTest(
        "packages/provider-utils/src/download-blob.test.ts::downloadBlob() SSRF protection::should reject localhost",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_reject_localhost()
    {
        await AssertBlocked("http://localhost/file");
    }

    [Fact]
    [UpstreamTest(
        "packages/provider-utils/src/download-blob.test.ts::downloadBlob() SSRF protection::should reject non-http protocols",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_reject_non_http_protocols()
    {
        await AssertBlocked("file:///etc/passwd");
    }

    [Fact]
    [UpstreamTest(
        "packages/provider-utils/src/download-blob.test.ts::downloadBlob() SSRF protection::should reject a redirect to a private IP without requesting it",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_reject_a_redirect_to_a_private_IP_without_requesting_it()
    {
        var calls = new List<(string Url, string Redirect)>();
        var cancelled = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        var headers = new HeaderCollection();
        headers.Add("location", "https://169.254.169.254/latest/meta-data/");
        var response = new DownloadResponse(
            302,
            "Found",
            headers,
            Encoding.UTF8.GetBytes("redirecting")
        )
        {
            OnCancel = () => cancelled.TrySetResult(true),
        };

        await Assert.ThrowsAsync<DownloadError>(() =>
            Download.GetAsync(new Uri("https://evil.com/redirect"), fetch: (url, request) =>
            {
                calls.Add((url, request.Redirect));
                return Task.FromResult(response);
            })
        );

        // The redirect target must never be requested.
        var call = Assert.Single(calls);
        Assert.Equal("https://evil.com/redirect", call.Url);
        Assert.Equal("manual", call.Redirect);
        // The body is cancelled without being awaited, so the open-redirect rejection does not leak the socket.
        Assert.True(await cancelled.Task.WaitAsync(TimeSpan.FromSeconds(10)));
    }

    [Fact]
    [UpstreamTest(
        "packages/provider-utils/src/download-blob.test.ts::downloadBlob() SSRF protection::should reject a redirect to localhost without requesting it",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_reject_a_redirect_to_localhost_without_requesting_it()
    {
        var calls = new List<(string Url, string Redirect)>();
        var cancelled = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        var headers = new HeaderCollection();
        headers.Add("location", "https://localhost:8080/admin");
        var response = new DownloadResponse(
            307,
            "Found",
            headers,
            Encoding.UTF8.GetBytes("redirecting")
        )
        {
            OnCancel = () => cancelled.TrySetResult(true),
        };

        await Assert.ThrowsAsync<DownloadError>(() =>
            Download.GetAsync(new Uri("https://evil.com/redirect"), fetch: (url, request) =>
            {
                calls.Add((url, request.Redirect));
                return Task.FromResult(response);
            })
        );

        // The redirect target must never be requested.
        var call = Assert.Single(calls);
        Assert.Equal("https://evil.com/redirect", call.Url);
        Assert.Equal("manual", call.Redirect);
        // The body is cancelled without being awaited, so the open-redirect rejection does not leak the socket.
        Assert.True(await cancelled.Task.WaitAsync(TimeSpan.FromSeconds(10)));
    }

    [Fact]
    [UpstreamTest(
        "packages/provider-utils/src/download-blob.test.ts::downloadBlob() SSRF protection::should follow redirects to safe URLs",
        Coverage = UpstreamCoverage.Covered,
        Note = "The port's downloadBlob is Download.GetAsync, which returns the bytes and the Content-Type instead of a Blob."
    )]
    public async Task Should_follow_redirects_to_safe_URLs()
    {
        var content = Encoding.UTF8.GetBytes("safe content");
        var calls = new List<(string Url, string Redirect)>();

        var result = await Download.GetAsync(
            new Uri("https://example.com/image.png"),
            fetch: (url, request) =>
            {
                calls.Add((url, request.Redirect));
                if (calls.Count == 1)
                {
                    var headers = new HeaderCollection();
                    headers.Add("location", "https://cdn.example.com/image.png");
                    return Task.FromResult(new DownloadResponse(302, "Found", headers, null));
                }

                return Task.FromResult(DownloadResponse.Bytes(content, "image/png"));
            }
        );

        Assert.Equal("image/png", result.MediaType);
        Assert.Equal(content, result.Data);
        Assert.Equal(2, calls.Count);
        Assert.Equal(("https://cdn.example.com/image.png", "manual"), calls[1]);
    }

    [Fact]
    [UpstreamTest(
        "packages/provider-utils/src/download-blob.test.ts::downloadBlob() SSRF protection::should let the browser follow redirects natively on an opaque redirect",
        Coverage = UpstreamCoverage.Covered,
        Note = "The port's downloadBlob is Download.GetAsync, which returns the bytes and the Content-Type instead of a Blob."
    )]
    public async Task Should_let_the_browser_follow_redirects_natively_on_an_opaque_redirect()
    {
        // In a browser, a manual redirect yields an unreadable opaque-redirect response. SSRF is not
        // reachable from the browser, so the request is re-issued with redirect "follow".
        var previous = Download.IsBrowser;
        Download.IsBrowser = true;
        try
        {
            var content = Encoding.UTF8.GetBytes("image bytes");
            var calls = new List<(string Url, string Redirect)>();

            var result = await Download.GetAsync(
                new Uri("https://example.com/image.png"),
                fetch: (url, request) =>
                {
                    calls.Add((url, request.Redirect));
                    if (calls.Count == 1)
                    {
                        return Task.FromResult(
                            new DownloadResponse(
                                0,
                                string.Empty,
                                new HeaderCollection(),
                                null,
                                "opaqueredirect"
                            )
                        );
                    }

                    return Task.FromResult(DownloadResponse.Bytes(content, "image/png"));
                }
            );

            Assert.Equal(content, result.Data);
            Assert.Equal(
                new[]
                {
                    ("https://example.com/image.png", "manual"),
                    ("https://example.com/image.png", "follow"),
                },
                calls
            );
        }
        finally
        {
            Download.IsBrowser = previous;
        }
    }

    [Fact]
    [UpstreamTest(
        "packages/provider-utils/src/download-blob.test.ts::downloadBlob() SSRF protection::should fail closed on an opaque redirect outside the browser",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_fail_closed_on_an_opaque_redirect_outside_the_browser()
    {
        var previous = Download.IsBrowser;
        Download.IsBrowser = false;
        try
        {
            var calls = 0;
            await Assert.ThrowsAsync<DownloadError>(() =>
                Download.GetAsync(new Uri("https://example.com/redirect"), fetch: (_, _) =>
                {
                    calls++;
                    return Task.FromResult(
                        new DownloadResponse(
                            0,
                            string.Empty,
                            new HeaderCollection(),
                            null,
                            "opaqueredirect"
                        )
                    );
                })
            );

            // The opaque redirect must not be followed.
            Assert.Equal(1, calls);
        }
        finally
        {
            Download.IsBrowser = previous;
        }
    }

    [Fact]
    [UpstreamTest(
        "packages/provider-utils/src/download-blob.test.ts::downloadBlob() SSRF protection::should reject relative redirects that resolve to a blocked host",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_reject_relative_redirects_that_resolve_to_a_blocked_host()
    {
        var calls = 0;
        var headers = new HeaderCollection();
        headers.Add("location", "https://10.0.0.1/internal");

        await Assert.ThrowsAsync<DownloadError>(() =>
            Download.GetAsync(new Uri("https://example.com/redirect"), fetch: (_, _) =>
            {
                calls++;
                return Task.FromResult(new DownloadResponse(302, "Found", headers, null));
            })
        );

        Assert.Equal(1, calls);
    }

    private static async Task AssertBlocked(string url)
    {
        var calls = 0;
        await Assert.ThrowsAsync<DownloadError>(() =>
            Download.GetAsync(new Uri(url), fetch: (_, _) =>
            {
                calls++;
                return Task.FromResult(DownloadResponse.Bytes(new byte[] { 1 }, "text/plain"));
            })
        );
        Assert.Equal(0, calls);
    }
}
