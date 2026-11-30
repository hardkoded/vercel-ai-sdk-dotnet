// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using State = Vercel.AI.ProviderUtils.StreamingToolCallArgumentState;

namespace Vercel.AI.Tests.Upstream.ProviderUtils.StreamingToolCallArgumentState;

/// <summary>Port of <c>streaming-tool-call-argument-state.test.ts</c> &gt; <c>StreamingToolCallArgumentState</c>.</summary>
public sealed class StreamingToolCallArgumentStateTests
{
    private const string Prefix =
        "packages/provider-utils/src/streaming-tool-call-argument-state.test.ts::StreamingToolCallArgumentState::";

    [Fact]
    [UpstreamTest(
        Prefix + "tracks a structured value across deltas",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Tracks_a_structured_value_across_deltas()
    {
        var state = new State("  {\"value\":");

        Assert.False(state.HasCompleteStructuredValue);

        state.Append("1}");

        Assert.True(state.HasCompleteStructuredValue);
    }

    [Fact]
    [UpstreamTest(Prefix + "tracks nested objects and arrays", Coverage = UpstreamCoverage.Covered)]
    public void Tracks_nested_objects_and_arrays()
    {
        var state = new State("[{\"value\":{\"items\":[1,2]}}]");

        Assert.True(state.HasCompleteStructuredValue);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "ignores structural characters inside strings",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Ignores_structural_characters_inside_strings()
    {
        var state = new State("{\"value\":\"braces: } ] { [\"}");

        Assert.True(state.HasCompleteStructuredValue);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "handles escaped quotes across deltas",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Handles_escaped_quotes_across_deltas()
    {
        var state = new State("{\"value\":\"escaped quote: \\\"");

        Assert.False(state.HasCompleteStructuredValue);

        state.Append(" still in string\"}");

        Assert.True(state.HasCompleteStructuredValue);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "can begin after an empty or whitespace-only delta",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Can_begin_after_an_empty_or_whitespace_only_delta()
    {
        var state = new State("  ");

        state.Append("[");
        Assert.False(state.HasCompleteStructuredValue);

        state.Append("]");
        Assert.True(state.HasCompleteStructuredValue);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "does not treat scalar arguments as a complete structured value",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Does_not_treat_scalar_arguments_as_a_complete_structured_value()
    {
        var state = new State("12");

        Assert.False(state.HasCompleteStructuredValue);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "does not recover mismatched structures as complete",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Does_not_recover_mismatched_structures_as_complete()
    {
        var state = new State("{\"value\":]");

        state.Append("}");

        Assert.False(state.HasCompleteStructuredValue);
    }
}
