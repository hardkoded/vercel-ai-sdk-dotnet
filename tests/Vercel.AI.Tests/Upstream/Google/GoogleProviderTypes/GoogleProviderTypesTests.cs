// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.Google.GoogleProviderTests.GoogleProviderTestSupport;

namespace Vercel.AI.Tests.Upstream.Google.GoogleProviderTypes;

/// <summary>
/// Port of <c>google-provider.test-d.ts</c>. A type test becomes a compile-time or runtime check: an assignment that
/// does not compile stands for a failed <c>expectTypeOf</c>.
/// </summary>
public sealed class GoogleProviderTypesTests
{
    private const string Prefix = "packages/google/src/google-provider.test-d.ts::";

    [Fact]
    [UpstreamTest(
        Prefix + "types realtime models by API",
        Coverage = UpstreamCoverage.Partial,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20",
        Note = "C# overloads cannot select the return type by the api option, so RealtimeModel(modelId, options) returns IRealtimeModel and the exact result type is checked at runtime; InteractionsRealtimeModel is the compile-time typed entry point. The @ts-expect-error cases (conversation without interactions, unknown conversation, unknown api) are checked as InvalidArgumentException at runtime, since enums with an out-of-range cast are the only way to reach them in C#."
    )]
    public void Types_realtime_models_by_API()
    {
        var (provider, _) = Create();

        Assert.IsType<global::Vercel.AI.Google.GoogleRealtimeModel>(
            provider.RealtimeModel("model")
        );
        Assert.IsType<global::Vercel.AI.Google.GoogleRealtimeModel>(
            provider.RealtimeModel(
                "model",
                new GoogleRealtimeOptions { Api = GoogleRealtimeApi.Live }
            )
        );
        Assert.IsType<global::Vercel.AI.Google.GoogleInteractionsRealtimeModel>(
            provider.RealtimeModel(
                "model",
                new GoogleRealtimeOptions { Api = GoogleRealtimeApi.Interactions }
            )
        );
        Assert.IsType<global::Vercel.AI.Google.GoogleInteractionsRealtimeModel>(
            provider.RealtimeModel(
                "model",
                new GoogleRealtimeOptions
                {
                    Api = GoogleRealtimeApi.Interactions,
                    Conversation = GoogleInteractionsRealtimeConversation.Continuous,
                }
            )
        );

        // Compile-time: the typed entry point returns the Interactions model, which is a realtime model.
        global::Vercel.AI.Google.GoogleInteractionsRealtimeModel typed =
            provider.InteractionsRealtimeModel("model");
        IRealtimeModel _ = typed;

        // @ts-expect-error conversation requires the Interactions API
        Assert.Throws<InvalidArgumentException>(() =>
            provider.RealtimeModel(
                "model",
                new GoogleRealtimeOptions
                {
                    Conversation = GoogleInteractionsRealtimeConversation.Continuous,
                }
            )
        );
        // @ts-expect-error unknown conversation
        Assert.Throws<InvalidArgumentException>(() =>
            provider.RealtimeModel(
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
            provider.RealtimeModel(
                "model",
                new GoogleRealtimeOptions { Api = (GoogleRealtimeApi)99 }
            )
        );
    }
}
