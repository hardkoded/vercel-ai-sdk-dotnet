// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.GenerateText.StreamText;

namespace Vercel.AI.Tests.Upstream.GenerateText.ArrayOutputStream;

/// <summary>Port of <c>array-output-stream.test.ts</c>, the tests outside any <c>describe</c>. Only the tests below are ported.</summary>
public sealed class ArrayOutputStreamTests
{
    private const string Prefix = "packages/ai/src/generate-text/array-output-stream.test.ts::";
    private const string Commit = "1a4307aa46a2ac8161fa71c3d337525d6fa2d3c4";
    private const string NumberSchema = "{\"type\":\"number\"}";

    // Maps to modelFor: one text delta per character.
    private static StreamTextResult StreamFor(string text, OutputSpec output)
    {
        return OptionsOutputSupport.Stream(
            OptionsOutputSupport.Text(text.Select(character => character.ToString()).ToArray()),
            output
        );
    }

    private static async Task<List<string>> Collect(IAsyncEnumerable<JsonElement> stream)
    {
        var values = new List<string>();
        await foreach (var value in stream)
        {
            values.Add(value.GetRawText());
        }

        return values;
    }

    private static AiClient Client() =>
        new(
            Vercel.AI.Gateway.GatewayProvider.Create(
                new Vercel.AI.Gateway.GatewayOptions { ApiKey = "test" }
            )
        );

