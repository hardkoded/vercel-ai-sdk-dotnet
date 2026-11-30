// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI;

/// <summary>Options of a <see cref="IBrowserRealtimeAudio"/>. Maps to <c>BrowserRealtimeAudioOptions</c>.</summary>
public sealed class BrowserRealtimeAudioOptions
{
    /// <summary>The capture sample rate.</summary>
    public int CaptureSampleRate { get; init; } = 24000;

    /// <summary>The playback sample rate.</summary>
    public int PlaybackSampleRate { get; init; } = 24000;

    /// <summary>Receives each captured, base64 encoded audio chunk. Maps to <c>onAudio</c>.</summary>
    public Action<string>? OnAudio { get; init; }

    /// <summary>Receives audio errors. Maps to <c>onError</c>.</summary>
    public Action<Exception>? OnError { get; init; }

    /// <summary>Receives capture state changes. Maps to <c>onCapturingChange</c>.</summary>
    public Action<bool>? OnCapturingChange { get; init; }

    /// <summary>Receives playback state changes. Maps to <c>onPlayingChange</c>.</summary>
    public Action<bool>? OnPlayingChange { get; init; }

    /// <summary>
    /// The playback buffer budget in seconds. Playback pauses past it until <c>ResumePlaybackAsync</c>. Defaults to no
    /// bound. Maps to <c>maxPlaybackSeconds</c>.
    /// </summary>
    public double? MaxPlaybackSeconds { get; init; }

    /// <summary>
    /// The audio APIs <see cref="BrowserRealtimeAudio"/> needs. Required by <see cref="BrowserRealtimeAudio"/>, unused
    /// by a host supplied <see cref="IBrowserRealtimeAudio"/>. .NET-only: the browser provides them as globals.
    /// </summary>
    public RealtimeAudioEnvironment? Environment { get; init; }
}

/// <summary>
/// Microphone capture and speaker playback. Maps to <c>BrowserRealtimeAudio</c>. .NET has no browser audio stack, so
/// the host supplies the implementation through <see cref="RealtimeSessionOptions.AudioFactory"/>.
/// </summary>
public interface IBrowserRealtimeAudio : IDisposable
{
    /// <summary>Prepares playback. Maps to <c>ensurePlaybackContext</c>.</summary>
    void EnsurePlaybackContext();

    /// <summary>Starts capturing a stream. Maps to <c>startCapture</c>.</summary>
    void StartCapture(IRealtimeMediaStream stream, bool ownsStream = true);

    /// <summary>Stops capturing. Maps to <c>stopCapture</c>.</summary>
    void StopCapture();

    /// <summary>Stops playback. Maps to <c>stopPlayback</c>.</summary>
    void StopPlayback();

    /// <summary>Resumes playback. Maps to <c>resumePlayback</c>.</summary>
    Task ResumePlaybackAsync();

    /// <summary>Plays a base64 encoded audio chunk. Maps to <c>playAudio</c>.</summary>
    void PlayAudio(string delta, string? itemId = null);

    /// <summary>The playback position, when known. Maps to <c>getPlaybackPosition</c>.</summary>
    (string ItemId, int AudioEndMs)? GetPlaybackPosition();
}

/// <summary>
/// Microphone capture and speaker playback over an audio context. Maps to <c>BrowserRealtimeAudio</c>. Members are
/// serialized by a lock, and callbacks run on the calling thread.
/// </summary>
public sealed class BrowserRealtimeAudio : IBrowserRealtimeAudio
{
    private readonly object _gate = new();
    private readonly BrowserRealtimeAudioOptions _options;
    private readonly RealtimeAudioEnvironment _environment;
    private readonly int _captureSampleRate;
    private readonly int _playbackSampleRate;
    private readonly double _maxPlaybackSeconds;
    private readonly List<(IRealtimeAudioNode Source, Playback Playback)> _activeSources = [];
    private readonly List<Action> _captureCleanup = [];
    private IRealtimeAudioContext? _captureContext;
    private IRealtimeScriptProcessorNode? _captureProcessor;
    private IRealtimeAudioNode? _captureSource;
    private IRealtimeMediaStream? _captureStream;
    private bool _ownsCaptureStream = true;
    private int _captureGeneration;
    private IRealtimeAudioContext? _playbackContext;
    private List<(float[] Samples, string? ItemId)> _playbackQueue = [];
    private double _playbackTime;
    private (string Id, int Samples)? _scheduledItem;
    private bool _isPlaying;
    private bool _playbackPaused;

