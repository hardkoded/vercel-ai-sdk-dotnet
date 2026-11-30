// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI;

/// <summary>The state of an <see cref="IRealtimeAudioContext"/>. Maps to <c>AudioContext.state</c>.</summary>
public enum RealtimeAudioContextState
{
    /// <summary>The context is suspended.</summary>
    Suspended,

    /// <summary>The context is running.</summary>
    Running,

    /// <summary>The context is closed.</summary>
    Closed,
}

/// <summary>A node of an audio graph. Stands in for the browser <c>AudioNode</c>.</summary>
public interface IRealtimeAudioNode
{
    /// <summary>Connects the node to another one. Maps to <c>connect</c>.</summary>
    void Connect(IRealtimeAudioNode destination);

    /// <summary>Disconnects the node. Maps to <c>disconnect</c>.</summary>
    void Disconnect();
}

/// <summary>A buffer of samples. Stands in for the browser <c>AudioBuffer</c>.</summary>
public interface IRealtimeAudioBuffer
{
    /// <summary>The length in seconds. Maps to <c>duration</c>.</summary>
    double Duration { get; }

    /// <summary>The samples of a channel, which the caller fills. Maps to <c>getChannelData</c>.</summary>
    float[] GetChannelData(int channel);
}

/// <summary>Receives microphone samples. Stands in for the browser <c>ScriptProcessorNode</c>.</summary>
public interface IRealtimeScriptProcessorNode : IRealtimeAudioNode
{
    /// <summary>Called with the first channel of each input buffer. Maps to <c>onaudioprocess</c>.</summary>
    Action<float[]>? OnAudioProcess { get; set; }
}

/// <summary>Plays one buffer. Stands in for the browser <c>AudioBufferSourceNode</c>.</summary>
public interface IRealtimeBufferSourceNode : IRealtimeAudioNode
{
    /// <summary>The buffer to play. Maps to <c>buffer</c>.</summary>
    IRealtimeAudioBuffer? Buffer { get; set; }

    /// <summary>Called when playback ended. Maps to <c>onended</c>.</summary>
    Action? OnEnded { get; set; }

    /// <summary>Schedules playback at a context time. Maps to <c>start</c>.</summary>
    void Start(double when);

    /// <summary>Stops playback. Maps to <c>stop</c>.</summary>
    void Stop();
}

/// <summary>An audio graph. Stands in for the browser <c>AudioContext</c>.</summary>
public interface IRealtimeAudioContext
{
    /// <summary>The context state. Maps to <c>state</c>.</summary>
    RealtimeAudioContextState State { get; }

    /// <summary>The context clock in seconds. Maps to <c>currentTime</c>.</summary>
    double CurrentTime { get; }

    /// <summary>The sample rate of the context. Maps to <c>sampleRate</c>.</summary>
    int SampleRate { get; }

    /// <summary>The output of the context. Maps to <c>destination</c>.</summary>
    IRealtimeAudioNode Destination { get; }

    /// <summary>Called when <see cref="State"/> changes. Maps to <c>onstatechange</c>.</summary>
    Action? OnStateChange { get; set; }

    /// <summary>Resumes the context. Maps to <c>resume</c>.</summary>
    Task ResumeAsync();

    /// <summary>Closes the context. Maps to <c>close</c>.</summary>
    Task CloseAsync();

    /// <summary>Creates a microphone processor. Maps to <c>createScriptProcessor</c>.</summary>
    IRealtimeScriptProcessorNode CreateScriptProcessor(
        int bufferSize,
        int inputChannels,
        int outputChannels
    );

    /// <summary>Creates a node that reads a stream. Maps to <c>createMediaStreamSource</c>.</summary>
    IRealtimeAudioNode CreateMediaStreamSource(IRealtimeMediaStream stream);

    /// <summary>Creates a playback node. Maps to <c>createBufferSource</c>.</summary>
    IRealtimeBufferSourceNode CreateBufferSource();

    /// <summary>Creates a buffer. Maps to <c>createBuffer</c>.</summary>
    IRealtimeAudioBuffer CreateBuffer(int channels, int length, int sampleRate);
}

/// <summary>
/// The browser audio APIs <see cref="BrowserRealtimeAudio"/> and <see cref="BrowserRealtimeLiveWebSocket"/> use:
/// <c>new AudioContext({ sampleRate })</c> and <c>navigator.mediaDevices.getUserMedia({ audio: true })</c>. They have no
/// .NET counterpart, so the host supplies them.
/// </summary>
public sealed class RealtimeAudioEnvironment
{
    /// <summary>Creates the environment.</summary>
    public RealtimeAudioEnvironment(
        Func<int, IRealtimeAudioContext> createAudioContext,
        Func<Task<IRealtimeMediaStream>>? getUserMediaAsync = null
    )
    {
        CreateAudioContext = createAudioContext
            ?? throw new ArgumentNullException(nameof(createAudioContext));
        GetUserMediaAsync = getUserMediaAsync;
    }

    /// <summary>Creates an audio context with a sample rate. Maps to <c>new AudioContext({ sampleRate })</c>.</summary>
    public Func<int, IRealtimeAudioContext> CreateAudioContext { get; }

    /// <summary>Opens the microphone. Maps to <c>navigator.mediaDevices.getUserMedia({ audio: true })</c>.</summary>
    public Func<Task<IRealtimeMediaStream>>? GetUserMediaAsync { get; }
}
