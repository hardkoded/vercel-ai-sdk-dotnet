// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Google;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.GetModelPathTests;

/// <summary>Port of <c>get-model-path.test.ts</c>.</summary>
public sealed class GetModelPathTests
{
    [Fact]
    [UpstreamTest(
        "packages/google/src/get-model-path.test.ts::should pass through model path for models/*",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Passes_through_models_prefix()
    {
        Assert.Equal("models/some-model", GoogleModelPath.Get("models/some-model"));
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/get-model-path.test.ts::should pass through model path for tunedModels/*",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Passes_through_tuned_models_prefix()
    {
        Assert.Equal("tunedModels/some-model", GoogleModelPath.Get("tunedModels/some-model"));
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/get-model-path.test.ts::should add model path prefix to models without slash",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Prefixes_models_without_a_slash()
    {
        Assert.Equal("models/some-model", GoogleModelPath.Get("some-model"));
    }
}
