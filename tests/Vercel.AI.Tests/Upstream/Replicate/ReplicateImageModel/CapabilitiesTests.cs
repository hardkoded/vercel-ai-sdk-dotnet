// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenAICompatible;
using Vercel.AI.Replicate;
using Model = Vercel.AI.Replicate.ReplicateImageModel;

namespace Vercel.AI.Tests.Upstream.Replicate.ReplicateImageModel;

/// <summary>Port of <c>replicate-image-model.test.ts</c> &gt; <c>capabilities</c>.</summary>
public sealed class CapabilitiesTests
{
    private const string Id =
        "packages/replicate/src/replicate-image-model.test.ts::capabilities::";

    [Theory]
    [InlineData("black-forest-labs/flux-fill-pro", true, true)]
    [InlineData("black-forest-labs/flux-2-pro", true, false)]
    [InlineData("custom/image-model", null, null)]
    [InlineData("black-forest-labs/flux-2-custom", null, null)]
    [InlineData("black-forest-labs/flux-2-dev", true, false)]
    [UpstreamTest(
        Id + "advertises file=$supportsFileInputs and mask=$supportsMaskInputs for $modelId",
        Coverage = UpstreamCoverage.Covered,
        Commit = "525efc552b"
    )]
    public void Advertises_file_and_mask_support_per_model(
        string modelId,
        bool? supportsFileInputs,
        bool? supportsMaskInputs
    )
    {
        var provider = Vercel.AI.Replicate.ReplicateProvider.Create(
            new OpenAICompatibleOptions { BaseUrl = "https://api.example.com", ApiKey = "test-key" }
        );
        var model = (Model)provider.ImageModel(modelId);

        Assert.Equal(supportsFileInputs, model.SupportsFileInputs);
        Assert.Equal(supportsMaskInputs, model.SupportsMaskInputs);
    }
}
