// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Google;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.SanitizeResponseJsonSchemaTests;

/// <summary>Port of <c>sanitize-response-json-schema.test.ts</c>.</summary>
public sealed class SanitizeResponseJsonSchemaTests
{
    [Fact]
    [UpstreamTest(
        "packages/google/src/sanitize-response-json-schema.test.ts::replaces const with enum while preserving JSON Schema",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Replaces_const_with_enum_without_mutating_the_input()
    {
        const string schema =
            "{\"type\":\"object\",\"properties\":{\"response\":{\"oneOf\":[{\"type\":\"object\",\"properties\":{\"type\":{\"type\":\"string\",\"const\":\"fruit\"}},\"required\":[\"type\"],\"additionalProperties\":false}]}},\"required\":[\"response\"],\"additionalProperties\":false,\"$defs\":{\"label\":{\"type\":\"string\",\"const\":\"produce\"}}}";
        var input = JsonNode.Parse(schema)!;
        var sanitized = GoogleJsonSchema.Sanitize(input);
        GoogleTestSupport.JsonEqual(
            sanitized,
            "{\"type\":\"object\",\"properties\":{\"response\":{\"oneOf\":[{\"type\":\"object\",\"properties\":{\"type\":{\"type\":\"string\",\"enum\":[\"fruit\"]}},\"required\":[\"type\"],\"additionalProperties\":false}]}},\"required\":[\"response\"],\"additionalProperties\":false,\"$defs\":{\"label\":{\"type\":\"string\",\"enum\":[\"produce\"]}}}"
        );
        GoogleTestSupport.JsonEqual(input, schema);
    }
}
