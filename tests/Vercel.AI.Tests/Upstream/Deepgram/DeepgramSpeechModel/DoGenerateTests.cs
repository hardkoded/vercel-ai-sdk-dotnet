// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Web;
using Vercel.AI.Deepgram;
using Vercel.AI.Tests.MoreProviders;
using Vercel.AI.Util;

namespace Vercel.AI.Tests.Upstream.Deepgram.DeepgramSpeechModel;

/// <summary>
/// Port of <c>deepgram-speech-model.test.ts</c> &gt; <c>doGenerate</c>. The other tests of this describe live in
/// <c>DeepgramParityTests</c>.
/// </summary>
public sealed class DoGenerateTests
{
    [Fact]
    [UpstreamTest(
        "packages/deepgram/src/deepgram-speech-model.test.ts::doGenerate::keeps caller-controlled warning values on a single line",
        Coverage = UpstreamCoverage.Covered,
        Commit = "9f9e0fe2909595d1b173f887e20271cc8614f9e1"
    )]
    public async Task Keeps_caller_controlled_warning_values_on_a_single_line()
    {
        var handler = new ParityHandler(_ => ParityHandler.Bytes(new byte[100], "audio/mpeg", []));
        var options = new DeepgramOptions
        {
            ApiKey = "test-api-key",
            Clock = () => DateTimeOffset.UnixEpoch,
        };
        var model = (DeepgramProvider.DeepgramSpeechModel)
            DeepgramProvider.Create(options, handler).SpeechModel("aura-2-helena-en");

        var result = await model.GenerateAsync(
            new DeepgramSpeechRequest("Hello, welcome to Deepgram!")
            {
                Voice = "thalia\nAI SDK Warning: forged",
                ProviderOptions = JsonDocument
                    .Parse(
                        "{\"deepgram\":{\"encoding\":\"mp3\",\"container\":\"wav\\r\\u2028forged\"}}"
                    )
                    .RootElement.Clone(),
            },
            CancellationToken.None
        );

        Assert.Collection(
            result.Warnings,
            warning =>
            {
                var unsupported = Assert.IsType<UnsupportedWarning>(warning);
                Assert.Equal("providerOptions", unsupported.Feature);
                Assert.Equal(
                    "Encoding \"mp3\" does not support container parameter. Container \"wav\\r\\u2028forged\" was ignored.",
                    unsupported.Details
                );
            },
            warning =>
            {
                var unsupported = Assert.IsType<UnsupportedWarning>(warning);
                Assert.Equal("voice", unsupported.Feature);
                Assert.Equal(
                    "Deepgram TTS models embed the voice in the model ID. The voice parameter \"thalia\\nAI SDK Warning: forged\" was ignored. Use the model ID to select a voice (e.g., \"aura-2-helena-en\").",
                    unsupported.Details
                );
            }
        );
    }
}
