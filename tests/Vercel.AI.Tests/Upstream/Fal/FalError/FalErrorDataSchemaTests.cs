// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Tests.Upstream.Fal.FalError;

/// <summary>Port of <c>fal-error.test.ts</c> &gt; <c>falErrorDataSchema</c>.</summary>
public sealed class FalErrorDataSchemaTests
{
    [Fact]
    [UpstreamTest(
        "packages/fal/src/fal-error.test.ts::falErrorDataSchema::should parse Fal resource exhausted error",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_parse_Fal_resource_exhausted_error()
    {
        var body =
            "\n{\"error\":{\"message\":\"{\\n  \\\"error\\\": {\\n    \\\"code\\\": 429,\\n    \\\"message\\\": \\\"Resource has been exhausted (e.g. check quota).\\\",\\n    \\\"status\\\": \\\"RESOURCE_EXHAUSTED\\\"\\n  }\\n}\\n\",\"code\":429}}\n";
        Assert.True(ProviderExchange.TryParseError(body, out var message, out var code));
        Assert.Equal(
            "{\n  \"error\": {\n    \"code\": 429,\n    \"message\": \"Resource has been exhausted (e.g. check quota).\",\n    \"status\": \"RESOURCE_EXHAUSTED\"\n  }\n}\n",
            message
        );
        Assert.Equal(429, code);
    }
}
