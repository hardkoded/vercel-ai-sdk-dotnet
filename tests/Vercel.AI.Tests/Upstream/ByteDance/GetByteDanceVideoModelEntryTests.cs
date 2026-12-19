// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ByteDance;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.ByteDance;

/// <summary>Port of <c>bytedance-model-catalog.test.ts</c> &gt; <c>getByteDanceVideoModelEntry</c>.</summary>
public sealed class GetByteDanceVideoModelEntryTests
{
    private const string Prefix =
        "packages/bytedance/src/bytedance-model-catalog.test.ts::getByteDanceVideoModelEntry::";

    private static IReadOnlyDictionary<string, ModelCapability> VideoOptions(string modelId) =>
        ByteDanceModelCatalog.GetByteDanceVideoModelEntry(modelId).ProviderOptions!.Video!;

    [Theory]
    [InlineData("dreamina-seedance-2-6-261215")]
    [InlineData("dreamina-seedance-2-5-260628")]
    [InlineData("dreamina-seedance-2-5-flash-261115")]
    [UpstreamTest(
        Prefix + "lists omniReferenceTaskType and outputFormat as supported on %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Lists_omniReferenceTaskType_and_outputFormat_as_supported(string id)
    {
        Assert.Same(ModelCapability.Supported, VideoOptions(id)["omniReferenceTaskType"]);
        Assert.Same(ModelCapability.Supported, VideoOptions(id)["outputFormat"]);
    }

    [Theory]
    [InlineData("dreamina-seedance-2-0-260128")]
    [InlineData("dreamina-seedance-2-0-mini-260615")]
    [InlineData("seedance-1-0-pro-250528")]
    [UpstreamTest(
        Prefix + "lists omniReferenceTaskType and outputFormat as unsupported on %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Lists_omniReferenceTaskType_and_outputFormat_as_unsupported(string id)
    {
        Assert.Same(ModelCapability.Unsupported, VideoOptions(id)["omniReferenceTaskType"]);
        Assert.Same(ModelCapability.Unsupported, VideoOptions(id)["outputFormat"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "keeps omniReferenceTaskType and outputFormat unknown for unlisted IDs",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Keeps_omniReferenceTaskType_and_outputFormat_unknown_for_unlisted_IDs()
    {
        Assert.Same(
            ModelCapability.Unknown,
            VideoOptions("custom-seedance")["omniReferenceTaskType"]
        );
        Assert.Same(ModelCapability.Unknown, VideoOptions("custom-seedance")["outputFormat"]);
    }
}
