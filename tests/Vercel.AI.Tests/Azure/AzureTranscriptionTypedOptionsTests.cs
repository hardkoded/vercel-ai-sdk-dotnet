// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Azure;
using Vercel.AI.Operations;

namespace Vercel.AI.Tests.Azure;

// .NET-only: upstream has the TypeScript types but no test of them. Issue #2276 asks for these.
public sealed class AzureTranscriptionTypedOptionsTests
{
    [Fact]
    public void Typed_options_serialize_to_the_azure_provider_options_json()
    {
        var options = new AzureTranscriptionModelOptions
        {
            Timestamps = AzureTranscriptionTimestamps.Word,
            Diarization = new AzureTranscriptionDiarization { Enabled = true },
            PhraseList = new AzureTranscriptionPhraseList { Phrases = ["Hardkoded"] },
        };

        var expected = JsonNode.Parse(
            """{"azure":{"timestamps":"word","diarization":{"enabled":true},"phraseList":{"phrases":["Hardkoded"]}}}"""
        );
        Assert.True(
            JsonNode.DeepEquals(
                expected,
                JsonSerializer.SerializeToNode(options.ToProviderOptions())
            )
        );
    }

    [Fact]
    public void Typed_options_cover_every_key_and_a_custom_provider_name()
    {
        var options = new AzureTranscriptionModelOptions
        {
            Api = AzureTranscriptionApi.Speech,
            Language = "en",
            Timestamps = AzureTranscriptionTimestamps.None,
            TranscribeStyle = AzureTranscriptionStyle.Clean,
            Locales = ["en"],
        };

        var expected = JsonNode.Parse(
            """{"gateway":{"api":"speech","language":"en","timestamps":"none","transcribeStyle":"clean","locales":["en"]}}"""
        );
        Assert.True(
            JsonNode.DeepEquals(
                expected,
                JsonSerializer.SerializeToNode(options.ToProviderOptions("gateway"))
            )
        );
    }

    [Fact]
    public void Locales_must_hold_exactly_one_code()
    {
        var options = new AzureTranscriptionModelOptions { Locales = ["en", "es"] };

        Assert.Throws<InvalidArgumentException>(() => options.ToProviderOptions());
    }

    [Fact]
    public void Typed_metadata_exposes_speakers_locales_and_word_timing()
    {
        using var document = JsonDocument.Parse(
            """
            {"azure":{"phrases":[{"text":"Hello world.","offsetMilliseconds":40,"durationMilliseconds":1500,
              "locale":"en-US","speaker":1,"confidence":0.9,
              "words":[{"text":"Hello","offsetMilliseconds":40,"durationMilliseconds":500}]},
              {"text":"Bye.","words":null}]}}
            """
        );

        var metadata = AzureTranscriptionProviderMetadata.FromProviderMetadata(
            document.RootElement
        );

        Assert.NotNull(metadata);
        var phrases = metadata!.Azure.Phrases;
        Assert.Equal(2, phrases.Count);
        Assert.Equal("en-US", phrases[0].Locale);
        Assert.Equal(1, phrases[0].Speaker);
        var word = Assert.Single(phrases[0].Words!);
        Assert.Equal("Hello", word.Text);
        Assert.Equal(500, word.DurationMilliseconds);
        Assert.Null(phrases[1].Speaker);
        Assert.Null(phrases[1].Words);
    }

    [Fact]
    public void Typed_metadata_is_null_without_azure_phrases()
    {
        using var document = JsonDocument.Parse("""{"openai":{}}""");

        Assert.Null(AzureTranscriptionProviderMetadata.FromProviderMetadata(document.RootElement));
        Assert.Null(AzureTranscriptionProviderMetadata.FromProviderMetadata(null));
    }
}
