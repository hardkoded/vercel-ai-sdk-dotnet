// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using static Vercel.AI.Tests.Upstream.Azure.AzureTranscriptionTestSupport;

namespace Vercel.AI.Tests.Upstream.Azure.AzureTranscriptionModel;

/// <summary>Port of <c>azure-transcription-model.test.ts</c> &gt; <c>MAI-Transcribe-2.5</c>.</summary>
public sealed class MaiTranscribe25Tests
{
    private const string Prefix =
        "packages/azure/src/azure-transcription-model.test.ts::MAI-Transcribe-2.5::";

    [Fact]
    [UpstreamTest(
        Prefix + "sends the model name and the segment timestamps default",
        Coverage = UpstreamCoverage.Covered,
        Commit = "16e035b4fb1f292712e9618887c9d551dd15578c"
    )]
    public async Task Sends_the_model_name_and_the_segment_timestamps_default()
    {
        var harness = Setup();

        await harness
            .Transcription("mai-transcribe-2.5")
            .DoGenerateAsync(Call(), CancellationToken.None);

        AssertJson(
            "{\"enhancedMode\":{\"enabled\":true,\"model\":\"MAI-Transcribe-2.5\",\"modelOptions\":{\"timestamps\":\"segment\"}}}",
            harness.Definition
        );
    }
}
