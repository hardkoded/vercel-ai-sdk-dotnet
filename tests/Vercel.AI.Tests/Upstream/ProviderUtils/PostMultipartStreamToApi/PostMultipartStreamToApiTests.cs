// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using static Vercel.AI.Tests.Upstream.ProviderUtils.ApiFetchMock;

namespace Vercel.AI.Tests.Upstream.ProviderUtils.PostMultipartStreamToApi;

/// <summary>Port of <c>post-multipart-stream-to-api.test.ts</c> &gt; <c>postMultipartStreamToApi</c>.</summary>
public sealed class PostMultipartStreamToApiTests
{
    private const string Prefix =
        "packages/provider-utils/src/post-multipart-stream-to-api.test.ts::postMultipartStreamToApi::";

    private sealed record IdResponse(string Id);

    private static IdResponse ValidateId(object? value) =>
        value is Dictionary<string, object?> map
        && map.TryGetValue("id", out var id)
        && id is string text
            ? new IdResponse(text)
            : throw new InvalidOperationException("Invalid response");

    private static Task<JsonResponseHandlerResult<IdResponse>> Post(
        IReadOnlyList<MultipartStreamPart> parts,
        FetchFunction fetch,
        IReadOnlyDictionary<string, string?>? headers = null
    ) =>
        Vercel.AI.ProviderUtils.PostMultipartStreamToApi.PostMultipartStreamToApiAsync(
            "https://api.test.com/files",
            parts,
            ResponseHandlers.CreateJsonResponseHandler(ValidateId),
            ResponseHandlers.CreateStatusCodeErrorResponseHandler(),
            headers,
            fetch: fetch
        );

    /// <summary>A stream that yields <paramref name="chunks"/> and records whether it was released.</summary>
    private sealed class ChunkedStream(params string[] chunks) : Stream
    {
        private readonly Queue<byte[]> _chunks = new(chunks.Select(Encoding.UTF8.GetBytes));

        public bool Released { get; private set; }

        public override int Read(byte[] buffer, int offset, int count)
        {
            if (_chunks.Count == 0)
            {
                return 0;
            }

            var chunk = _chunks.Dequeue();
            Array.Copy(chunk, 0, buffer, offset, chunk.Length);
            return chunk.Length;
        }

        protected override void Dispose(bool disposing)
        {
            Released = true;
            base.Dispose(disposing);
        }

        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => throw new NotSupportedException();
        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override void Flush() { }

        public override long Seek(long offset, SeekOrigin origin) =>
            throw new NotSupportedException();

        public override void SetLength(long value) => throw new NotSupportedException();

        public override void Write(byte[] buffer, int offset, int count) =>
            throw new NotSupportedException();
    }

    /// <summary>One chunk, then waits until it is released, like a stream that stays open.</summary>
    private sealed class OpenStream : Stream
    {
        private bool _first = true;

        public bool Released { get; private set; }

        public override async Task<int> ReadAsync(
            byte[] buffer,
            int offset,
            int count,
            CancellationToken cancellationToken
        )
        {
            if (_first)
            {
                _first = false;
                var chunk = Encoding.UTF8.GetBytes("first-chunk");
                Array.Copy(chunk, 0, buffer, offset, chunk.Length);
                return chunk.Length;
            }

            await Task.Delay(Timeout.Infinite, cancellationToken);
            return 0;
        }

        public override int Read(byte[] buffer, int offset, int count) =>
            throw new NotSupportedException();

        protected override void Dispose(bool disposing)
        {
            Released = true;
            base.Dispose(disposing);
        }

        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => throw new NotSupportedException();
        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override void Flush() { }

        public override long Seek(long offset, SeekOrigin origin) =>
            throw new NotSupportedException();

        public override void SetLength(long value) => throw new NotSupportedException();

        public override void Write(byte[] buffer, int offset, int count) =>
            throw new NotSupportedException();
    }

    /// <summary>A write-only stream that completes <see cref="Seen"/> once <c>marker</c> was written.</summary>
    private sealed class SignalingSink(string marker) : Stream
    {
        private readonly StringBuilder _text = new();
        private readonly TaskCompletionSource<bool> _seen = new(
            TaskCreationOptions.RunContinuationsAsynchronously
        );

        public Task Seen => _seen.Task;

