// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.RevAI;
using static Vercel.AI.Tests.Upstream.RevAI.RevAITranscriptionModel.RevAITranscriptionModelSupport;

namespace Vercel.AI.Tests.Upstream.RevAI.RevAITranscriptionModel;

/// <summary>Port of <c>revai-transcription-model.test.ts</c> &gt; <c>doGenerate</c> &gt; <c>response metadata</c>.</summary>
public sealed class DoGenerateResponseMetadataTests
{
    private const string Prefix =
        "packages/revai/src/revai-transcription-model.test.ts::doGenerate > response metadata::";

    [Fact]
    [UpstreamTest(
        Prefix + "should use real date when no custom date provider is specified",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_real_date_when_no_custom_date_provider_is_specified()
    {
        var handler = RevaiHandler();
        var provider = RevAIProvider.Create(
            new RevAIOptions
            {
                ApiKey = "test-api-key",
                Clock = () => DateTimeOffset.UnixEpoch,
                PollDelay = _ => Task.CompletedTask,
            },
            handler
        );
        var result = await (
            (RevAIProvider.RevAITranscriptionModel)provider.TranscriptionModel("machine")
        ).TranscribeAsync(Audio(), null, CancellationToken.None);
        Assert.Equal(DateTimeOffset.UnixEpoch, result.Response.Timestamp);
        Assert.Equal("machine", result.Response.ModelId);
    }
}
