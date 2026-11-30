// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI;

/// <summary>The state of a media track. Maps to <c>MediaStreamTrack.readyState</c>.</summary>
public enum RealtimeMediaStreamTrackState
{
    /// <summary>The track is delivering media.</summary>
    Live,

    /// <summary>The track has ended.</summary>
    Ended,
}

/// <summary>
/// An audio track. Stands in for the browser <c>MediaStreamTrack</c>, which has no .NET counterpart.
/// </summary>
public interface IRealtimeMediaStreamTrack
{
    /// <summary>Whether the track is enabled. Maps to <c>enabled</c>.</summary>
    bool Enabled { get; }

    /// <summary>Whether the source is muted. Maps to <c>muted</c>.</summary>
    bool Muted { get; }

    /// <summary>The track state. Maps to <c>readyState</c>.</summary>
    RealtimeMediaStreamTrackState ReadyState { get; }

    /// <summary>Stops the track. Maps to <c>stop</c>.</summary>
    void Stop();

    /// <summary>Adds a listener for <c>ended</c>, <c>mute</c> or <c>unmute</c>. Maps to <c>addEventListener</c>.</summary>
    void AddEventListener(string type, Action listener);

    /// <summary>Removes a listener. Maps to <c>removeEventListener</c>.</summary>
    void RemoveEventListener(string type, Action listener);
}

/// <summary>A set of tracks. Stands in for the browser <c>MediaStream</c>.</summary>
public interface IRealtimeMediaStream
{
    /// <summary>All tracks. Maps to <c>getTracks</c>.</summary>
    IReadOnlyList<IRealtimeMediaStreamTrack> GetTracks();

    /// <summary>The audio tracks. Maps to <c>getAudioTracks</c>.</summary>
    IReadOnlyList<IRealtimeMediaStreamTrack> GetAudioTracks();
}

/// <summary>The sender of a peer connection. Stands in for the browser <c>RTCRtpSender</c>.</summary>
public interface IRealtimeRtpSender
{
    /// <summary>The published track, or null. Maps to <c>track</c>.</summary>
    IRealtimeMediaStreamTrack? Track { get; }

    /// <summary>Replaces the published track. Maps to <c>replaceTrack</c>.</summary>
    Task ReplaceTrackAsync(IRealtimeMediaStreamTrack? track);
}

/// <summary>The state of a data channel. Maps to <c>RTCDataChannel.readyState</c>.</summary>
public enum RealtimeDataChannelState
{
    /// <summary>The channel is opening.</summary>
    Connecting,

    /// <summary>The channel is open.</summary>
    Open,

    /// <summary>The channel is closing.</summary>
    Closing,

    /// <summary>The channel is closed.</summary>
    Closed,
}

/// <summary>
/// A message received on a data channel: text, bytes or a <see cref="RealtimeBlob"/>. Stands in for the
/// <c>data</c> of a <c>MessageEvent</c>.
/// </summary>
public sealed class RealtimeDataChannelMessage
{
    private RealtimeDataChannelMessage(string? text, byte[]? bytes, RealtimeBlob? blob)
    {
        Text = text;
        Bytes = bytes;
        Blob = blob;
    }

    /// <summary>The text of a text message.</summary>
    public string? Text { get; }

    /// <summary>The bytes of a binary message.</summary>
    public byte[]? Bytes { get; }

    /// <summary>The blob of a binary message.</summary>
    public RealtimeBlob? Blob { get; }

    /// <summary>Creates a text message.</summary>
    public static RealtimeDataChannelMessage FromText(string text) =>
        new(text ?? throw new ArgumentNullException(nameof(text)), null, null);

    /// <summary>Creates a binary message.</summary>
    public static RealtimeDataChannelMessage FromBytes(byte[] bytes) =>
        new(null, bytes ?? throw new ArgumentNullException(nameof(bytes)), null);

    /// <summary>Creates a blob message.</summary>
    public static RealtimeDataChannelMessage FromBlob(RealtimeBlob blob) =>
        new(null, null, blob ?? throw new ArgumentNullException(nameof(blob)));
}

/// <summary>A data channel. Stands in for the browser <c>RTCDataChannel</c>.</summary>
public interface IRealtimeDataChannel
{
    /// <summary>The channel state. Maps to <c>readyState</c>.</summary>
    RealtimeDataChannelState ReadyState { get; }

    /// <summary>The bytes queued for sending. Maps to <c>bufferedAmount</c>.</summary>
    long BufferedAmount { get; }

    /// <summary>Called when the channel opens. Maps to <c>onopen</c>.</summary>
    Action? OnOpen { get; set; }

    /// <summary>Called when the channel closes. Maps to <c>onclose</c>.</summary>
    Action? OnClose { get; set; }

