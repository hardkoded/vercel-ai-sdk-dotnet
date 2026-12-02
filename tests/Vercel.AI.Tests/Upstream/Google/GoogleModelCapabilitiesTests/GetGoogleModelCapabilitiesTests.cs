// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Google;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.GoogleCoreTestSupport;

namespace Vercel.AI.Tests.GoogleModelCapabilitiesTests;

/// <summary>Port of <c>google-model-capabilities.test.ts</c> &gt; <c>getGoogleModelCapabilities</c>.</summary>
public sealed class GetGoogleModelCapabilitiesTests
{
    [Fact]
    [UpstreamTest(
        "packages/google/src/google-model-capabilities.test.ts::getGoogleModelCapabilities::classifies $modelId without falling back to legacy behavior",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Classifies_known_and_future_gemini_model_ids()
    {
        AssertCapabilities("gemini-pro", false, false, false);
        AssertCapabilities("gemini-pro-vision", false, false, false);
        AssertCapabilities("gemini-1.5-flash", false, false, false);
        AssertCapabilities("gemini-robotics-er-1.5-preview", false, false, false);
        AssertCapabilities("gemini-2.0-flash", true, false, false);
        AssertCapabilities("gemini-2.5-flash", true, true, false);
        AssertCapabilities("gemini-3.1-pro-preview", true, true, true);
        AssertCapabilities("gemini-99-pro-preview", true, true, true);
        AssertCapabilities("gemini-ultra-latest", true, true, true);
        AssertCapabilities("nano-banana-pro-preview", true, false, false);
        AssertCapabilities("eu.gemini-2.5-flash", true, true, false);
        AssertCapabilities("au.gemini-3.5-flash", true, true, true);
    }
}