    /// <summary>Creates the audio.</summary>
    public BrowserRealtimeAudio(BrowserRealtimeAudioOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
        _environment = options.Environment
            ?? throw new ArgumentException(
                "BrowserRealtimeAudio needs an audio environment.",
                nameof(options)
            );
        _captureSampleRate = options.CaptureSampleRate;
        _playbackSampleRate = options.PlaybackSampleRate;
        _maxPlaybackSeconds = options.MaxPlaybackSeconds ?? double.PositiveInfinity;
    }

    /// <inheritdoc />
    public void EnsurePlaybackContext()
    {
        lock (_gate)
        {
            EnsurePlaybackContextCore();
        }
    }

    /// <inheritdoc />
    public async Task ResumePlaybackAsync()
    {
        IRealtimeAudioContext? context;
        lock (_gate)
        {
            EnsurePlaybackContextCore();
            context = _playbackContext;
            if (_playbackPaused)
            {
                StopPlaybackCore();
            }

            if (_playbackContext != context)
            {
                return;
            }
        }

        if (context != null)
        {
            await context.ResumeAsync().ConfigureAwait(false);
        }

        lock (_gate)
        {
            if (_playbackContext != context)
            {
                return;
            }

            _playbackPaused = false;
            SetPlaying(
                _playbackContext?.State == RealtimeAudioContextState.Running
                    && _activeSources.Count > 0
            );
        }
    }

    /// <inheritdoc />
    public void StartCapture(IRealtimeMediaStream stream, bool ownsStream = true)
    {
        if (stream == null)
        {
            throw new ArgumentNullException(nameof(stream));
        }

        lock (_gate)
        {
            var generation = _captureGeneration + 1;
            StopCaptureCore();
            if (generation != _captureGeneration)
            {
                if (ownsStream)
                {
                    StopTracks(stream);
                }

                return;
            }

            try
            {
                _captureStream = stream;
                _ownsCaptureStream = ownsStream;
                var context = _environment.CreateAudioContext(_captureSampleRate);
                _captureContext = context;
                _ = ResumeCaptureContextAsync(context);
                if (_captureContext != context)
                {
                    // A faulted resume reported to a handler that stopped capture.
                    return;
                }

                var source = context.CreateMediaStreamSource(stream);
                _captureSource = source;
                var processor = context.CreateScriptProcessor(1024, 1, 1);
                _captureProcessor = processor;
                processor.OnAudioProcess = inputData =>
                {
                    lock (_gate)
                    {
                        if (_captureContext != context)
                        {
                            return;
                        }

                        var samples = AudioUtils.ResampleAudio(
                            (float[])inputData.Clone(),
                            context.SampleRate,
                            _captureSampleRate
                        );
                        try
                        {
                            _options.OnAudio?.Invoke(AudioUtils.EncodeRealtimeAudio(samples));
                        }
                        catch (Exception error)
                        {
                            _options.OnError?.Invoke(error);
                        }
                    }
                };
                source.Connect(processor);
                processor.Connect(context.Destination);

                var captureGeneration = _captureGeneration;

                void UpdateCapturing()
                {
                    lock (_gate)
                    {
                        if (captureGeneration != _captureGeneration)
                        {
                            return;
                        }

                        _options.OnCapturingChange?.Invoke(
                            stream
                                .GetAudioTracks()
                                .Any(track =>
                                    track.Enabled
                                    && !track.Muted
                                    && track.ReadyState == RealtimeMediaStreamTrackState.Live
                                )
                        );
                    }
                }

                foreach (var track in stream.GetAudioTracks())
                {
                    foreach (var type in new[] { "ended", "mute", "unmute" })
                    {
                        var tracked = track;
                        var eventType = type;
                        tracked.AddEventListener(eventType, UpdateCapturing);
                        _captureCleanup.Add(() =>
                            tracked.RemoveEventListener(eventType, UpdateCapturing)
                        );
                    }
                }

                UpdateCapturing();
            }
            catch
            {
                StopCaptureCore();
                throw;
            }
        }
    }

