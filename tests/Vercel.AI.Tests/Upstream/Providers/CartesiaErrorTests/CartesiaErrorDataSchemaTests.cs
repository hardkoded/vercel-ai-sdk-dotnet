// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.RegularExpressions;
using Vercel.AI.Cartesia;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Tests.MoreProviders;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.CartesiaErrorTests;

/// <summary>Port of <c>cartesia-error.test.ts</c> &gt; <c>cartesiaErrorDataSchema</c>.</summary>
public sealed class CartesiaErrorDataSchemaTests
{
    [Fact]
    [UpstreamTest(
        "packages/cartesia/src/cartesia-error.test.ts::cartesiaErrorDataSchema::should parse a Cartesia error",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Error_schema_parses_a_cartesia_error()
    {
        const string error =
            "{\"error_code\":\"authentication_failed\",\"title\":\"Authentication failed\",\"message\":\"Invalid API key.\",\"request_id\":\"550e8400-e29b-41d4-a716-446655440000\"}";
        var result = JsonParsing.SafeParse(error, CartesiaProvider.ErrorSchema);
        Assert.True(result.Success);
        JsonAssert.Equal(result.Value!.Value, error);
        JsonAssert.Equal(result.RawValue!.Value, error);
    }
}
