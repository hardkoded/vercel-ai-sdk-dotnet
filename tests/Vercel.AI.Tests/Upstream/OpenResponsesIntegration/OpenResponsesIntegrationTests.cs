// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenResponses;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.GenerateTextSteering;

namespace Vercel.AI.Tests.Upstream.OpenResponsesIntegration;

/// <summary>
/// Port of <c>open-responses.integration.test.ts</c> &gt; <c>Open Responses integration</c>.
/// </summary>
public sealed class OpenResponsesIntegrationTests
{
    private const string Prefix =
        "tools/integration-tests/src/open-responses.integration.test.ts::Open Responses integration::";

    private const string Commit = "8f41d40f2be8e3c7ed0471dd7b712d4cc676d419";

    [Fact]
    [UpstreamTest(
        Prefix + "replays a source-only extension item through generateText response messages",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task ReplaysASourceOnlyExtensionItemThroughGenerateTextResponseMessages()
    {
        const string receiptType = "acme:document_search_source";
        var receipt = new JsonObject
        {
            ["type"] = receiptType,
            ["id"] = "source_1",
            ["status"] = "completed",
            ["url"] = "https://example.com/documentation",
            ["title"] = "Extension documentation",
            ["opaque_receipt"] = new JsonObject { ["trace_id"] = "trace_source_1" },
        };
        var extension = new OpenResponsesExtension
        {
            Id = "acme.document_search_sources",
            ItemTypes = [receiptType],
            DecodeItem = context =>
                new GeneratedContent[]
                {
                    new GeneratedSource(
                        (string)context.Item["id"]!,
                        (string)context.Item["url"]!,
                        (string)context.Item["title"]!
                    ),
                },
        };

        using var handler = new RecordingJsonHandler(
            CreateResponse("response_1", receipt, Message("message_1", "Found the documentation.")),
            CreateResponse("response_2", Message("message_2", "The receipt was preserved."))
        );
        var provider = OpenResponsesProvider.Create(
            new OpenResponsesOptions
            {
                Name = "acme",
                BaseUrl = "https://localhost:1234/v1",
                Extensions = [extension],
            },
            handler
        );
        var model = provider.LanguageModel("acme-model");
        var client = SteeringTestSupport.Client();
        var messages = new List<ModelMessage>
        {
            new UserModelMessage("Find the extension documentation."),
        };

        var first = await client.GenerateTextAsync(
            new GenerateTextOptions { Model = model, Messages = messages.ToArray() }
        );
        messages.AddRange(first.Response.Messages);
        messages.Add(new UserModelMessage("Confirm that the source receipt remains in history."));
        await client.GenerateTextAsync(
            new GenerateTextOptions { Model = model, Messages = messages.ToArray() }
        );

        var source = Assert.Single(first.Sources);
        Assert.Equal("source_1", source.Id);
        Assert.Equal(
            "https://example.com/documentation",
            Assert.IsType<GeneratedSource>(source).Url
        );
        Assert.Equal("Extension documentation", source.Title);
        Assert.NotNull(source.ProviderMetadata);

        var input = handler.Requests[1]["input"]!.AsArray();
        Assert.Contains(input, item => JsonNode.DeepEquals(item, receipt));
        Assert.Single(input, item =>
            (string?)item?["type"] == receiptType && (string?)item?["id"] == "source_1"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "normalizes an Open Responses error event without merging type and code",
        Coverage = UpstreamCoverage.Partial,
        Note = "Upstream asserts StreamProviderError.isInstance. The port normalizes to Vercel.AI.Util.StreamProviderError, which is not the marker-based Vercel.AI.Util.StreamProviderError (issue #2739).",
        Commit = Commit
    )]
    public async Task NormalizesAnOpenResponsesErrorEventWithoutMergingTypeAndCode()
    {
        var data = new
        {
            type = "error",
            sequence_number = 1,
            error = new { code = "429", message = "Rate limit reached" },
        };
        using var handler = new SseHandler(
            $"data: {JsonSerializer.Serialize(data)}\n\n",
            "data: [DONE]\n\n"
        );
        var provider = OpenResponsesProvider.Create(
            new OpenResponsesOptions
            {
                Name = "test-open-responses",
                BaseUrl = "https://api.test.com/open-responses",
                ApiKey = "test-api-key",
            },
            handler
        );
        var errors = new List<Exception>();

        var result = SteeringTestSupport
            .Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = provider.LanguageModel("test-model"),
                    Prompt = "Test prompt",
                    // retryable provider errors are retried through maxRetries; this test
                    // covers normalization, so surface the error immediately.
                    MaxRetries = 0,
                    OnError = (error, _) =>
                    {
                        errors.Add(error);
                        return Task.CompletedTask;
                    },
                }
            );
        var parts = new List<TextStreamPart>();
        await foreach (var part in result.Stream())
        {
            parts.Add(part);
        }

        var errorPart = Assert.IsType<ErrorPart>(Assert.Single(parts, p => p.Type == "error"));
        var providerError = Assert.IsType<Vercel.AI.Util.StreamProviderError>(errorPart.Error);
        Assert.Equal(data.error.message, providerError.Message);
        Assert.Equal(data.type, providerError.Type);
        Assert.Equal(data.error.code, providerError.Code);
        Assert.Equal(429, providerError.StatusCode);
        Assert.True(providerError.IsRetryable);
        Assert.True(
            JsonNode.DeepEquals(
                JsonSerializer.SerializeToNode(data),
                JsonSerializer.SerializeToNode(providerError.Data)
            )
        );
        Assert.Same(providerError, Assert.Single(errors));
    }

    private static JsonObject Message(string id, string text) =>
        new()
        {
            ["type"] = "message",
            ["id"] = id,
            ["status"] = "completed",
            ["role"] = "assistant",
            ["content"] = new JsonArray(
                new JsonObject
                {
                    ["type"] = "output_text",
                    ["text"] = text,
                    ["annotations"] = new JsonArray(),
                    ["logprobs"] = new JsonArray(),
                }
            ),
        };

    private static JsonObject CreateResponse(string id, params JsonObject[] output) =>
        new()
        {
            ["id"] = id,
            ["object"] = "response",
            ["created_at"] = 0,
            ["status"] = "completed",
            ["model"] = "acme-model",
            ["output"] = new JsonArray(output.Select(item => (JsonNode)item.DeepClone()).ToArray()),
            ["usage"] = new JsonObject
            {
                ["input_tokens"] = 1,
                ["output_tokens"] = 1,
                ["total_tokens"] = 2,
            },
        };

    /// <summary>Answers each call with the next JSON body and records the request bodies, like the test server's <c>json-value</c>.</summary>
    private sealed class RecordingJsonHandler(params JsonObject[] responses) : HttpMessageHandler
    {
        public List<JsonObject> Requests { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            var body = await request.Content!.ReadAsStringAsync().ConfigureAwait(false);
            Requests.Add(JsonNode.Parse(body)!.AsObject());
            var response = responses[Math.Min(Requests.Count - 1, responses.Length - 1)];
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    response.ToJsonString(),
                    Encoding.UTF8,
                    "application/json"
                ),
            };
        }
    }

    /// <summary>Streams fixed chunks for every call, like the test server's <c>stream-chunks</c> response.</summary>
    private sealed class SseHandler(params string[] chunks) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        ) =>
            Task.FromResult(
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        string.Concat(chunks),
                        Encoding.UTF8,
                        "text/event-stream"
                    ),
                }
            );
    }
}
