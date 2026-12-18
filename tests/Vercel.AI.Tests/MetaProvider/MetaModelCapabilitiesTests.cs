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
        Id + "returns the capabilities of a realtime model",
        Coverage = UpstreamCoverage.Covered,
        Commit = "87af30578db37c7168716b8de275f7eaf0c1cf02"
    )]
    public void Returns_the_capabilities_of_a_realtime_model()
    {
        var realtime = MetaModelCapabilitiesLookup.Get("muse-realtime-voice-1.0")!.Endpoints[
            "realtime"
        ];

        Assert.Equal("realtime", realtime.Operation);
        var capabilities = realtime.Capabilities.Realtime!;
        Assert.Equal("turn-based", capabilities.Conversation);
        Assert.Equal(["websocket"], capabilities.Transports);
        Assert.Equal(["server-websocket"], capabilities.Connections);
        Assert.True(realtime.ProviderOptions!["delegation"].Support.IsSupported);
    }

    [Fact]
    [UpstreamTest(
        Id + "returns the capabilities of a video model",
        Coverage = UpstreamCoverage.Covered,
        Commit = "78da9a2fb30eea0e4d3c01e783bc3500c6faca54"
    )]
    public void Returns_the_capabilities_of_a_video_model()
    {
        var video = MetaModelCapabilitiesLookup.Get("muse-video-2.0")!.Endpoints["video"];

        Assert.Equal("video", video.Operation);
        var capabilities = video.Capabilities.Video!;
        Assert.True(capabilities.Inputs.Text.IsSupported);
        Assert.True(capabilities.Inputs.Image.IsSupported);
        Assert.Equal(
            "Sent as an ordinary reference image; steer its role in the prompt.",
            capabilities.Inputs.FirstFrame.Condition
        );
        Assert.False(capabilities.Inputs.LastFrame.IsSupported);
        Assert.True(capabilities.Inputs.ReferenceImage.IsSupported);
        Assert.True(capabilities.Inputs.ReferenceVideo.IsSupported);
        Assert.Equal(
            "Audio is always generated; disabling it is unsupported.",
            capabilities.GenerateAudio.Condition
        );
        Assert.True(capabilities.AspectRatio.IsSupported);
        Assert.True(capabilities.Resolution.IsSupported);
        Assert.True(capabilities.Duration.IsSupported);
        Assert.Equal("Fixed at 24 fps.", capabilities.Fps.Condition);
        Assert.False(capabilities.Seed.IsSupported);
        Assert.Equal(1, capabilities.MaxVideosPerCall);
        foreach (
            var option in new[]
            {
                "referenceImages",
                "referenceVideos",
                "referenceAudios",
                "previousVideo",
                "safetyIdentifier",
            }
        )
        {
            Assert.True(video.ProviderOptions![option].Support.IsSupported);
        }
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
