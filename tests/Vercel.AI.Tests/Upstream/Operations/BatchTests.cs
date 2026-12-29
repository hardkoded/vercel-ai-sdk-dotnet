// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.Json;
using Vercel.AI.GenerateText;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests;

/// <summary>Upstream parity for batch operations.</summary>
[Collection("LogWarnings")]
public sealed class BatchTests
{
    private const string Prefix = "packages/ai/src/batch/batch.test.ts::";

    [Fact]
    [UpstreamTest(
        Prefix + "cancelBatch::requests cancellation and returns provider metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Requests_cancellation_and_returns_metadata()
    {
        var api = new BatchFake();
        var result = await Batch.CancelBatchAsync(
            new CancelBatchOptions
            {
                Provider = ApiOrProvider<IBatchApi, IBatchProvider>.FromApi(api),
                Batch = new BatchReference(2, "batch-1", "test"),
            }
        );
        Assert.Equal("batch-1", api.Last!.BatchId);
        Assert.Equal("cancelling", result.Status);
        Assert.Equal("test", result.ProviderMetadata!.Value.GetProperty("provider").GetString());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "cancelBatch::throws when cancellation is unsupported",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Throws_when_cancellation_is_unsupported()
    {
        var error = await Assert.ThrowsAsync<UnsupportedFunctionalityException>(() =>
            Batch.CancelBatchAsync(
                new CancelBatchOptions
                {
                    Provider = ApiOrProvider<IBatchApi, IBatchProvider>.FromApi(
                        new BatchFake { CanCancel = false }
                    ),
                    Batch = new BatchReference(2, "batch-1", "test"),
                }
            )
        );
        Assert.Equal("batch cancellation", error.Functionality);
        Assert.Equal("The provider does not support batch cancellation.", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "listBatches::preserves the batch API as the method receiver",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Preserves_the_batch_api_as_the_receiver()
    {
        var api = new BatchFake();
        await Batch.ListBatchesAsync(
            new ListBatchesOptions
            {
                Provider = ApiOrProvider<IBatchApi, IBatchProvider>.FromApi(api),
            }
        );
        Assert.Same(api, api.Last!.Receiver);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "listBatches::returns normalized batch references and the next cursor",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Returns_normalized_batch_references()
    {
        var api = new BatchFake();
        var page = await Batch.ListBatchesAsync(
            new ListBatchesOptions
            {
                Provider = ApiOrProvider<IBatchApi, IBatchProvider>.FromApi(api),
                Limit = 2,
                Cursor = "start",
            }
        );
        Assert.Equal((int?)2, api.Last!.Limit);
        Assert.Equal("start", api.Last.Cursor);
        Assert.Equal(2, page.Batches[0].Version);
        Assert.Equal("test", page.Batches[0].Provider);
        Assert.Equal("batch-1", page.Batches[0].Id);
        Assert.Equal("next", page.NextCursor);
        Assert.Contains(AiSdkVersion.UserAgent, api.Last.Headers["user-agent"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "listBatches::throws when listing is unsupported",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Throws_when_listing_is_unsupported()
    {
        var error = await Assert.ThrowsAsync<UnsupportedFunctionalityException>(() =>
            Batch.ListBatchesAsync(
                new ListBatchesOptions
                {
                    Provider = ApiOrProvider<IBatchApi, IBatchProvider>.FromApi(
                        new BatchFake { CanList = false }
                    ),
                }
            )
        );
        Assert.Equal("batch listing", error.Functionality);
        Assert.Equal("The provider does not support listing batches.", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "startBatch::rejects unsupported request types before starting a batch",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rejects_unsupported_request_types_before_starting()
    {
        var api = new BatchFake();
        var error = await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            Batch.StartBatchAsync(
                new StartBatchOptions
                {
                    Provider = ApiOrProvider<IBatchApi, IBatchProvider>.FromApi(api),
                    Requests = new[] { new BatchRequest("a", "audio", "model") },
                }
            )
        );
        Assert.Equal("requests", error.Parameter);
        Assert.Contains("Unsupported batch request type \"audio\".", error.Message);
        Assert.Null(api.Last);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "startBatch::normalizes image requests before starting a batch",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Normalizes_image_requests()
    {
        var api = new BatchFake();
        await Batch.StartBatchAsync(
            new StartBatchOptions
            {
                Provider = ApiOrProvider<IBatchApi, IBatchProvider>.FromApi(api),
                Requests = new[]
                {
                    new BatchRequest("request-1", "image", "image-model")
                    {
                        Prompt = "A red panda",
                        N = 2,
                        AspectRatio = "16:9",
                    },
                },
            }
        );

        var request = Assert.Single(api.Last!.Requests!);
        Assert.Equal("request-1", request.Id);
        Assert.Equal("image", request.Type);
        Assert.Equal("image-model", request.ModelId);
        AssertJson(
            """{"prompt":"A red panda","n":2,"aspectRatio":"16:9","providerOptions":{}}""",
            request.Options
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "startBatch::uses the global default provider when provider is omitted",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Uses_the_global_default_provider()
    {
        var api = new BatchFake();
        var previous = BatchModels.Default;
        BatchModels.Default = () => new BatchProvider(api);
        try
        {
            var started = await Batch.StartBatchAsync(
                new StartBatchOptions
                {
                    Requests = new[]
                    {
                        new BatchRequest("a", "text", "language") { Prompt = "hi" },
                    },
                }
            );
            Assert.Same(api, api.Last!.Receiver);
            Assert.Equal("test", started.Provider);
            Assert.Equal(2, started.Version);
        }
        finally
        {
            BatchModels.Default = previous;
        }
    }

    [Fact]
    [UpstreamTest(
        Prefix + "startBatch::resolves the batch service from a provider",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Resolves_the_batch_service_from_a_provider()
    {
        var api = new BatchFake();
        await Batch.StartBatchAsync(
            new StartBatchOptions
            {
                Provider = ApiOrProvider<IBatchApi, IBatchProvider>.FromProvider(
                    new BatchProvider(api)
                ),
                Requests = new[] { new BatchRequest("a", "text", "language") { Prompt = "hi" } },
            }
        );
        Assert.Same(api, api.Last!.Receiver);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "startBatch::normalizes requests and returns the acknowledged batch",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Normalizes_text_requests_and_returns_the_batch()
    {
        var api = new BatchFake
        {
            Started = new BatchStartResult
            {
                Id = "batch-456",
                Status = "pending",
                RawStatus = "validating",
                RequestCounts = new BatchRequestCounts(1, 1, 0, 0),
                CreatedAt = "2026-08-03T12:00:00.000Z",
            },
        };
        var started = await Batch.StartBatchAsync(
            new StartBatchOptions
            {
                Provider = ApiOrProvider<IBatchApi, IBatchProvider>.FromApi(api),
                Requests = new[]
                {
                    new BatchRequest("request-1", "text", "request-model-id")
                    {
                        Prompt = "What is the capital of France?",
                        MaxOutputTokens = 100,
                        Temperature = 0,
                        TopP = 0.9,
                        TopK = 10,
                        PresencePenalty = 0.1,
                        FrequencyPenalty = 0.2,
                        StopSequences = new[] { "STOP" },
                        Seed = 42,
                        Reasoning = "low",
                        ProviderOptions = new Dictionary<string, JsonElement>
                        {
                            ["mock"] = OperationJson.Parse("""{"perRequest":true}"""),
                        },
                    },
                },
                ProviderOptions = new Dictionary<string, JsonElement>
                {
                    ["mock"] = OperationJson.Parse("""{"batch":true}"""),
                },
                Headers = new Dictionary<string, string> { ["x-test"] = "test-value" },
            }
        );

        Assert.Equal(2, started.Version);
        Assert.Equal("batch-456", started.Id);
        Assert.Equal("test", started.Provider);
        Assert.Equal("pending", started.Status);
        Assert.Equal("validating", started.RawStatus);
        Assert.Equal(1, started.RequestCounts!.Total);
        Assert.Equal(1, started.RequestCounts.Pending);
        Assert.Equal(0, started.RequestCounts.Completed);
        Assert.Equal(0, started.RequestCounts.Failed);
        Assert.Equal("2026-08-03T12:00:00.000Z", started.CreatedAt);
        Assert.Empty(started.Warnings);
        var request = Assert.Single(api.Last!.Requests!);
        Assert.Equal("request-1", request.Id);
        Assert.Equal("text", request.Type);
        Assert.Equal("request-model-id", request.ModelId);
        AssertJson(
            """
            {
              "prompt": [
                {
                  "role": "user",
                  "content": [{ "type": "text", "text": "What is the capital of France?" }]
                }
              ],
              "maxOutputTokens": 100,
              "temperature": 0,
              "topP": 0.9,
              "topK": 10,
              "presencePenalty": 0.1,
              "frequencyPenalty": 0.2,
              "stopSequences": ["STOP"],
              "seed": 42,
              "reasoning": "low",
              "providerOptions": { "mock": { "perRequest": true } },
              "toolChoice": { "type": "auto" }
            }
            """,
            request.Options
        );
        Assert.True(api.Last.ProviderOptions!["mock"].GetProperty("batch").GetBoolean());
        Assert.Equal("test-value", api.Last.Headers["x-test"]);
        Assert.StartsWith("ai/", api.Last.Headers["user-agent"]);
    }

    private static void AssertJson(string expected, JsonElement actual) =>
        Assert.True(
            JsonElement.DeepEquals(OperationJson.Parse(expected), actual),
            actual.GetRawText()
        );

    [Fact]
    [UpstreamTest(
        Prefix + "startBatch::rejects empty and duplicate request IDs",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rejects_empty_and_duplicate_request_ids()
    {
        var empty = await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            Batch.StartBatchAsync(
                new StartBatchOptions
                {
                    Provider = ApiOrProvider<IBatchApi, IBatchProvider>.FromApi(new BatchFake()),
                    Requests = Array.Empty<BatchRequest>(),
                }
            )
        );
        Assert.Contains("requests must not be empty", empty.Message);
        var blank = await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            Batch.StartBatchAsync(
                new StartBatchOptions
                {
                    Provider = ApiOrProvider<IBatchApi, IBatchProvider>.FromApi(new BatchFake()),
                    Requests = new[] { new BatchRequest("  ", "text", "model") },
                }
            )
        );
        Assert.Contains("request IDs must not be empty", blank.Message);
        var duplicate = await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            Batch.StartBatchAsync(
                new StartBatchOptions
                {
                    Provider = ApiOrProvider<IBatchApi, IBatchProvider>.FromApi(new BatchFake()),
                    Requests = new[]
                    {
                        new BatchRequest("a", "text", "model"),
                        new BatchRequest("a", "text", "model"),
                    },
                }
            )
        );
        Assert.Contains("duplicate ID \"a\"", duplicate.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "startBatch::rejects providers without batch support",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rejects_providers_without_batch_support()
    {
        var error = await Assert.ThrowsAsync<UnsupportedFunctionalityException>(() =>
            Batch.StartBatchAsync(
                new StartBatchOptions
                {
                    Provider = ApiOrProvider<IBatchApi, IBatchProvider>.FromProvider(
                        new BatchProvider(null)
                    ),
                    Requests = new[] { new BatchRequest("a", "text", "model") },
                }
            )
        );
        Assert.Contains("experimental_batch()", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "startBatch::forwards the webhook URL to the batch service",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Forwards_the_webhook_url()
    {
        var api = new BatchFake();
        await Batch.StartBatchAsync(
            new StartBatchOptions
            {
                Provider = ApiOrProvider<IBatchApi, IBatchProvider>.FromApi(api),
                WebhookUrl = "https://example.com/hook",
                Requests = new[] { new BatchRequest("a", "text", "model") { Prompt = "hi" } },
            }
        );
        Assert.Equal("https://example.com/hook", api.Last!.WebhookUrl);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "startBatch::logs request warnings with the request model",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Logs_request_warnings_with_the_request_model()
    {
        var seen = new List<WarningLogContext>();
        WarningLog.Observer = seen.Add;
        try
        {
            var api = new BatchFake
            {
                StartWarnings = new[]
                {
                    new BatchRequestWarning("a", OperationWarning.Other("careful")),
                },
            };
            await Batch.StartBatchAsync(
                new StartBatchOptions
                {
                    Provider = ApiOrProvider<IBatchApi, IBatchProvider>.FromApi(api),
                    Requests = new[]
                    {
                        new BatchRequest("a", "text", "language-model") { Prompt = "hi" },
                    },
                }
            );
            Assert.Equal("careful", seen[0].Warnings[0].Message);
            Assert.Equal("test", seen[0].Provider);
            Assert.Equal("language-model", seen[0].Model);
        }
        finally
        {
            WarningLog.Observer = null;
        }
    }

    [Fact]
    [UpstreamTest(
        Prefix + "startBatch::forwards definition-only tools without executing them",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Forwards_tools_without_executing_them()
    {
        var executed = 0;
        var tool = Tool.Function("weather", "Get the weather for a city.", WeatherSchema, (_, _) =>
        {
            executed++;
            return Task.FromResult("{\"temperature\":20}");
        });
        var api = new BatchFake();
        await Batch.StartBatchAsync(
            new StartBatchOptions
            {
                Provider = ApiOrProvider<IBatchApi, IBatchProvider>.FromApi(api),
                Requests = new[]
                {
                    new BatchRequest("a", "text", "model")
                    {
                        Prompt = "hi",
                        Tools = new[] { tool },
                        ToolChoice = ToolChoice.Required,
                    },
                },
            }
        );
        var tools = api.Last!.Requests![0].Options.GetProperty("tools");
        Assert.Equal("function", tools[0].GetProperty("type").GetString());
        Assert.Equal("weather", tools[0].GetProperty("name").GetString());
        Assert.Equal(
            "Get the weather for a city.",
            tools[0].GetProperty("description").GetString()
        );
        Assert.True(
            JsonElement.DeepEquals(
                OperationJson.Parse(WeatherSchema),
                tools[0].GetProperty("inputSchema")
            )
        );
        Assert.Equal(
            "required",
            api.Last.Requests[0].Options.GetProperty("toolChoice").GetProperty("type").GetString()
        );
        Assert.Equal(0, executed);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "startBatch::rejects incompatible definitions for the same tool name",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rejects_incompatible_tool_definitions()
    {
        var first = new BatchRequest("a", "text", "model")
        {
            Prompt = "hi",
            Tools = new[] { Tool.Function("lookup", null, "{\"type\":\"string\"}", null) },
        };
        var second = new BatchRequest("b", "text", "model")
        {
            Prompt = "hi",
            Tools = new[] { Tool.Function("lookup", null, "{\"type\":\"number\"}", null) },
        };
        var error = await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            Batch.StartBatchAsync(
                new StartBatchOptions
                {
                    Provider = ApiOrProvider<IBatchApi, IBatchProvider>.FromApi(new BatchFake()),
                    Requests = new[] { first, second },
                }
            )
        );
        Assert.Contains(
            "tool \"lookup\" must have the same definition in every batch request",
            error.Message
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "getBatchStatus::returns the latest status without the batch reference",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Returns_the_latest_status()
    {
        var api = new BatchFake();
        var status = await Batch.GetBatchStatusAsync(
            new GetBatchStatusOptions
            {
                Provider = ApiOrProvider<IBatchApi, IBatchProvider>.FromApi(api),
                Batch = new BatchReference(2, "batch-1", "test"),
            }
        );
        Assert.Equal("batch-1", api.Last!.BatchId);
        Assert.Equal("in_progress", status.Status);
        Assert.Equal(3, status.RequestCounts!.Total);
        Assert.IsNotType<BatchStartResult>(status);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "getBatchStatus::rejects an incompatible provider",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rejects_an_incompatible_provider()
    {
        var error = await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            Batch.GetBatchStatusAsync(
                new GetBatchStatusOptions
                {
                    Provider = ApiOrProvider<IBatchApi, IBatchProvider>.FromApi(new BatchFake()),
                    Batch = new BatchReference(2, "batch-1", "other"),
                }
            )
        );
        Assert.Contains("provider test is not compatible with batch provider other", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "getBatchResults::opens eagerly and streams normalized item results",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Opens_results_eagerly_and_streams_them()
    {
        var api = new BatchFake();
        var stream = Batch.GetBatchResults(
            new GetBatchResultsOptions
            {
                Provider = ApiOrProvider<IBatchApi, IBatchProvider>.FromApi(api),
                Batch = new BatchReference(2, "batch-1", "test"),
            }
        );
        await Task.Delay(30);
        Assert.Equal(1, api.ResultOpens);
        var results = await Read(stream);
        Assert.Equal(2, results.Count);
        Assert.Equal("Hello", results[0].Text);
        Assert.Equal((int?)8, results[0].Usage!.TotalTokens);
        Assert.Equal("failed", results[1].Status);
        Assert.Equal("bad", results[1].ErrorMessage);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "getBatchResults::normalizes provider-executed tool content and preserves usage",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Normalizes_provider_executed_tools_and_usage()
    {
        var api = new BatchFake
        {
            Items = new[] { ToolItem(providerExecuted: true, includeResult: true) },
        };
        var results = await Read(
            Batch.GetBatchResults(
                new GetBatchResultsOptions
                {
                    Provider = ApiOrProvider<IBatchApi, IBatchProvider>.FromApi(api),
                    Batch = new BatchReference(2, "batch-1", "test"),
                }
            )
        );
        Assert.Equal("request", results[0].Id);
        Assert.Equal("succeeded", results[0].Status);
        Assert.Equal("tool-calls", results[0].FinishReason);
        Assert.Equal("tool_use", results[0].RawFinishReason);
        Assert.Equal(string.Empty, results[0].Text);
        Assert.True(
            results[0]
                .ProviderMetadata!.Value.GetProperty("mock")
                .GetProperty("result")
                .GetBoolean()
        );
        Assert.Equal(2, results[0].Content!.Count);
        var call = Assert.IsType<GeneratedToolCall>(results[0].Content![0]);
        Assert.Equal("call-1", call.ToolCallId);
        Assert.Equal("weather", call.ToolName);
        Assert.Equal(
            "Paris",
            OperationJson.Parse(call.ArgumentsJson).GetProperty("city").GetString()
        );
        Assert.True(call.ProviderExecuted);
        Assert.True(call.Dynamic);
        Assert.False(call.Invalid);
        var toolResult = Assert.IsType<GeneratedToolResult>(results[0].Content![1]);
        Assert.Equal("call-1", toolResult.ToolCallId);
        Assert.Equal("weather", toolResult.ToolName);
        Assert.Equal(
            "Paris",
            OperationJson.Parse(toolResult.InputJson!).GetProperty("city").GetString()
        );
        Assert.Equal(
            20,
            OperationJson.Parse(toolResult.ResultJson).GetProperty("temperature").GetInt32()
        );
        Assert.True(toolResult.ProviderExecuted);
        Assert.True(toolResult.Dynamic);
        var usage = results[0].Usage!;
        Assert.Equal((int?)3, usage.InputTokens);
        Assert.Equal((int?)2, usage.NoCacheTokens);
        Assert.Equal((int?)1, usage.CacheReadTokens);
        Assert.Null(usage.CacheWriteTokens);
        Assert.Null(usage.Raw);
        Assert.Equal((int?)5, usage.OutputTokens);
        Assert.Equal((int?)4, usage.TextTokens);
        Assert.Equal((int?)1, usage.ReasoningTokens);
        Assert.Equal((int?)8, usage.TotalTokens);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "getBatchResults::normalizes successful image results",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Normalizes_successful_image_results()
    {
        var item = new BatchItem("image", "image-1", "succeeded")
        {
            Image = new BatchImageGeneration
            {
                Images = new object?[] { "aGVsbG8=" },
                Warnings = new[] { OperationWarning.Other("image") },
                ProviderMetadata = OperationJson.Parse(
                    "{\"openai\":{\"images\":[{\"revised\":\"cat\"}]}}"
                ),
                Usage = new ImageModelUsage(4, 0, 4),
            },
        };
        var results = await Read(
            Batch.GetBatchResults(
                new GetBatchResultsOptions
                {
                    Provider = ApiOrProvider<IBatchApi, IBatchProvider>.FromApi(
                        new BatchFake { Items = new[] { item } }
                    ),
                    Batch = new BatchReference(2, "batch-1", "test"),
                }
            )
        );
        var image = results[0].Images![0];
        Assert.Equal("hello", Encoding.UTF8.GetString(image.Data));
        Assert.Equal(
            "cat",
            image.ProviderMetadata!.Value.GetProperty("openai").GetProperty("revised").GetString()
        );
        Assert.Equal((int?)4, results[0].ImageUsage!.InputTokens);
        Assert.Equal("image/png", image.MediaType);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "getBatchResults::uses explicit mediaTypes on successful image batch results",
        Coverage = UpstreamCoverage.Covered,
        Commit = "ea7d69507aed27f0f331974ec4bbd68ecec272cf"
    )]
    public async Task Uses_explicit_mediaTypes_on_successful_image_batch_results()
    {
        var svgBase64 = Convert.ToBase64String(
            Encoding.UTF8.GetBytes("<svg xmlns=\"http://www.w3.org/2000/svg\"/>")
        );
        var item = new BatchItem("image", "image-svg", "succeeded")
        {
            Image = new BatchImageGeneration
            {
                Images = new object?[] { svgBase64 },
                MediaTypes = new string?[] { "image/svg+xml" },
            },
        };
        var results = await Read(
            Batch.GetBatchResults(
                new GetBatchResultsOptions
                {
                    Provider = ApiOrProvider<IBatchApi, IBatchProvider>.FromApi(
                        new BatchFake { Items = new[] { item } }
                    ),
                    Batch = new BatchReference(2, "batch-1", "test"),
                }
            )
        );
        Assert.Equal("image/svg+xml", results[0].Images![0].MediaType);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "getBatchResults::normalizes client tool calls with their definitions without executing them",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Normalizes_client_tool_calls_without_executing_them()
    {
        var executed = 0;
        var results = await Batch.GetAllBatchResultsAsync(
            new GetBatchResultsOptions
            {
                Provider = ApiOrProvider<IBatchApi, IBatchProvider>.FromApi(
                    new BatchFake { Items = new[] { ToolItem(providerExecuted: false) } }
                ),
                Batch = new BatchReference(2, "batch-1", "test"),
                Tools = new[] { Tool.Function("weather", null, WeatherSchema, (_, _) =>
                    {
                        executed++;
                        return Task.FromResult("{\"temperature\":20}");
                    }) },
            }
        );
        Assert.Equal("request", results[0].Id);
        Assert.Equal("succeeded", results[0].Status);
        var call = Assert.IsType<GeneratedToolCall>(Assert.Single(results[0].Content!));
        Assert.Equal("call-1", call.ToolCallId);
        Assert.Equal("weather", call.ToolName);
        Assert.Equal(
            "Paris",
            OperationJson.Parse(call.ArgumentsJson).GetProperty("city").GetString()
        );
        Assert.False(call.Invalid);
        Assert.Equal(0, executed);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "batch generated file downloads::downloads %s content",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Downloads_generated_file_content()
    {
        foreach (var type in new[] { "file", "reasoning-file" })
        {
            var results = await Read(
                Batch.GetBatchResults(
                    new GetBatchResultsOptions
                    {
                        Provider = ApiOrProvider<IBatchApi, IBatchProvider>.FromApi(
                            new BatchFake { Items = new[] { FileItem(type) } }
                        ),
                        Batch = new BatchReference(2, "batch-1", "test"),
                        Download = (_, _) =>
                            Task.FromResult(
                                new DownloadedMedia(
                                    Encoding.UTF8.GetBytes("Hello World"),
                                    "text/plain"
                                )
                            ),
                    }
                )
            );
            var file = results[0].Content![0];
            Assert.Equal(type, file.Type);
            var bytes = file switch
            {
                GeneratedFileContent generated => generated.File.Data,
                ReasoningFileOutput reasoning => reasoning.File.Data,
                _ => throw new InvalidOperationException("Unexpected content " + file.GetType()),
            };
            Assert.Equal("Hello World", Encoding.UTF8.GetString(bytes));
            Assert.Equal("SGVsbG8gV29ybGQ=", Convert.ToBase64String(bytes));
        }
    }

    [Fact]
    [UpstreamTest(
        Prefix + "batch generated file downloads::cancels in-flight downloads on %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Cancels_in_flight_downloads()
    {
        foreach (var mode in new[] { "abort", "timeout" })
        {
            using var source = new CancellationTokenSource();
            var started = new TaskCompletionSource<bool>();
            CancellationToken seen = default;
            var stream = Batch.GetBatchResults(
                new GetBatchResultsOptions
                {
                    Provider = ApiOrProvider<IBatchApi, IBatchProvider>.FromApi(
                        new BatchFake { Items = new[] { FileItem("file") } }
                    ),
                    Batch = new BatchReference(2, "batch-1", "test"),
                    CancellationToken = source.Token,
                    TimeoutMs = mode == "timeout" ? 80 : null,
                    Download = async (_, token) =>
                    {
                        seen = token;
                        started.TrySetResult(true);
                        await Task.Delay(Timeout.Infinite, token);
                        return new DownloadedMedia(Array.Empty<byte>(), null);
                    },
                }
            );
            var reading = Read(stream);
            await started.Task;
            if (mode == "abort")
            {
                source.Cancel();
            }

            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => reading);
            Assert.True(seen.IsCancellationRequested);
        }
    }

    private static async Task<List<BatchItemResult>> Read(IAsyncEnumerable<BatchItemResult> stream)
    {
        var results = new List<BatchItemResult>();
        await foreach (var item in stream)
        {
            results.Add(item);
        }

        return results;
    }

    private const string WeatherSchema =
        "{\"type\":\"object\",\"properties\":{\"city\":{\"type\":\"string\"}},\"required\":[\"city\"],\"additionalProperties\":false}";

    private static BatchItem ToolItem(bool providerExecuted, bool includeResult = false)
    {
        var content = new List<BatchContentPart>
        {
            new BatchContentPart("tool-call")
            {
                ToolCallId = "call-1",
                ToolName = "weather",
                Text = "{\"city\":\"Paris\"}",
                ProviderExecuted = providerExecuted,
                Dynamic = providerExecuted,
            },
        };
        if (includeResult)
        {
            content.Add(
                new BatchContentPart("tool-result")
                {
                    ToolCallId = "call-1",
                    ToolName = "weather",
                    Output = OperationJson.Parse("{\"temperature\":20}"),
                    ProviderExecuted = providerExecuted,
                    Dynamic = providerExecuted,
                }
            );
        }

        return new BatchItem("text", "request", "succeeded")
        {
            ProviderMetadata = OperationJson.Parse("{\"item\":true}"),
            Text = new BatchTextGeneration
            {
                Content = content,
                FinishReason = "tool-calls",
                RawFinishReason = "tool_use",
                ProviderMetadata = OperationJson.Parse("{\"mock\":{\"result\":true}}"),
                Usage = new BatchModelUsage(3, 2, 1, outputTotal: 5, text: 4, reasoning: 1),
            },
        };
    }

    private static BatchItem FileItem(string type)
    {
        return new BatchItem("text", "request", "succeeded")
        {
            Text = new BatchTextGeneration
            {
                Content = new[]
                {
                    new BatchContentPart(type)
                    {
                        MediaType = "text/plain",
                        FileUrl = "https://example.com/batch.txt",
                    },
                },
                FinishReason = "stop",
                Usage = new BatchModelUsage(3, 2, 1, outputTotal: 5, text: 4, reasoning: 1),
            },
        };
    }

    private sealed class BatchProvider : IBatchProvider
    {
        private readonly IBatchApi? _api;

        public BatchProvider(IBatchApi? api)
        {
            _api = api;
        }

        public IBatchApi? ExperimentalBatch()
        {
            return _api;
        }
    }

    internal sealed class BatchFake : IBatchApi
    {
        public string Provider => "test";

        public IReadOnlyDictionary<string, string> SupportedUrls { get; } =
            new Dictionary<string, string>();

        public BatchModelIds? ModelIds { get; set; }

        public bool CanCancel { get; set; } = true;

        public bool CanList { get; set; } = true;

        public BatchOperationCall? Last { get; private set; }

        public BatchStartResult? Started { get; set; }

        public int ResultOpens { get; private set; }

        public IReadOnlyList<BatchRequestWarning> StartWarnings { get; set; } =
            Array.Empty<BatchRequestWarning>();

        public IReadOnlyList<BatchItem> Items { get; set; } =
            new[]
            {
                new BatchItem("text", "request", "succeeded")
                {
                    Text = new BatchTextGeneration
                    {
                        Content = new[] { new BatchContentPart("text") { Text = "Hello" } },
                        FinishReason = "stop",
                        RawFinishReason = "stop",
                        Usage = new BatchModelUsage(3, 2, 1, outputTotal: 5, text: 4, reasoning: 1),
                    },
                },
                new BatchItem("text", "failed", "failed")
                {
                    ErrorMessage = "bad",
                    ErrorCode = "bad",
                },
            };

        public Task<BatchStartResult> DoStartAsync(
            BatchOperationCall call,
            CancellationToken cancellationToken
        )
        {
            Last = call;
            return Task.FromResult(
                Started
                    ?? new BatchStartResult
                    {
                        Id = "batch-1",
                        Status = "submitted",
                        Warnings = StartWarnings,
                        ProviderMetadata = OperationJson.Parse("{\"provider\":\"test\"}"),
                    }
            );
        }

        public Task<BatchStatus> DoGetStatusAsync(
            BatchOperationCall call,
            CancellationToken cancellationToken
        )
        {
            Last = call;
            return Task.FromResult(
                new BatchStatus
                {
                    Status = "in_progress",
                    RawStatus = "in_progress",
                    RequestCounts = new BatchRequestCounts(3, 1, 2, 0),
                }
            );
        }

        public Task<IAsyncEnumerable<BatchItem>> DoGetResultsAsync(
            BatchOperationCall call,
            CancellationToken cancellationToken
        )
        {
            Last = call;
            ResultOpens++;
            return Task.FromResult(Items.ToAsyncEnumerable());
        }

        public Task<BatchCancelResult> DoCancelAsync(
            BatchOperationCall call,
            CancellationToken cancellationToken
        )
        {
            Last = call;
            return Task.FromResult(
                new BatchCancelResult
                {
                    Status = "cancelling",
                    ProviderMetadata = OperationJson.Parse("{\"provider\":\"test\"}"),
                }
            );
        }

        public Task<BatchListResult> DoListAsync(
            BatchOperationCall call,
            CancellationToken cancellationToken
        )
        {
            Last = call;
            return Task.FromResult(
                new BatchListResult(
                    new[]
                    {
                        new ListedBatch { Id = "batch-1", Status = "in_progress" },
                    },
                    "next"
                )
            );
        }
    }
}
