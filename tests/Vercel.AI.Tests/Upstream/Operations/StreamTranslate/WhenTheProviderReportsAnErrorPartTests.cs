// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Operations;
using static Vercel.AI.Tests.TranslateTests;
using StreamTranslateOperation = Vercel.AI.Operations.StreamTranslate;

namespace Vercel.AI.Tests.Upstream.Operations.StreamTranslate;

/// <summary>Port of <c>stream-translate.test.ts</c> &gt; <c>streamSpeechTranslation</c> &gt; <c>when the provider reports an error part</c>.</summary>
public sealed class WhenTheProviderReportsAnErrorPartTests
{
    private const string Prefix =
        "packages/ai/src/translate/stream-translate.test.ts::streamSpeechTranslation > when the provider reports an error part::";

    private static readonly Exception ProviderError = new InvalidOperationException(
        "provider quota exceeded"
    );

    [Fact]
    [UpstreamTest(
        Prefix
            + "should attach the provider error as the cause when the stream ends without a translation",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Attaches_the_provider_error_as_the_cause_when_the_stream_ends_without_a_translation()
    {
        var result = StreamTranslateOperation.Start(
            Request(
                new TranslateFake
                {
                    Parts = new[]
                    {
                        new ModelStreamPart { Type = "stream-start" },
                        new ModelStreamPart { Type = "error", Error = ProviderError },
                    },
                }
            )
        );
        var error = await Assert.ThrowsAsync<NoTranslationGeneratedException>(() =>
            result.TranslationText
        );
        Assert.Equal("No translation generated.", error.Message);
        Assert.Same(ProviderError, error.InnerException);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should attach the provider error as the cause when the stream finishes without output",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Attaches_the_provider_error_as_the_cause_when_the_stream_finishes_without_output()
    {
        var result = StreamTranslateOperation.Start(
            Request(
                new TranslateFake
                {
                    Parts = new[]
                    {
                        new ModelStreamPart { Type = "stream-start" },
                        new ModelStreamPart { Type = "error", Error = ProviderError },
                        new ModelStreamPart
                        {
                            Type = "finish",
                            SourceText = "",
                            OutputText = "",
                        },
                    },
                }
            )
        );
        var error = await Assert.ThrowsAsync<NoTranslationGeneratedException>(() =>
            result.TranslationText
        );
        Assert.Same(ProviderError, error.InnerException);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should resolve the translation when the stream recovers after the error part",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Resolves_the_translation_when_the_stream_recovers_after_the_error_part()
    {
        var result = StreamTranslateOperation.Start(
            Request(
                new TranslateFake
                {
                    Parts = new[]
                    {
                        new ModelStreamPart { Type = "stream-start" },
                        new ModelStreamPart { Type = "error", Error = ProviderError },
                        new ModelStreamPart
                        {
                            Type = "finish",
                            SourceText = "Hello",
                            OutputText = "Hola",
                        },
                    },
                }
            )
        );
        Assert.Equal("Hola", await result.TranslationText);
    }
}