        public override Task WriteAsync(
            byte[] buffer,
            int offset,
            int count,
            CancellationToken cancellationToken
        )
        {
            _text.Append(Encoding.UTF8.GetString(buffer, offset, count));
            if (_text.ToString().Contains(marker))
            {
                _seen.TrySetResult(true);
            }

            return Task.CompletedTask;
        }

        public override void Write(byte[] buffer, int offset, int count) =>
            WriteAsync(buffer, offset, count, default).GetAwaiter().GetResult();

        public override bool CanRead => false;
        public override bool CanSeek => false;
        public override bool CanWrite => true;
        public override long Length => throw new NotSupportedException();
        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override void Flush() { }

        public override int Read(byte[] buffer, int offset, int count) =>
            throw new NotSupportedException();

        public override long Seek(long offset, SeekOrigin origin) =>
            throw new NotSupportedException();

        public override void SetLength(long value) => throw new NotSupportedException();
    }

    private sealed record ParsedPart(
        string Name,
        string? Filename,
        string? ContentType,
        string Body
    );

    /// <summary>Maps to <c>parseCapturedFormData</c>: splits a captured body on its boundary.</summary>
    private static async Task<List<ParsedPart>> ParseCapturedFormData(FetchRequestInit init)
    {
        var contentType = init.Headers["content-type"];
        var boundary =
            "--"
            + contentType.Substring(contentType.IndexOf("boundary=", StringComparison.Ordinal) + 9);
        var text = Encoding.UTF8.GetString(await ReadBody(init));
        var parts = new List<ParsedPart>();
        foreach (var raw in text.Split([boundary], StringSplitOptions.None).Skip(1))
        {
            if (raw.StartsWith("--", StringComparison.Ordinal))
            {
                break;
            }

            var split = raw.IndexOf("\r\n\r\n", StringComparison.Ordinal);
            var head = raw.Substring(0, split);
            var body = raw.Substring(split + 4, raw.Length - split - 4 - 2);
            var name = Regex.Match(head, "name=\"((?:[^\"\\\\]|\\\\.)*)\"").Groups[1].Value;
            var filename = Regex.Match(head, "filename=\"((?:[^\"\\\\]|\\\\.)*)\"");
            var type = Regex.Match(head, "Content-Type: (.*)");
            parts.Add(
                new ParsedPart(
                    name,
                    filename.Success ? filename.Groups[1].Value : null,
                    type.Success ? type.Groups[1].Value.Trim() : null,
                    body
                )
            );
        }

        return parts;
    }

    private static async Task<byte[]> ReadBody(FetchRequestInit init)
    {
        using var output = new MemoryStream();
        await init.Body!.CopyToAsync(output);
        return output.ToArray();
    }

