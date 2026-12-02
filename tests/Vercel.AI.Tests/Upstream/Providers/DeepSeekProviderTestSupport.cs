// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.Json.Nodes;
using Vercel.AI.DeepSeek;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests;

/// <summary>Helpers shared by the tests ported from the split <c>DeepSeekProvider</c> classes.</summary>
internal static class DeepSeekProviderTestSupport
{
    internal const string FileTests =
        "packages/deepseek/src/files/deepseek-files.test.ts::DeepSeek Files - uploadFile::";

    internal static readonly byte[] Png = { 0x89, 0x50, 0x4E, 0x47 };

    internal static DeepSeekFileStore Store(RequestCaptureHandler capture)
    {
        return (DeepSeekFileStore)
            DeepSeekProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" }, capture)
                .FileStore();
    }

    internal static RequestCaptureHandler FileResponse(string? body = null)
    {
        return new RequestCaptureHandler
        {
            ResponseBody = body
                ?? "{\"id\":\"file-api-abc123\",\"object\":\"file\",\"bytes\":1024,\"created_at\":1700000000,\"filename\":\"image.png\",\"purpose\":\"user_data\",\"expires_at\":null}",
        };
    }

    internal static UploadFileCall Call(
        object data,
        string mediaType,
        string? filename,
        IReadOnlyDictionary<string, string>? headers = null
    )
    {
        return new UploadFileCall(
            new UploadData("data", data),
            mediaType,
            filename,
            CancellationToken.None,
            headers,
            null
        );
    }

    internal static async Task AssertInvalidResponseField(Task upload, string field)
    {
        var error = await Assert.ThrowsAsync<ApiException>(() => upload);
        Assert.Equal("Invalid JSON response", error.Message);
        var cause = Assert.IsType<TypeValidationException>(error.InnerException);
        Assert.Contains("\"" + field + "\"", cause.Message);
    }

    internal static RequestCaptureHandler Ok(string id, string filename)
    {
        return new RequestCaptureHandler
        {
            ResponseBody = "{\"id\":\"" + id + "\",\"filename\":\"" + filename + "\"}",
        };
    }
}
