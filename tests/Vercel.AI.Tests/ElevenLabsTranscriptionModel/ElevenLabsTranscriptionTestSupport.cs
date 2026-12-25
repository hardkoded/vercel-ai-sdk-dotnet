// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Vercel.AI.ElevenLabs;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.MoreProviders;
using Vercel.AI.Tests.Upstream.ProviderUtils;

namespace Vercel.AI.Tests.ElevenLabsTranscriptionModel;

/// <summary>Helpers of <c>elevenlabs-transcription-model.test.ts</c>: the module-level <c>MockWebSocket</c>, <c>flush</c> and the <c>doStream</c> calls.</summary>
internal static class ElevenLabsTranscriptionTestSupport
{
    /// <summary>The content of <c>__fixtures__/elevenlabs-transcription.json</c>.</summary>
    public const string TranscriptJson =
        "{\"language_code\":\"eng\",\"language_probability\":0.8905608654022217,\"text\":\"Hello from the Vercel AI SDK.\",\"words\":["
        + "{\"text\":\"Hello\",\"start\":0.199,\"end\":0.479,\"type\":\"word\",\"speaker_id\":\"speaker_0\",\"logprob\":0},"
        + "{\"text\":\" \",\"start\":0.479,\"end\":0.499,\"type\":\"spacing\",\"speaker_id\":\"speaker_0\",\"logprob\":0},"
        + "{\"text\":\"from\",\"start\":0.5,\"end\":0.639,\"type\":\"word\",\"speaker_id\":\"speaker_0\",\"logprob\":0},"
        + "{\"text\":\" \",\"start\":0.639,\"end\":0.66,\"type\":\"spacing\",\"speaker_id\":\"speaker_0\",\"logprob\":0},"
        + "{\"text\":\"the\",\"start\":0.66,\"end\":0.759,\"type\":\"word\",\"speaker_id\":\"speaker_0\",\"logprob\":0},"
        + "{\"text\":\" \",\"start\":0.759,\"end\":0.759,\"type\":\"spacing\",\"speaker_id\":\"speaker_0\",\"logprob\":0},"
        + "{\"text\":\"Vercel\",\"start\":0.759,\"end\":1.12,\"type\":\"word\",\"speaker_id\":\"speaker_0\",\"logprob\":0},"
        + "{\"text\":\" \",\"start\":1.12,\"end\":1.2,\"type\":\"spacing\",\"speaker_id\":\"speaker_0\",\"logprob\":0},"
        + "{\"text\":\"AI\",\"start\":1.2,\"end\":1.519,\"type\":\"word\",\"speaker_id\":\"speaker_0\",\"logprob\":0},"
        + "{\"text\":\" \",\"start\":1.519,\"end\":1.58,\"type\":\"spacing\",\"speaker_id\":\"speaker_0\",\"logprob\":0},"
        + "{\"text\":\"SDK.\",\"start\":1.58,\"end\":2.479,\"type\":\"word\",\"speaker_id\":\"speaker_0\",\"logprob\":0}"
        + "],\"transcription_id\":\"dRgXxwt3SzzliHA3nDAQ\"}";

    private static readonly Regex FormField = new Regex(
        "name=\"?(?<name>[^\";\\r\\n]+)\"?[^\\r\\n]*\\r\\n(?:[^\\r\\n]+\\r\\n)*\\r\\n(?<value>[^\\r\\n]*)\\r\\n",
        RegexOptions.Compiled,
        TimeSpan.FromSeconds(1)
    );

    /// <summary>Maps to <c>createElevenLabs({ apiKey, webSocket: MockWebSocket })</c>.</summary>
    public static ElevenLabsProvider CreateProvider(
        Action<ElevenLabsOptions>? configure = null,
        bool mockWebSocket = true
    )
    {
        var options = new ElevenLabsOptions { ApiKey = "test-api-key" };
        if (mockWebSocket)
        {
            options.WebSocket = MockWebSocket.Factory;
        }

        configure?.Invoke(options);
        return ElevenLabsProvider.Create(options);
    }

    public static ITranscriptionCaller Transcription(
        string modelId = "scribe_v2_realtime",
        Action<ElevenLabsOptions>? configure = null,
        bool mockWebSocket = true
    ) => (ITranscriptionCaller)CreateProvider(configure, mockWebSocket).TranscriptionModel(modelId);

    /// <summary>Maps to <c>prepareJsonFixtureResponse('elevenlabs-transcription', headers)</c>.</summary>
    public static ParityHandler FixtureHandler(params (string Name, string Value)[] headers) =>
        new(call =>
            call.Uri.AbsoluteUri == "https://api.elevenlabs.io/v1/speech-to-text"
                ? ParityHandler.Json(TranscriptJson, headers)
                : new HttpResponseMessage(HttpStatusCode.NotFound)
        );

    /// <summary>The batch model with the upstream <c>currentDate: () =&gt; new Date(0)</c>.</summary>
    public static ElevenLabsProvider.ElevenLabsTranscriptionModel Model(
        ParityHandler handler,
        string modelId = "scribe_v1"
    )
    {
        var options = new ElevenLabsOptions
        {
            ApiKey = "test-api-key",
            Clock = () => DateTimeOffset.UnixEpoch,
        };
        return (ElevenLabsProvider.ElevenLabsTranscriptionModel)
            ElevenLabsProvider.Create(options, handler).TranscriptionModel(modelId);
    }

    public static AudioInput ModelAudio() => new([1, 2, 3], "audio/wav", null);

