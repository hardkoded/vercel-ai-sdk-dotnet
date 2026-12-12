// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.AmazonBedrock;
using Vercel.AI.DeepSeek;
using Vercel.AI.Gateway;
using Vercel.AI.Google;
using Vercel.AI.Groq;
using Vercel.AI.HuggingFace;
using Vercel.AI.Moonshot;
using Vercel.AI.OpenAI;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Streaming;
using Vercel.AI.Tests.Upstream.AmazonBedrock;
using Vercel.AI.Tests.Upstream.GenerateTextSteering;
using Vercel.AI.Xai;

namespace Vercel.AI.Tests.Upstream.StreamProviderErrorIntegration;

/// <summary>
/// Port of <c>stream-provider-error.integration.test.ts</c> &gt; <c>stream provider error integration</c>.
/// </summary>
public sealed class StreamProviderErrorIntegrationTests
{
    private const string Prefix =
        "packages/ai/src/generate-text/stream-provider-error.integration.test.ts::stream provider error integration::";

    private const string Commit = "8f41d40f2be8e3c7ed0471dd7b712d4cc676d419";

    private const string PartialNote =
        "Upstream asserts StreamProviderError.isInstance. The port normalizes to Vercel.AI.Prompt.StreamProviderError, which is not the marker-based Vercel.AI.Util.StreamProviderError (issue #2739).";

    private static string Sse(object frame) => $"data: {JsonSerializer.Serialize(frame)}\n\n";

    private static async Task ExpectNormalizedProviderError(
        ILanguageModel model,
        string message,
        string type,
        object? code,
        int statusCode,
        bool isRetryable,
        object data,
        int? maxRetries = 0
    )
    {
        var errors = new List<Exception>();
        var result = SteeringTestSupport
            .Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "Test prompt",
                    MaxRetries = maxRetries,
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
        var providerError = Assert.IsType<Vercel.AI.Prompt.StreamProviderError>(errorPart.Error);
        Assert.Equal(message, providerError.Message);
        Assert.Equal(type, providerError.Type);
        Assert.Equal(code?.ToString(), providerError.Code?.ToString());
        Assert.Equal(statusCode, providerError.StatusCode);
        Assert.Equal(isRetryable, providerError.IsRetryable);
        Assert.True(
            JsonNode.DeepEquals(
                JsonSerializer.SerializeToNode(data),
                JsonSerializer.SerializeToNode(providerError.Data)
            )
        );
        Assert.Same(providerError, Assert.Single(errors));
    }

    /// <summary>Streams fixed chunks for every call, like the test server's <c>stream-chunks</c> response.</summary>
    private sealed class SseHandler : HttpMessageHandler
    {
        private readonly object[] _chunks;
        private readonly string _contentType;

        public SseHandler(params string[] chunks)
        {
            _chunks = chunks;
            _contentType = "text/event-stream";
        }

        public SseHandler(byte[] frame, string contentType)
        {
            _chunks = [frame];
            _contentType = contentType;
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            var body = new MemoryStream();
            foreach (var chunk in _chunks)
            {
                var bytes = chunk is byte[] raw ? raw : Encoding.UTF8.GetBytes((string)chunk);
                body.Write(bytes, 0, bytes.Length);
            }

            body.Position = 0;
            var content = new StreamContent(body);
            content.Headers.ContentType = MediaTypeHeaderValue.Parse(_contentType);
            return Task.FromResult(
                new HttpResponseMessage(HttpStatusCode.OK) { Content = content }
            );
        }
    }

