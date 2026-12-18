// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.GenerateObject;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.GenerateObject.StreamObject;
using Vercel.AI.Tests.Upstream.GenerateText.StreamText;

namespace Vercel.AI.Tests.Upstream.GenerateText.ArrayOutputStream;

/// <summary>Port of <c>array-output-stream.test.ts</c> &gt; <c>%s array streaming</c>, run for <c>streamText</c> and <c>streamObject</c>.</summary>
public sealed class ArrayStreamingTests
{
    private const string Prefix =
        "packages/ai/src/generate-text/array-output-stream.test.ts::%s array streaming::";
    private const string Commit = "1a4307aa46a2ac8161fa71c3d337525d6fa2d3c4";
    private const string NumberSchema = "{\"type\":\"number\"}";
    private const string ObjectSchema =
        "{\"type\":\"object\",\"properties\":{\"value\":{\"type\":\"number\"}},\"required\":[\"value\"]}";
    private const string StringValueSchema =
        "{\"type\":\"object\",\"properties\":{\"value\":{\"type\":\"string\"}},\"required\":[\"value\"]}";

    // Maps to modelFor: one text delta per character.
    private static StreamObjectTestModel ModelFor(string text)
    {
        return StreamObjectTestSupport.Model(
            OptionsOutputSupport
                .Text(text.Select(character => character.ToString()).ToArray())
                .ToList()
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

    // The result of either API for the same model and element schema. Legacy streamObject exposes a single-consumer stream.
    private sealed class ArrayRun(string api, string text, string schema, Action? onValidate = null)
    {
        private readonly StreamTextResult? _text =
            api == "streamText"
                ? OptionsOutputSupport.Stream(
                    ModelFor(text),
                    OutputSpec.Array(schema, transform: element =>
                    {
                        onValidate?.Invoke();
                        return element;
                    })
                )
                : null;

        private readonly StreamObjectResult<List<JsonElement>>? _object =
            api == "streamObject"
                ? StreamObjectTestSupport
                    .Client()
                    .StreamObjectAsync(
                        new StreamObjectOptions<List<JsonElement>>
                        {
                            Model = ModelFor(text),
                            Prompt = "Return elements",
                            Output = StreamObjectOutput.Array,
                            Schema = schema,
                            Transform = onValidate is null
                                ? null
                                : element =>
                                {
                                    onValidate();
                                    return element;
                                },
                        }
                    )
                : null;

        public IAsyncEnumerable<JsonElement> ElementStream() =>
            _text?.ElementStream() ?? _object!.ElementStream();

        public IAsyncEnumerable<JsonElement> PartialStream() =>
            _text?.PartialOutputStream() ?? _object!.PartialObjectStream();

        public async Task<string> Output() =>
            _text != null
                ? (await _text.Output)!.Value.GetRawText()
                : JsonSerializer.Serialize(await _object!.Object);

        public async Task<string> Text()
        {
            var values = new List<string>();
            await foreach (var delta in _text?.TextStream() ?? _object!.TextStream())
            {
                values.Add(delta);
            }

            return string.Concat(values);
        }
    }

    [Theory]
    [InlineData("streamText")]
    [InlineData("streamObject")]
    [UpstreamTest(
        Prefix
            + "validates each completed element once, then validates the final output with Zod %s",
        Coverage = UpstreamCoverage.Partial,
        Note = "There is no Zod v3/v4 split: the element schema is a JSON schema, run once. A transform on the element schema counts the validations in place of superRefine.",
        Commit = Commit
    )]
    public async Task Validates_each_completed_element_once_then_validates_the_final_output(
        string api
    )
    {
        var validations = 0;
        var values = Enumerable
            .Range(0, 20)
            .Select(i => "{\"value\":\"value " + i + "\"}")
            .ToList();
        var run = new ArrayRun(
            api,
            "{\"elements\":[" + string.Join(",", values) + "]}",
            StringValueSchema,
            () => Interlocked.Increment(ref validations)
        );

        Assert.Equal(values, await Collect(run.ElementStream()));
        Assert.Equal("[" + string.Join(",", values) + "]", await run.Output());
        Assert.Equal(values.Count * 2, validations);
    }

    [Theory]
    [InlineData("streamText")]
    [InlineData("streamObject")]
    [UpstreamTest(
        Prefix
            + "hands published array state back to the existing parser without duplicate partials or text",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Hands_published_array_state_back_to_the_existing_parser_without_duplicate_partials_or_text(
        string api
    )
    {
        const string Json = "{\"elements\":[1,2],\"other\":3}";
        var (partials, elements, text) = (
            await Collect(new ArrayRun(api, Json, NumberSchema).PartialStream()),
            await Collect(new ArrayRun(api, Json, NumberSchema).ElementStream()),
            await new ArrayRun(api, Json, NumberSchema).Text()
        );

        Assert.Equal(new[] { "[]", "[1]", "[1,2]" }, partials);
        Assert.Equal(new[] { "1", "2" }, elements);
        Assert.Equal(api == "streamText" ? Json : "[1,2]", text);
    }

    [Theory]
    [InlineData("streamText")]
    [InlineData("streamObject")]
    [UpstreamTest(
        Prefix + "retains compatibility with nonstandard envelopes through the existing parser",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Retains_compatibility_with_nonstandard_envelopes_through_the_existing_parser(
        string api
    )
    {
        var run = new ArrayRun(
            api,
            "{\"other\": [], \"elements\": [{\"value\":1}, {\"value\":2}]}",
            ObjectSchema
        );

        Assert.Equal(
            new[] { "{\"value\":1}", "{\"value\":2}" },
            await Collect(run.ElementStream())
        );
    }
}
