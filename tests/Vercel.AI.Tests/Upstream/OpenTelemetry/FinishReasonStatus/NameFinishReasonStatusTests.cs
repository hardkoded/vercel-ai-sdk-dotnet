// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using System.Text.Json;
using Vercel.AI.GenerateObject;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.GenerateObject.GenerateObject;
using Vercel.AI.Tests.Upstream.GenerateObject.StreamObject;
using Vercel.AI.Tests.Upstream.GenerateText;
using Vercel.AI.Tests.Upstream.Telemetry;
using OtelIntegration = Vercel.AI.OpenTelemetry.OpenTelemetry;
using OtelOptions = Vercel.AI.OpenTelemetry.OpenTelemetryOptions;

namespace Vercel.AI.Tests.Upstream.OpenTelemetry.FinishReasonStatus;

/// <summary>
/// Port of <c>finish-reason-status.test.ts</c> &gt; <c>$name finish reason status</c>, for the <c>LegacyOpenTelemetry</c> and
/// <c>OpenTelemetry</c> integrations of the <c>describe.each</c>.
/// </summary>
public sealed class NameFinishReasonStatusTests
{
    private const string Suite =
        "packages/otel/src/finish-reason-status.test.ts::$name finish reason status";

    private const string LegacyName = "LegacyOpenTelemetry";

    private static readonly LanguageModelUsage Usage = new(7, 3, 10);

    private static readonly string[] IntegrationNames = [LegacyName, "OpenTelemetry"];

    public static TheoryData<string, string> StreamApis =>
        Cross(["streamText", "streamObject"], (name, api) => (name, api));

    public static TheoryData<string, string, FinishReason> ObjectCases
    {
        get
        {
            var data = new TheoryData<string, string, FinishReason>();
            foreach (var name in IntegrationNames)
            {
                foreach (var api in new[] { "generateObject", "streamObject" })
                {
                    data.Add(name, api, FinishReason.Error);
                    data.Add(name, api, FinishReason.Stop);
                }
            }

            return data;
        }
    }

    public static TheoryData<string, FinishReason> FinishReasons
    {
        get
        {
            var data = new TheoryData<string, FinishReason>();
            foreach (var name in IntegrationNames)
            {
                data.Add(name, FinishReason.Error);
                data.Add(name, FinishReason.Stop);
            }

            return data;
        }
    }

    private static TheoryData<string, string> Cross(
        string[] apis,
        Func<string, string, (string, string)> combine
    )
    {
        var data = new TheoryData<string, string>();
        foreach (var name in IntegrationNames)
        {
            foreach (var api in apis)
            {
                var (first, second) = combine(name, api);
                data.Add(first, second);
            }
        }

        return data;
    }

    /// <summary>Port of <c>setup().integration</c>: the integration of the <c>describe.each</c> row.</summary>
    private static ITelemetry Integration(string name, MockTracer tracer) =>
        name == LegacyName
            ? new Vercel.AI.OpenTelemetry.LegacyOpenTelemetry(
                new Vercel.AI.OpenTelemetry.LegacyOpenTelemetryOptions { Tracer = tracer.Source }
            )
            : new OtelIntegration(new OtelOptions { Tracer = tracer.Source });

    private static AiClient Client() => GenerateObjectTestSupport.Client();

    private static void AssertStatuses(
        IReadOnlyList<MockSpan> spans,
        int count,
        FinishReason reason
    )
    {
        Assert.Equal(count, spans.Count);
        foreach (var span in spans)
        {
            Assert.Equal(
                reason == FinishReason.Error ? ActivityStatusCode.Error : ActivityStatusCode.Unset,
                span.Activity.Status
            );
        }
    }

