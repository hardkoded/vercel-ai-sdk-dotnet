// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Cohere;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.MoreProviders;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.Cohere.CohereTestSupport;
using static Vercel.AI.Tests.Upstream.Cohere.CohereTranscriptionModel.CohereTranscriptionTestSupport;

namespace Vercel.AI.Tests.Upstream.Cohere.CohereTranscriptionModel;

/// <summary>Port of <c>cohere-transcription-model.test.ts</c> &gt; <c>workflow serialization</c>.</summary>
public sealed class WorkflowSerializationTests
{
    private const string Suite =
        "packages/cohere/src/transcription/cohere-transcription-model.test.ts::workflow serialization::";

    [Fact]
    [UpstreamTest(
        Suite + "should keep the model ID across a serialization round trip",
        Coverage = UpstreamCoverage.Covered,
        Commit = "6ea5863234503c0258bcb99eda4619ed3ee27a80"
    )]
    public async Task Should_keep_the_model_ID_across_a_serialization_round_trip()
    {
        var handler = FixtureHandler("cohere-transcription-verbose");
        var original = (Vercel.AI.Cohere.CohereTranscriptionModel)
            CohereProviderFor(handler).TranscriptionModel("cohere-transcribe-2.0-nano");

        var serialized = original.Serialize();
        Assert.Equal("cohere-transcribe-2.0-nano", serialized.ModelId);

        var restored = Vercel.AI.Cohere.CohereTranscriptionModel.Deserialize(
            serialized,
            "test-api-key",
            handler
        );
        await restored.DoGenerateAsync(Call(), CancellationToken.None);

        Assert.Equal("cohere-transcribe-2.0-nano", restored.ModelId);
        Assert.Equal("cohere-transcribe-2.0-nano", Fields(handler.Calls[0])["model"]);
    }
}
