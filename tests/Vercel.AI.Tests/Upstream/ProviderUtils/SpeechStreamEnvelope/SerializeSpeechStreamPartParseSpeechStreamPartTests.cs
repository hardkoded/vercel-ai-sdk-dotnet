// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Operations;
using Vercel.AI.ProviderUtils;
using Envelope = Vercel.AI.ProviderUtils.SpeechStreamEnvelope;

namespace Vercel.AI.Tests.Upstream.ProviderUtils.SpeechStreamEnvelope;

/// <summary>
/// Port of <c>speech-stream-envelope.test.ts</c> &gt; <c>serializeSpeechStreamPart / parseSpeechStreamPart</c>. The
/// non-serializable payload test stands in an error whose message cannot be read for upstream's bigint payload: a
/// <c>raw</c> payload is a <see cref="JsonElement"/>, which is always serializable.
/// </summary>
public sealed class SerializeSpeechStreamPartParseSpeechStreamPartTests
{
    private const string Prefix =
        "packages/provider-utils/src/speech-stream-envelope.test.ts::serializeSpeechStreamPart / parseSpeechStreamPart::";

    [Fact]
    [UpstreamTest(
        Prefix + "should round-trip binary audio as base64",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_round_trip_binary_audio_as_base64()
    {
        var text = Envelope.SerializeSpeechStreamPart(
            new SpeechModelStreamPart
            {
                Type = "audio",
                Audio = new byte[] { 1, 2, 3 },
                AudioFormat = new SpeechAudioFormat("audio/pcm", 24000),
            }
        );

        Assert.Equal(
            """{"type":"audio","audio":"AQID","audioFormat":{"type":"audio/pcm","rate":24000}}""",
            text
        );

        var part = Envelope.ParseSpeechStreamPart(text ?? string.Empty)!;
        Assert.Equal("audio", part.Type);
        Assert.Equal("AQID", part.AudioBase64);
        Assert.Equal("audio/pcm", part.AudioFormat!.Type);
        Assert.Equal(24000, part.AudioFormat.Rate);
    }

    [Fact]
    [UpstreamTest(Prefix + "should round-trip finish usage", Coverage = UpstreamCoverage.Covered)]
    public void Should_round_trip_finish_usage()
    {
        var part = new SpeechModelStreamPart
        {
            Type = "finish",
            Usage = new SpeechStreamUsage { InputCharacters = 12 },
            ProviderMetadata = JsonDocument
                .Parse("""{"gateway":{"cost":"0.0005"}}""")
                .RootElement.Clone(),
        };

        var parsed = Envelope.ParseSpeechStreamPart(
            Envelope.SerializeSpeechStreamPart(part) ?? string.Empty
        )!;

        Assert.Equal("finish", parsed.Type);
        Assert.Equal(12, parsed.Usage!.InputCharacters);
        Assert.Null(parsed.Usage.InputTokens);
        Assert.Null(parsed.Usage.OutputTokens);
        Assert.Equal(
            """{"gateway":{"cost":"0.0005"}}""",
            parsed.ProviderMetadata!.Value.GetRawText()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should serialize Error payloads with their message",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_serialize_Error_payloads_with_their_message()
    {
        Assert.Equal(
            """{"type":"error","error":{"name":"Error","message":"boom"}}""",
            Envelope.SerializeSpeechStreamPart(
                new SpeechModelStreamPart { Type = "error", Error = new Exception("boom") }
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should revive response-metadata timestamps",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_revive_response_metadata_timestamps()
    {
        var part = Envelope.ParseSpeechStreamPart(
            """{"type":"response-metadata","timestamp":"2024-01-01T00:00:00.000Z","modelId":"m"}"""
        )!;

        Assert.Equal("response-metadata", part.Type);
        Assert.Equal(new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc), part.Timestamp);
        Assert.Equal("m", part.ModelId);
    }

    [Theory]
    [InlineData("""{"type":"audio","audio":"AQ=="}""")]
    [InlineData("""{"type":"audio","audio":1,"audioFormat":{"type":"audio/mpeg"}}""")]
    [InlineData("""{"type":"finish","usage":{"inputCharacters":"1"}}""")]
    [InlineData("""{"type":"stream-start","warnings":[{}]}""")]
    [InlineData("""{"type":"stream-start","warnings":[{"type":"unsupported"}]}""")]
    [InlineData("""{"type":"stream-start","warnings":[{"type":"other","message":1}]}""")]
    [InlineData("""{"type":"stream-start","warnings":[{"type":"deprecated","setting":"x"}]}""")]
    [InlineData("""{"type":"response-metadata","timestamp":"not a date"}""")]
    [InlineData("""{"type":"unknown-part"}""")]
    [UpstreamTest(Prefix + "should drop invalid part %j", Coverage = UpstreamCoverage.Covered)]
    public void Should_drop_invalid_part(string text)
    {
        Assert.Null(Envelope.ParseSpeechStreamPart(text));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should keep known warnings and drop unknown warning types",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_keep_known_warnings_and_drop_unknown_warning_types()
    {
        var part = Envelope.ParseSpeechStreamPart(
            """{"type":"stream-start","warnings":[{"type":"unsupported","feature":"speed","details":"ignored"},{"type":"compatibility","feature":"format"},{"type":"deprecated","setting":"old","message":"use new"},{"type":"other","message":"note"},{"type":"future-warning","anything":true}]}"""
        )!;

        Assert.Equal("stream-start", part.Type);
        Assert.Equal(4, part.Warnings!.Count);

        Assert.Equal("unsupported", part.Warnings[0].Type);
        Assert.Equal("speed", part.Warnings[0].Feature);
        Assert.Equal("ignored", part.Warnings[0].Details);
        Assert.Null(part.Warnings[0].Message);
        Assert.Null(part.Warnings[0].Setting);

        Assert.Equal("compatibility", part.Warnings[1].Type);
        Assert.Equal("format", part.Warnings[1].Feature);
        Assert.Null(part.Warnings[1].Details);

        Assert.Equal("deprecated", part.Warnings[2].Type);
        Assert.Equal("old", part.Warnings[2].Setting);
        Assert.Equal("use new", part.Warnings[2].Message);

        Assert.Equal("other", part.Warnings[3].Type);
        Assert.Equal("note", part.Warnings[3].Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should drop non-serializable payloads",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_drop_non_serializable_payloads()
    {
        Assert.Null(
            Envelope.SerializeSpeechStreamPart(
                new SpeechModelStreamPart { Type = "error", Error = new ThrowingMessageException() }
            )
        );
    }

    private sealed class ThrowingMessageException : Exception
    {
        public override string Message => throw new InvalidOperationException("not serializable");
    }
}