    public static IReadOnlyDictionary<string, JsonElement> ProviderOptions(string elevenlabs)
    {
        using var document = JsonDocument.Parse("{\"elevenlabs\":" + elevenlabs + "}");
        return OperationJson.ToDictionary(document.RootElement.Clone())!;
    }

    /// <summary>The name and value of each multipart field.</summary>
    public static List<(string Name, string Value)> Fields(string multipart) =>
        FormField
            .Matches(multipart)
            .Select(match => (match.Groups["name"].Value, match.Groups["value"].Value))
            .ToList();

    public static AudioChunkStream Audio(params byte[][] chunks)
    {
        var stream = new AudioChunkStream();
        foreach (var chunk in chunks)
        {
            stream.Write(chunk);
        }

        stream.Complete();
        return stream;
    }

    public static Task<TranscriptionStreamStart?> DoStream(
        ITranscriptionCaller model,
        AudioChunkStream audio,
        AudioFormat? format = null,
        string providerOptions = "{}",
        IReadOnlyDictionary<string, string?>? headers = null
    )
    {
        using var options = JsonDocument.Parse(providerOptions);
        return model.DoStreamAsync(
            new TranscriptionStreamCall(
                audio,
                format ?? new AudioFormat("audio/pcm", 16000),
                OperationJson.ToDictionary(options.RootElement.Clone()),
                headers ?? new Dictionary<string, string?>(),
                null,
                CancellationToken.None
            ),
            CancellationToken.None
        );
    }

    /// <summary>Maps to <c>convertReadableStreamToArray</c>, started before the socket is driven.</summary>
    public static Task<List<ModelStreamPart>> Collect(TranscriptionStreamStart start) =>
        Task.Run(async () =>
        {
            var parts = new List<ModelStreamPart>();
            await foreach (var part in start.Stream.ReadAsync())
            {
                parts.Add(part);
            }

            return parts;
        });

    public static MockWebSocket Socket(int index = 0) => MockWebSocket.Instances[index];

    /// <summary>Maps to <c>ws.message(value)</c>.</summary>
    public static void Receive(this MockWebSocket socket, string json) =>
        socket.Message(JsonNode.Parse(json)!);

    /// <summary>Opens the socket and sends <c>session_started</c>, then waits for the audio and the final commit to be sent. Maps to <c>ws.open(); ws.message(...); await flush()</c>.</summary>
    public static async Task StartSessionAsync(MockWebSocket socket, int expectedSends)
    {
        socket.Open();
        socket.Receive("""{"message_type":"session_started","session_id":"session-1"}""");
        await Wait.UntilAsync(() => socket.Sent.Count >= expectedSends);
    }

    /// <summary>The query parameters of a socket URL, last value wins like <c>Object.fromEntries(url.searchParams)</c>.</summary>
    public static Dictionary<string, string> Query(Uri url)
    {
        var result = new Dictionary<string, string>();
        foreach (var (name, value) in Pairs(url))
        {
            result[name] = value;
        }

        return result;
    }

    public static List<string> QueryAll(Uri url, string name) =>
        Pairs(url).Where(pair => pair.Name == name).Select(pair => pair.Value).ToList();

    /// <summary>The parts in the shape of the upstream <c>toEqual</c> objects. Unset members are omitted, like <c>undefined</c>.</summary>
    public static JsonArray Describe(IEnumerable<ModelStreamPart> parts)
    {
        var array = new JsonArray();
        foreach (var part in parts)
        {
            var node = new JsonObject { ["type"] = part.Type };
            if (part.Warnings is not null)
            {
                node["warnings"] = new JsonArray(
                    part.Warnings.Select(warning =>
                            (JsonNode?)
                                new JsonObject
                                {
                                    ["type"] = warning.Type,
                                    ["feature"] = warning.Feature,
                                    ["details"] = warning.Details,
                                }
                        )
                        .ToArray()
                );
            }

            Set(node, "id", part.Id);
            Set(node, "text", part.Text);
            if (part.StartSecond is { } start)
            {
                node["startSecond"] = start;
            }

            if (part.EndSecond is { } end)
            {
                node["endSecond"] = end;
            }

            if (part.Segments is not null)
            {
                node["segments"] = new JsonArray(
                    part.Segments.Select(segment =>
                            (JsonNode?)
                                new JsonObject
                                {
                                    ["text"] = segment.Text,
                                    ["startSecond"] = segment.StartSecond,
                                    ["endSecond"] = segment.EndSecond,
                                }
                        )
                        .ToArray()
                );
            }

            Set(node, "language", part.Language);
            if (part.DurationInSeconds is { } duration)
            {
                node["durationInSeconds"] = duration;
            }

            if (part.ProviderMetadata is { } metadata)
            {
                node["providerMetadata"] = JsonNode.Parse(metadata.GetRawText());
            }

            array.Add(node);
        }

        return array;
    }

    private static void Set(JsonObject node, string name, string? value)
    {
        if (value is not null)
        {
            node[name] = value;
        }
    }

    private static IEnumerable<(string Name, string Value)> Pairs(Uri url)
    {
        foreach (
            var pair in url
                .Query.TrimStart('?')
                .Split(new[] { '&' }, StringSplitOptions.RemoveEmptyEntries)
        )
        {
            var parts = pair.Split(new[] { '=' }, 2);
            yield return (
                Uri.UnescapeDataString(parts[0].Replace('+', ' ')),
                Uri.UnescapeDataString(parts[1].Replace('+', ' '))
            );
        }
    }
}
