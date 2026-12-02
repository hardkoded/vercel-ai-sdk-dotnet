// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Google;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.GoogleCoreTestSupport;

namespace Vercel.AI.Tests.GoogleJsonAccumulatorTests;

/// <summary>Port of <c>google-json-accumulator.test.ts</c> &gt; <c>GoogleJSONAccumulator</c> &gt; <c>prototype pollution protection</c>.</summary>
public sealed class PrototypePollutionProtectionTests
{
    [Fact]
    [UpstreamTest(
        "packages/google/src/google-json-accumulator.test.ts::GoogleJSONAccumulator > prototype pollution protection::should not pollute Object.prototype through __proto__ path segments",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Stores_proto_as_an_ordinary_property()
    {
        var update = new GoogleJsonAccumulator().Process(
            new[] { Arg("$.__proto__.pollutedByGoogleAccumulatorTest", "true") }
        );
        GoogleTestSupport.JsonEqual(
            update.Current,
            "{\"__proto__\":{\"pollutedByGoogleAccumulatorTest\":\"true\"}}"
        );
        Assert.Equal(
            "true",
            update.Current["__proto__"]!["pollutedByGoogleAccumulatorTest"]!.GetValue<string>()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-json-accumulator.test.ts::GoogleJSONAccumulator > prototype pollution protection::should not pollute Object.prototype through constructor.prototype path segments",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Stores_constructor_prototype_as_data()
    {
        var update = new GoogleJsonAccumulator().Process(
            new[] { Arg("$.constructor.prototype.pollutedByGoogleConstructorTest", "true") }
        );
        GoogleTestSupport.JsonEqual(
            update.Current,
            "{\"constructor\":{\"prototype\":{\"pollutedByGoogleConstructorTest\":\"true\"}}}"
        );
    }
}
