// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Tests.Upstream.ProviderUtils;

/// <summary>
/// Runtime checks for <c>isJSONValue</c>, <c>isJSONArray</c>, and <c>isJSONObject</c>
/// (<c>packages/provider/src/json-value/is-json.ts</c>). Upstream checks these types only with
/// the type-level <c>json-value.test-d.ts</c>, so these tests follow its two cases by value.
/// </summary>
public sealed class JsonValueGuardTests
{
    [Fact]
    public void AcceptsRecursivelyJsonValues()
    {
        object?[] array =
        [
            "value",
            1,
            true,
            null,
            new Dictionary<string, object?> { ["nested"] = "value" },
        ];
        var obj = new Dictionary<string, object?>
        {
            ["null"] = null,
            ["string"] = "value",
            ["number"] = 1,
            ["boolean"] = true,
            ["object"] = new Dictionary<string, object?> { ["nested"] = "value" },
            ["array"] = new object?[]
            {
                "value",
                new Dictionary<string, object?> { ["nested"] = new object?[] { 1, true, null } },
            },
        };

        Assert.True(JsonValues.IsJsonValue(obj));
        Assert.True(JsonValues.IsJsonArray(array));
        Assert.True(JsonValues.IsJsonObject(obj));
    }

    [Fact]
    public void PreservesMutableObjectAndArrayAliases()
    {
        var obj = new Dictionary<string, object?>();
        var array = new List<object?> { obj };

        obj["value"] = "value";
        array.Add(obj);

        Assert.True(JsonValues.IsJsonValue(obj));
        Assert.True(JsonValues.IsJsonArray(array));
        Assert.True(JsonValues.IsJsonObject(obj));
    }

    [Fact]
    public void RejectsNonJsonValues()
    {
        Assert.False(JsonValues.IsJsonValue(new DateTime(2026, 1, 1)));
        Assert.False(JsonValues.IsJsonValue(new object()));
        Assert.False(JsonValues.IsJsonArray(new Dictionary<string, object?>()));
        Assert.False(JsonValues.IsJsonObject(new object?[] { new object() }));
        Assert.False(JsonValues.IsJsonValue(new object?[] { new object() }));
        Assert.False(JsonValues.IsJsonObject("value"));
    }

    [Fact]
    public void TreatsArraysAsObjectsLikeTypeofObject()
    {
        Assert.True(JsonValues.IsJsonObject(Array.Empty<object?>()));
        Assert.True(JsonValues.IsJsonObject(new object?[] { 1, "two", null }));
        Assert.True(JsonValues.IsJsonObject(new JsonArray(1, "two")));
        Assert.False(JsonValues.IsJsonObject(new List<object?> { new object() }));
    }

    [Fact]
    public void GuardsJsonElementsByKind()
    {
        using var arrayDocument = JsonDocument.Parse("""[1, "two", null]""");
        using var objectDocument = JsonDocument.Parse("""{"key": [true]}""");
        using var stringDocument = JsonDocument.Parse("\"value\"");

        Assert.True(JsonValues.IsJsonValue(arrayDocument.RootElement));
        Assert.True(JsonValues.IsJsonArray(arrayDocument.RootElement));
        Assert.False(JsonValues.IsJsonObject(arrayDocument.RootElement));
        Assert.True(JsonValues.IsJsonObject(objectDocument.RootElement));
        Assert.True(JsonValues.IsJsonValue(stringDocument.RootElement));
        Assert.False(JsonValues.IsJsonValue(default(JsonElement)));
        Assert.False(JsonValues.IsJsonArray(stringDocument.RootElement));
    }
}
