// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;
using Envelope = Vercel.AI.ProviderUtils.SpeechStreamEnvelope;

namespace Vercel.AI.Tests.Upstream.ProviderUtils.SpeechStreamEnvelope;

/// <summary>Port of <c>speech-stream-envelope.test.ts</c> &gt; <c>parseSpeechStreamClientFrame</c>.</summary>
public sealed class ParseSpeechStreamClientFrameTests
{
    private const string Prefix =
        "packages/provider-utils/src/speech-stream-envelope.test.ts::parseSpeechStreamClientFrame::";

    [Fact]
    [UpstreamTest(
        Prefix + "should parse a minimal start frame",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_parse_a_minimal_start_frame()
    {
        var result = Envelope.ParseSpeechStreamClientFrame("""{"type":"speech-stream.start"}""");

        Assert.Equal("start", result.Type);
        Assert.Equal("speech-stream.start", result.Frame!.Type);
        Assert.Null(result.Frame.Voice);
        Assert.Null(result.Frame.OutputFormat);
        Assert.Null(result.Frame.Instructions);
        Assert.Null(result.Frame.Speed);
        Assert.Null(result.Frame.Language);
        Assert.Null(result.Frame.ProviderOptions);
        Assert.Null(result.Frame.IncludeRawChunks);
        Assert.Null(result.Message);
    }

    [Fact]
    [UpstreamTest(Prefix + "should parse a full start frame", Coverage = UpstreamCoverage.Covered)]
    public void Should_parse_a_full_start_frame()
    {
        var result = Envelope.ParseSpeechStreamClientFrame(
            """{"type":"speech-stream.start","voice":"v1","outputFormat":{"type":"audio/pcm","rate":24000},"instructions":"calm","speed":1.1,"language":"en","providerOptions":{"elevenlabs":{"seed":1}},"includeRawChunks":true}"""
        );

        Assert.Equal("start", result.Type);
        Assert.Equal("v1", result.Frame!.Voice);
        Assert.Equal("audio/pcm", result.Frame.OutputFormat!.Type);
        Assert.Equal(24000, result.Frame.OutputFormat.Rate);
        Assert.Equal("calm", result.Frame.Instructions);
        Assert.Equal(1.1, result.Frame.Speed);
        Assert.Equal("en", result.Frame.Language);
        Assert.Equal(
            """{"elevenlabs":{"seed":1}}""",
            result.Frame.ProviderOptionsElement!.Value.GetRawText()
        );
        Assert.True(result.Frame.IncludeRawChunks);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should drop unknown start frame keys",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_drop_unknown_start_frame_keys()
    {
        var result = Envelope.ParseSpeechStreamClientFrame(
            """{"type":"speech-stream.start","voice":"v1","outputFormat":{"type":"audio/pcm","rate":16000,"extra":true},"headers":{"authorization":"x"}}"""
        );

        Assert.Equal("start", result.Type);
        Assert.Equal("v1", result.Frame!.Voice);
        Assert.Equal("audio/pcm", result.Frame.OutputFormat!.Type);
        Assert.Equal(16000, result.Frame.OutputFormat.Rate);
        Assert.Null(result.Frame.Instructions);
        Assert.Null(result.Frame.Speed);
        Assert.Null(result.Frame.Language);
        Assert.Null(result.Frame.ProviderOptions);
        Assert.Null(result.Frame.IncludeRawChunks);
    }

    [Theory]
    [InlineData(
        """{"type":"speech-stream.start","voice":1}""",
        "voice must be a string when present"
    )]
    [InlineData(
        """{"type":"speech-stream.start","speed":"1"}""",
        "speed must be a number when present"
    )]
    [InlineData(
        """{"type":"speech-stream.start","includeRawChunks":"yes"}""",
        "includeRawChunks must be a boolean when present"
    )]
    [InlineData(
        """{"type":"speech-stream.start","providerOptions":[]}""",
        "providerOptions must be an object of provider objects when present"
    )]
    [InlineData(
        """{"type":"speech-stream.start","providerOptions":{"openai":null}}""",
        "providerOptions must be an object of provider objects when present"
    )]
    [InlineData(
        """{"type":"speech-stream.start","providerOptions":{"openai":"x"}}""",
        "providerOptions must be an object of provider objects when present"
    )]
    [InlineData(
        """{"type":"speech-stream.start","outputFormat":{"type":""}}""",
        "outputFormat must be an audio format object ({ type, rate? }) when present"
    )]
    [InlineData(
        """{"type":"speech-stream.start","outputFormat":{"type":"audio/pcm","rate":-1}}""",
        "outputFormat must be an audio format object ({ type, rate? }) when present"
    )]
    [InlineData(
        """{"type":"speech-stream.start","outputFormat":"pcm_24000"}""",
        "outputFormat must be an audio format object ({ type, rate? }) when present"
    )]
    [UpstreamTest(
        Prefix + "should reject invalid start frame %j",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_reject_invalid_start_frame(string text, string message)
    {
        var result = Envelope.ParseSpeechStreamClientFrame(text);

        Assert.Equal("invalid", result.Type);
        Assert.Equal(message, result.Message);
        Assert.Null(result.Frame);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should parse text-delta and text-done frames",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_parse_text_delta_and_text_done_frames()
    {
        var delta = Envelope.ParseSpeechStreamClientFrame(
            """{"type":"speech-stream.text-delta","delta":"Hi 👋"}"""
        );
        var done = Envelope.ParseSpeechStreamClientFrame("""{"type":"speech-stream.text-done"}""");

        Assert.Equal("text-delta", delta.Type);
        Assert.Equal("Hi 👋", delta.Delta);
        Assert.Null(delta.Voice);
        Assert.Null(delta.ProviderOptions);
        Assert.Equal("text-done", done.Type);
        Assert.Null(done.Delta);
        Assert.Null(done.Frame);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should parse a text-delta frame with a voice and provider options",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_parse_a_text_delta_frame_with_a_voice_and_provider_options()
    {
        var result = Envelope.ParseSpeechStreamClientFrame(
            """{"type":"speech-stream.text-delta","delta":"Hi ","voice":"v2","providerOptions":{"elevenlabs":{"newTurn":true}}}"""
        );

        Assert.Equal("text-delta", result.Type);
        Assert.Equal("Hi ", result.Delta);
        Assert.Equal("v2", result.Voice);
        Assert.Equal(
            """{"elevenlabs":{"newTurn":true}}""",
            result.ProviderOptionsElement!.Value.GetRawText()
        );
    }

    [Theory]
    [InlineData(
        """{"type":"speech-stream.text-delta","delta":"Hi","voice":2}""",
        "text-delta voice must be a string when present"
    )]
    [InlineData(
        """{"type":"speech-stream.text-delta","delta":"Hi","providerOptions":"x"}""",
        "text-delta providerOptions must be an object of provider objects when present"
    )]
    [InlineData(
        """{"type":"speech-stream.text-delta","delta":"Hi","providerOptions":{"elevenlabs":[]}}""",
        "text-delta providerOptions must be an object of provider objects when present"
    )]
    [UpstreamTest(
        Prefix + "should reject invalid text-delta frame %j",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_reject_invalid_text_delta_frame(string text, string message)
    {
        var result = Envelope.ParseSpeechStreamClientFrame(text);

        Assert.Equal("invalid", result.Type);
        Assert.Equal(message, result.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should reject a text-delta frame without a string delta",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_reject_a_text_delta_frame_without_a_string_delta()
    {
        var result = Envelope.ParseSpeechStreamClientFrame(
            """{"type":"speech-stream.text-delta","delta":3}"""
        );

        Assert.Equal("invalid", result.Type);
        Assert.Equal("text-delta frame must have a string delta", result.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should classify malformed, non-object, and unknown frames",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_classify_malformed_non_object_and_unknown_frames()
    {
        var malformed = Envelope.ParseSpeechStreamClientFrame("{");
        var nonObject = Envelope.ParseSpeechStreamClientFrame("[]");
        var badType = Envelope.ParseSpeechStreamClientFrame("""{"type":1}""");
        var unknown = Envelope.ParseSpeechStreamClientFrame("""{"type":"speech-stream.x"}""");

        Assert.Equal("invalid", malformed.Type);
        Assert.Equal("malformed JSON", malformed.Message);
        Assert.Equal("invalid", nonObject.Type);
        Assert.Equal("frame must be a JSON object", nonObject.Message);
        Assert.Equal("invalid", badType.Type);
        Assert.Equal("frame type must be a string", badType.Message);
        Assert.Equal("unknown", unknown.Type);
        Assert.Null(unknown.Frame);
        Assert.Null(unknown.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should reject prototype-pollution payloads",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_reject_prototype_pollution_payloads()
    {
        var result = Envelope.ParseSpeechStreamClientFrame(
            """{"type":"speech-stream.start","__proto__":{"polluted":true}}"""
        );

        Assert.Equal("invalid", result.Type);
        Assert.Equal("malformed JSON", result.Message);
    }
}