    /// <summary>Called when the channel fails. Maps to <c>onerror</c>.</summary>
    Action? OnError { get; set; }

    /// <summary>Called for each message. Maps to <c>onmessage</c>.</summary>
    Action<RealtimeDataChannelMessage>? OnMessage { get; set; }

    /// <summary>Sends a text message. Maps to <c>send</c>.</summary>
    void Send(string data);

    /// <summary>Closes the channel. Maps to <c>close</c>.</summary>
    void Close();
}

/// <summary>The state of a peer connection. Maps to <c>RTCPeerConnection.connectionState</c>.</summary>
public enum RealtimePeerConnectionState
{
    /// <summary>The connection is new.</summary>
    New,

    /// <summary>The connection is connecting.</summary>
    Connecting,

    /// <summary>The connection is connected.</summary>
    Connected,

    /// <summary>The connection lost its transport and may recover.</summary>
    Disconnected,

    /// <summary>The connection failed.</summary>
    Failed,

    /// <summary>The connection is closed.</summary>
    Closed,
}

/// <summary>The ICE state of a peer connection. Maps to <c>RTCPeerConnection.iceConnectionState</c>.</summary>
public enum RealtimeIceConnectionState
{
    /// <summary>The ICE agent is new.</summary>
    New,

    /// <summary>The ICE agent is checking candidates.</summary>
    Checking,

    /// <summary>The ICE agent is connected.</summary>
    Connected,

    /// <summary>The ICE agent completed.</summary>
    Completed,

    /// <summary>The ICE agent failed.</summary>
    Failed,

    /// <summary>The ICE agent lost the connection.</summary>
    Disconnected,

    /// <summary>The ICE agent is closed.</summary>
    Closed,
}

/// <summary>The ICE gathering state. Maps to <c>RTCPeerConnection.iceGatheringState</c>.</summary>
public enum RealtimeIceGatheringState
{
    /// <summary>Gathering has not started.</summary>
    New,

    /// <summary>Gathering is in progress.</summary>
    Gathering,

    /// <summary>Gathering is complete.</summary>
    Complete,
}

/// <summary>A remote track. Maps to the <c>RTCTrackEvent</c> of <c>ontrack</c>.</summary>
public sealed class RealtimeTrackEvent
{
    /// <summary>Creates a track event.</summary>
    public RealtimeTrackEvent(
        IRealtimeMediaStreamTrack track,
        IReadOnlyList<IRealtimeMediaStream> streams
    )
    {
        Track = track ?? throw new ArgumentNullException(nameof(track));
        Streams = streams ?? throw new ArgumentNullException(nameof(streams));
    }

    /// <summary>The remote track.</summary>
    public IRealtimeMediaStreamTrack Track { get; }

    /// <summary>The streams the track belongs to.</summary>
    public IReadOnlyList<IRealtimeMediaStream> Streams { get; }
}

/// <summary>A peer connection. Stands in for the browser <c>RTCPeerConnection</c>.</summary>
public interface IRealtimePeerConnection
{
    /// <summary>The connection state. Maps to <c>connectionState</c>.</summary>
    RealtimePeerConnectionState ConnectionState { get; }

    /// <summary>The ICE state. Maps to <c>iceConnectionState</c>.</summary>
    RealtimeIceConnectionState IceConnectionState { get; }

    /// <summary>The ICE gathering state. Maps to <c>iceGatheringState</c>.</summary>
    RealtimeIceGatheringState IceGatheringState { get; }

    /// <summary>The SDP of the local description, or null. Maps to <c>localDescription.sdp</c>.</summary>
    string? LocalDescriptionSdp { get; }

    /// <summary>Called for each remote track. Maps to <c>ontrack</c>.</summary>
    Action<RealtimeTrackEvent>? OnTrack { get; set; }

    /// <summary>Called when the connection state changes. Maps to <c>onconnectionstatechange</c>.</summary>
    Action? OnConnectionStateChange { get; set; }

    /// <summary>Called when the ICE state changes. Maps to <c>oniceconnectionstatechange</c>.</summary>
    Action? OnIceConnectionStateChange { get; set; }

    /// <summary>Called when the ICE gathering state changes. Maps to <c>onicegatheringstatechange</c>.</summary>
    Action? OnIceGatheringStateChange { get; set; }

    /// <summary>Opens a data channel. Maps to <c>createDataChannel</c>.</summary>
    IRealtimeDataChannel CreateDataChannel(string label);

    /// <summary>Publishes a track. Maps to <c>addTrack</c>.</summary>
    IRealtimeRtpSender AddTrack(IRealtimeMediaStreamTrack track, IRealtimeMediaStream stream);