    [Fact]
    [UpstreamTest(
        Prefix + "publishes every element of a new step after a tool call",
        Coverage = UpstreamCoverage.Covered,
        Commit = "ea8c63b44505afa1578847c06eedbd9c4785dc33"
    )]
    public async Task Publishes_every_element_of_a_new_step_after_a_tool_call()
    {
        var step = 0;
        var model = new Vercel.AI.Tests.Upstream.GenerateObject.StreamObject.StreamObjectTestModel
        {
            OnStream = _ =>
                Task.FromResult(
                    Vercel.AI.Tests.Upstream.GenerateObject.StreamObject.StreamObjectTestSupport.Result(
                        step++ > 0
                            ? OptionsOutputSupport.Text(
                                "{\"elements\":[3,4,5]}".Select(c => c.ToString()).ToArray()
                            )
                            :
                            [
                                new TextStartStreamPart("1"),
                                new TextDeltaStreamPart("1", "{\"elements\":[1,2]}"),
                                new TextEndStreamPart("1"),
                                new ToolCallStreamPart("call-1", "lookup", "{}"),
                                new FinishStreamPart(
                                    FinishReason.ToolCalls,
                                    new LanguageModelUsage(1, 1, 2),
                                    "tool_calls"
                                ),
                            ]
                    )
                ),
        };
        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Tools =
                    [
                        Tool.Function("lookup", null, "{\"type\":\"object\"}", (_, _) =>
                            Task.FromResult("\"done\"")
                        ),
                    ],
                    StopWhen = StopWhen.IsStepCount(2),
                    Prompt = "Return numbers",
                    Output = OutputSpec.Array(NumberSchema),
                }
            );

        Assert.Equal(new[] { "1", "2", "3", "4", "5" }, await Collect(result.ElementStream()));
        Assert.Equal("[3,4,5]", (await result.Output)!.Value.GetRawText());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "publishes every recovered element after a stream retry",
        Coverage = UpstreamCoverage.Covered,
        Commit = "ea8c63b44505afa1578847c06eedbd9c4785dc33"
    )]
    public async Task Publishes_every_recovered_element_after_a_stream_retry()
    {
        var attempt = 0;
        var model = new Vercel.AI.Tests.Upstream.GenerateObject.StreamObject.StreamObjectTestModel
        {
            OnStream = _ =>
                Task.FromResult(
                    Vercel.AI.Tests.Upstream.GenerateObject.StreamObject.StreamObjectTestSupport.Result(
                        attempt++ == 0
                            ?
                            [
                                new TextStartStreamPart("1"),
                                new TextDeltaStreamPart("1", "{\"elements\":[1,2,3"),
                                new ErrorStreamPart("retry"),
                            ]
                            : OptionsOutputSupport.Text("{\"elements\":[4,5,6]}")
                    )
                ),
        };
        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "Return numbers",
                    Output = OutputSpec.Array(NumberSchema),
                    StreamRetries = 1,
                    OnError = (_, _) => Task.CompletedTask,
                    ScheduleTimeout = (fire, _) => fire(),
                }
            );

        Assert.Equal(new[] { "1", "2", "4", "5", "6" }, await Collect(result.ElementStream()));
        Assert.Equal("[4,5,6]", (await result.Output)!.Value.GetRawText());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "publishes every recovered element after reset-step",
        Coverage = UpstreamCoverage.Covered,
        Commit = "f1338f12d1d36be4ecd327d45a2d565614471991"
    )]
    public void Publishes_every_recovered_element_after_reset_step()
    {
        EnrichedStreamPart[] stream =
        [
            new(
                new TextDeltaPart("1", "{\"elements\":[1,2,3"),
                JsonSerializer.SerializeToElement(new[] { 1, 2 })
            ),
            new(new ResetStepPart()),
            new(
                new TextDeltaPart("2", "{\"elements\":[4,5]}"),
                JsonSerializer.SerializeToElement(new[] { 4, 5 })
            ),
        ];

        var transform = OutputSpec.Array(NumberSchema).CreateElementStreamTransform()!;

        Assert.Equal(
            new[] { "1", "2", "4", "5" },
            stream.SelectMany(chunk => transform(chunk)).Select(element => element.GetRawText())
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "isolates concurrent streams that reuse an Output.array specification",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Isolates_concurrent_streams_that_reuse_an_Output_array_specification()
    {
        var output = OutputSpec.Array(NumberSchema);
        var results = new[] { 1, 2 }
            .Select(value => StreamFor("{\"elements\":[" + value + "]}", output))
            .ToArray();

        var elements = await Task.WhenAll(
            results.Select(result => Collect(result.ElementStream()))
        );

        Assert.Equal(new[] { "1" }, elements[0]);
        Assert.Equal(new[] { "2" }, elements[1]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "reads elements without materializing any partial arrays until replay",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Reads_elements_without_materializing_any_partial_arrays_until_replay()
    {
        var result = StreamFor("{\"elements\":[1,2,3]}", OutputSpec.Array(NumberSchema));

        Assert.Equal(new[] { "1", "2", "3" }, await Collect(result.ElementStream()));
        var snapshots = (await result.Stream().ToListAsync())
            .OfType<TextDeltaPart>()
            .Select(part => part.ArraySnapshot)
            .Where(snapshot => snapshot != null)
            .ToList();
        // A getter spy is not available, so the shared storage counts its prefix copies.
        Assert.Equal(0, snapshots[0]!.Elements.PrefixCopies);

        Assert.Equal(
            new[] { "[]", "[1]", "[1,2]", "[1,2,3]" },
            await Collect(result.PartialOutputStream())
        );
        Assert.Equal(4, snapshots[0]!.Elements.PrefixCopies);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "replays the original array prefixes after consuming and editing partials",
        Coverage = UpstreamCoverage.Partial,
        Commit = Commit
    )]
    public async Task Replays_the_original_array_prefixes_after_consuming_and_editing_partials()
    {
        var result = StreamFor("{\"elements\":[1,2,3]}", OutputSpec.Array(NumberSchema));
        var expected = new[] { "[]", "[1]", "[1,2]", "[1,2,3]" };

        // A JsonElement is immutable, so a caller cannot push to or reverse a partial array.
        Assert.Equal(expected, await Collect(result.PartialOutputStream()));
        Assert.Equal(new[] { "1", "2", "3" }, await Collect(result.ElementStream()));
        Assert.Equal(expected, await Collect(result.PartialOutputStream()));
        Assert.Equal("[1,2,3]", (await result.Output)!.Value.GetRawText());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "reports only the prefix that exceeded maxItems when replaying elements",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Reports_only_the_prefix_that_exceeded_maxItems_when_replaying_elements()
    {
        var result = StreamFor(
            "{\"elements\":[1,2,3,4]}",
            OutputSpec.Array(NumberSchema, maxItems: 2)
        );

        await result.ConsumeStreamAsync();
        var failure = await Assert.ThrowsAsync<Vercel.AI.ProviderUtils.TypeValidationException>(
            async () =>
                await Collect(result.ElementStream())
        );

        Assert.Equal("[1,2,3]", failure.Value!.Value.GetRawText());
    }

    // A built-in array output whose partial parser or element transform is replaced. Everything else is the one of the inner output.
    private sealed class OverriddenOutput(
        OutputSpec inner,
        Func<string, JsonElement?>? parsePartialOutput = null,
        Func<Func<EnrichedStreamPart, IEnumerable<JsonElement>>>? createElementStreamTransform =
            null
    ) : OutputSpec
    {
        public override bool IsJson => inner.IsJson;

        internal override JsonElement? Schema => inner.Schema;

        internal override string? SchemaName => inner.SchemaName;

        internal override string? SchemaDescription => inner.SchemaDescription;

        public override string Name => inner.Name;

        public override JsonElement ParseCompleteOutput(string? text) =>
            inner.ParseCompleteOutput(text);

        // An output with its own partial parser has no array stream parser, so the existing parser runs.
        public override JsonElement? ParsePartialOutput(string text) =>
            parsePartialOutput != null ? parsePartialOutput(text) : inner.ParsePartialOutput(text);

        public override Func<
            EnrichedStreamPart,
            IEnumerable<JsonElement>
        >? CreateElementStreamTransform() =>
            createElementStreamTransform != null
                ? createElementStreamTransform()
                : inner.CreateElementStreamTransform();
    }

    [Fact]
    [UpstreamTest(
        Prefix + "resets incremental parsing after a failed stream attempt",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Resets_incremental_parsing_after_a_failed_stream_attempt()
    {
        var successful = OptionsOutputSupport.Text(
            "{\"elements\":[2]}".Select(c => c.ToString()).ToArray()
        );
        var calls = 0;
        var model = new Vercel.AI.Tests.Upstream.GenerateObject.StreamObject.StreamObjectTestModel
        {
            OnStream = _ =>
                Task.FromResult(
                    Vercel.AI.Tests.Upstream.GenerateObject.StreamObject.StreamObjectTestSupport.Result(
                        calls++ == 0
                            ?
                            [
                                new TextStartStreamPart("1"),
                                new TextDeltaStreamPart("1", "{\"elements\":[1,"),
                                new ErrorStreamPart("retry"),
                            ]
                            : successful
                    )
                ),
        };
        var result = new AiClient(
            Vercel.AI.Gateway.GatewayProvider.Create(
                new Vercel.AI.Gateway.GatewayOptions { ApiKey = "test" }
            )
        ).StreamTextAsync(
            new StreamTextOptions
            {
                Model = model,
                Prompt = "Return elements",
                Output = OutputSpec.Array(NumberSchema),
                StreamRetries = 1,
                OnError = (_, _) => Task.CompletedTask,
                ScheduleTimeout = (fire, _) => fire(),
            }
        );

        Assert.Equal(new[] { "2" }, await Collect(result.ElementStream()));
        Assert.Equal("[2]", (await result.Output)!.Value.GetRawText());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "honors an overridden partial parser on a built-in array output",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Honors_an_overridden_partial_parser_on_a_built_in_array_output()
    {
        var parsed = 0;
        var output = new OverriddenOutput(OutputSpec.Array(NumberSchema), parsePartialOutput: _ =>
        {
            Interlocked.Increment(ref parsed);
            return JsonDocument.Parse("[99]").RootElement.Clone();
        });
        var result = StreamFor("{\"elements\":[1]}", output);

        Assert.Equal(new[] { "99" }, await Collect(result.ElementStream()));
        Assert.True(parsed > 0);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "exposes ordinary partial arrays to custom element transforms",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Exposes_ordinary_partial_arrays_to_custom_element_transforms()
    {
        var output = new OverriddenOutput(
            OutputSpec.Array(NumberSchema),
            createElementStreamTransform: () =>
                chunk =>
                    chunk.PartialOutput is { } partial
                        ?
                        [
                            JsonDocument
                                .Parse(partial.GetArrayLength().ToString())
                                .RootElement.Clone(),
                        ]
                        : []
        );
        var result = StreamFor("{\"elements\":[1,2]}", output);

        Assert.Equal(new[] { "0", "1", "2" }, await Collect(result.ElementStream()));
    }
}
