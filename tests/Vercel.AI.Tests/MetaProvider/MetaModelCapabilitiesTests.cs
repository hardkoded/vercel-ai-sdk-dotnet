// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Meta;
using static Vercel.AI.Tests.MetaProvider.MetaProviderTestSupport;

namespace Vercel.AI.Tests.MetaProvider;

public sealed class MetaModelCapabilitiesTests
{
    private const string Id = Prefix + "metaModelCapabilities::";

    [Fact]
    [UpstreamTest(
        Id + "returns the capabilities of a language model",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Returns_the_capabilities_of_a_language_model()
    {
        var language = MetaModelCapabilitiesLookup.Get("muse-spark-1.2")!.Endpoints["responses"];

        Assert.Equal("language", language.Operation);
        var reasoning = language.Capabilities.Language!.Reasoning;
        Assert.True(reasoning.Support.IsSupported);
        Assert.Equal(["minimal", "low", "medium", "high", "xhigh"], reasoning.Efforts);
        Assert.True(language.ProviderOptions!["reasoningEffort"].Support.IsSupported);
    }

    [Fact]
    [UpstreamTest(
        Id + "returns the capabilities of an image model",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Returns_the_capabilities_of_an_image_model()
    {
        var image = MetaModelCapabilitiesLookup.Get("muse-image-1.0")!.Endpoints["image"];

        Assert.Equal("image", image.Operation);
        var capabilities = image.Capabilities.Image!;
        Assert.True(capabilities.FileInput.IsSupported);
        Assert.False(capabilities.MaskInput.IsSupported);
        Assert.Equal(10, capabilities.MaxImagesPerCall);
    }

    [Fact]
    [UpstreamTest(
        Id + "returns undefined for unlisted models",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Returns_undefined_for_unlisted_models()
    {
        Assert.Null(MetaModelCapabilitiesLookup.Get("unknown-model"));
    }
}
