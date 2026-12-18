// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Google;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.Google;

/// <summary>Helpers for the Gemini Live Interactions realtime tests: vitest <c>toStrictEqual</c> and <c>toMatchObject</c>.</summary>
internal static class GoogleInteractionsRealtimeTestSupport
{
    public const string ToolParametersJson =
        """{"type":"object","properties":{"location":{"type":"string"}},"required":["location"]}""";

    /// <summary>The upstream <c>tool</c> constant.</summary>
    public static RealtimeModelV4ToolDefinition WeatherTool { get; } =
        new("get_weather", "Get the weather.", GoogleTestSupport.Element(ToolParametersJson));

    public static string ToolJson =>
        """{"type":"function","name":"get_weather","description":"Get the weather.","parameters":"""
        + ToolParametersJson
        + "}";

    public static RealtimeModelV4ClientEvent Update(RealtimeModelV4SessionConfig? config = null)
    {
        return new RealtimeModelV4ClientEvent("session-update")
        {
            Config = config ?? new RealtimeModelV4SessionConfig(),
        };
    }

    /// <summary>The upstream <c>started</c> helper.</summary>
    public static GoogleInteractionsRealtimeSerializer Started(
        GoogleInteractionsRealtimeConversation conversation =
            GoogleInteractionsRealtimeConversation.TurnBased,
        RealtimeModelV4SessionConfig? config = null
    )
    {
        var serializer = new GoogleInteractionsRealtimeSerializer("test-model", conversation);
        serializer.Serialize(Update(config));
        return serializer;
    }

    public static GoogleInteractionsRealtimeConversation Conversation(string name)
    {
        return name == "continuous"
            ? GoogleInteractionsRealtimeConversation.Continuous
            : GoogleInteractionsRealtimeConversation.TurnBased;
    }

    public static RealtimeModelV4SessionConfig DisabledTurnDetection()
    {
        return new RealtimeModelV4SessionConfig
        {
            TurnDetection = new RealtimeModelV4TurnDetection { Type = "disabled" },
        };
    }

    public static JsonObject GoogleOptions(string json)
    {
        return new JsonObject { ["google"] = JsonNode.Parse(json) };
    }

    public static GoogleInteractionsRealtimeParser Parser(string conversation = "turn-based")
    {
        return new GoogleInteractionsRealtimeParser(Conversation(conversation));
    }

    public static IReadOnlyList<RealtimeModelV4ServerEvent> Parse(
        this GoogleInteractionsRealtimeParser parser,
        string json
    )
    {
        return parser.Parse(GoogleTestSupport.Element(json));
    }

    public static RealtimeModelV4ServerEvent ParseOne(
        this GoogleInteractionsRealtimeParser parser,
        string json
    )
    {
        return Assert.Single(parser.Parse(json));
    }

    public static List<RealtimeModelV4ServerEvent> ParseAll(
        this GoogleInteractionsRealtimeParser parser,
        params string[] frames
    )
    {
        return frames.SelectMany(frame => parser.Parse(frame)).ToList();
    }

    public static JsonElement El(string json)
    {
        return GoogleTestSupport.Element(json);
    }

    /// <summary>Compares every field of every event like <c>toStrictEqual</c>: unnamed fields must be unset.</summary>
    public static void AssertEvents(
        IReadOnlyList<RealtimeModelV4ServerEvent> actual,
        bool ignoreRaw,
        params RealtimeModelV4ServerEvent[] expected
    )
    {
        Assert.Equal(expected.Length, actual.Count);
        for (var index = 0; index < expected.Length; index++)
        {
            if (ignoreRaw)
            {
                Assert.NotNull(actual[index].Raw);
            }

            AssertEvent(actual[index], expected[index], ignoreRaw, index);
        }
    }

    public static void AssertEvents(
        IReadOnlyList<RealtimeModelV4ServerEvent> actual,
        params RealtimeModelV4ServerEvent[] expected
    )
    {
        AssertEvents(actual, false, expected);
    }

    public static void AssertEvent(
        RealtimeModelV4ServerEvent actual,
        RealtimeModelV4ServerEvent expected,
        bool ignoreRaw = false,
        int index = 0
    )
    {
        foreach (
            var property in typeof(RealtimeModelV4ServerEvent).GetProperties(
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance
            )
        )
        {
            if (ignoreRaw && property.Name == nameof(RealtimeModelV4ServerEvent.Raw))
            {
                continue;
            }

            var expectedValue = property.GetValue(expected);
            var actualValue = property.GetValue(actual);
            Assert.True(
                (expectedValue is null) == (actualValue is null)
                    && Describe(expectedValue) == Describe(actualValue),
                $"event {index} ({expected.Type}) field {property.Name}: expected {Describe(property.GetValue(expected))} but was {Describe(property.GetValue(actual))}"
            );
        }
    }

    public static RealtimeModelV4Usage Seconds(double seconds)
    {
        return new RealtimeModelV4Usage { Seconds = seconds };
    }

