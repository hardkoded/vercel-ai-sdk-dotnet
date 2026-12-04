// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Tests.Upstream.ProviderUtils.PostToApi;

/// <summary>Port of <c>post-to-api.test.ts</c> &gt; <c>postJsonToApi</c>.</summary>
public sealed class PostJsonToApiTests
{
    private const string Prefix =
        "packages/provider-utils/src/post-to-api.test.ts::postJsonToApi::";

    /// <summary>Sends a chunk, then fails with <paramref name="error"/>, like a stream that errors after it enqueued data.</summary>
    private sealed class FailingContent(Exception error) : HttpContent
    {
        protected override async Task SerializeToStreamAsync(
            Stream stream,
            TransportContext? context
        )
        {
            var chunk = System.Text.Encoding.UTF8.GetBytes("{\"value\":");
            await stream.WriteAsync(chunk, 0, chunk.Length);
            throw error;
        }

        protected override bool TryComputeLength(out long length)
        {
            length = 0;
            return false;
        }

        protected override Task<Stream> CreateContentReadStreamAsync() =>
            Task.FromResult<Stream>(new ErroringStream(error));
    }

    private sealed class ErroringStream(Exception error)
        : MemoryStream(System.Text.Encoding.UTF8.GetBytes("{\"value\":"))
    {
        public override int Read(byte[] buffer, int offset, int count)
        {
            var read = base.Read(buffer, offset, count);
            return read > 0 ? read : throw error;
        }

        public override Task<int> ReadAsync(
            byte[] buffer,
            int offset,
            int count,
            CancellationToken cancellationToken
        )
        {
            var read = base.Read(buffer, offset, count);
            return read > 0 ? Task.FromResult(read) : throw error;
        }

        public override ValueTask<int> ReadAsync(
            Memory<byte> buffer,
            CancellationToken cancellationToken = default
        )
        {
            var read = base.Read(buffer.Span);
            return read > 0 ? new ValueTask<int>(read) : throw error;
        }
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should mark socket errors while reading successful response bodies as retryable",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_mark_socket_errors_while_reading_successful_response_bodies_as_retryable()
    {
        var socketError = new IOException(
            "other side closed",
            new SocketException((int)SocketError.ConnectionReset)
        );
        var terminatedError = new InvalidOperationException("terminated", socketError);
        FetchFunction fetch = (_, _) =>
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new FailingContent(terminatedError),
            };
            response.Headers.TryAddWithoutValidation("x-request-id", "request-id");
            return Task.FromResult(response);
        };

        Exception? observedError = null;
        try
        {
            await Vercel.AI.ProviderUtils.PostToApi.PostJsonToApiAsync(
                "https://api.example.com/v1/generate",
                new Dictionary<string, object?> { ["prompt"] = "test" },
                ResponseHandlers.CreateJsonResponseHandler<object?>(),
                ResponseHandlers.CreateStatusCodeErrorResponseHandler(),
                fetch: fetch
            );
        }
        catch (Exception error)
        {
            observedError = error;
        }

        var apiError = Assert.IsType<ApiException>(observedError);
        Assert.Equal("Failed to process successful response", apiError.Message);
        Assert.Same(terminatedError, apiError.InnerException);
        Assert.Equal(200, apiError.StatusCode);
        Assert.Equal("request-id", apiError.ResponseHeaders!["x-request-id"]);
        Assert.True(apiError.IsRetryable);
    }
}
