// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text;

namespace Vercel.AI.Tests;

internal sealed class ScriptedHandler : HttpMessageHandler
{
    public List<HttpStatusCode> Statuses { get; } = new();

    public int Calls { get; private set; }

    public string Uri { get; private set; } = string.Empty;

    public string Body { get; private set; } = string.Empty;

    public Dictionary<string, string> Headers { get; } = new(StringComparer.OrdinalIgnoreCase);

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        Calls++;
        Uri = request.RequestUri?.AbsoluteUri ?? string.Empty;
        Body = request.Content is null
            ? string.Empty
            : await request.Content.ReadAsStringAsync().ConfigureAwait(false);
        Headers.Clear();
        foreach (var header in request.Headers)
        {
            Headers[header.Key] = string.Join(",", header.Value);
        }

        if (request.Headers.Authorization != null)
        {
            Headers["Authorization"] = request.Headers.Authorization.ToString();
        }

        var status =
            Statuses.Count > 0
                ? Statuses[Math.Min(Calls - 1, Statuses.Count - 1)]
                : HttpStatusCode.OK;
        if (status == HttpStatusCode.OK && Uri.Contains("/job?price=true"))
        {
            return new HttpResponseMessage(status) { Content = ProdiaJob() };
        }

        var json =
            status == HttpStatusCode.OK ? BodyFor(Uri) : "{\"error\":{\"message\":\"nope\"}}";
        return new HttpResponseMessage(status)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json"),
        };
    }

    private static StringContent ProdiaJob()
    {
        var content = new StringContent(
            "--b\r\nContent-Disposition: form-data; name=\"job\"\r\n\r\n{\"id\":\"job\"}\r\n--b\r\nContent-Disposition: form-data; name=\"output\"\r\nContent-Type: image/png\r\n\r\npng\r\n--b--\r\n",
            Encoding.UTF8
        );
        content.Headers.ContentType = System.Net.Http.Headers.MediaTypeHeaderValue.Parse(
            "multipart/form-data; boundary=b"
        );
        return content;
    }

    private static string BodyFor(string uri)
    {
        if (uri.Contains("language-model"))
        {
            return "{\"content\":[{\"type\":\"text\",\"text\":\"ok\"}],\"finishReason\":{\"unified\":\"stop\",\"raw\":\"stop\"},\"usage\":{\"inputTokens\":{\"total\":1},\"outputTokens\":{\"total\":1}}}";
        }

        if (uri.Contains("embedding-model"))
        {
            return "{\"embeddings\":[[0.25,0.5]],\"usage\":{\"tokens\":2}}";
        }

        if (uri.Contains("image-model"))
        {
            return "{\"images\":[{\"url\":\"https://example.test/cat.png\"}]}";
        }

        if (uri.Contains("/v1/agent"))
        {
            return "{\"id\":\"resp\",\"created_at\":1,\"model\":\"m\",\"object\":\"response\",\"output\":[{\"type\":\"message\",\"id\":\"msg\",\"content\":[{\"type\":\"output_text\",\"text\":\"ok\"}]}],\"status\":\"completed\",\"usage\":{\"input_tokens\":1,\"output_tokens\":1,\"total_tokens\":2}}";
        }

        if (uri.Contains("/responses"))
        {
            return "{\"status\":\"completed\",\"output_text\":\"ok\",\"output\":[{\"type\":\"message\",\"role\":\"assistant\",\"id\":\"msg_1\",\"content\":[{\"type\":\"output_text\",\"text\":\"ok\",\"annotations\":[]}]}],\"usage\":{\"input_tokens\":1,\"output_tokens\":1,\"total_tokens\":2}}";
        }

        if (uri.Contains("/v1/messages"))
        {
            return "{\"id\":\"msg\",\"type\":\"message\",\"content\":[{\"type\":\"text\",\"text\":\"ok\"}],\"stop_reason\":\"end_turn\",\"usage\":{\"input_tokens\":1,\"output_tokens\":1}}";
        }

        if (uri.Contains("embedContent"))
        {
            return "{\"embedding\":{\"values\":[0.25,0.5]}}";
        }

        if (uri.Contains("generateContent"))
        {
            return "{\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"ok\"}]},\"finishReason\":\"STOP\"}]}";
        }

        if (uri.Contains("/converse"))
        {
            return "{\"output\":{\"message\":{\"role\":\"assistant\",\"content\":[{\"text\":\"ok\"}]}},\"stopReason\":\"end_turn\",\"usage\":{\"inputTokens\":1,\"outputTokens\":1,\"totalTokens\":2}}";
        }

        if (uri.EndsWith("/chat", StringComparison.Ordinal) || uri.Contains("/chat?"))
        {
            return "{\"message\":{\"content\":[{\"type\":\"text\",\"text\":\"ok\"}]},\"finish_reason\":\"COMPLETE\"}";
        }

        if (uri.Contains("/v1/listen"))
        {
            return "{\"results\":{\"channels\":[{\"alternatives\":[{\"transcript\":\"hello\"}]}]}}";
        }

        if (uri.Contains("/svgs/"))
        {
            return "{\"id\":\"svg\",\"created\":1,\"data\":[{\"svg\":\"<svg/>\",\"mime_type\":\"image/svg+xml\"}]}";
        }

        if (uri.EndsWith("/images/generations", StringComparison.Ordinal))
        {
            return "{\"data\":[{\"b64_json\":\"aGVsbG8=\"}]}";
        }

        if (uri.EndsWith("/embed", StringComparison.Ordinal))
        {
            return "{\"embeddings\":{\"float\":[[0.25,0.5]]}}";
        }

        return "{\"text\":\"hello\",\"url\":\"https://example.test/out.bin\",\"upload_url\":\"https://example.test/upload\",\"id\":\"id_1\",\"status\":\"completed\",\"choices\":[{\"index\":0,\"message\":{\"role\":\"assistant\",\"content\":\"ok\"},\"finish_reason\":\"stop\"}],\"usage\":{\"prompt_tokens\":1,\"completion_tokens\":1,\"total_tokens\":2},\"data\":[{\"embedding\":[0.25,0.5]}],\"results\":[{\"index\":0,\"relevance_score\":0.9}]}";
    }
}
