// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Gateway;
using Vercel.AI.Operations;
using Vercel.AI.Tests.Upstream.ProviderUtils;

namespace Vercel.AI.Tests.Upstream.Gateway.GatewaySpeechModelStream;

/// <summary>Helpers of <c>gateway-speech-model-stream.test.ts</c>.</summary>
internal static class GatewaySpeechModelStreamSupport
{
    public const string StreamingModelId = "elevenlabs/eleven-flash-v2.5";

    /// <summary>Maps to <c>createStreamingTestModel</c>.</summary>
    public static Vercel.AI.Gateway.GatewaySpeechModel CreateStreamingTestModel(
        string? teamIdOrSlug = null,
        Func<DateTimeOffset>? currentDate = null
    )
    {
        var provider = GatewayProvider.Create(
            new GatewayOptions
            {
                ApiKey = "test-token",
                BaseUrl = "https://api.test.com",
                O11yHeaders = new Dictionary<string, string>(),
                WebSocket = MockWebSocket.Factory,
                CurrentDate = currentDate,
                TeamIdOrSlug = teamIdOrSlug,
            }
        );
        return (Vercel.AI.Gateway.GatewaySpeechModel)provider.SpeechModel(StreamingModelId);
    }

    public static Task<SpeechModelStreamResult> DoStream(
        Vercel.AI.Gateway.GatewaySpeechModel model,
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
    )
    {
        var options = providerOptions is null
            ? default
            : JsonDocument.Parse(providerOptions).RootElement.Clone();
        return model.DoStreamAsync(
            new SpeechModelStreamCall(
                new SpeechTextStream(text),
                voice,
                outputFormat,
                instructions,
                speed,
                language,
                OperationJson.ToDictionary(options),
                headers ?? new Dictionary<string, string>(),
                includeRawChunks,
                abortSignal,
                abortReason
            ),
            CancellationToken.None
        );
    }

    /// <summary>Maps to <c>textParts</c> / array text streams.</summary>
    public static SpeechTextStream TextOf(params string[] texts)
    {
        return new SpeechTextStream(
            SpeechTextStream.FromSync(texts.Select(text => new SpeechTextPart(text)))
        );
    }

    public static SpeechTextStream PartsOf(params SpeechTextPart[] parts)
    {
        return new SpeechTextStream(SpeechTextStream.FromSync(parts));
    }

    public static JsonElement JsonOf(string json)
    {
        return JsonDocument.Parse(json).RootElement.Clone();
    }

    /// <summary>Maps to <c>convertReadableStreamToArray</c>.</summary>
    public static async Task<List<SpeechModelStreamPart>> Collect(SpeechModelStreamResult result)
    {
        var parts = new List<SpeechModelStreamPart>();
        await foreach (var part in result.Stream)
        {
            parts.Add(part);
        }

        return parts;
    }

    public static List<JsonNode?> SentFrames(MockWebSocket socket)
    {
        return socket.Sent.OfType<string>().Select(frame => JsonNode.Parse(frame)).ToList();
    }

    public static JsonNode Node(string json) => JsonNode.Parse(json)!;
}

/// <summary>
/// A text stream that never yields until <see cref="Fail"/> is called, standing for upstream's manually
/// controlled <c>ReadableStream</c> text inputs. Disposing the enumerator records the upstream cancel.
/// </summary>
internal sealed class ControlledTextStream : IAsyncEnumerable<SpeechTextPart>
{
    private readonly TaskCompletionSource<bool> _gate = new(
        TaskCreationOptions.RunContinuationsAsynchronously
    );

    public bool Cancelled { get; private set; }

    public void Fail(Exception error)
    {
        _gate.TrySetException(error);
    }

    public IAsyncEnumerator<SpeechTextPart> GetAsyncEnumerator(
        CancellationToken cancellationToken = default
    )
    {
        return new Enumerator(this);
    }

    private sealed class Enumerator : IAsyncEnumerator<SpeechTextPart>
    {
        private readonly ControlledTextStream _owner;

        public Enumerator(ControlledTextStream owner)
        {
            _owner = owner;
        }

        public SpeechTextPart Current => throw new InvalidOperationException();

        public async ValueTask<bool> MoveNextAsync()
        {
            await _owner._gate.Task.ConfigureAwait(false);
            return false;
        }

        public ValueTask DisposeAsync()
        {
            _owner.Cancelled = true;
            return default;
        }
    }
}
