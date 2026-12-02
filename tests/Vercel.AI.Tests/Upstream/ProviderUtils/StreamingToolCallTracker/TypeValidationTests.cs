// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Operations;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.ProviderUtils.StreamingToolCallTracker.Collector;
using TypeValidation = Vercel.AI.ProviderUtils.StreamingToolCallTypeValidation;

namespace Vercel.AI.Tests.Upstream.ProviderUtils.StreamingToolCallTracker;

/// <summary>Port of <c>streaming-tool-call-tracker.test.ts</c> &gt; <c>StreamingToolCallTracker</c> &gt; <c>typeValidation</c>.</summary>
public sealed class TypeValidationTests
{
    private const string Prefix =
        "packages/provider-utils/src/streaming-tool-call-tracker.test.ts::StreamingToolCallTracker > typeValidation::";

    [Fact]
    [UpstreamTest(
        Prefix + "should not validate type with typeValidation: none",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_not_validate_type_with_typevalidation_none()
    {
        var collector = new Collector(typeValidation: TypeValidation.None);

        // Should not throw even with a non-function type
        collector.ProcessDelta(D(0, "call_1", "fn", "", "custom"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should validate type when present with typeValidation: if-present",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_validate_type_when_present_with_typevalidation_if_present()
    {
        var collector = new Collector(typeValidation: TypeValidation.IfPresent);

        // Should throw for non-function type
        var error = Assert.Throws<InvalidResponseDataException>(() =>
            collector.ProcessDelta(D(0, "call_1", "fn", "", "custom"))
        );
        Assert.Contains("Expected 'function' type.", error.Message);

        // Should not throw when type is null
        collector.ProcessDelta(D(0, "call_1", "fn", "", null));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should require function type with typeValidation: required",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_require_function_type_with_typevalidation_required()
    {
        var collector = new Collector(typeValidation: TypeValidation.Required);

        // Should throw when type is null/undefined
        var error = Assert.Throws<InvalidResponseDataException>(() =>
            collector.ProcessDelta(D(0, "call_1", "fn", "", null))
        );
        Assert.Contains("Expected 'function' type.", error.Message);

        // Should not throw for 'function' type
        collector.ProcessDelta(D(0, "call_1", "fn", "", "function"));
    }
}
