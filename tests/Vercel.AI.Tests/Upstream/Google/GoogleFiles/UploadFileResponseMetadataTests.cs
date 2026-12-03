// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using static Vercel.AI.Tests.Upstream.Google.GoogleFiles.GoogleFilesMock;

namespace Vercel.AI.Tests.Upstream.Google.GoogleFiles;

/// <summary>Port of <c>google-files.test.ts</c> &gt; <c>GoogleFiles &gt; uploadFile &gt; response metadata</c>.</summary>
public sealed class UploadFileResponseMetadataTests
{
    private const string Prefix =
        "packages/google/src/google-files.test.ts::GoogleFiles > uploadFile > response metadata::";

    [Fact]
    [UpstreamTest(
        Prefix + "should omit optional fields from metadata when not present",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldOmitOptionalFieldsFromMetadataWhenNotPresent()
    {
        var minimal = new JsonObject
        {
            ["name"] = "files/minimal",
            ["mimeType"] = "text/plain",
            ["uri"] = "https://generativelanguage.googleapis.com/v1beta/files/minimal",
            ["state"] = "ACTIVE",
        };
        var provider = ProviderFor(new MinimalHandler(minimal));

        var result = await provider
            .Files()
            .UploadFileAsync(
                Call(new byte[] { 1 }, "application/octet-stream", providerOptions: "{}"),
                CancellationToken.None
            );

        var google = result.ProviderMetadata!.Value.GetProperty("google");
        // toEqual treats an undefined field as missing, so displayName and sizeBytes are absent too.
        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    "{\"name\":\"files/minimal\",\"mimeType\":\"text/plain\",\"state\":\"ACTIVE\",\"uri\":\"https://generativelanguage.googleapis.com/v1beta/files/minimal\"}"
                ),
                JsonNode.Parse(google.GetRawText())
            )
        );
        Assert.False(google.TryGetProperty("createTime", out _));
        Assert.False(google.TryGetProperty("expirationTime", out _));
        Assert.False(google.TryGetProperty("sha256Hash", out _));
    }

    private sealed class MinimalHandler(JsonObject minimal) : HttpMessageHandler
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
                    ? Json(new JsonObject { ["file"] = minimal.DeepClone() })
                    : Text("Not found", 404)
            );
        }
    }
}
