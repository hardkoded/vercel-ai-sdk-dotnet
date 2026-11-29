// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Luma;
using Vercel.AI.OpenAICompatible;
using LumaProviderType = Vercel.AI.Luma.LumaProvider;
using Model = Vercel.AI.Luma.LumaImageModel;

namespace Vercel.AI.Tests.Upstream.Luma.LumaImageModel;

/// <summary>Port of <c>luma-image-model.test.ts</c> &gt; <c>LumaImageModel</c> &gt; <c>capabilities</c>.</summary>
public sealed class CapabilitiesTests
{
    private const string Id =
        "packages/luma/src/luma-image-model.test.ts::LumaImageModel > capabilities::";

    [Theory]
    [InlineData("photon-1", true, false)]
    [InlineData("custom-image-model", null, null)]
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
        var provider = LumaProviderType.Create(
            new OpenAICompatibleOptions { BaseUrl = "https://api.example.com", ApiKey = "test-key" }
        );
        var model = (Model)provider.ImageModel(modelId);

        Assert.Equal(supportsFileInputs, model.SupportsFileInputs);
        Assert.Equal(supportsMaskInputs, model.SupportsMaskInputs);
    }
}
