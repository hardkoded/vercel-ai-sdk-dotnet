// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Meta;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Tests.Upstream.Meta.MetaRealtimeModel;

/// <summary>Maps to the module-level <c>createModel</c> of <c>meta-realtime-model.test.ts</c>.</summary>
internal static class MetaRealtimeTestSupport
{
    internal const string Commit = "87af30578db37c7168716b8de275f7eaf0c1cf02";

    internal const string Prefix =
        "packages/meta/src/realtime/meta-realtime-model.test.ts::MetaRealtimeModel > ";

    public static global::Vercel.AI.Meta.MetaRealtimeModel CreateModel(
        ProviderValues.RuntimeProbe? probe = null
    )
    {
        IReadOnlyDictionary<string, string?> headers = new Dictionary<string, string?>
        {
            ["x-custom"] = "value",
            ["omitted"] = null,
        };
        return new global::Vercel.AI.Meta.MetaRealtimeModel(
            "muse-realtime-voice-1.0",
            new MetaRealtimeModelConfig(
                "meta.realtime",
                "https://api.meta.ai/v1",
                _ => Task.FromResult("test-key"),
                _ => Task.FromResult(headers)
            )
            {
                RuntimeProbe = probe,
            }
        );
    }

    public static JsonObject Providers(string json) => (JsonObject)JsonNode.Parse(json)!;

    public static void AssertJson(string expected, JsonNode? actual) =>
        Assert.True(
            JsonNode.DeepEquals(JsonNode.Parse(expected), actual),
            "Expected " + expected + " but got " + actual?.ToJsonString()
        );
}
