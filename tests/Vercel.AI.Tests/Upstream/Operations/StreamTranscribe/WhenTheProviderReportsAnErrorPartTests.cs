// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Operations;
using Vercel.AI.Tests.Upstream.Operations.Transcribe;
using StreamTranscriptionOperation = Vercel.AI.Operations.StreamTranscription;

namespace Vercel.AI.Tests.Upstream.Operations.StreamTranscribe;

/// <summary>Port of <c>stream-transcribe.test.ts</c> &gt; <c>streamTranscription</c> &gt; <c>when the provider reports an error part</c>.</summary>
public sealed class WhenTheProviderReportsAnErrorPartTests
{
    private const string Prefix =
        "packages/ai/src/transcribe/stream-transcribe.test.ts::streamTranscription > when the provider reports an error part::";

    private static readonly Exception ProviderError = new InvalidOperationException(
        "provider quota exceeded"
    );

    [Fact]
    [UpstreamTest(
        Prefix
            + "should attach the provider error as the cause when the stream ends without a transcript",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Attaches_the_provider_error_as_the_cause_when_the_stream_ends_without_a_transcript()
    {
        var result = Start(
            new ModelStreamPart { Type = "stream-start" },
            new ModelStreamPart { Type = "error", Error = ProviderError }
        );
        var error = await Assert.ThrowsAsync<NoTranscriptGeneratedException>(() => result.Text);
        Assert.Equal("No transcript generated.", error.Message);
        Assert.Same(ProviderError, error.InnerException);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should attach the provider error as the cause when the stream finishes with an empty transcript",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Attaches_the_provider_error_as_the_cause_when_the_stream_finishes_with_an_empty_transcript()
    {
        var result = Start(
            new ModelStreamPart { Type = "stream-start" },
            new ModelStreamPart { Type = "error", Error = ProviderError },
            new ModelStreamPart { Type = "finish", Text = "" }
        );
        var error = await Assert.ThrowsAsync<NoTranscriptGeneratedException>(() => result.Text);
        Assert.Same(ProviderError, error.InnerException);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should resolve the transcript when the stream recovers after the error part",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Resolves_the_transcript_when_the_stream_recovers_after_the_error_part()
    {
        var result = Start(
            new ModelStreamPart { Type = "stream-start" },
            new ModelStreamPart { Type = "error", Error = ProviderError },
            new ModelStreamPart { Type = "finish", Text = "Hello" }
        );
        Assert.Equal("Hello", await result.Text);
    }

    private static StreamTranscriptionResult Start(params ModelStreamPart[] parts) =>
        StreamTranscriptionOperation.Start(
            new StreamTranscriptionRequest
            {
                Model = new TranscribeSupport.TranscriptFake { Parts = parts },
                Audio = new AudioChunkStream(),
                InputAudioFormat = "pcm16",
            }
        );
}
