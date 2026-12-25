// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.Google.GoogleFiles.GoogleFilesMock;

namespace Vercel.AI.Tests.Upstream.Google.GoogleFiles;

/// <summary>Port of <c>google-files.test.ts</c> &gt; <c>GoogleFiles &gt; uploadFile &gt; error handling</c>.</summary>
public sealed class UploadFileErrorHandlingTests
{
    private const string Prefix =
        "packages/google/src/google-files.test.ts::GoogleFiles > uploadFile > error handling::";

    [Fact]
    [UpstreamTest(
        Prefix + "should throw when initiation request fails",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldThrowWhenInitiationRequestFails()
    {
        var (_, provider) = Create(initStatus: 500);

        var error = await Assert.ThrowsAsync<AiSdkException>(() =>
            provider
                .Files()
                .UploadFileAsync(
                    Call(new byte[] { 1 }, "application/octet-stream", providerOptions: "{}"),
                    CancellationToken.None
                )
        );
        Assert.Matches("Failed to initiate resumable upload", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should throw when no upload URL is returned",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldThrowWhenNoUploadUrlIsReturned()
    {
        var provider = ProviderFor(new NoUploadUrlHandler());

        var error = await Assert.ThrowsAsync<AiSdkException>(() =>
            provider
                .Files()
                .UploadFileAsync(
                    Call(new byte[] { 1 }, "application/octet-stream", providerOptions: "{}"),
                    CancellationToken.None
                )
        );
        Assert.Matches("No upload URL", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should throw when upload request fails",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldThrowWhenUploadRequestFails()
    {
        var (_, provider) = Create(uploadStatus: 500);

        var error = await Assert.ThrowsAsync<AiSdkException>(() =>
            provider
                .Files()
                .UploadFileAsync(
                    Call(new byte[] { 1 }, "application/octet-stream", providerOptions: "{}"),
                    CancellationToken.None
                )
        );
        Assert.Matches("Failed to upload file data", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should throw when the upload response has no file",
        Coverage = UpstreamCoverage.Covered,
        Commit = "b6942d31674ba5c16e0fbb8a64e31c8234bed979"
    )]
    public async Task ShouldThrowWhenTheUploadResponseHasNoFile()
    {
        var provider = ProviderFor(new NoFileHandler());

        var error = await Assert.ThrowsAsync<ApiException>(() =>
            provider
                .Files()
                .UploadFileAsync(Call(new byte[] { 1 }, "text/plain"), CancellationToken.None)
        );

        Assert.Equal("Invalid JSON response", error.Message);
        Assert.Equal("https://generativelanguage.googleapis.com/upload/v1beta/files", error.Url);
    }

    private sealed class NoFileHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{}"),
            };
            if (request.RequestUri!.Host != "upload.example.com")
            {
                response.Headers.TryAddWithoutValidation(
                    "x-goog-upload-url",
                    "https://upload.example.com/session"
                );
            }

            return Task.FromResult(response);
        }
    }

    private sealed class NoUploadUrlHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        ) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
    }
}
