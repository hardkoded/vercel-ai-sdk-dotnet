// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Channels;
using Vercel.AI.Deepgram;
using Vercel.AI.Operations;
using Vercel.AI.Tests.Upstream.ProviderUtils;

namespace Vercel.AI.Tests.Upstream.Deepgram.DeepgramSpeechStream;

/// <summary>
/// Maps to <c>model</c>, <c>text</c>, <c>flush</c>, <c>hashBytes</c> and the shared message fixtures of
/// <c>deepgram-speech-stream.test.ts</c>.
/// </summary>
internal static class SpeechStreamSupport
{
    public static readonly long Budget = (long)
        global::Vercel.AI.Deepgram.DeepgramSpeechStream.AudioBackpressureBudgetBytes;

    public static readonly JsonNode Connected = JsonNode.Parse(
        """{"type":"Connected","request_id":"request-id","model_name":"haley","model_version":"2026-08-12.0","model_uuids":["model-uuid"]}"""
    )!;

    public static readonly JsonNode SpeechMetadata = JsonNode.Parse(
        """{"type":"SpeechMetadata","speech_id":"dg_sp_1","audio_duration_ms":1200,"input_character_count":12,"billable_character_count":11}"""
    )!;

    public static readonly JsonNode SessionMetadata = JsonNode.Parse(
        """{"type":"SessionMetadata","total_audio_duration_ms":1200,"total_input_character_count":12,"total_billable_character_count":11}"""
    )!;

    public static DeepgramProvider.DeepgramSpeechModel Model(
        string modelId = "flux",
        TimeSpan? keepalive = null
    ) =>
        (DeepgramProvider.DeepgramSpeechModel)
            DeepgramProvider
                .Create(
                    new DeepgramOptions
                    {
                        ApiKey = "test-key",
                        WebSocket = MockWebSocket.Factory,
                        FluxKeepaliveInterval = keepalive,
                    }
                )
                .SpeechModel(modelId);

    public static PushText Text(params object[] parts)
    {
        var text = new PushText();
        foreach (var part in parts)
        {
            text.Enqueue(part is string value ? new SpeechTextPart(value) : (SpeechTextPart)part);
        }

        text.Close();
        return text;
    }

    public static Task<SpeechModelStreamResult> DoStreamAsync(
        DeepgramProvider.DeepgramSpeechModel model,
        IAsyncEnumerable<SpeechTextPart> text,
        string? voice = null,
        SpeechAudioFormat? outputFormat = null,
        string? instructions = null,
        double? speed = null,
        string? language = null,
        string? providerOptions = null,
        bool? includeRawChunks = null,
        IReadOnlyDictionary<string, string>? headers = null,
        CancellationToken abortSignal = default,
        Exception? abortReason = null
    ) =>
        model.DoStreamAsync(
            new SpeechModelStreamCall(
                new SpeechTextStream(text),
                voice,
                outputFormat,
                instructions,
                speed,
                language,
                OperationJson.ToDictionary(
                    JsonDocument.Parse(providerOptions ?? "{}").RootElement.Clone()
                ),
                headers ?? new Dictionary<string, string>(),
                includeRawChunks,
                abortSignal,
                abortReason
            ),
            abortSignal
        );

    /// <summary>Maps to <c>convertReadableStreamToArray</c>: reads the stream to its end from a background task.</summary>
    public static Task<List<SpeechModelStreamPart>> Collect(SpeechModelStreamResult result) =>
        Task.Run(async () =>
        {
            var parts = new List<SpeechModelStreamPart>();
            await foreach (var part in result.Stream)
            {
                parts.Add(part);
            }

            return parts;
        });

    /// <summary>Maps to <c>result.stream.cancel()</c>.</summary>
    public static async Task CancelAsync(SpeechModelStreamResult result)
    {
        using var abort = new CancellationTokenSource();
        var reader = result.Stream.GetAsyncEnumerator(abort.Token);
        var pending = reader.MoveNextAsync().AsTask();
        abort.Cancel();
        try
        {
            await pending;
        }
        catch (OperationCanceledException)
        {
            // The read was waiting for the first part.
        }

        await reader.DisposeAsync();
    }

    /// <summary>Maps to <c>socket.sentMessages()</c>, as the JSON text that was sent.</summary>
    public static List<string> Sent(MockWebSocket socket) =>
        socket.Sent.Select(sent => (string)sent).ToList();

