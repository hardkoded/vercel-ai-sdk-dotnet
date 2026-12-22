// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using Vercel.AI.OpenAI;

namespace Vercel.AI.Tests.Upstream.OpenAI.OpenAIFiles;

internal static class OpenAIFilesTestSupport
{
    internal const string UploadResponse =
        "{\"id\":\"file-abc123\",\"object\":\"file\",\"bytes\":1024,\"created_at\":1700000000,\"filename\":\"test.csv\",\"purpose\":\"assistants\",\"status\":\"processed\",\"expires_at\":null}";

    internal static string PartText(OpenAICapture capture, string name)
    {
        return Encoding.UTF8.GetString(
            Assert.Single(capture.Parts, part => part.Name == name).Data
        );
    }

    internal static async Task<OpenAICapture> UploadBytes(string? purpose, int? seconds)
    {
        var capture = new OpenAICapture { ResponseJson = UploadResponse };
        await CallUpload(
                capture,
                new byte[] { 1, 2, 3 },
                "application/octet-stream",
                purpose,
                seconds
            )
            .ConfigureAwait(false);
        return capture;
    }

    internal static Task<Vercel.AI.Operations.UploadFileModelResult> CallUpload(
        OpenAICapture capture,
        object data,
        string mediaType,
        string? purpose,
        int? expiresAfter,
        Action<OpenAIOptions>? configure = null
    )
    {
        var fields = new List<string>();
        if (purpose != null)
        {
            fields.Add("\"purpose\":\"" + purpose + "\"");
        }

        if (expiresAfter is { } seconds)
        {
            fields.Add("\"expiresAfter\":" + seconds);
        }

        return new OpenAIFileStore(OpenAITestSupport.Provider(capture, configure)).UploadFileAsync(
            new Vercel.AI.Operations.UploadFileCall(
                new Vercel.AI.Operations.UploadData("data", data),
                mediaType,
                null,
                CancellationToken.None,
                null,
                Vercel.AI.Operations.OperationJson.ToDictionary(
                    System
                        .Text.Json.JsonDocument.Parse(
                            "{\"openai\":{" + string.Join(",", fields) + "}}"
                        )
                        .RootElement.Clone()
                )
            ),
            CancellationToken.None
        );
    }

    internal static async Task<OpenAICapture> UploadStream(string? fileName)
    {
        var capture = new OpenAICapture { ResponseJson = UploadResponse };
        using var data = new MemoryStream(Encoding.UTF8.GetBytes("x"));
        await new OpenAIFileStore(OpenAITestSupport.Provider(capture))
            .UploadFileAsync(StreamCall(data, fileName, "batch", null), CancellationToken.None)
            .ConfigureAwait(false);
        return capture;
    }

    internal static Vercel.AI.Operations.UploadFileCall StreamCall(
        Stream data,
        string? fileName,
        string purpose,
        int? expiresAfter
    )
    {
        var options =
            "{\"openai\":{\"purpose\":\""
            + purpose
            + "\""
            + (expiresAfter is { } seconds ? ",\"expiresAfter\":" + seconds : string.Empty)
            + "}}";
        return new Vercel.AI.Operations.UploadFileCall(
            new Vercel.AI.Operations.UploadData("stream", data),
            "application/jsonl",
            fileName,
            CancellationToken.None,
            null,
            Vercel.AI.Operations.OperationJson.ToDictionary(
                System.Text.Json.JsonDocument.Parse(options).RootElement.Clone()
            )
        );
    }
}
