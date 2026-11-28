// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text;
using System.Text.Json;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Perplexity;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.PerplexityLanguageModelTests;

/// <summary>Fixtures shared by the <c>perplexity-language-model.test.ts</c> Agent API port.</summary>
internal static class PerplexityAgentSupport
{
    internal static string MessageJson()
    {
        return "{\"id\":\"msg-123\",\"type\":\"message\",\"content\":[{\"type\":\"output_text\",\"text\":\"Hello from Perplexity.\",\"annotations\":[]}]}";
    }

    internal static string CreateStreamEvents(
        string? responseOverrides = null,
        string? financePrefix = null
    )
    {
        var completedOverrides = responseOverrides;
        if (financePrefix != null)
        {
            completedOverrides =
                "{\"output\":["
                + financePrefix
                + ","
                + MessageJson()
                + ",{\"type\":\"search_results\",\"results\":[{\"id\":1,\"title\":\"Example source\",\"url\":\"https://example.com/source\",\"snippet\":\"An example search result.\",\"date\":\"2026-08-01\",\"source\":\"web\"}]}]}";
        }

        var completed = SampleResponse(completedOverrides);
        var created = SampleResponse("{\"output\":[],\"usage\":null}");
        var events = new[]
        {
            "{\"type\":\"response.created\",\"sequence_number\":0,\"response\":" + created + "}",
            "{\"type\":\"response.reasoning.search_results\",\"sequence_number\":1,\"results\":[{\"id\":1,\"title\":\"Example source\",\"url\":\"https://example.com/source\",\"snippet\":\"An example search result.\",\"source\":\"web\"}]}",
            "{\"type\":\"response.output_text.delta\",\"sequence_number\":2,\"item_id\":\"msg-123\",\"output_index\":1,\"content_index\":0,\"delta\":\"Hello \"}",
            "{\"type\":\"response.output_text.delta\",\"sequence_number\":3,\"item_id\":\"msg-123\",\"output_index\":1,\"content_index\":0,\"delta\":\"from Perplexity.\"}",
            "{\"type\":\"response.output_text.done\",\"sequence_number\":4,\"item_id\":\"msg-123\",\"output_index\":1,\"content_index\":0,\"text\":\"Hello from Perplexity.\"}",
            "{\"type\":\"response.completed\",\"sequence_number\":5,\"response\":"
                + completed
                + "}",
        };
        return string.Join(string.Empty, events.Select(Event));
    }

    internal static PerplexityProvider Create(AgentHandler handler)
    {
        return PerplexityProvider.Create(
            new OpenAICompatibleOptions { ApiKey = "secret" },
            handler
        );
    }

    internal static LanguageModelCallOptions PromptOf(string text)
    {
        return new LanguageModelCallOptions
        {
            Prompt = new ModelMessage[] { new UserModelMessage(text) },
        };
    }

    internal static LanguageModelCallOptions FilePromptOf(string mediaType)
    {
        return new LanguageModelCallOptions
        {
            Prompt = new ModelMessage[]
            {
                new UserModelMessage(
                    new UserContentPart[]
                    {
                        new FileContentPart(mediaType, null, new byte[] { 1 }, null),
                    }
                ),
            },
        };
    }

    internal static string SampleResponse(string? overrides = null)
    {
        var response =
            "{"
            + "\"id\":\"resp-123\","
            + "\"created_at\":1784292159,"
            + "\"model\":\"openai/gpt-5.1\","
            + "\"object\":\"response\","
            + "\"output\":["
            + "{\"type\":\"search_results\",\"results\":[{\"id\":1,\"title\":\"Example source\",\"url\":\"https://example.com/source\",\"snippet\":\"An example search result.\",\"date\":\"2026-08-01\",\"source\":\"web\"}]},"
            + "{\"id\":\"msg-123\",\"type\":\"message\",\"content\":[{\"type\":\"output_text\",\"text\":\"Hello from Perplexity.\",\"annotations\":[]}]}"
            + "],"
            + "\"status\":\"completed\","
            + "\"usage\":{"
            + "\"input_tokens\":120,"
            + "\"input_tokens_details\":{\"cache_creation_input_tokens\":10,\"cache_read_input_tokens\":20},"
            + "\"output_tokens\":45,"
            + "\"output_tokens_details\":{\"reasoning_tokens\":5},"
            + "\"total_tokens\":165,"
            + "\"tool_calls_details\":{\"search_web\":{\"invocation\":2}},"
            + "\"cost\":{\"currency\":\"USD\",\"input_cost\":0.001,\"output_cost\":0.002,\"tool_calls_cost\":0.003,\"total_cost\":0.006}"
            + "}}";
        if (overrides == null)
        {
            return response;
        }

        using var document = JsonDocument.Parse(response);
        using var patch = JsonDocument.Parse(overrides);
        var merged = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(
            document.RootElement.GetRawText()
        )!;
        foreach (var property in patch.RootElement.EnumerateObject())
        {
            merged[property.Name] = property.Value.Clone();
        }

        return JsonSerializer.Serialize(merged);
    }