    /// <summary>The JSON a <c>Speak</c> message is sent as. The text is written as is, so a lone surrogate stays escaped.</summary>
    public static string Speak(string text) => "{\"type\":\"Speak\",\"text\":\"" + text + "\"}";

    /// <summary>Compares JSON values, not their text.</summary>
    public static void AssertJson(string expected, string actual) =>
        Assert.True(
            JsonNode.DeepEquals(JsonNode.Parse(expected), JsonNode.Parse(actual)),
            "Expected " + expected + " but was " + actual
        );

    public static void AssertJson(JsonNode expected, JsonElement? actual) =>
        AssertJson(expected.ToJsonString(), actual!.Value.GetRawText());

    public const string Flush = """{"type":"Flush"}""";

    public const string Close = """{"type":"Close"}""";

    public const string Configure = """{"type":"Configure"}""";

    public static List<KeyValuePair<string, string>> Query(Uri url) =>
        url
            .Query.TrimStart('?')
            .Split('&', StringSplitOptions.RemoveEmptyEntries)
            .Select(pair => pair.Split('=', 2))
            .Select(pair => new KeyValuePair<string, string>(
                Uri.UnescapeDataString(pair[0]),
                Uri.UnescapeDataString(pair[1])
            ))
            .ToList();

    /// <summary>Maps to <c>Object.fromEntries(url.searchParams)</c>: a repeated key keeps its last value.</summary>
    public static Dictionary<string, string> QueryMap(Uri url)
    {
        var map = new Dictionary<string, string>();
        foreach (var pair in Query(url))
        {
            map[pair.Key] = pair.Value;
        }

        return map;
    }

    public static List<byte[]> AudioOf(IEnumerable<SpeechModelStreamPart> parts) =>
        parts.Where(part => part.Type == "audio").Select(part => part.Audio!).ToList();

    public static async Task<Exception> ErrorOf(Task<List<SpeechModelStreamPart>> parts)
    {
        try
        {
            await parts;
        }
        catch (Exception error)
        {
            return error;
        }

        throw new Xunit.Sdk.XunitException("The stream did not fail.");
    }

    public static string Json(JsonElement? element) => element!.Value.GetRawText();
}

/// <summary>
/// A text stream the test pushes into. Maps to <c>convertArrayToReadableStream</c> and
/// <c>new ReadableStream({ start(controller), cancel })</c>.
/// </summary>
internal sealed class PushText : IAsyncEnumerable<SpeechTextPart>
{
    private readonly Channel<SpeechTextPart> _channel = Channel.CreateUnbounded<SpeechTextPart>();
    private int _cancelled;

    /// <summary>True once the reader cancelled before the end. Maps to the <c>cancel</c> mock being called.</summary>
    public bool Cancelled => Volatile.Read(ref _cancelled) != 0;

    /// <summary>Maps to <c>controller.enqueue</c>.</summary>
    public void Enqueue(SpeechTextPart part) => _channel.Writer.TryWrite(part);

    public void Enqueue(string text) => Enqueue(new SpeechTextPart(text));

    /// <summary>Maps to <c>controller.close</c>.</summary>
    public void Close() => _channel.Writer.TryComplete();

    /// <summary>Maps to <c>controller.error</c>.</summary>
    public void Fail(Exception error) => _channel.Writer.TryComplete(error);

    public IAsyncEnumerator<SpeechTextPart> GetAsyncEnumerator(
        CancellationToken cancellationToken = default
    ) => new Enumerator(this, cancellationToken);

    private void Cancel() => Interlocked.Exchange(ref _cancelled, 1);

    private sealed class Enumerator(PushText owner, CancellationToken cancellationToken)
        : IAsyncEnumerator<SpeechTextPart>
    {
        private bool _ended;

        public SpeechTextPart Current { get; private set; } = null!;

        public async ValueTask<bool> MoveNextAsync()
        {
            try
            {
                if (!await owner._channel.Reader.WaitToReadAsync(cancellationToken))
                {
                    _ended = true;
                    return false;
                }

                owner._channel.Reader.TryRead(out var part);
                Current = part!;
                return true;
            }
            catch (OperationCanceledException)
            {
                owner.Cancel();
                _ended = true;
                return false;
            }
            catch (Exception)
            {
                _ended = true;
                throw;
            }
        }

        public ValueTask DisposeAsync()
        {
            if (!_ended)
            {
                owner.Cancel();
            }

            return default;
        }
    }
}