    /// <summary>Checks the fields that are given, like <c>toMatchObject</c>.</summary>
    public static void AssertMatch(
        RealtimeModelV4ServerEvent actual,
        string type,
        string? responseId = null,
        string? itemId = null,
        string? delta = null,
        string? callId = null,
        string? name = null,
        string? rawType = null,
        string? status = null,
        string? sessionId = null
    )
    {
        Assert.Equal(type, actual.Type);
        AssertField(responseId, actual.ResponseId);
        AssertField(itemId, actual.ItemId);
        AssertField(delta, actual.Delta);
        AssertField(callId, actual.CallId);
        AssertField(name, actual.Name);
        AssertField(rawType, actual.RawType);
        AssertField(status, actual.Status);
        AssertField(sessionId, actual.SessionId);
    }

    /// <summary>Checks the usage fields that are given, like <c>toMatchObject</c>.</summary>
    public static void AssertUsage(
        RealtimeModelV4Usage? actual,
        int? inputTokens = null,
        int? outputTokens = null,
        int? cachedInputTokens = null,
        int? inputTextTokens = null,
        int? inputAudioTokens = null,
        int? outputAudioTokens = null,
        int? cachedInputTextTokens = null
    )
    {
        Assert.NotNull(actual);
        AssertField(inputTokens, actual.InputTokens);
        AssertField(outputTokens, actual.OutputTokens);
        AssertField(cachedInputTokens, actual.CachedInputTokens);
        AssertField(inputTextTokens, actual.InputTextTokens);
        AssertField(inputAudioTokens, actual.InputAudioTokens);
        AssertField(outputAudioTokens, actual.OutputAudioTokens);
        AssertField(cachedInputTextTokens, actual.CachedInputTextTokens);
    }

    /// <summary>The usage <c>mapped</c> of the upstream usage tests, with optional totals.</summary>
    public static RealtimeModelV4Usage MappedUsage(int inputTokens = 103, int outputTokens = 45)
    {
        return new RealtimeModelV4Usage
        {
            InputTokens = inputTokens,
            OutputTokens = outputTokens,
            CachedInputTokens = 20,
            InputTextTokens = 25,
            InputAudioTokens = 70,
            OutputAudioTokens = 40,
            CachedInputTextTokens = 20,
        };
    }

    /// <summary>Compares two JSON values like <c>toMatchObject</c>: every property of the subset must match.</summary>
    public static void JsonMatches(JsonNode? actual, string subset)
    {
        Assert.True(
            Matches(actual, JsonNode.Parse(subset)),
            (actual?.ToJsonString() ?? "null") + " does not match " + subset
        );
    }

    public static void AssertNoProperty(JsonObject actual, string name)
    {
        Assert.False(actual.ContainsKey(name), name + " must be absent: " + actual.ToJsonString());
    }

    public static ConcurrentDictionary<string, string> CallNames()
    {
        return new ConcurrentDictionary<string, string>(StringComparer.Ordinal);
    }

    public static global::Vercel.AI.Google.GoogleInteractionsRealtimeModel CreateModel(
        GoogleInteractionsRealtimeConversation? conversation = null,
        string baseUrl = "https://generativelanguage.googleapis.com/v1beta"
    )
    {
        return new global::Vercel.AI.Google.GoogleInteractionsRealtimeModel(
            "test-model",
            new GoogleInteractionsRealtimeModelConfig("google.realtime", baseUrl, _ =>
                Task.FromResult<IReadOnlyDictionary<string, string?>>(
                    new Dictionary<string, string?>
                    {
                        ["x-goog-api-key"] = "test-key",
                        ["omitted"] = null,
                    }
                )
            )
            {
                Conversation = conversation,
            }
        );
    }

    private static void AssertField<T>(T? expected, T? actual)
        where T : struct
    {
        if (expected != null)
        {
            Assert.Equal(expected, actual);
        }
    }

    private static void AssertField(string? expected, string? actual)
    {
        if (expected != null)
        {
            Assert.Equal(expected, actual);
        }
    }

    private static string Describe(object? value)
    {
        return value switch
        {
            null => "undefined",
            JsonElement element => JsonNode.Parse(element.GetRawText())?.ToJsonString() ?? "null",
            RealtimeModelV4Usage usage => JsonSerializer.Serialize(usage),
            _ => Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture)
                ?? string.Empty,
        };
    }

    private static bool Matches(JsonNode? actual, JsonNode? subset)
    {
        switch (subset)
        {
            case JsonObject expectedObject:
                if (actual is not JsonObject actualObject)
                {
                    return false;
                }

                return expectedObject.All(pair =>
                    actualObject.TryGetPropertyValue(pair.Key, out var value)
                    && Matches(value, pair.Value)
                );
            case JsonArray expectedArray:
                if (actual is not JsonArray actualArray || actualArray.Count != expectedArray.Count)
                {
                    return false;
                }

                return !expectedArray
                    .Where((item, index) => !Matches(actualArray[index], item))
                    .Any();
            default:
                return JsonNode.DeepEquals(actual, subset);
        }
    }
}