    [Fact]
    [UpstreamTest(
        Prefix + "sends a parseable multipart body with parts in array order",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Sends_a_parseable_multipart_body_with_parts_in_array_order()
    {
        FetchRequestInit? captured = null;
        List<ParsedPart>? parsed = null;
        var mock = new ApiFetchMock(Json(new { id = "file-123" }));
        FetchFunction fetch = async (url, init) =>
        {
            captured = init;
            parsed = await ParseCapturedFormData(init);
            return await mock.Fetch(url, init);
        };

        var result = await Post(
            [
                new MultipartStreamFieldPart("purpose", "batch"),
                new MultipartStreamFieldPart("expires_after[seconds]", "172800"),
                new MultipartStreamFilePart(
                    "file",
                    new ChunkedStream("{\"a\":1}\n", "{\"b\":2}\n"),
                    "batch.jsonl",
                    "application/jsonl"
                ),
            ],
            fetch,
            new Dictionary<string, string?> { ["Authorization"] = "Bearer test" }
        );

        Assert.Equal(new IdResponse("file-123"), result.Value);
        var call = Assert.Single(mock.Calls);
        Assert.Equal("https://api.test.com/files", call.Url);
        Assert.Equal("POST", captured!.Method);
        Assert.Matches(
            "^multipart/form-data; boundary=ai-sdk-multipart-",
            captured!.Headers["content-type"]
        );
        Assert.Equal("Bearer test", captured.Headers["authorization"]);

        Assert.Equal(
            ["purpose", "expires_after[seconds]", "file"],
            parsed!.Select(part => part.Name)
        );
        Assert.Equal("batch", parsed![0].Body);
        Assert.Equal("172800", parsed[1].Body);
        Assert.Equal("batch.jsonl", parsed[2].Filename);
        Assert.Equal("application/jsonl", parsed[2].ContentType);
        Assert.Equal("{\"a\":1}\n{\"b\":2}\n", parsed[2].Body);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "supports Uint8Array file content and omitted filename/mediaType",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Supports_Uint8Array_file_content_and_omitted_filename_mediaType()
    {
        string? bodyText = null;
        List<ParsedPart>? parsed = null;
        var mock = new ApiFetchMock(Json(new { id = "file-456" }));
        FetchFunction fetch = async (url, init) =>
        {
            bodyText = Encoding.UTF8.GetString(await ReadBody(init));
            parsed = await ParseCapturedFormData(init);
            return await mock.Fetch(url, init);
        };

        await Post(
            [new MultipartStreamFilePart("file", Encoding.UTF8.GetBytes("raw-bytes"))],
            fetch
        );

        Assert.Contains("Content-Type: application/octet-stream", bodyText);
        // Without a filename the part still parses as a file (default "blob"): omitting filename= would demote it to a scalar field.
        var file = Assert.Single(parsed!);
        Assert.Equal("blob", file.Filename);
        Assert.Equal("raw-bytes", file.Body);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "escapes CR/LF and quotes in part names and filenames",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Escapes_CR_LF_and_quotes_in_part_names_and_filenames()
    {
        string? bodyText = null;
        var mock = new ApiFetchMock(Json(new { id = "file-789" }));
        FetchFunction fetch = async (url, init) =>
        {
            bodyText = Encoding.UTF8.GetString(await ReadBody(init));
            return await mock.Fetch(url, init);
        };

        await Post(
            [
                new MultipartStreamFilePart(
                    "file",
                    Encoding.UTF8.GetBytes("x"),
                    "evil\"\r\nX-Injected: 1.jsonl"
                ),
            ],
            fetch
        );

        Assert.Contains("filename=\"evil\\\"X-Injected: 1.jsonl\"", bodyText);
        Assert.DoesNotContain("evil\"\r\nX-Injected", bodyText);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "cancels un-entered source streams when fetch rejects before consuming the body",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Cancels_un_entered_source_streams_when_fetch_rejects_before_consuming_the_body()
    {
        var source = new ChunkedStream();
        FetchFunction fetch = (_, _) => throw new HttpRequestException("fetch failed");

        await Assert.ThrowsAnyAsync<Exception>(() =>
            Post(
                [
                    new MultipartStreamFieldPart("purpose", "batch"),
                    new MultipartStreamFilePart("file", source, "batch.jsonl"),
                ],
                fetch
            )
        );

        Assert.True(source.Released);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "cancels an in-flight source read when the request is abandoned mid-body",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Cancels_an_in_flight_source_read_when_the_request_is_abandoned_mid_body()
    {
        // One chunk, then stays open: the writer is suspended in a read.
        var source = new OpenStream();
        FetchFunction fetch = async (_, init) =>
        {
            // Consume the preamble and the first file chunk, leave the next read pending.
            var sink = new SignalingSink("first-chunk");
            var writing = init.Body!.CopyToAsync(sink);
            await sink.Seen;
            GC.KeepAlive(writing.ContinueWith(task => task.Exception, TaskScheduler.Default));
            throw new HttpRequestException("connection reset");
        };

        await Assert.ThrowsAnyAsync<Exception>(() =>
            Post([new MultipartStreamFilePart("file", source, "batch.jsonl")], fetch)
        );

        Assert.True(source.Released);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "throws an APICallError for a failed response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Throws_an_APICallError_for_a_failed_response()
    {
        var mock = new ApiFetchMock(Text("bad request", 400, reason: "Bad Request"));

        await Assert.ThrowsAsync<ApiException>(() =>
            Post([new MultipartStreamFieldPart("purpose", "batch")], mock.Fetch)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "reports part names but never stream contents in error request values",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Reports_part_names_but_never_stream_contents_in_error_request_values()
    {
        var mock = new ApiFetchMock(Text("bad request", 400, reason: "Bad Request"));

        var error = await Assert.ThrowsAsync<ApiException>(() =>
            Post(
                [
                    new MultipartStreamFieldPart("purpose", "batch"),
                    new MultipartStreamFilePart(
                        "file",
                        new ChunkedStream("secret-content"),
                        "batch.jsonl"
                    ),
                ],
                mock.Fetch
            )
        );

        Assert.Equal(
            new Dictionary<string, object?>
            {
                ["purpose"] = "batch",
                ["file"] = "<file:batch.jsonl>",
            },
            error.RequestBodyValues
        );
    }
}
