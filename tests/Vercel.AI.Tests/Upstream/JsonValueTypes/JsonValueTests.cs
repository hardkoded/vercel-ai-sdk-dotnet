// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Tests.Upstream.JsonValueTypes;

// C# has no test-d.ts and no JSONValue type. Each method checks the upstream values with the runtime guards.
// The catalog lists only *.test.ts files, so these methods carry no UpstreamTest attribute.
// json-value.test-d.ts > JSONValue
public sealed class JsonValueTests
{
    // json-value.test-d.ts > JSONValue > should accept recursively readonly JSON values
    [Fact]
    public void Should_accept_recursively_readonly_JSON_values()
    {
        var array = new object?[]
        {
            "value",
            new Dictionary<string, object?> { ["nested"] = new object?[] { 1, true, null } },
        };
        var readonlyObject = new Dictionary<string, object?>
        {
            ["null"] = null,
            ["string"] = "value",
            ["number"] = 1,
            ["boolean"] = true,
            ["object"] = new Dictionary<string, object?> { ["nested"] = "value" },
            ["array"] = array,
        };

        Assert.True(JsonValues.IsJsonValue(readonlyObject));
        Assert.True(JsonValues.IsJsonValue(array));
    }

    // json-value.test-d.ts > JSONValue > should preserve mutable object and array aliases
    [Fact]
    public void Should_preserve_mutable_object_and_array_aliases()
    {
        var obj = new Dictionary<string, object?>();
        var array = new List<object?>();

        obj["value"] = "value";
        array.Add(obj);

        Assert.True(JsonValues.IsJsonValue(obj));
        Assert.True(JsonValues.IsJsonValue(array));
    }
}
