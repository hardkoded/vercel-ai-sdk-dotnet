// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Operations;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.ConvertToOpenAIResponsesInput.ConvertUserAndReasoningSupport;

namespace Vercel.AI.Tests.OpenAIResponsesAudio;

/// <summary>Port of <c>openai-responses-audio.test.ts</c> &gt; <c>OpenAI Responses audio understanding &gt; convertToOpenAIResponsesInput</c>.</summary>
public sealed class ConvertToOpenAIResponsesInputAudioTests
{
    private const string Id =
        "packages/openai/src/responses/openai-responses-audio.test.ts::OpenAI Responses audio understanding > convertToOpenAIResponsesInput::";

    private static Vercel.AI.OpenAI.OpenAIResponsesLanguageModel.ResponsesInput Convert(
        params ModelMessage[] prompt
    ) => ConvertPrompt(prompt, supportsAudioUnderstanding: true);

    [Fact]
    [UpstreamTest(
        Id + "converts uploaded audio provider references to input_audio with file_id",
        Coverage = UpstreamCoverage.Covered,
        Commit = "ae3beec5c511d4a5be799058f9eb0bad28d02e86"
    )]
    public void Converts_uploaded_audio_provider_references_to_input_audio_with_file_id()
    {
        var result = Convert(
            User(
                FileContentPart.FromProviderReference(
                    "audio/mpeg",
                    new Dictionary<string, string> { ["openai"] = "file-audio123" }
                ),
                new TextContentPart("What interrupted the speaker?")
            )
        );

        AssertInput(
            """[{"role":"user","content":[{"type":"input_audio","file_id":"file-audio123"},{"type":"input_text","text":"What interrupted the speaker?"}]}]""",
            result
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Id + "converts legacy file-id strings to input_audio with file_id",
        Coverage = UpstreamCoverage.Covered,
        Commit = "ae3beec5c511d4a5be799058f9eb0bad28d02e86"
    )]
    public void Converts_legacy_file_id_strings_to_input_audio_with_file_id()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                User(FileContentPart.FromBase64("audio/wav", "file-legacyaudio")),
            },
            fileIdPrefixes: new[] { "file-" },
            supportsAudioUnderstanding: true
        );

        AssertInput(
            """[{"role":"user","content":[{"type":"input_audio","file_id":"file-legacyaudio"}]}]""",
            result
        );
    }

    [Theory]
    [InlineData("audio/wav", "audio/wav")]
    [InlineData("audio/x-wav", "audio/wav")]
    [InlineData("audio/mpeg", "audio/mpeg")]
    [InlineData("audio/mp3", "audio/mpeg")]
    [InlineData("audio/mp4", "audio/mp4")]
    [InlineData("audio/m4a", "audio/mp4")]
    [InlineData("audio/webm", "audio/webm")]
    [InlineData("audio/ogg", "audio/ogg")]
    [UpstreamTest(
        Id + "converts inline %s audio bytes to input_audio with data URL (%s)",
        Coverage = UpstreamCoverage.Covered,
        Commit = "ae3beec5c511d4a5be799058f9eb0bad28d02e86"
    )]
    public void Converts_inline_audio_bytes_to_input_audio_with_data_URL(
        string inputMediaType,
        string expectedMediaType
    )
    {
        var result = Convert(
            User(new FileContentPart(inputMediaType, null, new byte[] { 1, 2, 3, 4 }, null))
        );

        AssertInput(
            "[{\"role\":\"user\",\"content\":[{\"type\":\"input_audio\",\"audio_url\":\"data:"
                + expectedMediaType
                + ";base64,AQIDBA==\"}]}]",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "auto-detects container media type when mediaType is bare audio",
        Coverage = UpstreamCoverage.Covered,
        Commit = "ae3beec5c511d4a5be799058f9eb0bad28d02e86"
    )]
    public void Auto_detects_container_media_type_when_mediaType_is_bare_audio()
    {
        // RIFF....WAVE header
        var wavBytes = new byte[]
        {
            0x52,
            0x49,
            0x46,
            0x46,
            0x24,
            0x00,
            0x00,
            0x00,
            0x57,
            0x41,
            0x56,
            0x45,
        };
        var result = Convert(User(new FileContentPart("audio", null, wavBytes, null)));

        AssertInput(
            """[{"role":"user","content":[{"type":"input_audio","audio_url":"data:audio/wav;base64,UklGRiQAAABXQVZF"}]}]""",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "converts raw PCM inline and uploaded inputs with format.sample_rate",
        Coverage = UpstreamCoverage.Covered,
        Commit = "ae3beec5c511d4a5be799058f9eb0bad28d02e86"
    )]
    public void Converts_raw_PCM_inline_and_uploaded_inputs_with_format_sample_rate()
    {
        var result = Convert(
            User(
                new FileContentPart("audio/pcm", null, new byte[] { 0, 1, 2, 3 }, null)
                {
                    ProviderOptions = Options(
                        """{"openai":{"audioFormat":{"type":"audio/pcm","sampleRate":16000}}}"""
                    ),
                },
                FileContentPart.FromProviderReference(
                    "audio/pcm",
                    new Dictionary<string, string> { ["openai"] = "file-pcm123" },
                    providerOptions: Options(
                        """{"openai":{"audioFormat":{"type":"audio/pcm","sampleRate":24000}}}"""
                    )
                )
            )
        );

        AssertInput(
            """[{"role":"user","content":[{"type":"input_audio","audio_url":"data:audio/pcm;base64,AAECAw==","format":{"type":"audio/pcm","sample_rate":16000}},{"type":"input_audio","file_id":"file-pcm123","format":{"type":"audio/pcm","sample_rate":24000}}]}]""",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "forwards promptCacheBreakpoint on both inline and uploaded audio inputs",
        Coverage = UpstreamCoverage.Covered,
        Commit = "ae3beec5c511d4a5be799058f9eb0bad28d02e86"
    )]
    public void Forwards_promptCacheBreakpoint_on_both_inline_and_uploaded_audio_inputs()
    {
        var result = Convert(
            User(
                FileContentPart.FromProviderReference(
                    "audio/mpeg",
                    new Dictionary<string, string> { ["openai"] = "file-cache1" },
                    providerOptions: Options(
                        """{"openai":{"promptCacheBreakpoint":{"mode":"explicit","ttl":"30m"}}}"""
                    )
                ),
                new FileContentPart("audio/wav", null, new byte[] { 1, 2 }, null)
                {
                    ProviderOptions = Options(
                        """{"openai":{"promptCacheBreakpoint":{"mode":"explicit"}}}"""
                    ),
                }
            )
        );

        AssertInput(
            """[{"role":"user","content":[{"type":"input_audio","file_id":"file-cache1","prompt_cache_breakpoint":{"mode":"explicit","ttl":"30m"}},{"type":"input_audio","audio_url":"data:audio/wav;base64,AQI=","prompt_cache_breakpoint":{"mode":"explicit"}}]}]""",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "preserves part order in mixed user messages containing text, image, audio, and video",
        Coverage = UpstreamCoverage.Partial,
        Commit = "ae3beec5c511d4a5be799058f9eb0bad28d02e86",
        Note = "The video reference part is not part of this port: the video_read tool is not ported (issue 2717)."
    )]
    public void Preserves_part_order_in_mixed_user_messages_containing_text_image_audio()
    {
        var result = Convert(
            User(
                new TextContentPart("First compare the audio:"),
                FileContentPart.FromProviderReference(
                    "audio/mpeg",
                    new Dictionary<string, string> { ["openai"] = "file-audio1" }
                ),
                new FileContentPart("image/png", "https://example.com/slide.png", null, null),
                new TextContentPart("With the second recording:"),
                new FileContentPart("audio/ogg", null, new byte[] { 9, 8, 7 }, null)
            )
        );

        AssertInput(
            """[{"role":"user","content":[{"type":"input_text","text":"First compare the audio:"},{"type":"input_audio","file_id":"file-audio1"},{"type":"input_image","image_url":"https://example.com/slide.png"},{"type":"input_text","text":"With the second recording:"},{"type":"input_audio","audio_url":"data:audio/ogg;base64,CQgH"}]}]""",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        Id
            + "rejects remote audio URLs, unsupported audio media types, missing PCM sampleRate, and conflicting formats",
        Coverage = UpstreamCoverage.Covered,
        Commit = "ae3beec5c511d4a5be799058f9eb0bad28d02e86"
    )]
    public void Rejects_remote_audio_URLs_unsupported_audio_media_types_missing_PCM_sampleRate_and_conflicting_formats()
    {
        Assert.Throws<UnsupportedFunctionalityException>(() =>
            Convert(
                User(new FileContentPart("audio/mpeg", "https://example.com/clip.mp3", null, null))
            )
        );

        Assert.Throws<UnsupportedFunctionalityException>(() =>
            Convert(User(new FileContentPart("audio/flac", null, new byte[] { 1, 2, 3 }, null)))
        );

        Assert.Throws<UnsupportedFunctionalityException>(() =>
            Convert(User(new FileContentPart("audio/pcm", null, new byte[] { 0, 1 }, null)))
        );

        Assert.Throws<UnsupportedFunctionalityException>(() =>
            Convert(
                User(
                    new FileContentPart("audio/mpeg", null, new byte[] { 1, 2 }, null)
                    {
                        ProviderOptions = Options(
                            """{"openai":{"audioFormat":{"type":"audio/wav"}}}"""
                        ),
                    }
                )
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "rejects out-of-range PCM sampleRate",
        Coverage = UpstreamCoverage.Covered,
        Commit = "ae3beec5c511d4a5be799058f9eb0bad28d02e86"
    )]
    public void Rejects_out_of_range_PCM_sampleRate()
    {
        Assert.ThrowsAny<Exception>(() =>
            Convert(
                User(
                    new FileContentPart("audio/pcm", null, new byte[] { 0, 1 }, null)
                    {
                        ProviderOptions = Options(
                            """{"openai":{"audioFormat":{"type":"audio/pcm","sampleRate":4000}}}"""
                        ),
                    }
                )
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "carries earlier audio parts through across multi-turn conversation replay",
        Coverage = UpstreamCoverage.Covered,
        Commit = "ae3beec5c511d4a5be799058f9eb0bad28d02e86"
    )]
    public void Carries_earlier_audio_parts_through_across_multi_turn_conversation_replay()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                User(
                    new FileContentPart("audio/pcm", null, new byte[] { 0, 1, 2, 3 }, null)
                    {
                        ProviderOptions = Options(
                            """{"openai":{"audioFormat":{"type":"audio/pcm","sampleRate":16000},"promptCacheBreakpoint":{"mode":"explicit"}}}"""
                        ),
                    },
                    new TextContentPart("What interrupted the speaker?")
                ),
                new AssistantModelMessage(
                    new AssistantContentPart[]
                    {
                        new AssistantTextPart(
                            "A doorbell rang around 0:04.",
                            Options("""{"openai":{"itemId":"msg_1"}}""")
                        ),
                    }
                ),
                User(new TextContentPart("What did the speaker say right after the doorbell?")),
            },
            store: false,
            supportsAudioUnderstanding: true
        );

        AssertInput(
            """[{"role":"user","content":[{"type":"input_audio","audio_url":"data:audio/pcm;base64,AAECAw==","format":{"type":"audio/pcm","sample_rate":16000},"prompt_cache_breakpoint":{"mode":"explicit"}},{"type":"input_text","text":"What interrupted the speaker?"}]},{"role":"assistant","content":"A doorbell rang around 0:04."},{"role":"user","content":[{"type":"input_text","text":"What did the speaker say right after the doorbell?"}]}]""",
            result
        );
    }
}
