// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenAICompatible;
using Vercel.AI.QuiverAI;
using Model = Vercel.AI.QuiverAI.QuiverAIImageModel;

namespace Vercel.AI.Tests.Upstream.QuiverAI.QuiverAIImageModel;

/// <summary>Port of <c>quiverai-image-model.test.ts</c> &gt; <c>QuiverAIImageModel</c> &gt; <c>capabilities</c>.</summary>
public sealed class CapabilitiesTests
{
    private const string Id =
        "packages/quiverai/src/quiverai-image-model.test.ts::QuiverAIImageModel > capabilities::";

    [Theory]
    [InlineData("arrow-1", true, false)]
    [InlineData("arrow-1.1", true, false)]
    [InlineData("arrow-1.1-max", true, false)]
    [InlineData("arrow-2", true, false)]
    [InlineData("arrow-2-telos", true, false)]
    [InlineData("arrow-2-custom", null, null)]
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
        var provider = QuiverAIProvider.Create(
            new OpenAICompatibleOptions { BaseUrl = "https://api.example.com", ApiKey = "test-key" }
        );
        var model = (Model)provider.ImageModel(modelId);

        Assert.Equal(supportsFileInputs, model.SupportsFileInputs);
        Assert.Equal(supportsMaskInputs, model.SupportsMaskInputs);
    }
}
