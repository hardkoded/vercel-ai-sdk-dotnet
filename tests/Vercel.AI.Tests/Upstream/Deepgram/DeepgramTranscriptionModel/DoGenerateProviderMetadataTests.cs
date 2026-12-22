// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Deepgram;
using Vercel.AI.Operations;
using Vercel.AI.Tests.MoreProviders;

namespace Vercel.AI.Tests.Upstream.Deepgram.DeepgramTranscriptionModel;

/// <summary>Port of <c>deepgram-transcription-model.test.ts</c> &gt; <c>doGenerate &gt; provider metadata</c>.</summary>
public sealed class DoGenerateProviderMetadataTests
{
    private const string Prefix =
        "packages/deepgram/src/deepgram-transcription-model.test.ts::doGenerate > provider metadata::";

    private const string Commit = "a0284d4b2846db67b5388eccad50ef0250dd1881";
    private const string FollowUpCommit = "409f5d409b25265594b1a56e0947e2d380dc0efd";

    private static readonly byte[] AudioData = { 1, 2, 3, 4, 5 };

    private const string Words =
        """[{"word":"hello","start":0.1,"end":0.4,"confidence":0.99},{"word":"from","start":0.5,"end":0.7,"confidence":0.98},{"word":"acme","start":0.8,"end":1.1,"confidence":0.97}]""";

    private const string Summary = """{"result":"success","short":"A greeting from Acme."}""";

    private const string TopicSegment =
        """{"text":"hello from acme","start_word":0,"end_word":2,"topics":[{"topic":"Greeting","confidence_score":0.81}]}""";

    private const string IntentSegment =
        """{"text":"hello from acme","start_word":0,"end_word":2,"intents":[{"intent":"Introduce company","confidence_score":0.72}]}""";

    private const string SentimentSegment =
        """{"text":"hello from acme","start_word":0,"end_word":2,"sentiment":"positive","sentiment_score":0.42}""";

    private const string Topics = "{\"segments\":[" + TopicSegment + "]}";
    private const string Intents = "{\"segments\":[" + IntentSegment + "]}";
    private const string Sentiments =
        "{\"segments\":["
        + SentimentSegment
        + "],\"average\":{\"sentiment\":\"positive\",\"sentiment_score\":0.42}}";

    private const string Uuid = "00000000-0000-4000-8000-000000000000";

    private static string FeatureInfo(int inputTokens, int outputTokens) =>
        "{\"model_uuid\":\""
        + Uuid
        + "\",\"input_tokens\":"
        + inputTokens
        + ",\"output_tokens\":"
        + outputTokens
        + "}";

    private static string Channels(string alternativeExtras) =>
        "[{\"alternatives\":[{\"transcript\":\"hello from acme\"," + alternativeExtras + "}]}]";

    private static string WordsOnly => "\"words\":" + Words;

    // The body of the mocked /v1/listen response: `metadata` and `results` are merged over the defaults.
    private static string Respond(
        string metadata = "{}",
        string results = "{}",
        string? channels = null
    )
    {
        var meta = new JsonObject { ["duration"] = 1.2 };
        foreach (var (key, value) in JsonNode.Parse(metadata)!.AsObject().ToList())
        {
            meta.Remove(key);
            meta[key] = value?.DeepClone();
        }

        var res = new JsonObject
        {
            ["channels"] = JsonNode.Parse(channels ?? Channels("\"confidence\":0.98," + WordsOnly)),
        };
        foreach (var (key, value) in JsonNode.Parse(results)!.AsObject().ToList())
        {
            res.Remove(key);
            res[key] = value?.DeepClone();
        }

        return new JsonObject { ["metadata"] = meta, ["results"] = res }.ToJsonString();
    }

    private static async Task<TranscriptionModelResult> Generate(
        string body,
        string? providerOptions = null
    )
    {
        var handler = new ParityHandler(_ => ParityHandler.Json(body));
        var options = new DeepgramOptions
        {
            ApiKey = "test-api-key",
            Clock = () => DateTimeOffset.UnixEpoch,
        };
        var model = (DeepgramProvider.DeepgramTranscriptionModel)
            DeepgramProvider.Create(options, handler).TranscriptionModel("nova-3");
        return await model.DoGenerateAsync(
            new TranscriptionModelCall(
                AudioData,
                "audio/wav",
                OperationJson.ToDictionary(
                    providerOptions is null
                        ? default
                        : JsonDocument.Parse(providerOptions).RootElement.Clone()
                ),
                new Dictionary<string, string>(),
                default
            ),
            CancellationToken.None
        );
    }

