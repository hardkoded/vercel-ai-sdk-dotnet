// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using System.Net;
using System.Text.Json.Nodes;
using Vercel.AI.Google;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.Google.GoogleFiles.GoogleFilesMock;

namespace Vercel.AI.Tests.Upstream.Google.GoogleFiles;

/// <summary>Port of <c>google-files.test.ts</c> &gt; <c>GoogleFiles &gt; uploadFile &gt; polling</c>.</summary>
public sealed class UploadFilePollingTests
{
    private const string Prefix =
        "packages/google/src/google-files.test.ts::GoogleFiles > uploadFile > polling::";

    [Theory]
    [InlineData("files/abc/../../secret", "files%2Fabc%2F..%2F..%2Fsecret")]
    [InlineData("files/.", "files/%252E")]
    [InlineData("files/..", "files/%252E%252E")]
    [InlineData(".", "%252E")]
    [InlineData("..", "%252E%252E")]
    [UpstreamTest(
        Prefix + "should preserve $name in the polling URL",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldPreserveNameInThePollingUrl(string name, string expectedPath)
    {
        var fileResource = (JsonObject)DefaultFileResource.DeepClone();
        fileResource["name"] = name;
        var (mock, provider) = Create(
            fileResource: fileResource,
            pollResponses: ["PROCESSING", "ACTIVE"]
        );

        await provider
            .Files()
            .UploadFileAsync(
                Call(
                    new byte[] { 1 },
                    "application/octet-stream",
                    providerOptions: "{\"google\":{\"pollIntervalMs\":1}}"
                ),
                CancellationToken.None
            );

        var pollUrl = mock.Calls.Last(call => call.Url.StartsWith(BaseUrl + "/")).Url;
        Assert.Equal(BaseUrl + "/" + expectedPath, pollUrl);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should reject promptly when aborted during the polling delay",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldRejectPromptlyWhenAbortedDuringThePollingDelay()
    {
        var (_, provider) = Create(pollResponses: ["PROCESSING", "PROCESSING"]);
        using var controller = new CancellationTokenSource();

        // a long interval that only an abort-aware delay can escape
        var uploadTask = provider
            .Files()
            .UploadFileAsync(
                Call(
                    new byte[] { 1 },
                    "application/octet-stream",
                    providerOptions: "{\"google\":{\"pollIntervalMs\":60000,\"pollTimeoutMs\":120000}}"
                ),
                controller.Token
            );

        controller.CancelAfter(10);

        var start = Stopwatch.StartNew();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => uploadTask);
        Assert.True(start.ElapsedMilliseconds < 5000);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should poll until file state becomes ACTIVE",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldPollUntilFileStateBecomesActive()
    {
        var (mock, provider) = Create(pollResponses: ["PROCESSING", "PROCESSING", "ACTIVE"]);

        var result = await provider
            .Files()
            .UploadFileAsync(
                Call(
                    new byte[] { 1 },
                    "application/octet-stream",
                    providerOptions: "{\"google\":{\"pollIntervalMs\":10}}"
                ),
                CancellationToken.None
            );

        Assert.Equal(
            DefaultFileResource["uri"]!.GetValue<string>(),
            result.ProviderReference["google"]
        );

        var pollCalls = mock
            .Calls.Where(call => call.Url.Contains(DefaultFileResource["name"]!.GetValue<string>()))
            .ToList();
        Assert.True(pollCalls.Count >= 1);
        Assert.Equal(
            BaseUrl + "/" + DefaultFileResource["name"]!.GetValue<string>(),
            pollCalls[0].Url
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not poll when file is immediately ACTIVE",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldNotPollWhenFileIsImmediatelyActive()
    {
        var (mock, provider) = Create();

        await provider
            .Files()
            .UploadFileAsync(
                Call(new byte[] { 1 }, "application/octet-stream", providerOptions: "{}"),
                CancellationToken.None
            );

        var pollCalls = mock.Calls.Where(call =>
            call.Url.Contains(DefaultFileResource["name"]!.GetValue<string>())
            && !call.Url.Contains("/upload/")
        );
        Assert.Empty(pollCalls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should throw when file state is FAILED",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldThrowWhenFileStateIsFailed()
    {
        var failed = (JsonObject)DefaultFileResource.DeepClone();
        failed["state"] = "FAILED";
        var (_, provider) = Create(fileResource: failed);

        var error = await Assert.ThrowsAsync<AiSdkException>(() =>
            provider
                .Files()
                .UploadFileAsync(
                    Call(new byte[] { 1 }, "application/octet-stream", providerOptions: "{}"),
                    CancellationToken.None
                )
        );
        Assert.Matches("File processing failed", error.Message);
    }

    [Fact]
    [UpstreamTest(Prefix + "should throw on poll timeout", Coverage = UpstreamCoverage.Covered)]
    public async Task ShouldThrowOnPollTimeout()
    {
        var processing = (JsonObject)DefaultFileResource.DeepClone();
        processing["state"] = "PROCESSING";
        var provider = ProviderFor(new ProcessingForeverHandler(processing));

        var error = await Assert.ThrowsAsync<AiSdkException>(() =>
            provider
                .Files()
                .UploadFileAsync(
                    Call(
                        new byte[] { 1 },
                        "application/octet-stream",
                        providerOptions: "{\"google\":{\"pollIntervalMs\":10,\"pollTimeoutMs\":50}}"
                    ),
                    CancellationToken.None
                )
        );
        Assert.Matches("timed out", error.Message);
    }

    private sealed class ProcessingForeverHandler(JsonObject processing) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            var url = request.RequestUri!.AbsoluteUri;
            if (url.Contains("/upload/v1beta/files"))
            {
                var started = new HttpResponseMessage(HttpStatusCode.OK);
                started.Headers.TryAddWithoutValidation("x-goog-upload-url", DefaultUploadUrl);
                return Task.FromResult(started);
            }

            return Task.FromResult(
                url == DefaultUploadUrl
                    ? Json(new JsonObject { ["file"] = processing.DeepClone() })
                    : Json(processing.DeepClone())
            );
        }
    }
}