    [Fact]
    [UpstreamTest(
        Prefix + "normalizes an actual Gateway mid-stream error once for callbacks and consumers",
        Coverage = UpstreamCoverage.Partial,
        Note = PartialNote,
        Commit = Commit
    )]
    public async Task NormalizesAnActualGatewayMidStreamErrorOnceForCallbacksAndConsumers()
    {
        var data = new
        {
            message = "Upstream provider overloaded",
            type = "provider_overloaded",
            code = "upstream_overloaded",
            statusCode = 503,
            isRetryable = true,
        };
        using var handler = new SseHandler(
            Sse(new { type = "stream-start", warnings = Array.Empty<object>() }),
            Sse(new { type = "text-start", id = "text-1" }),
            Sse(
                new
                {
                    type = "text-delta",
                    id = "text-1",
                    delta = "Partial output",
                }
            ),
            Sse(new { type = "error", error = data })
        );
        var gateway = GatewayProvider.Create(
            new GatewayOptions { ApiKey = "test-api-key", BaseUrl = "https://api.test.com" },
            handler
        );

        await ExpectNormalizedProviderError(
            gateway.LanguageModel("test-model"),
            data.message,
            data.type,
            data.code,
            data.statusCode,
            data.isRetryable,
            data,
            maxRetries: null
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "normalizes an actual Amazon Bedrock modeled exception with its documented metadata",
        Coverage = UpstreamCoverage.Partial,
        Note = PartialNote,
        Commit = Commit
    )]
    public async Task NormalizesAnActualAmazonBedrockModeledExceptionWithItsDocumentedMetadata()
    {
        const string type = "modelStreamErrorException";
        var details = new
        {
            message = "The model stream failed",
            originalStatusCode = 503,
            originalMessage = "Upstream service unavailable",
        };
        var data = new Dictionary<string, object> { [type] = details };
        using var handler = new SseHandler(
            EventStreamFrames.Exception(type, JsonSerializer.Serialize(details)),
            "application/vnd.amazon.eventstream"
        );
        var provider = AmazonBedrockProvider.Create(
            new AmazonBedrockOptions
            {
                ApiKey = "test-api-key",
                Region = "us-east-1",
                BaseUrl = "https://api.test.com/bedrock",
            },
            handler
        );

        await ExpectNormalizedProviderError(
            provider.LanguageModel("anthropic.claude-3-haiku-20240307-v1:0"),
            details.message,
            type,
            null,
            424,
            true,
            data
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "normalizes an actual Hugging Face Responses error event without merging type and code",
        Coverage = UpstreamCoverage.Partial,
        Note = PartialNote,
        Commit = Commit
    )]
    public async Task NormalizesAnActualHuggingFaceResponsesErrorEventWithoutMergingTypeAndCode()
    {
        var data = new
        {
            type = "error",
            code = "503",
            message = "Service unavailable",
            param = (string?)null,
            sequence_number = 1,
        };
        using var handler = new SseHandler(Sse(data));
        var provider = HuggingFaceProvider.Create(
            new OpenAICompatibleOptions
            {
                ApiKey = "test-api-key",
                BaseUrl = "https://api.test.com/huggingface",
            },
            handler
        );

        await ExpectNormalizedProviderError(
            provider.ResponsesModel("test-model"),
            data.message,
            data.type,
            data.code,
            503,
            true,
            data
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "normalizes an actual Google Interactions error event without merging type and code",
        Coverage = UpstreamCoverage.Partial,
        Note = PartialNote,
        Commit = Commit
    )]
    public async Task NormalizesAnActualGoogleInteractionsErrorEventWithoutMergingTypeAndCode()
    {
        var data = new
        {
            event_type = "error",
            event_id = "event-error",
            error = new { code = "429", message = "Rate limit reached" },
        };
        using var handler = new SseHandler(Sse(data));
        var provider = GoogleProvider.Create(
            new GoogleOptions { ApiKey = "test-api-key", BaseUrl = "https://api.test.com/google" },
            handler
        );

        await ExpectNormalizedProviderError(
            provider.Interactions("gemini-2.5-flash"),
            data.error.message,
            data.event_type,
            data.error.code,
            429,
            true,
            data
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "normalizes an actual OpenAI Responses rate-limit event with provider-owned metadata",
        Coverage = UpstreamCoverage.Partial,
        Note = PartialNote,
        Commit = Commit
    )]
    public async Task NormalizesAnActualOpenAIResponsesRateLimitEventWithProviderOwnedMetadata()
    {
        var data = new
        {
            type = "error",
            sequence_number = 2,
            code = "rate_limit_exceeded",
            message = "Rate limit reached",
            param = (string?)null,
        };
        using var handler = new SseHandler(
            Sse(
                new
                {
                    type = "response.created",
                    sequence_number = 0,
                    response = new
                    {
                        id = "resp_test",
                        created_at = 1_741_269_019,
                        model = "gpt-4o-mini",
                        service_tier = (string?)null,
                    },
                }
            ),
            Sse(
                new
                {
                    type = "response.output_item.added",
                    sequence_number = 1,
                    output_index = 0,
                    item = new { id = "msg_test", type = "message" },
                }
            ),
            Sse(data)
        );
        var provider = OpenAIProvider.Create(
            new OpenAIOptions
            {
                ApiKey = "test-api-key",
                BaseUrl = "https://api.test.com/openai/v1",
            },
            handler
        );

        await ExpectNormalizedProviderError(
            provider.ResponsesModel("gpt-4o-mini"),
            data.message,
            data.type,
            data.code,
            429,
            true,
            data
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "exposes OpenAI insufficient quota as non-retryable to callbacks and consumers",
        Coverage = UpstreamCoverage.Partial,
        Note = PartialNote,
        Commit = Commit
    )]
    public async Task ExposesOpenAIInsufficientQuotaAsNonRetryableToCallbacksAndConsumers()
    {
        var data = new
        {
            type = "error",
            sequence_number = 2,
            code = "insufficient_quota",
            message = "You exceeded your current quota.",
            param = (string?)null,
        };
        using var handler = new SseHandler(
            Sse(
                new
                {
                    type = "response.created",
                    sequence_number = 0,
                    response = new
                    {
                        id = "resp_quota",
                        created_at = 1_741_269_019,
                        model = "gpt-4o-mini",
                        service_tier = (string?)null,
                    },
                }
            ),
            Sse(
                new
                {
                    type = "response.output_item.added",
                    sequence_number = 1,
                    output_index = 0,
                    item = new { id = "msg_quota", type = "message" },
                }
            ),
            Sse(data)
        );
        var provider = OpenAIProvider.Create(
            new OpenAIOptions
            {
                ApiKey = "test-api-key",
                BaseUrl = "https://api.test.com/openai/v1",
            },
            handler
        );

        await ExpectNormalizedProviderError(
            provider.ResponsesModel("gpt-4o-mini"),
            data.message,
            data.type,
            data.code,
            429,
            false,
            data
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "normalizes an actual DeepSeek rate-limit event with provider-owned metadata",
        Coverage = UpstreamCoverage.Partial,
        Note = PartialNote,
        Commit = Commit
    )]
    public async Task NormalizesAnActualDeepSeekRateLimitEventWithProviderOwnedMetadata()
    {
        var data = new
        {
            error = new
            {
                message = "Rate limit reached",
                type = "rate_limit_error",
                code = "rate_limit_exceeded",
            },
        };
        using var handler = new SseHandler(
            Sse(
                new
                {
                    id = "chatcmpl-test",
                    choices = new[]
                    {
                        new
                        {
                            delta = new { role = "assistant", content = "Partial output" },
                            finish_reason = (string?)null,
                        },
                    },
                }
            ),
            Sse(data),
            "data: [DONE]\n\n"
        );
        var provider = DeepSeekProvider.Create(
            new OpenAICompatibleOptions
            {
                ApiKey = "test-api-key",
                BaseUrl = "https://api.test.com/deepseek",
            },
            handler
        );

        await ExpectNormalizedProviderError(
            provider.ChatModel("deepseek-chat"),
            data.error.message,
            data.error.type,
            data.error.code,
            429,
            true,
            data
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "normalizes an actual Moonshot AI server event with provider-owned metadata",
        Coverage = UpstreamCoverage.Partial,
        Note = PartialNote,
        Commit = Commit
    )]
    public async Task NormalizesAnActualMoonshotAIServerEventWithProviderOwnedMetadata()
    {
        var data = new { error = new { message = "Internal server error", type = "server_error" } };
        using var handler = new SseHandler(
            Sse(
                new
                {
                    id = "chatcmpl-test",
                    choices = new[]
                    {
                        new
                        {
                            delta = new { role = "assistant", content = "Partial output" },
                            finish_reason = (string?)null,
                        },
                    },
                }
            ),
            Sse(data),
            "data: [DONE]\n\n"
        );
        var provider = MoonshotProvider.Create(
            new OpenAICompatibleOptions
            {
                ApiKey = "test-api-key",
                BaseUrl = "https://api.test.com/moonshot/v1",
            },
            handler
        );

        await ExpectNormalizedProviderError(
            provider.CreateChatModel("kimi-k3"),
            data.error.message,
            data.error.type,
            null,
            500,
            true,
            data
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "normalizes an actual Groq rate-limit event with provider-owned metadata",
        Coverage = UpstreamCoverage.Partial,
        Note = PartialNote,
        Commit = Commit
    )]
    public async Task NormalizesAnActualGroqRateLimitEventWithProviderOwnedMetadata()
    {
        var data = new
        {
            error = new { message = "Rate limit reached", type = "rate_limit_error" },
        };
        using var handler = new SseHandler(Sse(data), "data: [DONE]\n\n");
        var provider = GroqProvider.Create(
            new OpenAICompatibleOptions
            {
                ApiKey = "test-api-key",
                BaseUrl = "https://api.test.com/groq/v1",
            },
            handler
        );

        await ExpectNormalizedProviderError(
            provider.LanguageModel("llama-3.3-70b-versatile"),
            data.error.message,
            data.error.type,
            null,
            429,
            true,
            data
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "normalizes an actual xAI response.failed event with provider-owned metadata",
        Coverage = UpstreamCoverage.Partial,
        Note = PartialNote,
        Commit = Commit
    )]
    public async Task NormalizesAnActualXaiResponseFailedEventWithProviderOwnedMetadata()
    {
        var data = new
        {
            type = "response.failed",
            response = new
            {
                error = new { code = "server_error", message = "Internal server error" },
                incomplete_details = (string?)null,
                usage = (string?)null,
            },
        };
        using var handler = new SseHandler(
            Sse(
                new
                {
                    type = "response.created",
                    response = new
                    {
                        id = "resp_test",
                        @object = "response",
                        model = "grok-4-fast-non-reasoning",
                        output = Array.Empty<object>(),
                    },
                }
            ),
            Sse(data),
            "data: [DONE]\n\n"
        );
        var provider = XaiProvider.Create(
            new OpenAICompatibleOptions
            {
                ApiKey = "test-api-key",
                BaseUrl = "https://api.test.com/xai/v1",
            },
            handler
        );

        await ExpectNormalizedProviderError(
            provider.ResponsesModel("grok-4-fast-non-reasoning"),
            data.response.error.message,
            data.type,
            data.response.error.code,
            500,
            true,
            data
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "retries an OpenAI Responses server_is_overloaded event arriving after the accepted grace window under maxRetries",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task RetriesAnOpenAIResponsesServerIsOverloadedEventArrivingAfterTheAcceptedGraceWindowUnderMaxRetries()
    {
        var responseMeta = ResponseMeta("resp_overload", "in_progress");
        var attempts = new (int DelayMs, object Frame)[][]
        {
            [
                (0, Created(responseMeta)),
                (0, InProgress(responseMeta)),
                (
                    120,
                    new
                    {
                        type = "error",
                        sequence_number = 2,
                        code = "server_is_overloaded",
                        message = "Our servers are currently overloaded. Please try again later.",
                        param = (string?)null,
                    }
                ),
            ],
            [
                (0, Created(responseMeta)),
                (0, InProgress(responseMeta)),
                (
                    0,
                    new
                    {
                        type = "response.output_item.added",
                        sequence_number = 2,
                        output_index = 0,
                        item = new
                        {
                            type = "message",
                            id = "msg_1",
                            role = "assistant",
                            status = "in_progress",
                            content = Array.Empty<object>(),
                        },
                    }
                ),
                (
                    0,
                    new
                    {
                        type = "response.output_text.delta",
                        sequence_number = 3,
                        item_id = "msg_1",
                        output_index = 0,
                        content_index = 0,
                        delta = "Hello!",
                        logprobs = Array.Empty<object>(),
                    }
                ),
                (
                    0,
                    new
                    {
                        type = "response.output_item.done",
                        sequence_number = 4,
                        output_index = 0,
                        item = new
                        {
                            type = "message",
                            id = "msg_1",
                            role = "assistant",
                            status = "completed",
                            content = new[]
                            {
                                new
                                {
                                    type = "output_text",
                                    text = "Hello!",
                                    annotations = Array.Empty<object>(),
                                    logprobs = Array.Empty<object>(),
                                },
                            },
                        },
                    }
                ),
                (
                    0,
                    new
                    {
                        type = "response.completed",
                        sequence_number = 5,
                        response = ResponseMeta(
                            "resp_overload",
                            "completed",
                            new
                            {
                                input_tokens = 1,
                                output_tokens = 1,
                                total_tokens = 2,
                            }
                        ),
                    }
                ),
            ],
        };

        using var handler = new ScriptedSseHandler(attempts);
        var errors = new List<Exception>();
        var result = Stream(handler, errors, maxRetries: 2);

        var parts = new List<TextStreamPart>();
        await foreach (var part in result.Stream())
        {
            parts.Add(part);
        }

        Assert.Equal(2, handler.Calls);
        Assert.Equal("Hello!", await result.Text);
        Assert.Empty(errors);
        Assert.DoesNotContain(parts, part => part.Type == "error");
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "does not retry a non-retryable OpenAI Responses error arriving after the accepted grace window",
        Coverage = UpstreamCoverage.Partial,
        Note = "Upstream asserts StreamProviderError.isInstance. The port normalizes to Vercel.AI.Prompt.StreamProviderError, which is not the marker-based Vercel.AI.Util.StreamProviderError (issue #2739).",
        Commit = Commit
    )]
    public async Task DoesNotRetryANonRetryableOpenAIResponsesErrorArrivingAfterTheAcceptedGraceWindow()
    {
        var responseMeta = ResponseMeta("resp_quota_late", "in_progress");
        var attempts = new (int DelayMs, object Frame)[][]
        {
            [
                (0, Created(responseMeta)),
                (0, InProgress(responseMeta)),
                (
                    120,
                    new
                    {
                        type = "error",
                        sequence_number = 2,
                        code = "insufficient_quota",
                        message = "You exceeded your current quota.",
                        param = (string?)null,
                    }
                ),
            ],
        };

        using var handler = new ScriptedSseHandler(attempts);
        var errors = new List<Exception>();
        var result = Stream(handler, errors, maxRetries: 2);

        var parts = new List<TextStreamPart>();
        await foreach (var part in result.Stream())
        {
            parts.Add(part);
        }

        Assert.Equal(1, handler.Calls);
        var error = Assert.Single(errors);
        var providerError = Assert.IsType<Vercel.AI.Prompt.StreamProviderError>(error);
        Assert.Equal("insufficient_quota", providerError.Code);
        Assert.False(providerError.IsRetryable);
        Assert.Contains(parts, part => part.Type == "error");
    }

    private static StreamTextResult Stream(
        ScriptedSseHandler handler,
        List<Exception> errors,
        int maxRetries
    )
    {
        var provider = OpenAIProvider.Create(
            new OpenAIOptions { ApiKey = "test-api-key" },
            handler
        );
        return SteeringTestSupport
            .Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = provider.ResponsesModel("gpt-5.1"),
                    Prompt = "Say hello",
                    MaxRetries = maxRetries,
                    OnError = (error, _) =>
                    {
                        errors.Add(error);
                        return Task.CompletedTask;
                    },
                }
            );
    }

    private static object ResponseMeta(string id, string status, object? usage = null) =>
        new
        {
            id,
            @object = "response",
            created_at = 1_741_269_019,
            model = "gpt-5.1",
            status,
            output = Array.Empty<object>(),
            usage,
        };

    private static object Created(object response) =>
        new
        {
            type = "response.created",
            sequence_number = 0,
            response,
        };

    private static object InProgress(object response) =>
        new
        {
            type = "response.in_progress",
            sequence_number = 1,
            response,
        };

    /// <summary>The mocked <c>fetch</c> of upstream: each call streams the next script, repeating the last one.</summary>
    private sealed class ScriptedSseHandler((int DelayMs, object Frame)[][] attempts)
        : HttpMessageHandler
    {
        private int _calls;

        public int Calls => Volatile.Read(ref _calls);

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            var call = Interlocked.Increment(ref _calls) - 1;
            var steps = attempts[Math.Min(call, attempts.Length - 1)];
            var body = new GatedStream();
            _ = Task.Run(async () =>
            {
                foreach (var (delayMs, frame) in steps)
                {
                    if (delayMs > 0)
                    {
                        await Task.Delay(delayMs).ConfigureAwait(false);
                    }

                    body.Write($"data: {JsonSerializer.Serialize(frame)}\n\n");
                }

                body.Complete();
            });

            var content = new StreamContent(body);
            content.Headers.ContentType = MediaTypeHeaderValue.Parse("text/event-stream");
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = content };
            response.Headers.TryAddWithoutValidation("retry-after-ms", "0");
            return Task.FromResult(response);
        }
    }
}
