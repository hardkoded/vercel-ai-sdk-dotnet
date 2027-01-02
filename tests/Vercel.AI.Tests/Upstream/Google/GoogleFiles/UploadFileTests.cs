// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using static Vercel.AI.Tests.Upstream.Google.GoogleFiles.GoogleFilesMock;

namespace Vercel.AI.Tests.Upstream.Google.GoogleFiles;

/// <summary>Port of <c>google-files.test.ts</c> &gt; <c>GoogleFiles &gt; uploadFile</c>.</summary>
public sealed class UploadFileTests
{
    private const string Prefix =
        "packages/google/src/google-files.test.ts::GoogleFiles > uploadFile::";

    [Fact]
    [UpstreamTest(
        Prefix + "should reject stream data at runtime and cancel the stream",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldRejectStreamDataAtRuntimeAndCancelTheStream()
    {
        var stream = new UploadStream();
        var (mock, provider) = Create();

        await Assert.ThrowsAsync<UnsupportedFunctionalityException>(() =>
            provider
                .Files()
                .UploadFileAsync(
                    Call(stream, "application/pdf", dataType: "stream"),
                    CancellationToken.None
                )
        );

        Assert.True(stream.Cancelled);
        Assert.Empty(mock.Calls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should thread per-call headers and abortSignal through the upload",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldThreadPerCallHeadersAndAbortSignalThroughTheUpload()
    {
        var (mock, provider) = Create();
        using var controller = new CancellationTokenSource();
        var signals = new List<CancellationToken>();
        provider.Http.OnRequest = signals.Add;

        await provider
            .Files()
            .UploadFileAsync(
                Call(
                    new byte[] { 1, 2, 3 },
                    "application/pdf",
                    headers: new Dictionary<string, string> { ["x-request-id"] = "req-1" }
                ),
                controller.Token
            );

        var initCall = mock.Calls.First(call => call.Url.Contains("/upload/v1beta/files"));
        Assert.Equal("req-1", initCall.Headers["x-request-id"]);
        Assert.Equal(controller.Token, signals[0]);

        Assert.Equal(DefaultUploadUrl, mock.Calls[1].Url);
        Assert.Equal(controller.Token, signals[1]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send correct headers for resumable upload initiation",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldSendCorrectHeadersForResumableUploadInitiation()
    {
        var (mock, provider) = Create();

        await provider
            .Files()
            .UploadFileAsync(
                Call(new byte[] { 1, 2, 3 }, "application/pdf"),
                CancellationToken.None
            );

        var headers = mock.Calls.Last(call => call.Url.Contains("/upload/v1beta/files")).Headers;
        Assert.Equal("resumable", headers["X-Goog-Upload-Protocol"]);
        Assert.Equal("start", headers["X-Goog-Upload-Command"]);
        Assert.Equal("3", headers["X-Goog-Upload-Header-Content-Length"]);
        Assert.Equal("application/pdf", headers["X-Goog-Upload-Header-Content-Type"]);
        Assert.Equal("application/json", headers["Content-Type"]);
        Assert.Equal("test-api-key", headers["x-goog-api-key"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should include displayName in initiation body when provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldIncludeDisplayNameInInitiationBodyWhenProvided()
    {
        var (mock, provider) = Create();

        await provider
            .Files()
            .UploadFileAsync(
                Call(
                    new byte[] { 1 },
                    "text/plain",
                    providerOptions: "{\"google\":{\"displayName\":\"my-document\"}}"
                ),
                CancellationToken.None
            );

        var body = mock.Calls.Last(call =>
            call.Url.Contains("/upload/v1beta/files") && call.Body.Length > 0
        );
        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse("{\"file\":{\"display_name\":\"my-document\"}}"),
                JsonNode.Parse(body.Body)
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should omit displayName from body when not provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldOmitDisplayNameFromBodyWhenNotProvided()
    {
        var (mock, provider) = Create();

        await provider
            .Files()
            .UploadFileAsync(
                Call(new byte[] { 1 }, "application/octet-stream", providerOptions: "{}"),
                CancellationToken.None
            );

        var body = mock.Calls.Last(call =>
            call.Url.Contains("/upload/v1beta/files") && call.Body.Length > 0
        );
        Assert.True(
            JsonNode.DeepEquals(JsonNode.Parse("{\"file\":{}}"), JsonNode.Parse(body.Body))
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send ArrayBuffer-backed data and let fetch derive its content length",
        Coverage = UpstreamCoverage.Partial,
        Note = "Upstream copies a SharedArrayBuffer-backed Uint8Array into an ArrayBuffer-backed one. .NET has only byte[], so the copy has no counterpart. The sent bytes, the method and the headers are checked."
    )]
    public async Task ShouldSendArrayBufferBackedDataAndLetFetchDeriveItsContentLength()
    {
        const string uploadUrl = "https://upload.example.com/resume-session";
        var (mock, provider) = Create(uploadUrl: uploadUrl);

        await provider
            .Files()
            .UploadFileAsync(
                Call(new byte[] { 10, 20, 30 }, "application/octet-stream", providerOptions: "{}"),
                CancellationToken.None
            );

        var upload = mock.Calls.Single(call => call.Url == uploadUrl);
        Assert.Equal("POST", upload.Method);
        Assert.False(upload.Headers.ContainsKey("Content-Length"));
        Assert.Equal("0", upload.Headers["X-Goog-Upload-Offset"]);
        Assert.Equal("upload, finalize", upload.Headers["X-Goog-Upload-Command"]);
        Assert.Equal(new byte[] { 10, 20, 30 }, upload.Body);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should preserve ArrayBuffer-backed upload data",
        Coverage = UpstreamCoverage.Partial,
        Note = "Upstream checks that the offset view is passed through by identity (toBe). .NET has only byte[], so only the bytes are compared."
    )]
    public async Task ShouldPreserveArrayBufferBackedUploadData()
    {
        const string uploadUrl = "https://upload.example.com/resume-session";
        var (mock, provider) = Create(uploadUrl: uploadUrl);
        var bytes = new byte[] { 10, 20, 30 };

        await provider
            .Files()
            .UploadFileAsync(
                Call(bytes, "application/octet-stream", providerOptions: "{}"),
                CancellationToken.None
            );

        Assert.Equal(bytes, mock.Calls.Single(call => call.Url == uploadUrl).Body);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should return providerReference with google key set to file URI",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldReturnProviderReferenceWithGoogleKeySetToFileUri()
    {
        var (_, provider) = Create();

        var result = await provider
            .Files()
            .UploadFileAsync(
                Call(new byte[] { 1 }, "application/octet-stream", providerOptions: "{}"),
                CancellationToken.None
            );

        Assert.Equal(
            new Dictionary<string, string>
            {
                ["google"] = "https://generativelanguage.googleapis.com/v1beta/files/abc123",
            },
            result.ProviderReference
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should return empty warnings when filename is not provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldReturnEmptyWarningsWhenFilenameIsNotProvided()
    {
        var (_, provider) = Create();

        var result = await provider
            .Files()
            .UploadFileAsync(
                Call(new byte[] { 1 }, "application/octet-stream", providerOptions: "{}"),
                CancellationToken.None
            );

        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should return unsupported warning when filename is provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldReturnUnsupportedWarningWhenFilenameIsProvided()
    {
        var (_, provider) = Create();

        var result = await provider
            .Files()
            .UploadFileAsync(
                Call(
                    new byte[] { 1 },
                    "application/octet-stream",
                    filename: "test.pdf",
                    providerOptions: "{}"
                ),
                CancellationToken.None
            );

        var warning = Assert.Single(result.Warnings);
        Assert.Equal("unsupported", warning.Type);
        Assert.Equal("filename", warning.Feature);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should return providerMetadata with file details",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldReturnProviderMetadataWithFileDetails()
    {
        var (_, provider) = Create();

        var result = await provider
            .Files()
            .UploadFileAsync(
                Call(new byte[] { 1 }, "application/octet-stream", providerOptions: "{}"),
                CancellationToken.None
            );

        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    "{\"google\":{\"name\":\"files/abc123\",\"displayName\":\"test-file\",\"mimeType\":\"application/pdf\",\"sizeBytes\":\"1024\",\"state\":\"ACTIVE\",\"uri\":\"https://generativelanguage.googleapis.com/v1beta/files/abc123\",\"createTime\":\"2025-01-01T00:00:00Z\",\"updateTime\":\"2025-01-01T00:00:00Z\",\"expirationTime\":\"2025-01-02T00:00:00Z\",\"sha256Hash\":\"abc123hash\"}}"
                ),
                JsonNode.Parse(result.ProviderMetadata!.Value.GetRawText())
            )
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "should handle base64 string data", Coverage = UpstreamCoverage.Covered)]
    public async Task ShouldHandleBase64StringData()
    {
        var (mock, provider) = Create();

        await provider
            .Files()
            .UploadFileAsync(
                Call(
                    Convert.ToBase64String(Encoding.UTF8.GetBytes("hello")),
                    "application/octet-stream",
                    providerOptions: "{}"
                ),
                CancellationToken.None
            );

        var upload = mock.Calls.Single(call => call.Url == DefaultUploadUrl);
        Assert.Equal("hello", Encoding.UTF8.GetString(upload.Body));
    }
}