    private static void AssertDeepgram(string expected, TranscriptionModelResult result)
    {
        Assert.NotNull(result.ProviderMetadata);
        var actual = result.ProviderMetadata!.Value.GetRawText();
        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse("{\"deepgram\":" + expected + "}"),
                JsonNode.Parse(actual)
            ),
            "Expected " + expected + " but was " + actual
        );
    }

    private static void AssertWarnings(
        TranscriptionModelResult result,
        params (string Type, string? Feature, string? Details, string? Message)[] expected
    )
    {
        Assert.Equal(
            expected,
            result.Warnings.Select(w => (w.Type, w.Feature, w.Details, w.Message)).ToArray()
        );
    }

    private static (string, string?, string?, string?) Unsupported(
        string feature,
        string? details = null
    ) => ("unsupported", feature, details, null);

    private static (string, string?, string?, string?) Other(string message) =>
        ("other", null, null, message);

    [Fact]
    [UpstreamTest(
        Prefix + "should not return provider metadata when no feature is returned",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Not_return_provider_metadata_when_no_feature_is_returned()
    {
        var result = await Generate(Respond());

        Assert.Null(result.ProviderMetadata);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should return the summary and its usage",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Return_the_summary_and_its_usage()
    {
        var result = await Generate(
            Respond(
                metadata: "{\"summary_info\":" + FeatureInfo(120, 40) + "}",
                results: "{\"summary\":" + Summary + "}"
            )
        );

        AssertDeepgram(
            "{\"summary\":{\"short\":\"A greeting from Acme.\",\"result\":\"success\"},\"usage\":{\"summary\":{\"modelUuid\":\""
                + Uuid
                + "\",\"inputTokens\":120,\"outputTokens\":40}}}",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should return topics and their usage",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Return_topics_and_their_usage()
    {
        var result = await Generate(
            Respond(
                metadata: "{\"topics_info\":" + FeatureInfo(118, 22) + "}",
                results: "{\"topics\":" + Topics + "}"
            )
        );

        AssertDeepgram(
            "{\"topics\":{\"segments\":[{\"text\":\"hello from acme\",\"startWord\":0,\"endWord\":2,\"topics\":[{\"topic\":\"Greeting\",\"confidenceScore\":0.81}]}]},\"usage\":{\"topics\":{\"modelUuid\":\""
                + Uuid
                + "\",\"inputTokens\":118,\"outputTokens\":22}}}",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should return intents and their usage",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Return_intents_and_their_usage()
    {
        var result = await Generate(
            Respond(
                metadata: "{\"intents_info\":" + FeatureInfo(118, 4) + "}",
                results: "{\"intents\":" + Intents + "}"
            )
        );

        AssertDeepgram(
            "{\"intents\":{\"segments\":[{\"text\":\"hello from acme\",\"startWord\":0,\"endWord\":2,\"intents\":[{\"intent\":\"Introduce company\",\"confidenceScore\":0.72}]}]},\"usage\":{\"intents\":{\"modelUuid\":\""
                + Uuid
                + "\",\"inputTokens\":118,\"outputTokens\":4}}}",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should return sentiments with their average and usage",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Return_sentiments_with_their_average_and_usage()
    {
        var result = await Generate(
            Respond(
                metadata: "{\"sentiment_info\":" + FeatureInfo(118, 118) + "}",
                results: "{\"sentiments\":" + Sentiments + "}"
            )
        );

        AssertDeepgram(
            "{\"sentiments\":{\"segments\":[{\"text\":\"hello from acme\",\"startWord\":0,\"endWord\":2,\"sentiment\":\"positive\",\"sentimentScore\":0.42}],\"average\":{\"sentiment\":\"positive\",\"sentimentScore\":0.42}},\"usage\":{\"sentiment\":{\"modelUuid\":\""
                + Uuid
                + "\",\"inputTokens\":118,\"outputTokens\":118}}}",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should return entities",
        Coverage = UpstreamCoverage.Covered,
        Commit = FollowUpCommit
    )]
    public async Task Return_entities()
    {
        var result = await Generate(
            Respond(
                channels: Channels(
                    WordsOnly
                        + ",\"entities\":[{\"label\":\"ORGANIZATION\",\"value\":\"acme\",\"raw_value\":\"acme\",\"confidence\":0.93,\"start_word\":2,\"end_word\":3}]"
                )
            )
        );

        AssertDeepgram(
            "{\"entities\":[{\"channelIndex\":0,\"label\":\"ORGANIZATION\",\"value\":\"acme\",\"rawValue\":\"acme\",\"confidence\":0.93,\"startWord\":2,\"endWord\":3}]}",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should return an empty entity list when Deepgram returns one",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Return_an_empty_entity_list_when_Deepgram_returns_one()
    {
        var result = await Generate(Respond(channels: Channels(WordsOnly + ",\"entities\":[]")));

        AssertDeepgram("{\"entities\":[]}", result);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should return a speaker label for each diarized word",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Return_a_speaker_label_for_each_diarized_word()
    {
        var result = await Generate(
            Respond(
                channels: Channels(
                    "\"words\":["
                        + "{\"word\":\"hello\",\"start\":0.1,\"end\":0.4,\"confidence\":0.99,\"speaker\":0,\"speaker_confidence\":0.6},"
                        + "{\"word\":\"from\",\"start\":0.5,\"end\":0.7,\"confidence\":0.98,\"speaker\":0,\"speaker_confidence\":0.6},"
                        + "{\"word\":\"acme\",\"start\":0.8,\"end\":1.1,\"confidence\":0.97,\"speaker\":1}]"
                )
            )
        );

        AssertDeepgram(
            "{\"speakerLabels\":["
                + "{\"channelIndex\":0,\"text\":\"hello\",\"startSecond\":0.1,\"endSecond\":0.4,\"speaker\":0,\"speakerConfidence\":0.6},"
                + "{\"channelIndex\":0,\"text\":\"from\",\"startSecond\":0.5,\"endSecond\":0.7,\"speaker\":0,\"speakerConfidence\":0.6},"
                + "{\"channelIndex\":0,\"text\":\"acme\",\"startSecond\":0.8,\"endSecond\":1.1,\"speaker\":1}]}",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should return utterances",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Return_utterances()
    {
        var result = await Generate(
            Respond(
                results: "{\"utterances\":[{\"id\":\"00000000-0000-4000-8000-000000000001\",\"start\":0.1,\"end\":1.1,\"confidence\":0.97,\"channel\":0,\"transcript\":\"hello from acme\",\"speaker\":0,\"words\":"
                    + Words
                    + "}]}"
            )
        );

        AssertDeepgram(
            "{\"utterances\":[{\"channelIndex\":0,\"text\":\"hello from acme\",\"startSecond\":0.1,\"endSecond\":1.1,\"speaker\":0,\"confidence\":0.97}]}",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should keep the channel of utterances with multichannel audio",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Keep_the_channel_of_utterances_with_multichannel_audio()
    {
        var result = await Generate(
            Respond(
                results: "{\"utterances\":["
                    + "{\"start\":0.1,\"end\":1.1,\"confidence\":0.9,\"channel\":0,\"transcript\":\"channel 0\"},"
                    + "{\"start\":0.1,\"end\":1.1,\"confidence\":0.9,\"channel\":1,\"transcript\":\"channel 1\"}]}"
            )
        );

        AssertDeepgram(
            "{\"utterances\":["
                + "{\"channelIndex\":0,\"text\":\"channel 0\",\"startSecond\":0.1,\"endSecond\":1.1,\"confidence\":0.9},"
                + "{\"channelIndex\":1,\"text\":\"channel 1\",\"startSecond\":0.1,\"endSecond\":1.1,\"confidence\":0.9}]}",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should return every feature together",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Return_every_feature_together()
    {
        var result = await Generate(
            Respond(
                metadata: "{\"summary_info\":"
                    + FeatureInfo(120, 40)
                    + ",\"topics_info\":"
                    + FeatureInfo(118, 11)
                    + ",\"intents_info\":"
                    + FeatureInfo(118, 4)
                    + ",\"sentiment_info\":"
                    + FeatureInfo(118, 118)
                    + "}",
                results: "{\"summary\":"
                    + Summary
                    + ",\"topics\":"
                    + Topics
                    + ",\"intents\":"
                    + Intents
                    + ",\"sentiments\":"
                    + Sentiments
                    + "}",
                channels: Channels(
                    "\"words\":["
                        + "{\"word\":\"hello\",\"start\":0.1,\"end\":0.4,\"confidence\":0.99,\"speaker\":0},"
                        + "{\"word\":\"from\",\"start\":0.5,\"end\":0.7,\"confidence\":0.98,\"speaker\":0},"
                        + "{\"word\":\"acme\",\"start\":0.8,\"end\":1.1,\"confidence\":0.97,\"speaker\":0}],"
                        + "\"entities\":[{\"label\":\"ORGANIZATION\",\"value\":\"acme\",\"confidence\":0.93,\"start_word\":2,\"end_word\":3}]"
                )
            )
        );

        Assert.Equal("hello from acme", result.Text);
        AssertDeepgram(
            """
            {"entities":[{"channelIndex":0,"confidence":0.93,"endWord":3,"label":"ORGANIZATION","startWord":2,"value":"acme"}],
             "intents":{"segments":[{"endWord":2,"intents":[{"confidenceScore":0.72,"intent":"Introduce company"}],"startWord":0,"text":"hello from acme"}]},
             "sentiments":{"average":{"sentiment":"positive","sentimentScore":0.42},"segments":[{"endWord":2,"sentiment":"positive","sentimentScore":0.42,"startWord":0,"text":"hello from acme"}]},
             "speakerLabels":[
               {"channelIndex":0,"endSecond":0.4,"speaker":0,"startSecond":0.1,"text":"hello"},
               {"channelIndex":0,"endSecond":0.7,"speaker":0,"startSecond":0.5,"text":"from"},
               {"channelIndex":0,"endSecond":1.1,"speaker":0,"startSecond":0.8,"text":"acme"}],
             "summary":{"result":"success","short":"A greeting from Acme."},
             "topics":{"segments":[{"endWord":2,"startWord":0,"text":"hello from acme","topics":[{"confidenceScore":0.81,"topic":"Greeting"}]}]},
             "usage":{
               "intents":{"inputTokens":118,"modelUuid":"00000000-0000-4000-8000-000000000000","outputTokens":4},
               "sentiment":{"inputTokens":118,"modelUuid":"00000000-0000-4000-8000-000000000000","outputTokens":118},
               "summary":{"inputTokens":120,"modelUuid":"00000000-0000-4000-8000-000000000000","outputTokens":40},
               "topics":{"inputTokens":118,"modelUuid":"00000000-0000-4000-8000-000000000000","outputTokens":11}}}
            """,
            result
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should pass token counts through exactly and drop counts that are not non-negative integers",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Pass_token_counts_through_exactly_and_drop_counts_that_are_not_nonnegative_integers()
    {
        var result = await Generate(
            Respond(
                metadata: "{\"summary_info\":{\"model_uuid\":\""
                    + Uuid
                    + "\",\"input_tokens\":0,\"output_tokens\":9007199254740991},"
                    + "\"topics_info\":{\"input_tokens\":-1,\"output_tokens\":2.5},"
                    + "\"intents_info\":{\"input_tokens\":\"118\",\"output_tokens\":null},"
                    + "\"sentiment_info\":{\"output_tokens\":7}}",
                results: "{\"summary\":"
                    + Summary
                    + ",\"topics\":"
                    + Topics
                    + ",\"intents\":"
                    + Intents
                    + ",\"sentiments\":"
                    + Sentiments
                    + "}"
            )
        );

        var usage = JsonNode.Parse(result.ProviderMetadata!.Value.GetRawText())!["deepgram"]![
            "usage"
        ];
        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    "{\"summary\":{\"modelUuid\":\""
                        + Uuid
                        + "\",\"inputTokens\":0,\"outputTokens\":9007199254740991},\"sentiment\":{\"outputTokens\":7}}"
                ),
                usage
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should drop a malformed feature block and keep the rest",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Drop_a_malformed_feature_block_and_keep_the_rest()
    {
        var result = await Generate(
            Respond(
                metadata: "{\"summary_info\":\"unexpected\",\"topics_info\":"
                    + FeatureInfo(118, 22)
                    + "}",
                results: "{\"summary\":{\"short\":42},\"topics\":"
                    + Topics
                    + ",\"intents\":null,\"sentiments\":{\"segments\":\"unexpected\"},\"utterances\":[{\"transcript\":\"hello\"}]}",
                channels: Channels(
                    "\"words\":[{\"word\":\"hello\",\"start\":0.1,\"end\":0.4,\"confidence\":0.99,\"speaker\":\"zero\"}],\"entities\":[{\"label\":\"ORGANIZATION\"}]"
                )
            )
        );

        Assert.Equal("hello from acme", result.Text);
        var segment = Assert.Single(result.Segments);
        Assert.Equal(("hello", 0.1, 0.4), (segment.Text, segment.StartSecond, segment.EndSecond));
        AssertDeepgram(
            "{\"topics\":{\"segments\":[{\"text\":\"hello from acme\",\"startWord\":0,\"endWord\":2,\"topics\":[{\"topic\":\"Greeting\",\"confidenceScore\":0.81}]}]},\"usage\":{\"topics\":{\"modelUuid\":\""
                + Uuid
                + "\",\"inputTokens\":118,\"outputTokens\":22}}}",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should keep the well-formed items of each list and drop only the malformed ones",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Keep_the_wellformed_items_of_each_list_and_drop_only_the_malformed_ones()
    {
        const string entity =
            "\"label\":\"ORGANIZATION\",\"value\":\"acme\",\"confidence\":0.93,\"start_word\":2,\"end_word\":3";
        const string segment = "\"text\":\"hello from acme\",\"start_word\":0,\"end_word\":2";
        var result = await Generate(
            Respond(
                results: "{\"topics\":{\"segments\":["
                    + "{"
                    + segment
                    + ",\"topics\":[{\"topic\":\"Greeting\",\"confidence_score\":0.81},{\"topic\":\"Acme\"}]},"
                    + "{"
                    + segment
                    + ",\"topics\":[{\"topic\":7,\"confidence_score\":0.5}]},"
                    + "{\"text\":\"no indexes\",\"topics\":[]}]},"
                    + "\"intents\":{\"segments\":[{\"text\":\"hello from acme\",\"start_word\":\"0\",\"end_word\":2,\"intents\":[]},"
                    + IntentSegment
                    + "]},"
                    + "\"sentiments\":{\"segments\":[{"
                    + segment
                    + ",\"sentiment\":\"positive\"},"
                    + SentimentSegment
                    + "],\"average\":{\"sentiment\":\"positive\"}},"
                    + "\"utterances\":[{\"transcript\":\"hello from acme\",\"start\":0.1,\"end\":1.1,\"speaker\":0},{\"transcript\":\"hello\",\"start\":\"0.1\",\"end\":0.4},null]}",
                channels: Channels(
                    "\"words\":["
                        + "{\"word\":\"hello\",\"start\":0.1,\"end\":0.4,\"confidence\":0.99,\"speaker\":0},"
                        + "{\"word\":\"from\",\"start\":0.5,\"end\":0.7,\"confidence\":0.98,\"speaker\":1,\"speaker_confidence\":\"high\"},"
                        + "{\"word\":\"acme\",\"start\":0.8,\"end\":1.1,\"confidence\":0.97,\"speaker\":1}],"
                        + "\"entities\":[{\"label\":\"PERSON\",\"value\":\"acme\",\"confidence\":0.93,\"end_word\":3},{"
                        + entity
                        + "},"
                        + "{\"label\":\"ORGANIZATION\",\"value\":null,\"confidence\":0.93,\"start_word\":2,\"end_word\":3},"
                        + "{\"label\":\"ORGANIZATION\",\"value\":\"acme\",\"confidence\":0.93,\"start_word\":\"2\",\"end_word\":\"3\"}]"
                )
            )
        );

        Assert.Equal("hello from acme", result.Text);
        AssertDeepgram(
            """
            {"topics":{"segments":[{"text":"hello from acme","startWord":0,"endWord":2,"topics":[{"topic":"Greeting","confidenceScore":0.81}]}]},
             "intents":{"segments":[{"text":"hello from acme","startWord":0,"endWord":2,"intents":[{"intent":"Introduce company","confidenceScore":0.72}]}]},
             "sentiments":{"segments":[{"text":"hello from acme","startWord":0,"endWord":2,"sentiment":"positive","sentimentScore":0.42}]},
             "entities":[{"channelIndex":0,"label":"ORGANIZATION","value":"acme","confidence":0.93,"startWord":2,"endWord":3}],
             "speakerLabels":[
               {"channelIndex":0,"text":"hello","startSecond":0.1,"endSecond":0.4,"speaker":0},
               {"channelIndex":0,"text":"acme","startSecond":0.8,"endSecond":1.1,"speaker":1}],
             "utterances":[{"channelIndex":0,"text":"hello from acme","startSecond":0.1,"endSecond":1.1,"speaker":0}]}
            """,
            result
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should leave out a list whose items are all malformed",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Leave_out_a_list_whose_items_are_all_malformed()
    {
        var result = await Generate(
            Respond(
                results: "{\"topics\":{\"segments\":[{\"text\":\"hello\",\"topics\":[{\"topic\":\"Greeting\"}]}]},"
                    // Well-formed segments whose own lists hold nothing well formed.
                    + "\"intents\":{\"segments\":[{\"text\":\"hello\",\"start_word\":0,\"end_word\":1,\"intents\":[{\"intent\":5}]}]},"
                    + "\"utterances\":[{\"transcript\":\"hello\"},\"unexpected\"]}",
                channels: Channels(
                    "\"words\":[{\"word\":\"hello\",\"start\":0.1,\"end\":0.4,\"confidence\":0.99,\"speaker\":\"zero\"}],\"entities\":[{\"label\":\"ORGANIZATION\",\"value\":null},42]"
                )
            )
        );

        Assert.Equal("hello from acme", result.Text);
        Assert.Null(result.ProviderMetadata);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should keep empty segment lists, and segments whose own list is empty",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Keep_empty_segment_lists_and_segments_whose_own_list_is_empty()
    {
        var result = await Generate(
            Respond(
                results: "{\"topics\":{\"segments\":[{\"text\":\"hello from acme\",\"start_word\":0,\"end_word\":2,\"topics\":[]}]},\"intents\":{\"segments\":[]},\"sentiments\":{\"segments\":[]}}"
            )
        );

        AssertDeepgram(
            "{\"topics\":{\"segments\":[{\"text\":\"hello from acme\",\"startWord\":0,\"endWord\":2,\"topics\":[]}]},\"intents\":{\"segments\":[]},\"sentiments\":{\"segments\":[]}}",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should keep an empty intent list on its segment",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Keep_an_empty_intent_list_on_its_segment()
    {
        var result = await Generate(
            Respond(
                results: "{\"intents\":{\"segments\":[{\"text\":\"hello\",\"start_word\":0,\"end_word\":1,\"intents\":[]}]},\"topics\":{\"segments\":[]}}"
            )
        );

        AssertDeepgram(
            "{\"intents\":{\"segments\":[{\"text\":\"hello\",\"startWord\":0,\"endWord\":1,\"intents\":[]}]},\"topics\":{\"segments\":[]}}",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should keep a readable sentiment average when no segment is readable",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Keep_a_readable_sentiment_average_when_no_segment_is_readable()
    {
        var result = await Generate(
            Respond(
                results: "{\"sentiments\":{\"segments\":[{\"text\":\"hello\",\"sentiment\":\"positive\"}],\"average\":{\"sentiment\":\"positive\",\"sentiment_score\":0.42}}}"
            )
        );

        AssertDeepgram(
            "{\"sentiments\":{\"segments\":[],\"average\":{\"sentiment\":\"positive\",\"sentimentScore\":0.42}}}",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should return every speaker label and entity of a very long transcript",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Return_every_speaker_label_and_entity_of_a_very_long_transcript()
    {
        const int count = 250_000;
        var words = new StringBuilder("\"words\":[");
        var entities = new StringBuilder("\"entities\":[");
        for (var index = 0; index < count; index++)
        {
            if (index > 0)
            {
                words.Append(',');
                entities.Append(',');
            }

            words
                .Append("{\"word\":\"hi\",\"start\":")
                .Append(index)
                .Append(",\"end\":")
                .Append(index)
                .Append(".5,\"speaker\":")
                .Append(index % 2)
                .Append('}');
            entities
                .Append("{\"label\":\"NAME\",\"value\":\"hi\",\"start_word\":")
                .Append(index)
                .Append(",\"end_word\":")
                .Append(index + 1)
                .Append('}');
        }

        var result = await Generate(
            Respond(
                channels: "[{\"alternatives\":[{\"transcript\":\"hi\","
                    + words
                    + "],"
                    + entities
                    + "]}]}]"
            )
        );

        var deepgram = JsonNode.Parse(result.ProviderMetadata!.Value.GetRawText())!["deepgram"]!;
        var labels = deepgram["speakerLabels"]!.AsArray();
        Assert.Equal(count, labels.Count);
        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    "{\"channelIndex\":0,\"text\":\"hi\",\"startSecond\":"
                        + (count - 1)
                        + ",\"endSecond\":"
                        + (count - 1)
                        + ".5,\"speaker\":1}"
                ),
                labels[^1]
            )
        );
        Assert.Equal(count, deepgram["entities"]!.AsArray().Count);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should keep a failure-shaped summary without short",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Keep_a_failureshaped_summary_without_short()
    {
        var result = await Generate(Respond(results: "{\"summary\":{\"result\":\"failure\"}}"));

        AssertDeepgram("{\"summary\":{\"result\":\"failure\"}}", result);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should keep the summary usage when the summary itself is absent",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Keep_the_summary_usage_when_the_summary_itself_is_absent()
    {
        var result = await Generate(
            Respond(metadata: "{\"summary_info\":" + FeatureInfo(0, 0) + "}")
        );

        AssertDeepgram(
            "{\"usage\":{\"summary\":{\"modelUuid\":\""
                + Uuid
                + "\",\"inputTokens\":0,\"outputTokens\":0}}}",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should report features Deepgram did not run as warnings",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Report_features_Deepgram_did_not_run_as_warnings()
    {
        var result = await Generate(
            Respond(
                metadata: """
                {"warnings":[
                  {"parameter":"topics","type":"unsupported_language","message":"Topics are only supported for English."},
                  {"parameter":"detect_entities","type":"unsupported_language","message":"Entity detection is not supported.\nfor this audio"},
                  {"type":"deprecation","message":"An option is deprecated."},
                  {"parameter":"summarize","type":"other","message":"Slow."},
                  {"parameter":"intents","type":"unsupported_language"},
                  "unexpected",
                  null]}
                """,
                results: "{\"summary\":{\"result\":\"failure\",\"short\":\"Summarization is not available for this language.\"}}"
            )
        );

        Assert.Equal("hello from acme", result.Text);
        AssertWarnings(
            result,
            Unsupported(
                "providerOptions.deepgram.topics",
                "Topics are only supported for English."
            ),
            Unsupported(
                "providerOptions.deepgram.detectEntities",
                "Entity detection is not supported.\\nfor this audio"
            ),
            Other("Deepgram: An option is deprecated."),
            Other("Deepgram summarize: Slow."),
            Unsupported("providerOptions.deepgram.intents")
        );
        AssertDeepgram(
            "{\"summary\":{\"result\":\"failure\",\"short\":\"Summarization is not available for this language.\"}}",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should keep an unsupported feature warning whose message is missing, null or not a string",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Keep_an_unsupported_feature_warning_whose_message_is_missing_null_or_not_a_string()
    {
        var result = await Generate(
            Respond(
                metadata: """
                {"warnings":[
                  {"parameter":"summarize","type":"unsupported_language"},
                  {"parameter":"topics","type":"unsupported_language","message":null},
                  {"parameter":"sentiment","type":"unsupported_language","message":7},
                  {"type":"deprecation","message":null},
                  {"parameter":"intents","type":"other"}]}
                """
            )
        );

        Assert.Equal("hello from acme", result.Text);
        AssertWarnings(
            result,
            Unsupported("providerOptions.deepgram.summarize"),
            Unsupported("providerOptions.deepgram.topics"),
            Unsupported("providerOptions.deepgram.sentiment")
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should report an unsupported warning without a usable parameter as an other warning",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Report_an_unsupported_warning_without_a_usable_parameter_as_an_other_warning()
    {
        var result = await Generate(
            Respond(
                metadata: """
                {"warnings":[
                  {"type":"unsupported_language","message":"Not supported."},
                  {"parameter":"","type":"unsupported_language","message":"Empty."},
                  {"parameter":"  ","type":"unsupported_language","message":"Blank."},
                  {"parameter":3,"type":"unsupported_language","message":"Number."},
                  {"parameter":"","type":"unsupported_language"}]}
                """
            )
        );

        Assert.Equal("hello from acme", result.Text);
        AssertWarnings(
            result,
            Other("Deepgram: Not supported."),
            Other("Deepgram: Empty."),
            Other("Deepgram: Blank."),
            Other("Deepgram: Number.")
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should escape control characters in the feature name",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Escape_control_characters_in_the_feature_name()
    {
        var result = await Generate(
            Respond(
                metadata: """
                {"warnings":[{"parameter":"detect_entities\nsecond_line","type":"unsupported_language","message":"Not supported."}]}
                """
            )
        );

        AssertWarnings(
            result,
            Unsupported("providerOptions.deepgram.detectEntities\\nsecondLine", "Not supported.")
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should return request warnings before Deepgram response warnings",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Return_request_warnings_before_Deepgram_response_warnings()
    {
        var result = await Generate(
            Respond(
                metadata: """
                {"warnings":[{"parameter":"topics","type":"unsupported_language","message":"Topics are only supported for English."}]}
                """
            ),
            "{\"deepgram\":{\"streaming\":{\"interimResults\":true}}}"
        );

        AssertWarnings(
            result,
            Unsupported(
                "providerOptions.deepgram.streaming",
                "Deepgram batch transcription does not support streaming options."
            ),
            Unsupported("providerOptions.deepgram.topics", "Topics are only supported for English.")
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not add warnings when Deepgram reports none",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Not_add_warnings_when_Deepgram_reports_none()
    {
        var result = await Generate(Respond(metadata: "{\"warnings\":\"unexpected\"}"));

        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should keep the channel of entities and speaker labels with multichannel audio",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Keep_the_channel_of_entities_and_speaker_labels_with_multichannel_audio()
    {
        static string ChannelOf(int channel) =>
            "{\"alternatives\":[{\"transcript\":\"channel "
            + channel
            + "\",\"words\":[{\"word\":\"channel\",\"start\":0.1,\"end\":0.5,\"speaker\":"
            + channel
            + "}],"
            + "\"entities\":[{\"label\":\"CARDINAL\",\"value\":\""
            + channel
            + "\",\"confidence\":0.9,\"start_word\":1,\"end_word\":2}]}]}";
        var result = await Generate(
            Respond(channels: "[" + ChannelOf(0) + "," + ChannelOf(1) + "]")
        );

        AssertDeepgram(
            """
            {"entities":[
               {"channelIndex":0,"label":"CARDINAL","value":"0","confidence":0.9,"startWord":1,"endWord":2},
               {"channelIndex":1,"label":"CARDINAL","value":"1","confidence":0.9,"startWord":1,"endWord":2}],
             "speakerLabels":[
               {"channelIndex":0,"text":"channel","startSecond":0.1,"endSecond":0.5,"speaker":0},
               {"channelIndex":1,"text":"channel","startSecond":0.1,"endSecond":0.5,"speaker":1}]}
            """,
            result
        );
    }

    [Theory]
    [InlineData("a string", "\"twenty three\"", "twenty three")]
    [InlineData("absent", null, null)]
    [InlineData("null", "null", null)]
    [InlineData("a number", "23", null)]
    [InlineData("an object", "{\"text\":\"twenty three\"}", null)]
    [UpstreamTest(
        Prefix + "should keep an entity whose raw_value is %s, with rawValue only for a string",
        Coverage = UpstreamCoverage.Covered,
        Commit = FollowUpCommit
    )]
    public async Task Keeps_an_entity_whose_raw_value_is_malformed_with_rawValue_only_for_a_string(
        string label,
        string? rawValue,
        string? expected
    )
    {
        Assert.NotEmpty(label);
        var result = await Generate(
            Respond(
                channels: Channels(
                    WordsOnly
                        + ",\"entities\":[{\"label\":\"CARDINAL_NUM\",\"value\":\"23\","
                        + (rawValue is null ? "" : "\"raw_value\":" + rawValue + ",")
                        + "\"start_word\":0,\"end_word\":1}]"
                )
            )
        );

        AssertDeepgram(
            "{\"entities\":[{\"channelIndex\":0,\"label\":\"CARDINAL_NUM\",\"value\":\"23\","
                + (expected is null ? "" : "\"rawValue\":\"" + expected + "\",")
                + "\"startWord\":0,\"endWord\":1}]}",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should label only the words that carry a speaker, keeping speaker 0",
        Coverage = UpstreamCoverage.Covered,
        Commit = FollowUpCommit
    )]
    public async Task Labels_only_the_words_that_carry_a_speaker_keeping_speaker_0()
    {
        var result = await Generate(
            Respond(
                channels: Channels(
                    "\"words\":["
                        + "{\"word\":\"hello\",\"start\":0.1,\"end\":0.4,\"confidence\":0.99},"
                        + "{\"word\":\"from\",\"start\":0.5,\"end\":0.7,\"confidence\":0.98,\"speaker\":null},"
                        + "{\"word\":\"acme\",\"start\":0.8,\"end\":1.1,\"confidence\":0.97,\"speaker\":\"one\"},"
                        + "{\"word\":\"and\",\"start\":1.2,\"end\":1.3,\"speaker\":0},"
                        + "{\"word\":\"beta\",\"start\":1.4,\"end\":1.8,\"speaker\":2,\"speaker_confidence\":0.7}]"
                )
            )
        );

        AssertDeepgram(
            "{\"speakerLabels\":["
                + "{\"channelIndex\":0,\"text\":\"and\",\"startSecond\":1.2,\"endSecond\":1.3,\"speaker\":0},"
                + "{\"channelIndex\":0,\"text\":\"beta\",\"startSecond\":1.4,\"endSecond\":1.8,\"speaker\":2,\"speakerConfidence\":0.7}]}",
            result
        );
    }
}
