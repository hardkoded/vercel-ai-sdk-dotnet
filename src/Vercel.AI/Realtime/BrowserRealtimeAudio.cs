// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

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
    void StartCapture(RealtimeModelV4MediaStream stream, bool ownsStream = true);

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
