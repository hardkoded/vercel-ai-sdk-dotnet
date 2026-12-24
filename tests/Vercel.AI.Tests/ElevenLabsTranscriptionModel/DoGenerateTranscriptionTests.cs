// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.ElevenLabs;
using Vercel.AI.Operations;
using Vercel.AI.Tests.MoreProviders;

namespace Vercel.AI.Tests.ElevenLabsTranscriptionModel;

/// <summary>Port of <c>elevenlabs-transcription-model.test.ts</c> &gt; <c>doGenerate</c> &gt; <c>transcription</c>.</summary>
public sealed class DoGenerateTranscriptionTests
{
    private const string Prefix =
        "packages/elevenlabs/src/elevenlabs-transcription-model.test.ts::doGenerate > transcription::";

    [Fact]
    [UpstreamTest(
        Prefix + "should preserve word metadata in provider metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_preserve_word_metadata_in_provider_metadata()
    {
        const string words = """
            [{"text":"hi","type":"word","start":0,"end":0.4,"speaker_id":"speaker_1"},{"text":" ","type":"spacing","start":0.4,"end":0.5},{"text":"(laughter)","type":"audio_event","start":0.5,"end":1.2,"speaker_id":"speaker_1"}]
            """;
        var handler = new ParityHandler(_ =>
            ParityHandler.Json(
                $$"""{"language_code":"eng","language_probability":1,"text":"hi (laughter)","words":{{words}}}"""
            )
        );
        var model = (ITranscriptionCaller)
            ElevenLabsProvider
                .Create(new ElevenLabsOptions { ApiKey = "test-api-key" }, handler)
                .TranscriptionModel("scribe_v1");

        var result = await model.DoGenerateAsync(
            new TranscriptionModelCall(
                new byte[] { 1, 2, 3 },
                "audio/wav",
                OperationJson.ToDictionary(
                    JsonDocument.Parse("""{"elevenlabs":{"diarize":true}}""").RootElement.Clone()
                ),
                new Dictionary<string, string>(),
                CancellationToken.None
            ),
            CancellationToken.None
        );

        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    "{\"elevenlabs\":{\"words\":" + words + ",\"languageProbability\":1}}"
                ),
                JsonNode.Parse(result.ProviderMetadata!.Value.GetRawText())
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should return the language probability, transcription id, and word log probabilities",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a6453902e6d0b793907e8f891ff87bd0a3de7972"
    )]
    public async Task Should_return_the_language_probability_transcription_id_and_word_log_probabilities()
    {
        var result = await Generate("scribe_v1", FixtureHandler());

        var metadata = result.ProviderMetadata!.Value.GetProperty("elevenlabs");
        Assert.Equal(0.8905608654022217, metadata.GetProperty("languageProbability").GetDouble());
        Assert.Equal("dRgXxwt3SzzliHA3nDAQ", metadata.GetProperty("transcriptionId").GetString());
        Assert.Contains(metadata.GetProperty("words").EnumerateArray(), word =>
            word.GetProperty("text").GetString() == "Hello"
            && word.GetProperty("logprob").GetDouble() == 0
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should report the character cost header as usage",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a6453902e6d0b793907e8f891ff87bd0a3de7972"
    )]
    public async Task Should_report_the_character_cost_header_as_usage()
    {
        var result = await Generate("scribe_v1", FixtureHandler(characterCost: "7"));

        Assert.Equal("""{"credits":7}""", result.Usage!.Value.GetRawText());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not report usage for a non-numeric character cost header",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a6453902e6d0b793907e8f891ff87bd0a3de7972"
    )]
    public async Task Should_not_report_usage_for_a_non_numeric_character_cost_header()
    {
        var result = await Generate("scribe_v1", FixtureHandler(characterCost: "n/a"));

        Assert.Null(result.Usage);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not report usage without the character cost header",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a6453902e6d0b793907e8f891ff87bd0a3de7972"
    )]
    public async Task Should_not_report_usage_without_the_character_cost_header()
    {
        var result = await Generate("scribe_v1", FixtureHandler());

        Assert.Null(result.Usage);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass the number format and secondary language codes",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0f1bddd33b4fa019781e96a5a5c1829a3bcf1c25"
    )]
    public async Task Should_pass_the_number_format_and_secondary_language_codes()
    {
        var handler = FixtureHandler();

        await Generate(
            "scribe_v3",
            handler,
            """{"elevenlabs":{"languageCode":"en","numbersFormat":"words","secondaryLanguageCodes":["es","fr"]}}"""
        );

        var body = handler.Calls[0].Text;
        Assert.Equal(["scribe_v3"], Field(body, "model_id"));
        Assert.Equal(["words"], Field(body, "numbers_format"));
        Assert.Equal(["es", "fr"], Field(body, "secondary_language_codes"));
    }

    [Theory]
    [InlineData("scribe_v2", true)]
    [InlineData("scribe_v9_custom", false)]
    [UpstreamTest(
        Prefix + "%s: %s does not declare the number format and secondary language codes",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0f1bddd33b4fa019781e96a5a5c1829a3bcf1c25"
    )]
    public async Task Does_not_declare_the_number_format_and_secondary_language_codes(
        string modelId,
        bool omitted
    )
    {
        var handler = FixtureHandler();

        var result = await Generate(
            modelId,
            handler,
            """{"elevenlabs":{"languageCode":"en","numbersFormat":"words","secondaryLanguageCodes":["es"]}}"""
        );

        var body = handler.Calls[0].Text;
        Assert.Equal([modelId], Field(body, "model_id"));
        Assert.Equal(omitted ? [] : ["words"], Field(body, "numbers_format"));
        Assert.Equal(omitted ? [] : ["es"], Field(body, "secondary_language_codes"));
        Assert.Equal(
            omitted
                ?
                [
                    "unsupported|providerOptions.elevenlabs.numbersFormat|scribe_v2 does not support numbersFormat, so it was not sent.",
                    "unsupported|providerOptions.elevenlabs.secondaryLanguageCodes|scribe_v2 does not support secondaryLanguageCodes, so it was not sent.",
                ]
                : (string[])[],
            result.Warnings.Select(warning => $"{warning.Type}|{warning.Feature}|{warning.Details}")
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "rejects an empty transcriptEdit, which ElevenLabs would receive as transcript_edit=",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0f1bddd33b4fa019781e96a5a5c1829a3bcf1c25"
    )]
    public async Task Rejects_an_empty_transcriptEdit_which_ElevenLabs_would_receive_as_transcript_edit()
    {
        var model = ElevenLabsTranscriptionTestSupport.Transcription("scribe_v3_live");

        var error = await Assert.ThrowsAsync<Vercel.AI.Util.InvalidArgumentError>(() =>
            ElevenLabsTranscriptionTestSupport.DoStream(
                model,
                ElevenLabsTranscriptionTestSupport.Audio(),
                providerOptions: """{"elevenlabs":{"streaming":{"transcriptEdit":""}}}"""
            )
        );

        Assert.Contains("invalid elevenlabs provider options", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not send the number format or secondary language codes by default",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0f1bddd33b4fa019781e96a5a5c1829a3bcf1c25"
    )]
    public async Task Should_not_send_the_number_format_or_secondary_language_codes_by_default()
    {
        var handler = FixtureHandler();

        await Generate("scribe_v1", handler);

        var body = handler.Calls[0].Text;
        Assert.DoesNotContain("numbers_format", body);
        Assert.DoesNotContain("secondary_language_codes", body);
    }

    // The parts of `elevenlabs-transcription.json` these tests read.
    private static ParityHandler FixtureHandler(string? characterCost = null) =>
        new(_ =>
        {
            var response = ParityHandler.Json(
                """{"language_code":"eng","language_probability":0.8905608654022217,"text":"Hello from the Vercel AI SDK.","words":[{"text":"Hello","start":0.199,"end":0.479,"type":"word","speaker_id":"speaker_0","logprob":0}],"transcription_id":"dRgXxwt3SzzliHA3nDAQ"}"""
            );
            if (characterCost is not null)
            {
                response.Headers.Add("character-cost", characterCost);
            }

            return response;
        });

    private static Task<TranscriptionModelResult> Generate(
        string modelId,
        ParityHandler handler,
        string? providerOptions = null
    )
    {
        var model = (ITranscriptionCaller)
            ElevenLabsProvider
                .Create(new ElevenLabsOptions { ApiKey = "test-api-key" }, handler)
                .TranscriptionModel(modelId);
        return model.DoGenerateAsync(
            new TranscriptionModelCall(
                new byte[] { 1, 2, 3 },
                "audio/wav",
                providerOptions is null
                    ? null
                    : OperationJson.ToDictionary(
                        JsonDocument.Parse(providerOptions).RootElement.Clone()
                    ),
                new Dictionary<string, string>(),
                CancellationToken.None
            ),
            CancellationToken.None
        );
    }

    /// <summary>The values of a multipart field, like <c>formData.getAll(name)</c>.</summary>
    private static string[] Field(string body, string name) =>
        System
            .Text.RegularExpressions.Regex.Matches(
                body,
                "name=\"?" + name + "\"?\r\n\r\n([^\r\n]*)",
                System.Text.RegularExpressions.RegexOptions.None,
                TimeSpan.FromSeconds(1)
            )
            .Select(match => match.Groups[1].Value)
            .ToArray();
}
