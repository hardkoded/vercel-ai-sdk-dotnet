// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Operations;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.ProviderUtils.StreamingToolCallTracker.Collector;
using TypeValidation = Vercel.AI.ProviderUtils.StreamingToolCallTypeValidation;

namespace Vercel.AI.Tests.Upstream.ProviderUtils.StreamingToolCallTracker;

/// <summary>Port of <c>streaming-tool-call-tracker.test.ts</c> &gt; <c>StreamingToolCallTracker</c> &gt; <c>processDelta</c>.</summary>
public sealed class ProcessDeltaTests
{
    private const string Prefix =
        "packages/provider-utils/src/streaming-tool-call-tracker.test.ts::StreamingToolCallTracker > processDelta::";

    [Fact]
    [UpstreamTest(
        Prefix + "should handle a single tool call accumulated across multiple deltas",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_a_single_tool_call_accumulated_across_multiple_deltas()
    {
        var collector = new Collector();
        collector.ProcessDelta(D(0, "call_1", "get_weather", "{\"ci"));

        Assert.Equal(
            new[]
            {
                new Part("tool-input-start", "call_1", ToolName: "get_weather"),
                new Part("tool-input-delta", "call_1", Delta: "{\"ci"),
            },
            collector.Parts
        );

        collector.Parts.Clear();
        collector.ProcessDelta(D(0, null, null, "ty\": \"San"));

        Assert.Equal(
            new[] { new Part("tool-input-delta", "call_1", Delta: "ty\": \"San") },
            collector.Parts
        );

        collector.Parts.Clear();

        // Third delta: completes the JSON. It must not finalize before flush,
        // since a parsable buffer can still be the prefix of longer arguments.
        collector.ProcessDelta(D(0, null, null, " Francisco\"}"));

        Assert.Equal(
            new[] { new Part("tool-input-delta", "call_1", Delta: " Francisco\"}") },
            collector.Parts
        );

        collector.Parts.Clear();

        collector.Flush();

        Assert.Equal(
            new[]
            {
                new Part("tool-input-end", "call_1"),
                Call("call_1", "get_weather", "{\"city\": \"San Francisco\"}"),
            },
            collector.Parts
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle a full tool call in a single chunk",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_a_full_tool_call_in_a_single_chunk()
    {
        var collector = new Collector();
        collector.ProcessDelta(D(0, "call_1", "get_weather", "{\"city\": \"London\"}"));

        Assert.Equal(
            new[]
            {
                new Part("tool-input-start", "call_1", ToolName: "get_weather"),
                new Part("tool-input-delta", "call_1", Delta: "{\"city\": \"London\"}"),
            },
            collector.Parts
        );

        collector.Parts.Clear();

        collector.Flush();

        Assert.Equal(
            new[]
            {
                new Part("tool-input-end", "call_1"),
                Call("call_1", "get_weather", "{\"city\": \"London\"}"),
            },
            collector.Parts
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not finalize a tool call when its argument prefix is parsable JSON",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_not_finalize_a_tool_call_when_its_argument_prefix_is_parsable_json()
    {
        var collector = new Collector();
        collector.ProcessDelta(D(0, "call_1", "search", "{\"query\": \"test\"}"));

        // The parsable prefix must not emit tool-input-end / tool-call.
        Assert.Equal(
            new[] { "tool-input-start", "tool-input-delta" },
            collector.Parts.Select(part => part.Type)
        );

        collector.ProcessDelta(D(0, null, null, ", \"limit\": 10}"));

        collector.Flush();

        Assert.Equal(
            Call("call_1", "search", "{\"query\": \"test\"}, \"limit\": 10}"),
            collector.Parts[^1]
        );

        Assert.Single(collector.ToolCalls());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle multiple concurrent tool calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_multiple_concurrent_tool_calls()
    {
        var collector = new Collector();
        collector.ProcessDelta(D(0, "call_1", "get_weather", ""));
        collector.ProcessDelta(D(1, "call_2", "get_time", ""));

        Assert.Equal(
            new[]
            {
                new Part("tool-input-start", "call_1", ToolName: "get_weather"),
                new Part("tool-input-start", "call_2", ToolName: "get_time"),
            },
            collector.Parts
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle non-zero and non-contiguous indexes",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_non_zero_and_non_contiguous_indexes()
    {
        var collector = new Collector();
        collector.ProcessDelta(D(1, "call_1", "fn1", "{\"value\":1}"));
        collector.ProcessDelta(D(3, "call_2", "fn2", "{\"value\":2}"));
        collector.Flush();

        Assert.Equal(
            new[]
            {
                Call("call_1", "fn1", "{\"value\":1}"),
                Call("call_2", "fn2", "{\"value\":2}"),
            },
            collector.ToolCalls()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should keep distinct tool calls that reuse an index",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_keep_distinct_tool_calls_that_reuse_an_index()
    {
        var collector = new Collector();
        collector.ProcessDelta(D(0, "call_1", "fn", "{\"value\":1}"));
        collector.ProcessDelta(D(0, "call_2", "fn", "{\"value\":2}"));
        collector.Flush();

        Assert.Equal(
            new[] { Call("call_1", "fn", "{\"value\":1}"), Call("call_2", "fn", "{\"value\":2}") },
            collector.ToolCalls()
        );
    }

    [Theory]
    [InlineData("call_1", "call_2")]
    [InlineData(null, null)]
    [UpstreamTest(
        Prefix
            + "should keep same-name calls with empty opening arguments distinct when continuations $description",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_keep_same_name_calls_with_empty_opening_arguments_distinct_when_continuations(
        string? firstContinuationId,
        string? secondContinuationId
    )
    {
        var collector = new Collector();
        collector.ProcessDelta(D(0, "call_1", "get_weather", ""));
        collector.ProcessDelta(D(0, firstContinuationId, null, "{\"city\":\"Berlin\"}"));
        collector.ProcessDelta(D(0, "call_2", "get_weather", ""));
        collector.ProcessDelta(D(0, secondContinuationId, null, "{\"city\":\"Paris\"}"));
        collector.Flush();

        Assert.Equal(
            new[]
            {
                Call("call_1", "get_weather", "{\"city\":\"Berlin\"}"),
                Call("call_2", "get_weather", "{\"city\":\"Paris\"}"),
            },
            collector.ToolCalls()
        );
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" \n")]
    [UpstreamTest(
        Prefix
            + "should retain an incomplete call when its id changes on a named fragment with arguments %j",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_retain_an_incomplete_call_when_its_id_changes_on_a_named_fragment_with_arguments(
        string? argumentsDelta
    )
    {
        var collector = new Collector();
        collector.ProcessDelta(D(0, "call_1", "get_weather", "{\"city\":"));
        collector.ProcessDelta(D(0, "alias", "get_weather", argumentsDelta));
        collector.ProcessDelta(D(0, "alias", null, "\"Berlin\"}"));
        collector.Flush();

        Assert.Equal(
            new[]
            {
                Call("call_1", "get_weather", $"{{\"city\":{argumentsDelta ?? ""}\"Berlin\"}}"),
            },
            collector.ToolCalls()
        );
        Assert.Equal(
            new[] { new Part("tool-input-start", "call_1", ToolName: "get_weather") },
            collector.Parts.Where(part => part.Type == "tool-input-start")
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should use an unlabeled continuation for the only call without complete structured arguments",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_use_an_unlabeled_continuation_for_the_only_call_without_complete_structured_arguments()
    {
        var collector = new Collector();
        collector.ProcessDelta(D(0, "call_1", "get_weather", ""));
        collector.ProcessDelta(D(null, null, null, "{\"city\":\"Berlin\"}"));
        collector.ProcessDelta(D(1, "call_2", "get_weather", ""));
        collector.ProcessDelta(D(null, null, null, "{\"city\":\"Paris\"}"));
        collector.Flush();

        Assert.Equal(
            new[]
            {
                Call("call_1", "get_weather", "{\"city\":\"Berlin\"}"),
                Call("call_2", "get_weather", "{\"city\":\"Paris\"}"),
            },
            collector.ToolCalls()
        );
    }

    [Theory]
    [InlineData(null)]
    [InlineData(7)]
    [UpstreamTest(
        Prefix
            + "should continue the latest tool call when an index is omitted after starting at %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_continue_the_latest_tool_call_when_an_index_is_omitted_after_starting_at(
        int? index
    )
    {
        var collector = new Collector();
        collector.ProcessDelta(D(index, "call_1", "fn", "{\"val"));
        collector.ProcessDelta(D(null, null, null, "ue\":1}"));
        collector.Flush();

        Assert.Equal(new[] { Call("call_1", "fn", "{\"value\":1}") }, collector.ToolCalls());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use the index when continuation IDs are empty",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_use_the_index_when_continuation_ids_are_empty()
    {
        var collector = new Collector();
        collector.ProcessDelta(D(0, "call_1", "fn", "{\"val"));
        collector.ProcessDelta(D(0, "", null, "ue\":1}"));
        collector.Flush();

        Assert.Equal(new[] { Call("call_1", "fn", "{\"value\":1}") }, collector.ToolCalls());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should skip deltas for already-finished tool calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_skip_deltas_for_already_finished_tool_calls()
    {
        var collector = new Collector();
        collector.ProcessDelta(D(0, "call_1", "fn", "{}"));

        // Finalize via flush
        collector.Flush();

        collector.Parts.Clear();

        // Late delta for the same tool call
        collector.ProcessDelta(D(0, null, null, "extra"));

        Assert.Empty(collector.Parts);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should skip delta emission when arguments are null",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_skip_delta_emission_when_arguments_are_null()
    {
        var collector = new Collector();

        // Create tool call
        collector.ProcessDelta(D(0, "call_1", "fn", ""));

        collector.Parts.Clear();

        // Delta with null arguments
        collector.ProcessDelta(D(0, null, null, null));

        Assert.Empty(collector.Parts);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use index fallback when index is not provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_use_index_fallback_when_index_is_not_provided()
    {
        var collector = new Collector();
        collector.ProcessDelta(D(null, "call_1", "fn1", "{}"));
        collector.ProcessDelta(D(null, "call_2", "fn2", "{}"));

        Assert.Equal(
            new[]
            {
                new Part("tool-input-start", "call_1", ToolName: "fn1"),
                new Part("tool-input-start", "call_2", ToolName: "fn2"),
            },
            collector.Parts.Where(part => part.Type == "tool-input-start")
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should generate an id when id is missing",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_generate_an_id_when_id_is_missing()
    {
        var collector = new Collector(generateId: () => "generated-id");
        collector.ProcessDelta(D(0, null, "fn", "{}"));
        collector.Flush();

        Assert.Equal(new[] { Call("generated-id", "fn", "{}") }, collector.ToolCalls());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should throw when function.name is missing",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_throw_when_function_name_is_missing()
    {
        var collector = new Collector();

        var error = Assert.Throws<InvalidResponseDataException>(() =>
            collector.ProcessDelta(D(0, "call_1", null, null))
        );
        Assert.Contains("Expected 'function.name' to be a string.", error.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [UpstreamTest(
        Prefix
            + "should ignore a blank function name without preventing prior calls from finalizing",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_ignore_a_blank_function_name_without_preventing_prior_calls_from_finalizing(
        string name
    )
    {
        var collector = new Collector();
        collector.ProcessDelta(D(0, "call_1", "valid_tool", "{\"value\":1}"));

        // Does not throw.
        collector.ProcessDelta(D(1, "call_2", name, "{\"value\":2}"));

        collector.Flush();

        Assert.Equal(
            new[] { Call("call_1", "valid_tool", "{\"value\":1}") },
            collector.ToolCalls()
        );
    }

    [Theory]
    [InlineData("", null, "call_1")]
    [InlineData("   ", 0, null)]
    [UpstreamTest(
        Prefix + "should retain continuation arguments for a $description",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_retain_continuation_arguments_for_a(
        string name,
        int? continuationIndex,
        string? continuationId
    )
    {
        var collector = new Collector();
        collector.ProcessDelta(D(0, "call_1", "read_file", "{\"pa"));
        collector.ProcessDelta(D(continuationIndex, continuationId, name, "th\":\"a\"}"));
        collector.Flush();

        Assert.Equal(
            new[] { Call("call_1", "read_file", "{\"path\":\"a\"}") },
            collector.ToolCalls()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should keep id-less calls distinct when an index is reused and type is omitted",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_keep_id_less_calls_distinct_when_an_index_is_reused_and_type_is_omitted()
    {
        var collector = new Collector(
            generateId: Sequence("generated-1", "generated-2", "generated-3")
        );
        collector.ProcessDelta(D(0, null, "read_file", "{\"path\":\"p0\"}", null));
        collector.ProcessDelta(D(0, null, "write_file", "{\"path\":\"p1\"}", null));
        collector.ProcessDelta(D(0, null, "read_file", "{\"path\":\"p2\"}", null));
        collector.Flush();

        Assert.Equal(
            new[]
            {
                Call("generated-1", "read_file", "{\"path\":\"p0\"}"),
                Call("generated-2", "write_file", "{\"path\":\"p1\"}"),
                Call("generated-3", "read_file", "{\"path\":\"p2\"}"),
            },
            collector.ToolCalls()
        );
    }

    [Theory]
    [InlineData(null)]
    [InlineData("dup")]
    [UpstreamTest(
        Prefix
            + "should keep complete same-name calls distinct with $description and a reused index",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_keep_complete_same_name_calls_distinct_with_and_a_reused_index(string? id)
    {
        var collector = new Collector(generateId: () => "generated-id");
        collector.ProcessDelta(D(0, id, "same_tool", "{\"value\":1}"));
        collector.ProcessDelta(D(0, id, "same_tool", "{\"value\":2}"));
        collector.Flush();

        var toolCalls = collector.ToolCalls();
        Assert.Equal(
            new[] { "{\"value\":1}", "{\"value\":2}" },
            toolCalls.Select(toolCall => toolCall.Input)
        );
        Assert.Equal(2, toolCalls.Select(toolCall => toolCall.Id).Distinct().Count());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("dup")]
    [UpstreamTest(
        Prefix
            + "should keep a partial same-name call distinct with $description and a reused index",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_keep_a_partial_same_name_call_distinct_with_and_a_reused_index(string? id)
    {
        var collector = new Collector(generateId: () => "generated-id");
        collector.ProcessDelta(D(0, id, "same_tool", "{\"value\":1}"));
        collector.ProcessDelta(D(0, id, "same_tool", "{\"value\":"));
        collector.Flush();

        var toolCalls = collector.ToolCalls();
        Assert.Equal(
            new[] { "{\"value\":1}", "{\"value\":" },
            toolCalls.Select(toolCall => toolCall.Input)
        );
        Assert.Equal(2, toolCalls.Select(toolCall => toolCall.Id).Distinct().Count());
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should keep interleaved same-name calls with distinct ids and a reused index separate",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_keep_interleaved_same_name_calls_with_distinct_ids_and_a_reused_index_separate()
    {
        var collector = new Collector();
        collector.ProcessDelta(D(0, "call_1", "same_tool", "{\"value\":"));
        collector.ProcessDelta(D(0, "call_2", "same_tool", "{\"value\":2}"));
        collector.ProcessDelta(D(0, "call_1", null, "1}"));
        collector.Flush();

        Assert.Equal(
            new[]
            {
                Call("call_1", "same_tool", "{\"value\":1}"),
                Call("call_2", "same_tool", "{\"value\":2}"),
            },
            collector.ToolCalls()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should ignore an index-only continuation after the index is reused",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_ignore_an_index_only_continuation_after_the_index_is_reused()
    {
        var collector = new Collector();
        collector.ProcessDelta(D(0, "call_1", "first", "{\"value\":1}"));
        collector.ProcessDelta(D(0, "call_2", "second", "{\"value\":2}"));
        collector.ProcessDelta(D(0, null, null, "{\"unattributed\":true}"));
        collector.Flush();

        Assert.Equal(
            new[]
            {
                Call("call_1", "first", "{\"value\":1}"),
                Call("call_2", "second", "{\"value\":2}"),
            },
            collector.ToolCalls()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use the index when continuation ids are blank",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_use_the_index_when_continuation_ids_are_blank()
    {
        var collector = new Collector();
        collector.ProcessDelta(D(0, "call_1", "read_file", "{\"pa"));
        collector.ProcessDelta(D(0, "   ", null, "th\":\"a\"}"));
        collector.Flush();

        Assert.Equal(
            new[] { Call("call_1", "read_file", "{\"path\":\"a\"}") },
            collector.ToolCalls()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should generate unique ids for blank and repeated ids",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_generate_unique_ids_for_blank_and_repeated_ids()
    {
        var collector = new Collector(generateId: Sequence("generated-1", "generated-2"));
        collector.ProcessDelta(D(0, "", "read_file", "{}"));
        collector.ProcessDelta(D(1, "dup", "read_file", "{}"));
        collector.ProcessDelta(D(2, "dup", "write_file", "{}"));
        collector.Flush();

        Assert.Equal(
            new[]
            {
                Call("generated-1", "read_file", "{}"),
                Call("dup", "read_file", "{}"),
                Call("generated-2", "write_file", "{}"),
            },
            collector.ToolCalls()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should keep same-name calls with repeated ids and distinct indices separate",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_keep_same_name_calls_with_repeated_ids_and_distinct_indices_separate()
    {
        var collector = new Collector(generateId: () => "generated-id");
        collector.ProcessDelta(D(0, "dup", "same_tool", "{\"value\":0}"));
        collector.ProcessDelta(D(1, "dup", "same_tool", "{\"value\":1}"));
        collector.Flush();

        Assert.Equal(
            new[]
            {
                Call("dup", "same_tool", "{\"value\":0}"),
                Call("generated-id", "same_tool", "{\"value\":1}"),
            },
            collector.ToolCalls()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should preserve nonblank ids and function names exactly",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_preserve_nonblank_ids_and_function_names_exactly()
    {
        var collector = new Collector();
        collector.ProcessDelta(D(0, " spaced ", " same_tool ", "{\"value\":"));
        collector.ProcessDelta(D(0, " spaced ", null, "0}"));
        collector.ProcessDelta(D(1, "spaced", " same_tool ", "{\"value\":1}"));
        collector.Flush();

        Assert.Equal(
            new[]
            {
                Call(" spaced ", " same_tool ", "{\"value\":0}"),
                Call("spaced", " same_tool ", "{\"value\":1}"),
            },
            collector.ToolCalls()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should create bounded unique ids when generateId returns duplicates",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_create_bounded_unique_ids_when_generateid_returns_duplicates()
    {
        var generated = 0;
        var collector = new Collector(generateId: () =>
        {
            generated++;
            return "generated-id";
        });
        collector.ProcessDelta(D(0, null, "first", "{}"));
        collector.ProcessDelta(D(1, null, "second", "{}"));
        collector.ProcessDelta(D(2, null, "third", "{}"));
        collector.Flush();

        Assert.Equal(3, generated);
        Assert.Equal(
            new[] { "generated-id", "generated-id-1", "generated-id-2" },
            collector.ToolCalls().Select(part => part.Id)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should create usable ids when generateId returns blank values",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_create_usable_ids_when_generateid_returns_blank_values()
    {
        var generated = 0;
        var collector = new Collector(generateId: () =>
        {
            generated++;
            return "   ";
        });
        collector.ProcessDelta(D(0, null, "first", "{}"));
        collector.ProcessDelta(D(1, null, "second", "{}"));
        collector.Flush();

        Assert.Equal(2, generated);
        Assert.Equal(
            new[] { "tool-call", "tool-call-1" },
            collector.ToolCalls().Select(part => part.Id)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should ignore unattributable deltas when multiple calls are active",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_ignore_unattributable_deltas_when_multiple_calls_are_active()
    {
        var collector = new Collector();
        collector.ProcessDelta(D(0, "call_1", "read_file", "{\"path\":\"a\"}"));
        collector.ProcessDelta(D(1, "call_2", "write_file", "{\"path\":\"b\"}"));
        collector.ProcessDelta(D(null, null, null, "{\"unattributed\":true}", null));
        collector.Flush();

        Assert.Equal(
            new[]
            {
                Call("call_1", "read_file", "{\"path\":\"a\"}"),
                Call("call_2", "write_file", "{\"path\":\"b\"}"),
            },
            collector.ToolCalls()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should ignore an ambiguous continuation for a repeated id",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_ignore_an_ambiguous_continuation_for_a_repeated_id()
    {
        var collector = new Collector(generateId: () => "generated-id");
        collector.ProcessDelta(D(0, "dup", "read_file", "{\"path\":\"a\"}"));
        collector.ProcessDelta(D(1, "dup", "write_file", "{\"path\":\"b\"}"));
        collector.ProcessDelta(D(null, "dup", null, "{\"unattributed\":true}", null));
        collector.Flush();

        Assert.Equal(
            new[]
            {
                Call("dup", "read_file", "{\"path\":\"a\"}"),
                Call("generated-id", "write_file", "{\"path\":\"b\"}"),
            },
            collector.ToolCalls()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use a matching name and index for an id-less continuation",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_use_a_matching_name_and_index_for_an_id_less_continuation()
    {
        var collector = new Collector(typeValidation: TypeValidation.Required);
        collector.ProcessDelta(D(0, "call_1", "read_file", "{\"pa"));
        collector.ProcessDelta(D(0, null, "read_file", "th\":\"a\"}", null));
        collector.Flush();

        Assert.Equal(
            new[] { Call("call_1", "read_file", "{\"path\":\"a\"}") },
            collector.ToolCalls()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use the index when a continuation has an unexpected id",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_use_the_index_when_a_continuation_has_an_unexpected_id()
    {
        var collector = new Collector();
        collector.ProcessDelta(D(0, "call_1", "read_file", "{\"pa"));
        collector.ProcessDelta(D(0, "unexpected", null, "th\":\"a\"}", null));
        collector.Flush();

        Assert.Equal(
            new[] { Call("call_1", "read_file", "{\"path\":\"a\"}") },
            collector.ToolCalls()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should continue a call when its id changes but its index and name match",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_continue_a_call_when_its_id_changes_but_its_index_and_name_match()
    {
        var collector = new Collector();
        collector.ProcessDelta(D(0, "call_1", "read_file", "{\"pa"));
        collector.ProcessDelta(D(0, "unexpected", "read_file", "th\":\"a\"}"));
        collector.Flush();

        Assert.Equal(
            new[] { Call("call_1", "read_file", "{\"path\":\"a\"}") },
            collector.ToolCalls()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should continue a call when all labels repeat after a parsable argument prefix",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_continue_a_call_when_all_labels_repeat_after_a_parsable_argument_prefix()
    {
        var collector = new Collector();
        collector.ProcessDelta(D(0, "call_1", "calculate", "1"));
        collector.ProcessDelta(D(0, "call_1", "calculate", "2"));
        collector.Flush();

        Assert.Equal(new[] { Call("call_1", "calculate", "12") }, collector.ToolCalls());
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should continue a structured argument when repeated labels precede a nested object",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_continue_a_structured_argument_when_repeated_labels_precede_a_nested_object()
    {
        var collector = new Collector();
        collector.ProcessDelta(D(0, "call_1", "calculate", "{\"value\":"));
        collector.ProcessDelta(D(0, "call_1", "calculate", "{\"nested\":true}}"));
        collector.Flush();

        Assert.Equal(
            new[] { Call("call_1", "calculate", "{\"value\":{\"nested\":true}}") },
            collector.ToolCalls()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should emit tool calls in index order",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_emit_tool_calls_in_index_order()
    {
        var collector = new Collector();
        collector.ProcessDelta(D(1, "call_1", "second", "{}"));
        collector.ProcessDelta(D(0, "call_0", "first", "{}"));
        collector.Flush();

        Assert.Equal(
            new[] { "first", "second" },
            collector.ToolCalls().Select(part => part.ToolName)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should preserve insertion order when calls mix present and omitted indices",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_preserve_insertion_order_when_calls_mix_present_and_omitted_indices()
    {
        var collector = new Collector();
        collector.ProcessDelta(D(null, "call_without_index", "first", "{}"));
        collector.ProcessDelta(D(0, "call_with_index", "second", "{}"));
        collector.Flush();

        Assert.Equal(
            new[] { "first", "second" },
            collector.ToolCalls().Select(part => part.ToolName)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should throw when function.name is missing from a new call",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_throw_when_function_name_is_missing_from_a_new_call()
    {
        var collector = new Collector();

        var error = Assert.Throws<InvalidResponseDataException>(() =>
            collector.ProcessDelta(D(0, "call_1", null, null))
        );
        Assert.Contains("Expected 'function.name' to be a string.", error.Message);
    }
}