    /// <summary>
    /// Adds a send and receive audio transceiver and returns its sender. Maps to
    /// <c>addTransceiver('audio', { direction: 'sendrecv' }).sender</c>.
    /// </summary>
    IRealtimeRtpSender AddSendRecvAudioTransceiver();

    /// <summary>Creates an offer and returns its SDP. Maps to <c>createOffer</c>.</summary>
    Task<string> CreateOfferAsync();

    /// <summary>Sets the local offer. Maps to <c>setLocalDescription</c>.</summary>
    Task SetLocalDescriptionAsync(string offerSdp);

    /// <summary>Sets the remote answer. Maps to <c>setRemoteDescription({ type: 'answer', sdp })</c>.</summary>
    Task SetRemoteDescriptionAsync(string answerSdp);

    /// <summary>Closes the connection. Maps to <c>close</c>.</summary>
    void Close();
}

/// <summary>The audio output. Stands in for the browser <c>HTMLAudioElement</c>.</summary>
public interface IRealtimeAudioElement
{
    /// <summary>Whether playback starts on its own. Maps to <c>autoplay</c>.</summary>
    bool Autoplay { get; set; }

    /// <summary>The played stream. Maps to <c>srcObject</c>.</summary>
    IRealtimeMediaStream? SrcObject { get; set; }

    /// <summary>Called when playback starts. Maps to <c>onplaying</c>.</summary>
    Action? OnPlaying { get; set; }

    /// <summary>Called when playback pauses. Maps to <c>onpause</c>.</summary>
    Action? OnPause { get; set; }

    /// <summary>Called when playback ends. Maps to <c>onended</c>.</summary>
    Action? OnEnded { get; set; }

    /// <summary>Called when playback waits for data. Maps to <c>onwaiting</c>.</summary>
    Action? OnWaiting { get; set; }

    /// <summary>Starts playback. Maps to <c>play</c>.</summary>
    Task PlayAsync();

    /// <summary>Pauses playback. Maps to <c>pause</c>.</summary>
    void Pause();
}

/// <summary>
/// The browser APIs <see cref="BrowserRealtimeWebRTC"/> uses: <c>RTCPeerConnection</c>,
/// <c>navigator.mediaDevices.getUserMedia</c>, the audio element and <c>fetch</c>. They have no .NET counterpart, so
/// the host supplies them.
/// </summary>
public sealed class RealtimeWebRTCEnvironment
{
    private static readonly HttpClient s_httpClient = new();

    /// <summary>Creates the environment.</summary>
    public RealtimeWebRTCEnvironment(
        Func<IRealtimePeerConnection> createPeerConnection,
        Func<Task<IRealtimeMediaStream>> getUserMediaAsync,
        Func<IRealtimeAudioElement> createAudioElement,
        Func<IReadOnlyList<IRealtimeMediaStreamTrack>, IRealtimeMediaStream> createMediaStream
    )
    {
        CreatePeerConnection = createPeerConnection
            ?? throw new ArgumentNullException(nameof(createPeerConnection));
        GetUserMediaAsync = getUserMediaAsync
            ?? throw new ArgumentNullException(nameof(getUserMediaAsync));
        CreateAudioElement = createAudioElement
            ?? throw new ArgumentNullException(nameof(createAudioElement));
        CreateMediaStream = createMediaStream
            ?? throw new ArgumentNullException(nameof(createMediaStream));
    }

    /// <summary>Creates a peer connection. Maps to <c>new RTCPeerConnection()</c>.</summary>
    public Func<IRealtimePeerConnection> CreatePeerConnection { get; }

    /// <summary>Opens the microphone. Maps to <c>navigator.mediaDevices.getUserMedia({ audio: true })</c>.</summary>
    public Func<Task<IRealtimeMediaStream>> GetUserMediaAsync { get; }

    /// <summary>Creates the audio output. Maps to <c>document.createElement('audio')</c>.</summary>
    public Func<IRealtimeAudioElement> CreateAudioElement { get; }

    /// <summary>Wraps a remote track in a stream. Maps to <c>new MediaStream([track])</c>.</summary>
    public Func<
        IReadOnlyList<IRealtimeMediaStreamTrack>,
        IRealtimeMediaStream
    > CreateMediaStream { get; }

    /// <summary>Sends the session request. Maps to <c>fetch</c>. Defaults to a shared <see cref="HttpClient"/>.</summary>
    public Func<
        HttpRequestMessage,
        CancellationToken,
        Task<HttpResponseMessage>
    >? SendAsync { get; init; }

    internal Task<HttpResponseMessage> Send(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    ) =>
        SendAsync != null
            ? SendAsync(request, cancellationToken)
            : s_httpClient.SendAsync(
                request,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken
            );
}