    [Theory]
    [MemberData(nameof(StreamApis))]
    [UpstreamTest(
        Suite + "::reports a %s setup failure to telemetry once",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Reports_a_setup_failure_to_telemetry_once(string name, string api)
    {
        using var tracer = new MockTracer();
        var integration = Integration(name, tracer);
        var error = new InvalidOperationException("provider setup failed");
        var errors = new List<TelemetryErrorEvent>();
        var telemetry = new TelemetryOptions
        {
            Integrations =
            [
                integration,
                new TestTelemetry
                {
                    OnError = (e, _) =>
                    {
                        lock (errors)
                        {
                            errors.Add(e);
                        }

                        return Task.CompletedTask;
                    },
                },
            ],
        };
        var model = new StepErrorModel(doStream: (_, _) => throw error);

        if (api == "streamText")
        {
            var result = Client()
                .StreamTextAsync(
                    new StreamTextOptions
                    {
                        Model = model,
                        Prompt = "hi",
                        MaxRetries = 0,
                        Telemetry = telemetry,
                        OnError = (_, _) => Task.CompletedTask,
                    }
                );
            await foreach (var _ in result.Stream()) { }
        }
        else
        {
            var result = Client()
                .StreamObjectAsync(
                    new StreamObjectOptions<JsonElement>
                    {
                        Model = model,
                        Prompt = "hi",
                        MaxRetries = 0,
                        Output = StreamObjectOutput.NoSchema,
                        Telemetry = telemetry,
                        OnError = (_, _) => Task.CompletedTask,
                    }
                );
            await foreach (var _ in result.FullStream()) { }
        }

        var reported = Assert.Single(errors);
        Assert.Same(error, reported.Error);
        AssertStatuses(
            tracer.FinishedSpans,
            api == "streamText" && name != LegacyName ? 3 : 2,
            FinishReason.Error
        );
    }

    [Theory]
    [MemberData(nameof(ObjectCases))]
    [UpstreamTest(
        Suite + " > %s::sets span status from the final %s finish reason",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Sets_span_status_from_the_final_finish_reason(
        string name,
        string api,
        FinishReason finishReason
    )
    {
        using var tracer = new MockTracer();
        var integration = Integration(name, tracer);
        var telemetry = new TelemetryOptions { Integrations = [integration] };
        const string text = "{\"value\":\"response\"}";

        if (api == "generateObject")
        {
            var model = new GenerateObjectTestModel
            {
                Generate = _ => new LanguageModelGenerateResult(
                    [new GeneratedText(text)],
                    finishReason,
                    Usage
                ),
            };
            var result = await Client()
                .GenerateObjectAsync(
                    new GenerateObjectOptions<JsonElement>
                    {
                        Model = model,
                        Prompt = "hi",
                        Output = StreamObjectOutput.NoSchema,
                        Telemetry = telemetry,
                    }
                );
            Assert.Equal("response", result.Object.GetProperty("value").GetString());
        }
        else
        {
            var model = StreamObjectTestSupport.Model([
                new TextStartStreamPart("0"),
                new TextDeltaStreamPart("0", text),
                new TextEndStreamPart("0"),
                new FinishStreamPart(finishReason, Usage),
            ]);
            var result = Client()
                .StreamObjectAsync(
                    new StreamObjectOptions<JsonElement>
                    {
                        Model = model,
                        Prompt = "hi",
                        Output = StreamObjectOutput.NoSchema,
                        Telemetry = telemetry,
                    }
                );
            await foreach (var _ in result.FullStream()) { }

            Assert.Equal("response", (await result.Object).GetProperty("value").GetString());
        }

        AssertStatuses(tracer.FinishedSpans, 2, finishReason);
    }

    [Theory]
    [MemberData(nameof(FinishReasons))]
    [UpstreamTest(
        Suite + "::sets generateText span status from the final %s finish reason",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Sets_generateText_span_status_from_the_final_finish_reason(
        string name,
        FinishReason finishReason
    )
    {
        using var tracer = new MockTracer();
        var integration = Integration(name, tracer);

        await Client()
            .GenerateTextAsync(
                new GenerateTextOptions
                {
                    Model = new StepErrorModel(
                        doGenerate: (_, _) =>
                            Task.FromResult(
                                new LanguageModelGenerateResult(
                                    [new GeneratedText("response")],
                                    finishReason,
                                    Usage
                                )
                            )
                    ),
                    Prompt = "hi",
                    Telemetry = new TelemetryOptions { Integrations = [integration] },
                }
            );

        AssertStatuses(tracer.FinishedSpans, name == LegacyName ? 2 : 3, finishReason);
    }

    [Theory]
    [MemberData(nameof(FinishReasons))]
    [UpstreamTest(
        Suite + "::waits for streamText completion and uses the final %s finish reason",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Waits_for_streamText_completion_and_uses_the_final_finish_reason(
        string name,
        FinishReason finishReason
    )
    {
        using var tracer = new MockTracer();
        var integration = Integration(name, tracer);
        var errors = new List<TelemetryErrorEvent>();
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        async IAsyncEnumerable<LanguageModelStreamPart> Parts()
        {
            yield return new ResponseMetadataStreamPart(
                "response-id",
                "response-model",
                DateTimeOffset.FromUnixTimeMilliseconds(0)
            );
            yield return new ErrorStreamPart("provider stream error");
            await release.Task;
            yield return new FinishStreamPart(finishReason, Usage);
        }

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = new StepErrorModel(
                        doStream: (_, _) => StepErrorModel.StreamOf(Parts())
                    ),
                    Prompt = "hi",
                    Telemetry = new TelemetryOptions
                    {
                        Integrations =
                        [
                            integration,
                            new TestTelemetry
                            {
                                OnError = (e, _) =>
                                {
                                    lock (errors)
                                    {
                                        errors.Add(e);
                                    }

                                    return Task.CompletedTask;
                                },
                            },
                        ],
                    },
                    OnError = (_, _) => Task.CompletedTask,
                }
            );

        await using var enumerator = result.Stream().GetAsyncEnumerator();
        while (await enumerator.MoveNextAsync())
        {
            if (enumerator.Current is ErrorPart)
            {
                break;
            }
        }

        Assert.Empty(tracer.FinishedSpans);

        release.SetResult();
        while (await enumerator.MoveNextAsync()) { }

        Assert.Equal(finishReason, await result.FinishReason);
        Assert.Empty(errors);
        var spans = tracer.FinishedSpans;
        AssertStatuses(spans, name == LegacyName ? 2 : 3, finishReason);
        var responseSpan = Assert.Single(spans, s =>
            s.Attributes.ContainsKey("gen_ai.response.id")
        );
        Assert.Equal("response-id", responseSpan.Attributes["gen_ai.response.id"]);
        Assert.Equal("response-model", responseSpan.Attributes["gen_ai.response.model"]);
        Assert.Equal(
            [finishReason == FinishReason.Error ? "error" : "stop"],
            Assert
                .IsAssignableFrom<System.Collections.IEnumerable>(
                    responseSpan.Attributes["gen_ai.response.finish_reasons"]
                )
                .Cast<object>()
        );
        Assert.Equal(7, responseSpan.Attributes["gen_ai.usage.input_tokens"]);
        Assert.Equal(3, responseSpan.Attributes["gen_ai.usage.output_tokens"]);
    }
}
