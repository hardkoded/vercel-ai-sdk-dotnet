// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Vercel.AI.OpenAI;
using Vercel.AI.Tests.Streaming;
using Vercel.AI.Tests.Upstream.GenerateTextSteering;

namespace Vercel.AI.Tests.Upstream.StreamProviderErrorIntegration;

/// <summary>
/// Port of <c>stream-provider-error.integration.test.ts</c> &gt; <c>stream provider error integration</c>.
/// </summary>
public sealed class StreamProviderErrorIntegrationTests
{
    private const string Prefix =
        "packages/ai/src/generate-text/stream-provider-error.integration.test.ts::stream provider error integration::";

    private const string Commit = "8f41d40f2be8e3c7ed0471dd7b712d4cc676d419";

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
