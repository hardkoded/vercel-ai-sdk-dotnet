// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Fireworks;
using Vercel.AI.OpenAICompatible;
using Model = Vercel.AI.Fireworks.FireworksImageModel;

namespace Vercel.AI.Tests.Upstream.Fireworks.FireworksImageModelTests;

/// <summary>Port of <c>fireworks-image-model.test.ts</c> &gt; <c>FireworksImageModel</c> &gt; <c>capabilities</c>.</summary>
public sealed class CapabilitiesTests
{
    private const string Id =
        "packages/fireworks/src/fireworks-image-model.test.ts::FireworksImageModel > capabilities::";

    [Theory]
    [InlineData("accounts/fireworks/models/flux-kontext-pro", true, false)]
    [InlineData("accounts/fireworks/models/playground-v2-5-1024px-aesthetic", false, false)]
    [InlineData("accounts/fireworks/models/custom-image-model", null, null)]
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
        var provider = FireworksProvider.Create(
            new OpenAICompatibleOptions { BaseUrl = "https://api.example.com", ApiKey = "test-key" }
        );
        var model = (Model)provider.ImageModel(modelId);

        Assert.Equal(supportsFileInputs, model.SupportsFileInputs);
        Assert.Equal(supportsMaskInputs, model.SupportsMaskInputs);
    }
}
