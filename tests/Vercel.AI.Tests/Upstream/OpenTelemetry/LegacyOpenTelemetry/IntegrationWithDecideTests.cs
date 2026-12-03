// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Operations;
using Vercel.AI.Tests.Upstream.Operations.Decide;
using static Vercel.AI.Tests.DecisionFixtures;
using DecideOperation = Vercel.AI.Operations.Decide;
using LegacyIntegration = Vercel.AI.OpenTelemetry.LegacyOpenTelemetry;
using LegacyOptions = Vercel.AI.OpenTelemetry.LegacyOpenTelemetryOptions;

namespace Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry;

/// <summary>Port of <c>legacy-open-telemetry.test.ts</c> &gt; <c>LegacyOpenTelemetry integration with decide</c>.</summary>
[Collection("DownloadFetch")]
public sealed class IntegrationWithDecideTests
{
    private const string Test =
        "packages/otel/src/legacy-open-telemetry.test.ts::LegacyOpenTelemetry integration with decide::";

    private static Dictionary<string, DecisionQuestion> RefundQuestions() =>
        new() { ["refund"] = Q("boolean", "Refund?") };

    [Theory]
    [InlineData("deprecated")]
    [InlineData("current")]
    [UpstreamTest(
        Test + "honors %s subclass hooks with and without super calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Honors_subclass_hooks_with_and_without_super_calls(string hooks)
    {
        foreach (var callSuper in new[] { false, true })
        {
            var calls = new List<(string, string)>();
            using var tracer = new MockTracer();
            var options = new LegacyOptions { Tracer = tracer.Source };
            LegacyIntegration integration =
                hooks == "deprecated"
                    ? new DeprecatedHooksIntegration(options, calls, callSuper)
                    : new CurrentHooksIntegration(options, calls, callSuper);

            await DecideOperation.DecideAsync(
                new DecideRequest
                {
                    Model = new DecideModel
                    {
                        Result = new DecisionModelResult(
                            new Dictionary<string, DecisionAnswer>
                            {
                                ["refund"] = new DecisionAnswer("boolean", probability: 0.9),
                            }
                        ),
                    },
                    State = "Please refund me",
                    Questions = RefundQuestions(),
                    Telemetry = new TelemetryOptions { Integrations = [integration] },
                }
            );

            Assert.Equal(
                new[]
                {
                    ("start", "ai.decide"),
                    ("model-start", "ai.decide.doDecide"),
                    ("model-end", "ai.decide.doDecide"),
                    ("end", "ai.decide"),
                },
                calls
            );
            Assert.Equal(callSuper ? 2 : 0, tracer.Spans.Count);
            Assert.All(tracer.Spans, span => Assert.True(span.Ended));
        }
    }

#pragma warning disable CS0618, CS0672
    private sealed class DeprecatedHooksIntegration(
        LegacyOptions options,
        List<(string, string)> calls,
        bool callSuper
    ) : LegacyIntegration(options)
    {
        public override Func<EvaluateEvent, CancellationToken, Task>? OnEvaluateStart =>
            Hook("start", base.OnEvaluateStart);

        public override Func<
            EvaluateModelEvent,
            CancellationToken,
            Task
        >? OnEvaluationModelCallStart => Hook("model-start", base.OnEvaluationModelCallStart);

        public override Func<
            EvaluateModelEvent,
            CancellationToken,
            Task
        >? OnEvaluationModelCallEnd => Hook("model-end", base.OnEvaluationModelCallEnd);

        public override Func<EvaluateEvent, CancellationToken, Task>? OnEvaluateEnd =>
            Hook("end", base.OnEvaluateEnd);

        private Func<TEvent, CancellationToken, Task> Hook<TEvent>(
            string name,
            Func<TEvent, CancellationToken, Task>? inner
        )
            where TEvent : class
        {
            return (e, ct) =>
            {
                calls.Add((name, OperationIdOf(e)));
                return callSuper ? inner!(e, ct) : Task.CompletedTask;
            };
        }
    }

    private sealed class CurrentHooksIntegration(
        LegacyOptions options,
        List<(string, string)> calls,
        bool callSuper
    ) : LegacyIntegration(options)
    {
        public override Func<DecideEvent, CancellationToken, Task>? OnDecideStart =>
            Hook("start", base.OnDecideStart);

        public override Func<
            DecisionModelEvent,
            CancellationToken,
            Task
        >? OnDecisionModelCallStart => Hook("model-start", base.OnDecisionModelCallStart);

        public override Func<DecisionModelEvent, CancellationToken, Task>? OnDecisionModelCallEnd =>
            Hook("model-end", base.OnDecisionModelCallEnd);

        public override Func<DecideEvent, CancellationToken, Task>? OnDecideEnd =>
            Hook("end", base.OnDecideEnd);

        private Func<TEvent, CancellationToken, Task> Hook<TEvent>(
            string name,
            Func<TEvent, CancellationToken, Task>? inner
        )
            where TEvent : class
        {
            return (e, ct) =>
            {
                calls.Add((name, OperationIdOf(e)));
                return callSuper ? inner!(e, ct) : Task.CompletedTask;
            };
        }
    }
#pragma warning restore CS0618, CS0672

    private static string OperationIdOf(object e) =>
        e switch
        {
            DecideEvent decide => decide.OperationId,
            DecisionModelEvent model => model.OperationId,
            _ => throw new InvalidOperationException(),
        };

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [UpstreamTest(
        Test + "serializes decision image bytes with recordInputs=%s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Serializes_decision_image_bytes(bool recordInputs)
    {
        using var tracer = new MockTracer();
        byte[] bytes = [0x89, 0x50, 0x4e, 0x47, 0xff, 0xff];

        await DecideOperation.DecideAsync(
            new DecideRequest
            {
                Model = new DecideModel
                {
                    Result = new DecisionModelResult(
                        new Dictionary<string, DecisionAnswer>
                        {
                            ["visible"] = new DecisionAnswer("boolean", probability: 0.9),
                        }
                    ),
                },
                State = S(
                    new List<object?>
                    {
                        new Dictionary<string, object?>
                        {
                            ["type"] = "file",
                            ["mediaType"] = "image/png",
                            ["data"] = bytes,
                        },
                    }
                ),
                Questions = new Dictionary<string, DecisionQuestion>
                {
                    ["visible"] = Q("boolean", "Is the product visible?"),
                },
                Telemetry = new TelemetryOptions
                {
                    RecordInputs = recordInputs,
                    Integrations = [LegacyOpenTelemetrySupport.Create(tracer)],
                },
            }
        );

        var attributes = LegacyOpenTelemetrySupport
            .JsonSpans(tracer)
            .Select(span => span!["attributes"]!.AsObject())
            .ToList();
        Assert.Equal(2, attributes.Count);
        foreach (var value in attributes)
        {
            value.TryGetPropertyValue("ai.decision.state", out var state);
            Assert.Equal(
                recordInputs
                    ? "[{\"type\":\"file\",\"mediaType\":\"image/png\",\"data\":\"iVBOR///\"}]"
                    : null,
                (string?)state
            );
        }
    }

    [Theory]
    [InlineData("current")]
    [InlineData("deprecated")]
    [UpstreamTest(
        Test + "records decision inputs, outputs, and usage through the %s API",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Records_decision_inputs_outputs_and_usage_through_the_API(string api)
    {
        using var tracer = new MockTracer();
        var model = new DecideModel
        {
            Result = new DecisionModelResult(
                new Dictionary<string, DecisionAnswer>
                {
                    ["refund"] = new DecisionAnswer("boolean", probability: 0.9),
                },
                usage: new OperationUsage(12, 2)
            ),
        };
        var state = S(new Dictionary<string, object?> { ["message"] = "Please refund me" });
        var telemetry = new TelemetryOptions
        {
            Integrations = [LegacyOpenTelemetrySupport.Create(tracer)],
        };

        if (api == "current")
        {
            await DecideOperation.DecideAsync(
                new DecideRequest
                {
                    Model = model,
                    State = state,
                    Questions = RefundQuestions(),
                    Telemetry = telemetry,
                }
            );
        }
        else
        {
#pragma warning disable CS0618, CS0672
            await Evaluate.EvaluateAsync(
                new EvaluateRequest
                {
                    Model = model,
                    State = state,
                    Questions = RefundQuestions()
                        .ToDictionary(
                            pair => pair.Key,
                            pair => new EvaluationQuestion(pair.Value.Type, pair.Value.Instructions)
                        ),
                    Telemetry = telemetry,
                }
            );
#pragma warning restore CS0618, CS0672
        }

        OtelJson.Equal(
            """
            [
              {
                "attributes": {
                  "ai.decision.answers": "{\"refund\":{\"type\":\"boolean\",\"probability\":0.9}}",
                  "ai.decision.questions": "{\"refund\":{\"type\":\"boolean\",\"instructions\":\"Refund?\"}}",
                  "ai.decision.state": "{\"message\":\"Please refund me\"}",
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.decide",
                  "ai.settings.maxRetries": 2,
                  "operation.name": "ai.decide"
                },
                "events": [],
                "name": "ai.decide"
              },
              {
                "attributes": {
                  "ai.decision.answers": "{\"refund\":{\"type\":\"boolean\",\"probability\":0.9}}",
                  "ai.decision.questions": "{\"refund\":{\"type\":\"boolean\",\"instructions\":\"Refund?\"}}",
                  "ai.decision.state": "[{\"type\":\"json\",\"value\":{\"message\":\"Please refund me\"}}]",
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.decide.doDecide",
                  "ai.settings.maxRetries": 2,
                  "ai.usage.inputTokens": 12,
                  "ai.usage.outputTokens": 2,
                  "operation.name": "ai.decide.doDecide"
                },
                "events": [],
                "name": "ai.decide.doDecide"
              }
            ]
            """,
            LegacyOpenTelemetrySupport.JsonSpans(tracer)
        );
    }
}