    internal static string Event(string json)
    {
        return "data: " + json + "\n\n";
    }

    internal static JsonElement Body(AgentHandler handler)
    {
        using var document = JsonDocument.Parse(handler.Body);
        return document.RootElement.Clone();
    }

    internal static JsonElement Json(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    internal static string Fixture(string name)
    {
        return Path.Combine(AppContext.BaseDirectory, "Fixtures", name);
    }

    internal static async Task<List<LanguageModelStreamPart>> Read(
        IAsyncEnumerable<LanguageModelStreamPart> stream
    )
    {
        var parts = new List<LanguageModelStreamPart>();
        await foreach (var part in stream)
        {
            parts.Add(part);
        }

        return parts;
    }

    internal static async Task AssertCitationAnnotations(string terminalType, string status)
    {
        var message =
            "{\"id\":\"msg-123\",\"type\":\"message\",\"content\":[{\"type\":\"output_text\",\"text\":\"A cited answer.\",\"annotations\":[{\"type\":\"url_citation\",\"url\":\"https://example.com/first\",\"title\":\"First\"},{\"type\":\"file_citation\",\"file_id\":\"file-123\"}]}]}";
        var second =
            "{\"type\":\"message\",\"content\":[{\"type\":\"output_text\",\"text\":\"Another citation.\",\"annotations\":[{\"type\":\"url_citation\",\"url\":\"https://example.com/second\",\"title\":\"Second\"}]}]}";
        var events =
            Event(
                "{\"type\":\"response.output_item.done\",\"item\":"
                    + message
                    + ",\"output_index\":0}"
            )
            + Event(
                "{\"type\":\""
                    + terminalType
                    + "\",\"response\":"
                    + SampleResponse(
                        "{\"status\":\""
                            + status
                            + "\",\"output\":["
                            + message
                            + ","
                            + second
                            + "]}"
                    )
                    + "}"
            );
        var parts = await Read(
            (
                await Create(new AgentHandler(events, sse: true))
                    .LanguageModel("low")
                    .DoStreamAsync(PromptOf("Hello"), CancellationToken.None)
            )
        );
        var sources = parts.OfType<SourceStreamPart>().ToList();

        Assert.Equal(2, sources.Count);
        Assert.Equal("https://example.com/first", sources[0].Url);
        Assert.Equal("First", sources[0].Title);
        Assert.Equal("https://example.com/second", sources[1].Url);
        Assert.Equal("Second", sources[1].Title);
    }

    internal static async Task AssertRecoveredText(string type)
    {
        var message =
            "{\"id\":\"msg-123\",\"type\":\"message\",\"content\":[{\"type\":\"output_text\",\"text\":\"Hello from Perplexity.\",\"annotations\":[]}]}";
        var response = SampleResponse("{\"output\":[" + message + "]}");
        var events = Event(
            "{\"type\":\""
                + type
                + "\",\"item_id\":\"msg-123\",\"output_index\":0,\"content_index\":0,\"text\":\"Hello from Perplexity.\",\"item\":"
                + message
                + ",\"response\":"
                + response
                + "}"
        );
        var parts = await Read(
            (
                await Create(new AgentHandler(events, sse: true))
                    .LanguageModel("low")
                    .DoStreamAsync(PromptOf("Hello"), CancellationToken.None)
            )
        );
        var text = parts
            .Where(part => part.Type.StartsWith("text-", StringComparison.Ordinal))
            .ToList();

        Assert.Equal("text-start", text[0].Type);
        Assert.Equal("msg-123", Assert.IsType<TextStartStreamPart>(text[0]).Id);
        Assert.Equal("Hello from Perplexity.", Assert.IsType<TextDeltaStreamPart>(text[1]).Delta);
        Assert.Equal("msg-123", Assert.IsType<TextDeltaStreamPart>(text[1]).Id);
        Assert.Equal("text-end", text[2].Type);
    }

    internal sealed class AgentHandler : HttpMessageHandler
    {
        private readonly string _body;
        private readonly bool _sse;

        private readonly IReadOnlyDictionary<string, string>? _responseHeaders;

        public AgentHandler(
            string body,
            bool sse = false,
            IReadOnlyDictionary<string, string>? responseHeaders = null
        )
        {
            _body = body;
            _sse = sse;
            _responseHeaders = responseHeaders;
        }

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

            if (Uri.Contains("/embeddings"))
            {
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        "{\"data\":[{\"embedding\":\"AQI=\"}]}",
                        Encoding.UTF8,
                        "application/json"
                    ),
                };
            }

            var mediaType = _sse ? "text/event-stream" : "application/json";
            var message = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(_body, Encoding.UTF8, mediaType),
            };
            if (_responseHeaders != null)
            {
                foreach (var header in _responseHeaders)
                {
                    message.Headers.TryAddWithoutValidation(header.Key, header.Value);
                }
            }

            return message;
        }
    }
}
