// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using RevAIErrorType = Vercel.AI.RevAI.RevAIError;

namespace Vercel.AI.Tests.Upstream.RevAI.RevAIError;

/// <summary>Port of <c>revai-error.test.ts</c> &gt; <c>revaiErrorDataSchema</c>.</summary>
public sealed class RevAIErrorDataSchemaTests
{
    private const string ExhaustedMessage =
        "{\n  \"error\": {\n    \"code\": 429,\n    \"message\": \"Resource has been exhausted (e.g. check quota).\",\n    \"status\": \"RESOURCE_EXHAUSTED\"\n  }\n}\n";

    private static string ExhaustedJson()
    {
        return new JsonObject
        {
            ["error"] = new JsonObject { ["message"] = ExhaustedMessage, ["code"] = 429 },
        }.ToJsonString();
    }

    [Fact]
    [UpstreamTest(
        "packages/revai/src/revai-error.test.ts::revaiErrorDataSchema::should parse Rev.ai resource exhausted error",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_parse_Rev_ai_resource_exhausted_error()
    {
        var result = RevAIErrorType.Parse(ExhaustedJson());
        Assert.True(result.Success);
        Assert.Equal(ExhaustedMessage, result.Value!.Message);
        Assert.Equal(429, result.Value.Code);
        Assert.Equal(result.Value.Message, result.RawValue!.Message);
        Assert.Equal(result.Value.Code, result.RawValue.Code);
    }
}
