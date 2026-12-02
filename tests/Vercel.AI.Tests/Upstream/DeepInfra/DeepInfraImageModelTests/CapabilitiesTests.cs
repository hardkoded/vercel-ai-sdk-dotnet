// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.DeepInfra;
using Vercel.AI.OpenAICompatible;
using Model = Vercel.AI.DeepInfra.DeepInfraImageModel;

namespace Vercel.AI.Tests.Upstream.DeepInfra.DeepInfraImageModelTests;

/// <summary>Port of <c>deepinfra-image-model.test.ts</c> &gt; <c>DeepInfraImageModel</c> &gt; <c>capabilities</c>.</summary>
public sealed class CapabilitiesTests
{
    private const string Id =
        "packages/deepinfra/src/deepinfra-image-model.test.ts::DeepInfraImageModel > capabilities::";

    [Theory]
    [InlineData("black-forest-labs/FLUX.1-Kontext-pro", true, true)]
    [InlineData("Qwen/Qwen-Image-Edit", true, true)]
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
        var provider = DeepInfraProvider.Create(
            new OpenAICompatibleOptions { BaseUrl = "https://api.example.com", ApiKey = "test-key" }
        );
        var model = (Model)provider.ImageModel(modelId);

        Assert.Equal(supportsFileInputs, model.SupportsFileInputs);
        Assert.Equal(supportsMaskInputs, model.SupportsMaskInputs);
    }
}
