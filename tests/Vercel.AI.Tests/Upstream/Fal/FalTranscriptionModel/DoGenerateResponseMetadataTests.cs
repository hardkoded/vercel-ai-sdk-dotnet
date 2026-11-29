// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;
using static Vercel.AI.Tests.Upstream.Fal.FalTranscriptionModel.FalTranscriptionModelSupport;

namespace Vercel.AI.Tests.Upstream.Fal.FalTranscriptionModel;

/// <summary>Port of <c>fal-transcription-model.test.ts</c> &gt; <c>doGenerate</c> &gt; <c>response metadata</c>.</summary>
public sealed class DoGenerateResponseMetadataTests
{
    private const string Prefix =
        "packages/fal/src/fal-transcription-model.test.ts::doGenerate > response metadata::";

    [Fact]
    [UpstreamTest(
        Prefix + "should use real date when no custom date provider is specified",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_real_date_when_no_custom_date_provider_is_specified()
    {
        var date = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var result = await CreateModel(Server(), () => date)
            .DoGenerateAsync(Call(), CancellationToken.None);
        Assert.Equal(date, result.Response.Timestamp);
        Assert.Equal("wizper", result.Response.ModelId);
    }
}