    /// <inheritdoc />
    public void StopCapture()
    {
        lock (_gate)
        {
            StopCaptureCore();
        }
    }

    /// <inheritdoc />
    public void PlayAudio(string delta, string? itemId = null)
    {
        lock (_gate)
        {
            if (_playbackPaused)
            {
                return;
            }

            EnsurePlaybackContextCore();
            var samples = AudioUtils.DecodeRealtimeAudio(delta);
            if (
                Math.Max(0, _playbackTime - (_playbackContext?.CurrentTime ?? 0))
                    + ((double)samples.Length / _playbackSampleRate)
                > _maxPlaybackSeconds
            )
            {
                _playbackPaused = true;
                StopPlaybackCore();
                _options.OnError?.Invoke(
                    new InvalidOperationException(
                        "Realtime audio playback buffer is full; playback paused, call resumePlayback() to resume at the live edge"
                    )
                );
                return;
            }

            _playbackQueue.Add((samples, itemId));
            SchedulePlayback();
        }
    }

    /// <inheritdoc />
    public void StopPlayback()
    {
        lock (_gate)
        {
            StopPlaybackCore();
        }
    }

    /// <inheritdoc />
    public (string ItemId, int AudioEndMs)? GetPlaybackPosition()
    {
        lock (_gate)
        {
            var context = _playbackContext;
            if (context == null)
            {
                return null;
            }

            var now = context.CurrentTime;
            // Chunks are scheduled back to back, in insertion order. Take the latest chunk that has started, or the
            // first pending one if none has.
            Playback? current = null;
            foreach (var (_, playback) in _activeSources)
            {
                if (current != null && playback.StartTime > now)
                {
                    break;
                }

                current = playback;
            }

            if (current?.ItemId == null)
            {
                return null;
            }

            double rate = _playbackSampleRate;
            var played = Math.Min(Math.Max(now - current.StartTime, 0), current.SampleCount / rate);
            var heardMs = (int)
                Math.Round(
                    ((current.ItemOffset / rate) + played) * 1000,
                    MidpointRounding.AwayFromZero
                );
            // Never report more than the item's scheduled audio, rounded down: providers reject a truncation past the
            // end of the item.
            var scheduledMs = (int)
                Math.Floor((current.ItemOffset + current.SampleCount) * 1000 / rate);
            return (current.ItemId, Math.Min(heardMs, scheduledMs));
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        lock (_gate)
        {
            try
            {
                StopCaptureCore();
            }
            finally
            {
                DisposePlayback();
            }
        }
    }

    private void DisposePlayback()
    {
        var context = _playbackContext;
        _playbackContext = null;
        _playbackTime = 0;
        _scheduledItem = null;
        _playbackPaused = false;
        try
        {
            StopPlaybackCore();
        }
        finally
        {
            if (context != null)
            {
                context.OnStateChange = null;
                _ = CloseContextAsync(context);
            }
        }
    }

    private static void StopTracks(IRealtimeMediaStream stream)
    {
        foreach (var track in stream.GetTracks())
        {
            track.Stop();
        }
    }

    private static async Task CloseContextAsync(IRealtimeAudioContext context)
    {
        try
        {
            await context.CloseAsync().ConfigureAwait(false);
        }
        catch
        {
            // Closing an already closed context is not an error.
        }
    }

    private async Task ResumeCaptureContextAsync(IRealtimeAudioContext context)
    {
        try
        {
            await context.ResumeAsync().ConfigureAwait(false);
        }
        catch (Exception error)
        {
            lock (_gate)
            {
                if (_captureContext == context)
                {
                    _options.OnError?.Invoke(error);
                }
            }
        }
    }

    private void EnsurePlaybackContextCore()
    {
        if (_playbackContext != null)
        {
            return;
        }

        var context = _environment.CreateAudioContext(_playbackSampleRate);
        _playbackContext = context;
        context.OnStateChange = () =>
        {
            lock (_gate)
            {
                if (_playbackContext == context)
                {
                    SetPlaying(
                        context.State == RealtimeAudioContextState.Running
                            && _activeSources.Count > 0
                    );
                }
            }
        };
    }

    private void StopCaptureCore()
    {
        _captureGeneration++;
        var processor = _captureProcessor;
        var source = _captureSource;
        var context = _captureContext;
        var stream = _captureStream;
        var cleanups = _captureCleanup.ToArray();
        _captureProcessor = null;
        _captureSource = null;
        _captureContext = null;
        _captureStream = null;
        _captureCleanup.Clear();
        // Every step runs even when an earlier one throws; the first error is rethrown.
        var errors = new List<Exception>();
        void Step(Action action)
        {
            try
            {
                action();
            }
            catch (Exception error)
            {
                errors.Add(error);
            }
        }

        if (processor != null)
        {
            Step(() => processor.OnAudioProcess = null);
        }

        foreach (var cleanup in cleanups)
        {
            Step(cleanup);
        }

        if (processor != null)
        {
            Step(processor.Disconnect);
        }

        if (source != null)
        {
            Step(source.Disconnect);
        }

        if (context != null)
        {
            Step(() => _ = CloseContextAsync(context));
        }

        if (_ownsCaptureStream && stream != null)
        {
            Step(() => StopTracks(stream));
        }

        Step(() => _options.OnCapturingChange?.Invoke(false));
        if (errors.Count > 0)
        {
            throw errors.Count == 1 ? errors[0] : new AggregateException(errors);
        }
    }

    private void StopPlaybackCore()
    {
        _playbackQueue = [];
        foreach (var (source, _) in _activeSources.ToArray())
        {
            var node = (IRealtimeBufferSourceNode)source;
            try
            {
                node.OnEnded = null;
                node.Stop();
            }
            catch
            {
                // Source may already be stopped by the host.
            }
            finally
            {
                try
                {
                    node.Disconnect();
                }
                catch
                {
                    // Source may already be disconnected by the host.
                }
            }
        }

        _activeSources.Clear();
        if (_playbackContext != null)
        {
            _playbackTime = _playbackContext.CurrentTime;
        }

        SetPlaying(false);
    }

    private void SetPlaying(bool isPlaying)
    {
        if (_isPlaying != isPlaying)
        {
            _isPlaying = isPlaying;
            _options.OnPlayingChange?.Invoke(isPlaying);
        }
    }

    private void SchedulePlayback()
    {
        var context = _playbackContext;
        if (context == null || _playbackQueue.Count == 0)
        {
            return;
        }

        while (_playbackQueue.Count > 0)
        {
            var (samples, itemId) = _playbackQueue[0];
            _playbackQueue.RemoveAt(0);
            var buffer = context.CreateBuffer(1, samples.Length, _playbackSampleRate);
            samples.CopyTo(buffer.GetChannelData(0), 0);

            var source = context.CreateBufferSource();
            var startTime = Math.Max(_playbackTime, context.CurrentTime);
            try
            {
                source.Buffer = buffer;
                source.Connect(context.Destination);
                source.Start(startTime);
            }
            catch
            {
                // The source is not tracked yet: release it before reporting the failure.
                try
                {
                    source.Disconnect();
                }
                catch
                {
                    // Nothing was connected.
                }

                throw;
            }

            _playbackTime = startTime + buffer.Duration;

            var itemOffset =
                itemId != null && _scheduledItem?.Id == itemId ? _scheduledItem.Value.Samples : 0;
            if (itemId != null)
            {
                _scheduledItem = (itemId, itemOffset + samples.Length);
            }

            _activeSources.Add(
                (source, new Playback(itemId, startTime, samples.Length, itemOffset))
            );
            // Attach before publishing the playing state: a listener that stops playback must find this source fully
            // set up so it is detached.
            source.OnEnded = () =>
            {
                lock (_gate)
                {
                    source.Disconnect();
                    _activeSources.RemoveAll(entry => ReferenceEquals(entry.Source, source));
                    if (_playbackQueue.Count == 0 && _activeSources.Count == 0)
                    {
                        SetPlaying(false);
                    }
                }
            };
            SetPlaying(context.State == RealtimeAudioContextState.Running);
            if (_playbackContext != context)
            {
                return;
            }
        }
    }

    /// <summary>One scheduled chunk of output audio. <c>ItemOffset</c> counts the samples of the same item before it.</summary>
    private sealed record Playback(
        string? ItemId,
        double StartTime,
        int SampleCount,
        int ItemOffset
    );
}
