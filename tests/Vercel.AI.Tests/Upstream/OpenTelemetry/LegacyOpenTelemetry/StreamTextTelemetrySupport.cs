// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.StreamText;
using static Vercel.AI.Tests.Upstream.StreamText.StreamTextTransformTestSupport;

namespace Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry;

/// <summary>The fixtures of the streamText tests of <c>legacy-open-telemetry.test.ts</c>: <c>streamTextTestUsage</c>, <c>mockTwoStepStreamTextTelemetryNow</c> and the two-step model.</summary>
internal static class StreamTextTelemetrySupport
{
    /// <summary>The JSON schema zod produces for <c>z.object({ value: z.string() })</c>.</summary>
    public const string ValueSchema =
        "{\"$schema\":\"http://json-schema.org/draft-07/schema#\",\"type\":\"object\",\"properties\":{\"value\":{\"type\":\"string\"}},\"required\":[\"value\"],\"additionalProperties\":false}";

    /// <summary>
    /// Port of <c>mockTwoStepStreamTextTelemetryNow</c>. The port reads the clock twice more in the first step than upstream, so two
    /// more 600 values follow the upstream ones. The timings are the same: first chunk after 100 ms and finish after 500 ms in step one,
    /// first chunk after 0 ms and finish after 400 ms in step two.
    /// </summary>
    public static Func<double> MockTwoStepNow() =>
        MockValues(0, 0, 100, 500, 500, 600, 600, 600, 600, 1000, 1000, 1000, 1400, 1400, 1400);

    /// <summary>The model of the two step tests: a reasoning step with a tool call, then a text step.</summary>
    public static CallsModel TwoStepModel() =>
        new(
            (call, _) =>
                call switch
                {
                    0 => new CallScript(
                        [
                            new ResponseMetadataStreamPart(
                                "id-0",
                                "mock-model-id",
                                DateTimeOffset.UnixEpoch
                            ),
                            new ReasoningStartStreamPart("0"),
                            new ReasoningDeltaStreamPart("0", "thinking"),
                            new ReasoningEndStreamPart("0"),
                            new ToolCallStreamPart("call-1", "tool1", "{ \"value\": \"value\" }"),
                            new FinishStreamPart(FinishReason.ToolCalls, TestUsage, null),
                        ],
                        Headers: new Dictionary<string, string> { ["call"] = "1" }
                    ),
                    1 => new CallScript(
                        [
                            new ResponseMetadataStreamPart(
                                "id-1",
                                "mock-model-id",
                                DateTimeOffset.FromUnixTimeMilliseconds(1000)
                            ),
                            new TextStartStreamPart("1"),
                            new TextDeltaStreamPart("1", "Hello, "),
                            new TextDeltaStreamPart("1", "world!"),
                            new TextEndStreamPart("1"),
                            new FinishStreamPart(FinishReason.Stop, TestUsage2, "stop"),
                        ],
                        Headers: new Dictionary<string, string> { ["call"] = "2" }
                    ),
                    _ => throw new InvalidOperationException(
                        $"Unexpected response count: {call + 1}"
                    ),
                }
        );
}
