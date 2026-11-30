// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text;
using System.Threading.Channels;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>Port of <c>openai-responses-language-model.test.ts</c> &gt; <c>OpenAIResponsesLanguageModel &gt; doStream &gt; errors</c>.</summary>
public sealed class DoStreamErrorsTests
{
    private const string Id =
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doStream > errors::";

    private static async Task<ApiException> ThrowsApiError(
        string serverSentEvents,
        string modelId,
        bool includeRawChunks = false
    )
    {
        var capture = new OpenAICapture { ServerSentEvents = serverSentEvents };
        return await Assert
            .ThrowsAnyAsync<ApiException>(async () =>
                await OpenAITestSupport
                    .Read(
                        await OpenAIResponsesStreamSupport
                            .Model(capture, modelId)
                            .DoStreamAsync(
                                OpenAIResponsesStreamSupport.Options(
                                    includeRawChunks: includeRawChunks
                                ),
                                CancellationToken.None
                            )
                    )
                    .ConfigureAwait(false)
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        Id + "should throw an api error when the stream errors before output starts",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_throw_an_api_error_when_the_stream_errors_before_output_starts()
    {
        var error = await ThrowsApiError(
            OpenAIResponsesStreamSupport.FixtureSse("openai-error.1"),
            "gpt-4o-mini"
        );

        Assert.Equal(
            "You exceeded your current quota, please check your plan and billing details. For more information on this error, read the docs: https://platform.openai.com/docs/guides/error-codes/api-errors.",
            error.Message
        );
        Assert.Equal(429, error.StatusCode);
        Assert.False(error.IsRetryable);
    }

    [Fact]
    [UpstreamTest(
        Id
            + "should throw a retryable api error for nested error events with a null code before output starts",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_throw_a_retryable_api_error_for_nested_error_events_with_a_null_code_before_output_starts()
    {
        var error = await ThrowsApiError(
            OpenAIResponsesStreamSupport.InlineSse("err-nested"),
            "gpt-5"
        );

        Assert.Equal("Sorry, something went wrong.", error.Message);
        Assert.Equal(500, error.StatusCode);
        Assert.True(error.IsRetryable);
    }

    [Fact]
    [UpstreamTest(
        Id + "should throw an api error for documented top-level error events before output starts",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_throw_an_api_error_for_documented_top_level_error_events_before_output_starts()
    {
        var error = await ThrowsApiError(
            OpenAIResponsesStreamSupport.InlineSse("err-top"),
            "gpt-4o-mini",
            includeRawChunks: true
        );

        Assert.Equal("Rate limit reached", error.Message);
        Assert.Equal(429, error.StatusCode);
        Assert.True(error.IsRetryable);
    }

    [Fact]
    [UpstreamTest(
        Id
            + "should make the stream available after response.in_progress without waiting for the first output token",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_make_the_stream_available_after_response_in_progress_without_waiting_for_the_first_output_token()
    {
        using var handler = new ControlledStreamHandler();
        var model = OpenAIProvider
            .Create(new OpenAIOptions { ApiKey = "test-api-key" }, handler)
            .ResponsesModel("gpt-4o-mini");

        var streamPromise = model.DoStreamAsync(
            OpenAIResponsesStreamSupport.Options(),
            CancellationToken.None
        );

        handler.Write(
            """data:{"type":"response.created","sequence_number":0,"response":{"id":"resp_in_progress_early","created_at":1741269019,"model":"gpt-4o-2024-07-18","service_tier":null}}"""
        );
        handler.Write(
            """data:{"type":"response.in_progress","sequence_number":1,"response":{"id":"resp_in_progress_early","created_at":1741269019,"model":"gpt-4o-2024-07-18","service_tier":null}}"""
        );
        // the stream now stalls: no output item yet (first token pending)

        // doStream must resolve via the accepted-chunk grace window instead of
        // blocking until the first output token:
        var result = await streamPromise.WaitAsync(TimeSpan.FromSeconds(30));
        var eventsPromise = OpenAITestSupport.Read(result);

        // output arrives after doStream already resolved:
        handler.Write(
            """data:{"type":"response.output_item.added","sequence_number":2,"output_index":0,"item":{"id":"msg_in_progress_early","type":"message"}}"""
        );
        handler.Write(
            """data:{"type":"response.output_text.delta","sequence_number":3,"item_id":"msg_in_progress_early","output_index":0,"delta":"Hello"}"""
        );
        handler.Write(
            """data:{"type":"response.completed","sequence_number":4,"response":{"id":"resp_in_progress_early","object":"response","created_at":1741269019,"status":"completed","error":null,"incomplete_details":null,"model":"gpt-4o-2024-07-18","output":[],"service_tier":null,"usage":{"input_tokens":10,"input_tokens_details":{"cached_tokens":0},"output_tokens":1,"output_tokens_details":{"reasoning_tokens":0},"total_tokens":11}}}"""
        );
        handler.Close();

        var events = await eventsPromise.WaitAsync(TimeSpan.FromSeconds(30));

        var metadata = Assert.Single(events.OfType<ResponseMetadataStreamPart>());
        Assert.Equal("resp_in_progress_early", metadata.Id);
        Assert.Equal("gpt-4o-2024-07-18", metadata.ModelId);
        Assert.Equal(DateTimeOffset.Parse("2025-03-06T13:50:19.000Z"), metadata.Timestamp);
        Assert.Contains(events, part =>
            part is TextDeltaStreamPart { Id: "msg_in_progress_early", Delta: "Hello" }
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should throw an api error when response.failed arrives before output starts",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_throw_an_api_error_when_response_failed_arrives_before_output_starts()
    {
        var error = await ThrowsApiError(
            OpenAIResponsesStreamSupport.InlineSse("err-failed"),
            "gpt-4o-mini"
        );

        Assert.Equal("response failed", error.Message);
        Assert.Equal(500, error.StatusCode);
        Assert.True(error.IsRetryable);
    }

    [Fact]
    [UpstreamTest(
        Id + "should use usage and raw finish reason from a late response.failed event",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_usage_and_raw_finish_reason_from_a_late_response_failed_event()
    {
        var run = await OpenAIResponsesStreamSupport.Run(
            OpenAIResponsesStreamSupport.InlineSse("err-late"),
            "gpt-4o-mini"
        );

        OpenAIResponsesSupport.AssertStreamSnapshot(
            run.Parts,
            "openai-responses-do-stream.err-late"
        );
    }

    // `TestResponseController` with a `controlled-stream` response: the body is written chunk by chunk after the call started.
    private sealed class ControlledStreamHandler : HttpMessageHandler
    {
        private readonly Channel<byte[]> _chunks = Channel.CreateUnbounded<byte[]>();

        public void Write(string eventPayload) =>
            _chunks.Writer.TryWrite(Encoding.UTF8.GetBytes(eventPayload + "\n\n"));

        public void Close() => _chunks.Writer.TryComplete();

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            var content = new StreamContent(new ChannelStream(_chunks.Reader));
            content.Headers.ContentType = new("text/event-stream");
            return Task.FromResult(
                new HttpResponseMessage(HttpStatusCode.OK) { Content = content }
            );
        }
    }

    private sealed class ChannelStream(ChannelReader<byte[]> reader) : Stream
    {
        private byte[] _current = [];
        private int _offset;

        public override bool CanRead => true;

        public override bool CanSeek => false;

        public override bool CanWrite => false;

        public override long Length => throw new NotSupportedException();

        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override async ValueTask<int> ReadAsync(
            Memory<byte> buffer,
            CancellationToken cancellationToken = default
        )
        {
            while (_offset >= _current.Length)
            {
                if (!await reader.WaitToReadAsync(cancellationToken).ConfigureAwait(false))
                {
                    return 0;
                }

                if (reader.TryRead(out var next))
                {
                    _current = next;
                    _offset = 0;
                }
            }

            var count = Math.Min(buffer.Length, _current.Length - _offset);
            _current.AsMemory(_offset, count).CopyTo(buffer);
            _offset += count;
            return count;
        }

        public override Task<int> ReadAsync(
            byte[] buffer,
            int offset,
            int count,
            CancellationToken cancellationToken
        ) => ReadAsync(buffer.AsMemory(offset, count), cancellationToken).AsTask();

        public override int Read(byte[] buffer, int offset, int count) =>
            ReadAsync(buffer.AsMemory(offset, count)).AsTask().GetAwaiter().GetResult();

        public override void Flush() { }

        public override long Seek(long offset, SeekOrigin origin) =>
            throw new NotSupportedException();

        public override void SetLength(long value) => throw new NotSupportedException();

        public override void Write(byte[] buffer, int offset, int count) =>
            throw new NotSupportedException();
    }
}
