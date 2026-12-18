// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using GoogleLiveModel = global::Vercel.AI.Google.GoogleRealtimeModel;
using InteractionsModel = global::Vercel.AI.Google.GoogleInteractionsRealtimeModel;

namespace Vercel.AI.Tests.Upstream.Google.GoogleProviderTypes;

/// <summary>
/// Port of <c>google-provider.test-d.ts</c>. The type tests become compile-time checks where C# can express them
/// and runtime checks of the model type otherwise.
/// </summary>
public sealed class GoogleProviderTypesTests
{
    private const string Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20";
    private const string Prefix = "packages/google/src/google-provider.test-d.ts::";

    private readonly GoogleProvider _google = GoogleTestSupport.Client(
        new RecordingHandler(),
        new GoogleOptions { ApiKey = "test-key" }
    );

    [Fact]
    [UpstreamTest(
        Prefix + "types realtime models by API",
        Coverage = UpstreamCoverage.Partial,
        Note = "RealtimeModel(modelId, options) returns IRealtimeModel for both APIs, so the result type per API is asserted at runtime; the typed InteractionsRealtimeModel overload is checked at compile time. The three @ts-expect-error cases (conversation without Interactions, unknown conversation, unknown api) become InvalidArgumentException checks, because a C# enum cannot reject them at compile time.",
        Commit = Commit
    )]
    public void Types_realtime_models_by_API()
    {
        Assert.IsType<GoogleLiveModel>(_google.RealtimeModel("model"));
        Assert.IsType<GoogleLiveModel>(
            _google.RealtimeModel(
                "model",
                new GoogleRealtimeOptions { Api = GoogleRealtimeApi.Live }
            )
        );
        Assert.IsType<InteractionsModel>(
            _google.RealtimeModel(
                "model",
                new GoogleRealtimeOptions { Api = GoogleRealtimeApi.Interactions }
            )
        );
        Assert.IsType<InteractionsModel>(
            _google.RealtimeModel(
                "model",
                new GoogleRealtimeOptions
                {
                    Api = GoogleRealtimeApi.Interactions,
                    Conversation = GoogleInteractionsRealtimeConversation.Continuous,
                }
            )
        );

        // Compile-time: the typed factory returns the Interactions model, which is an IRealtimeModel.
        InteractionsModel typed = _google.InteractionsRealtimeModel("model");
        IRealtimeModel realtime = typed;
        Assert.NotNull(realtime);

        // @ts-expect-error conversation requires the Interactions API
        Assert.Throws<InvalidArgumentException>(() =>
            _google.RealtimeModel(
                "model",
                new GoogleRealtimeOptions
                {
                    Conversation = GoogleInteractionsRealtimeConversation.Continuous,
                }
            )
        );
        // @ts-expect-error unknown conversation
        Assert.Throws<InvalidArgumentException>(() =>
            _google.RealtimeModel(
                "model",
                new GoogleRealtimeOptions
                {
                    Api = GoogleRealtimeApi.Interactions,
                    Conversation = (GoogleInteractionsRealtimeConversation)99,
                }
            )
        );
        // @ts-expect-error unknown api
        Assert.Throws<InvalidArgumentException>(() =>
            _google.RealtimeModel(
                "model",
                new GoogleRealtimeOptions { Api = (GoogleRealtimeApi)99 }
            )
        );
    }
}
