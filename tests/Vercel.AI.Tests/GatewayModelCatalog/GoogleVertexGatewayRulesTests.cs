// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Gateway;
using static Vercel.AI.Tests.GatewayModelCatalog.GatewayModelCatalogTestSupport;

namespace Vercel.AI.Tests.GatewayModelCatalog;

/// <summary>Port of <c>gateway-model-catalog.test.ts</c> &gt; <c>buildGatewayModelEntry</c> &gt; <c>Google &amp; Vertex Gateway rules</c>.</summary>
public sealed class GoogleVertexGatewayRulesTests
{
    private const string Id = Prefix + "buildGatewayModelEntry > Google & Vertex Gateway rules::";

    [Fact]
    [UpstreamTest(
        Id
            + "reconciles google/vertex namespaces, keeps Vertex-only keys out of google, and marks cachedContent as BYOK-only",
        Coverage = UpstreamCoverage.Covered,
        Commit = RouterCommit
    )]
    public void Reconciles_google_vertex_namespaces_keeps_Vertex_only_keys_out_of_google_and_marks_cachedContent_as_BYOK_only()
    {
        var pro = Entry("google/gemini-2.5-pro");
        AssertCondition(Option(pro, "google", "cachedContent"), "BYOK");
        // Vertex-only options are false under `google` and enabled under `vertex`/`googleVertex`.
        AssertFalse(Option(pro, "google", "audioTimestamp"));
        AssertFalse(Option(pro, "google", "labels"));
        AssertFalse(Option(pro, "google", "streamFunctionCallArguments"));
        AssertFalse(Option(pro, "google", "sharedRequestType"));
        AssertFalse(Option(pro, "google", "requestType"));

        AssertTrue(Option(pro, "vertex", "audioTimestamp"));
        AssertCondition(Option(pro, "vertex", "labels"), "Vertex");
        AssertFalse(Option(pro, "vertex", "serviceTier"));
        AssertCondition(Option(pro, "vertex", "sharedRequestType"), "flex and priority");
        // Internal capacity details stay out of condition strings.
        var requestType = Option(pro, "vertex", "requestType");
        Assert.NotNull(requestType.Condition);
        Assert.DoesNotContain("Provisioned Throughput", requestType.Condition);
        Assert.True(pro.ProviderOptions.ContainsKey("googleVertex"));
    }

    [Fact]
    [UpstreamTest(
        Id + "preserves the Gemini Helium aspect ratio restriction on Google",
        Coverage = UpstreamCoverage.Covered,
        Commit = RouterCommit
    )]
    public void Preserves_the_Gemini_Helium_aspect_ratio_restriction_on_Google()
    {
        AssertCondition(
            Option(Entry("google/gemini-helium"), "google", "imageConfig"),
            "does not support aspectRatio"
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "uses google namespace only for Interactions API models even when served by Vertex",
        Coverage = UpstreamCoverage.Covered,
        Commit = RouterCommit
    )]
    public void Uses_google_namespace_only_for_Interactions_API_models_even_when_served_by_Vertex()
    {
        var omni = Entry("google/gemini-omni-flash-preview");
        Assert.Equal(["vertex"], omni.Providers);
        Assert.True(omni.ProviderOptions.ContainsKey("google"));
        Assert.True(omni.ProviderOptions["google"].ContainsKey("thinkingLevel"));
        Assert.False(omni.ProviderOptions.ContainsKey("vertex"));
        Assert.False(omni.ProviderOptions.ContainsKey("googleVertex"));
    }

    [Fact]
    [UpstreamTest(
        Id + "maps Veo video models to vertex/googleVertex only (not google)",
        Coverage = UpstreamCoverage.Covered,
        Commit = RouterCommit
    )]
    public void Maps_Veo_video_models_to_vertex_googleVertex_only_not_google()
    {
        var veo = Entry("google/veo-3.1-generate-001");
        Assert.Equal(["vertex"], veo.Providers);
        Assert.True(veo.ProviderOptions.ContainsKey("vertex"));
        Assert.True(veo.ProviderOptions.ContainsKey("googleVertex"));
        Assert.False(veo.ProviderOptions.ContainsKey("google"));
        AssertCondition(Option(veo, "vertex", "gcsOutputDirectory"), "BYOK");
    }
}
