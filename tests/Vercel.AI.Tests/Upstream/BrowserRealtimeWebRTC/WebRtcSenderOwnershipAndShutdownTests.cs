// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.RealtimeFixtures;
using Transport = Vercel.AI.BrowserRealtimeWebRTC;

namespace Vercel.AI.Tests.Upstream.BrowserRealtimeWebRTC;

/// <summary>Port of <c>browser-realtime-webrtc.test.ts</c> &gt; <c>WebRTC sender ownership and shutdown</c>.</summary>
public sealed class WebRtcSenderOwnershipAndShutdownTests : IDisposable
{
    private const string Prefix =
        "packages/ai/src/realtime/browser-realtime-webrtc.test.ts::WebRTC sender ownership and shutdown::";

    private readonly FakeBrowser _browser = new();
    private readonly List<Transport> _transports = [];

    public void Dispose()
    {
        foreach (var transport in _transports)
        {
            transport.Dispose();
        }
    }

    private sealed class BlockedBlob(Task<string> text) : RealtimeBlob
    {
        public override Task<string> TextAsync() => text;
    }

    private sealed class BodyStream : Stream
    {
        private readonly byte[] _data;
        private int _position;

        public BodyStream(byte[] data)
        {
            _data = data;
        }

        /// <summary>Whether the remaining body was cancelled (the stream disposed).</summary>
        public bool Cancelled { get; private set; }

        public override bool CanRead => true;

        public override bool CanSeek => false;

        public override bool CanWrite => false;

        public override long Length => throw new NotSupportedException();

        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            var read = Math.Min(count, _data.Length - _position);
            Array.Copy(_data, _position, buffer, offset, read);
            _position += read;
            return read;
        }

        public override void Flush() { }

        public override long Seek(long offset, SeekOrigin origin) =>
            throw new NotSupportedException();

        public override void SetLength(long value) => throw new NotSupportedException();

        public override void Write(byte[] buffer, int offset, int count) =>
            throw new NotSupportedException();

        protected override void Dispose(bool disposing)
        {
            Cancelled = true;
            base.Dispose(disposing);
        }
    }

    private sealed class Callbacks
    {
        public ConcurrentQueue<bool> Capturing { get; } = new();

        public ConcurrentQueue<Exception?> Closed { get; } = new();

        public ConcurrentQueue<Exception> Errors { get; } = new();

        public ConcurrentQueue<RealtimeModelV4ServerEvent> Events { get; } = new();

        public int ClosingCount;

        public Action<bool>? OnCapturingHook { get; set; }

        public Action? OnClosingHook { get; set; }

        public Transport Rtc { get; set; } = null!;

        public void ClearCapturing() => Capturing.Clear();
    }

    private Callbacks Create(FakeRealtimeModel? model = null)
    {
        var callbacks = new Callbacks();
        callbacks.Rtc = new Transport(
            new BrowserRealtimeWebRTCOptions(
                model ?? new FakeRealtimeModel(),
                e =>
                {
                    callbacks.Events.Enqueue(e);
                    return Task.CompletedTask;
                },
                callbacks.Errors.Enqueue,
                callbacks.Closed.Enqueue,
                value =>
                {
                    callbacks.Capturing.Enqueue(value);
                    callbacks.OnCapturingHook?.Invoke(value);
                },
                _ => { },
                _browser.Environment
            )
            {
                OnClosing = () =>
                {
                    Interlocked.Increment(ref callbacks.ClosingCount);
                    callbacks.OnClosingHook?.Invoke();
                },
            }
        );
        _transports.Add(callbacks.Rtc);
        return callbacks;
    }

    private static BrowserRealtimeWebRTCConnectOptions Setup(
        bool capture = true,
        IRealtimeMediaStream? stream = null
    ) => new("/api/session", 1_000) { Capture = capture, Stream = stream };

    private static Task Flush() => FakeRealtime.FlushEvents();

    private static IRealtimeMediaStreamTrack?[] Calls(FakePeerConnection pc)
    {
        lock (pc.Sender.ReplaceTrackCalls)
        {
            return [.. pc.Sender.ReplaceTrackCalls];
        }
    }

    [Fact]
    [UpstreamTest(
        Prefix + "serializes stop behind an in-flight attachment and fences the stale start",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Serializes_stop_behind_an_in_flight_attachment_and_fences_the_stale_start()
    {
        var c = Create();
        await c.Rtc.ConnectAsync(Setup(capture: false));
        var pc = _browser.Instances[0];
        var attached = FakeRealtime.Deferred<bool>();
        var replace = pc.Sender.ReplaceTrackImplementation;
        pc.Sender.ReplaceTrackImplementation = async track =>
        {
            if (track != null)
            {
                await attached.Task;
            }

            await replace(track);
        };
        var starting = c.Rtc.StartCaptureAsync(_browser.Stream);
        await Flush();
        Assert.Same(_browser.Track, Calls(pc)[^1]);
        c.ClearCapturing();
        var stopping = c.Rtc.StopCaptureAsync();
        await Flush();
        Assert.Equal(2, Calls(pc).Length);
        Assert.Empty(c.Capturing);
        attached.SetResult(true);
        await Task.WhenAll(starting, stopping);
        Assert.Null(pc.Sender.Track);
        Assert.Equal([false], c.Capturing.ToArray());
        Assert.Equal(0, _browser.Track.StopCount);
        Assert.True(_browser.Track.Enabled);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "keeps capture published until detach completes and queues a newer start behind it",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Keeps_capture_published_until_detach_completes_and_queues_a_newer_start_behind_it()
    {
        var c = Create();
        await c.Rtc.ConnectAsync(Setup(stream: _browser.Stream));
        var pc = _browser.Instances[0];
        var detached = FakeRealtime.Deferred<bool>();
        pc.Sender.ReplaceTrackOnce(async track =>
        {
            await detached.Task;
            pc.Sender.Track = track;
        });
        c.ClearCapturing();
        var stopping = c.Rtc.StopCaptureAsync();
        var next = new FakeStream();
        var starting = c.Rtc.StartCaptureAsync(next);
        await Flush();
        Assert.Equal([null], Calls(pc).Select(t => (object?)t).ToArray());
        Assert.Same(_browser.Track, pc.Sender.Track);
        Assert.Empty(c.Capturing);
        detached.SetResult(true);
        await Task.WhenAll(stopping, starting);
        Assert.Same(next.Track, pc.Sender.Track);
        Assert.Equal([false, true], c.Capturing.ToArray());
        Assert.Equal(0, _browser.Track.StopCount);
        Assert.Equal(0, next.Track.StopCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "detaches an obsolete attachment before attaching the latest requested microphone",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Detaches_an_obsolete_attachment_before_attaching_the_latest_requested_microphone()
    {
        var c = Create();
        await c.Rtc.ConnectAsync(Setup(capture: false));
        var pc = _browser.Instances[0];
        var attached = FakeRealtime.Deferred<bool>();
        var replace = pc.Sender.ReplaceTrackImplementation;
        pc.Sender.ReplaceTrackImplementation = async track =>
        {
            if (ReferenceEquals(track, _browser.Track))
            {
                await attached.Task;
            }

            await replace(track);
        };
        var first = c.Rtc.StartCaptureAsync(_browser.Stream);
        await Flush();
        c.ClearCapturing();
        var next = new FakeStream();
        var second = c.Rtc.StartCaptureAsync(next);
        await Flush();
        Assert.Equal(2, Calls(pc).Length);
        attached.SetResult(true);
        await Task.WhenAll(first, second);
        Assert.Equal(
            [null, _browser.Track, null, null, next.Track],
            Calls(pc).Select(t => (object?)t).ToArray()
        );
        Assert.Same(next.Track, pc.Sender.Track);
        Assert.Equal([false, true], c.Capturing.ToArray());
        Assert.Equal(0, _browser.Track.StopCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "does not wait for microphone permission to stop and releases a late owned stream",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_wait_for_microphone_permission_to_stop_and_releases_a_late_owned_stream()
    {
        var c = Create();
        await c.Rtc.ConnectAsync(Setup(capture: false));
        var media = new TaskCompletionSource<IRealtimeMediaStream>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        _browser.GetUserMediaOnce(media.Task);
        var starting = c.Rtc.StartCaptureAsync();
        // Wait until the capture actually reaches getUserMedia: a fixed flush can expire first on a
        // stalled runner, and then the stop below returns before the late stream is ever obtained.
        var waited = Stopwatch.StartNew();
        while (_browser.GetUserMediaCount == 0 && waited.Elapsed < TimeSpan.FromSeconds(10))
        {
            await Task.Delay(10);
        }

        Assert.Equal(1, _browser.GetUserMediaCount);
        await c.Rtc.StopCaptureAsync();
        media.SetResult(_browser.Stream);
        await starting;
        Assert.Equal(1, _browser.Track.StopCount);
        Assert.Null(_browser.Instances[0].Sender.Track);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "does not let an old attachment completion mutate a reconnected peer",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_let_an_old_attachment_completion_mutate_a_reconnected_peer()
    {
        var c = Create();
        await c.Rtc.ConnectAsync(Setup(capture: false));
        var old = _browser.Instances[0];
        var attached = FakeRealtime.Deferred<bool>();
        var replace = old.Sender.ReplaceTrackImplementation;
        old.Sender.ReplaceTrackImplementation = async track =>
        {
            if (track != null)
            {
                await attached.Task;
            }

            await replace(track);
        };
        var starting = c.Rtc.StartCaptureAsync(_browser.Stream);
        await Flush();
        var stopping = c.Rtc.StopCaptureAsync();
        var next = new FakeStream();
        await c.Rtc.ConnectAsync(Setup(stream: next));
        c.ClearCapturing();
        attached.SetResult(true);
        await Task.WhenAll(starting, stopping);
        Assert.Equal(1, old.CloseCount);
        Assert.Same(next.Track, _browser.Instances[1].Sender.Track);
        Assert.Empty(Calls(_browser.Instances[1]));
        Assert.Empty(c.Capturing);
        Assert.Equal(0, _browser.Track.StopCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "closes the peer on rejected detach before reporting stopped, without stopping borrowed tracks",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Closes_the_peer_on_rejected_detach_before_reporting_stopped_without_stopping_borrowed_tracks()
    {
        var c = Create();
        await c.Rtc.ConnectAsync(Setup(stream: _browser.Stream));
        var pc = _browser.Instances[0];
        var detached = FakeRealtime.Deferred<bool>();
        pc.Sender.ReplaceTrackOnce(async _ =>
        {
            await detached.Task;
            throw new InvalidOperationException("detach rejected");
        });
        c.ClearCapturing();
        var stoppedPeerStates = new ConcurrentQueue<RealtimePeerConnectionState>();
        c.OnCapturingHook = value =>
        {
            if (!value)
            {
                stoppedPeerStates.Enqueue(pc.ConnectionState);
            }
        };
        var stopping = c.Rtc.StopCaptureAsync();
        await Flush();
        Assert.Empty(c.Capturing);
        detached.SetResult(true);
        await stopping;
        await Flush();
        Assert.Equal(1, pc.CloseCount);
        Assert.NotEmpty(stoppedPeerStates);
        Assert.All(stoppedPeerStates, state =>
            Assert.Equal(RealtimePeerConnectionState.Closed, state)
        );
        Assert.Equal(0, _browser.Track.StopCount);
        Assert.True(_browser.Track.Enabled);
        Assert.Equal(1, c.ClosingCount);
        Assert.Equal("detach rejected", Assert.Single(c.Errors).Message);
    }

    [Theory]
    [InlineData("data-channel")]
    [InlineData("ice")]
    [UpstreamTest(
        Prefix
            + "establishes %s drain semantics before capture callbacks and retains queued terminal usage",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Establishes_drain_semantics_before_capture_callbacks_and_retains_queued_terminal_usage(
        string cause
    )
    {
        var c = Create();
        await c.Rtc.ConnectAsync(Setup(stream: _browser.Stream));
        var pc = _browser.Instances[0];
        var terminal = FakeRealtime.Deferred<string>();
        pc.Dc.OnMessage?.Invoke(
            RealtimeDataChannelMessage.FromBlob(new BlockedBlob(terminal.Task))
        );
        c.ClearCapturing();
        Task? drain = null;
        var failures = new ConcurrentQueue<Exception>();
        c.OnClosingHook = () =>
        {
            try
            {
                Assert.Empty(c.Capturing);
                Assert.ThrowsAny<Exception>(() =>
                {
                    _ = c.Rtc.SendEventAsync(new RealtimeModelV4ClientEvent("input-audio-mute"));
                });
                drain = c.Rtc.FinishAsync();
            }
            catch (Exception error)
            {
                failures.Enqueue(error);
            }
        };
        if (cause == "data-channel")
        {
            pc.Dc.Close();
        }
        else
        {
            pc.IceConnectionState = RealtimeIceConnectionState.Failed;
            pc.OnIceConnectionStateChange?.Invoke();
        }

        Assert.Empty(failures);
        Assert.Equal(1, c.ClosingCount);
        Assert.Equal(cause == "ice" ? 1 : 0, c.Errors.Count);
        if (cause == "ice")
        {
            Assert.Equal("Realtime ICE connection failed", Assert.Single(c.Errors).Message);
        }

        Assert.NotNull(drain);
        await Flush();
        Assert.Empty(c.Closed);
        terminal.SetResult("{\"type\":\"session-closed\",\"usage\":{\"seconds\":9},\"raw\":{}}");
        await drain!;
        await Flush();
        var received = Assert.Single(c.Events, e => e.Type == "session-closed");
        Assert.Equal(9, received.Usage!.Seconds);
        Assert.Single(c.Closed);
        Assert.Equal(0, _browser.Track.StopCount);
    }

    [Theory]
    [InlineData("data-channel")]
    [InlineData("ice")]
    [UpstreamTest(
        Prefix + "fences teardown when the %s closing callback reconnects",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Fences_teardown_when_the_closing_callback_reconnects(string cause)
    {
        var c = Create();
        await c.Rtc.ConnectAsync(Setup(stream: _browser.Stream));
        var pc = _browser.Instances[0];
        var next = new FakeStream();
        Task? reconnecting = null;
        c.OnClosingHook = () =>
        {
            c.OnClosingHook = null;
            reconnecting = c.Rtc.ConnectAsync(Setup(stream: next));
        };
        if (cause == "data-channel")
        {
            pc.Dc.Close();
        }
        else
        {
            pc.IceConnectionState = RealtimeIceConnectionState.Failed;
            pc.OnIceConnectionStateChange?.Invoke();
        }

        await reconnecting!;
        await Flush();
        Assert.Equal(1, pc.CloseCount);
        Assert.Equal(0, _browser.Instances[1].CloseCount);
        Assert.Same(next.Track, _browser.Instances[1].Sender.Track);
        Assert.Equal(0, next.Track.StopCount);
    }

    [Theory]
    [InlineData("{\"sdp\":\"\",\"sessionId\":\"session-1\"}")]
    [InlineData("{\"sdp\":\" \\r\\n\\t\",\"sessionId\":\"session-1\"}")]
    [InlineData("{\"sdp\":\"remote-answer\",\"sessionId\":\"\"}")]
    [InlineData("{\"sdp\":\"remote-answer\",\"sessionId\":\" \\t \"}")]
    [InlineData("{\"sdp\":null,\"sessionId\":\"session-1\"}")]
    [InlineData("{\"sdp\":\"remote-answer\",\"sessionId\":42}")]
    [UpstreamTest(
        Prefix + "rejects an invalid SDP setup answer %j before negotiation",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rejects_an_invalid_SDP_setup_answer_before_negotiation(string answer)
    {
        var c = Create();
        _browser.FetchOnce(FakeBrowser.JsonResponse(answer));
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            c.Rtc.ConnectAsync(Setup())
        );
        Assert.Contains("Invalid realtime session answer", error.Message);
        Assert.Empty(_browser.Instances[0].RemoteDescriptions);
        Assert.Equal(1, _browser.Instances[0].CloseCount);
        Assert.Equal(1, _browser.Track.StopCount);
    }

    [Theory]
    [InlineData("declared")]
    [InlineData("chunked")]
    [InlineData("understated")]
    [UpstreamTest(
        Prefix + "bounds a %s SDP response in bytes and cancels the remaining body",
        Coverage = UpstreamCoverage.Partial,
        Note = "Disposing a Stream is idempotent, so the test checks that the body was cancelled, not that it was cancelled exactly once."
    )]
    public async Task Bounds_an_SDP_response_in_bytes_and_cancels_the_remaining_body(string size)
    {
        var c = Create();
        var body = new BodyStream([
            .. Encoding.UTF8.GetBytes(new string('é', 512 * 1024)),
            .. Encoding.UTF8.GetBytes("x"),
        ]);
        var content = new StreamContent(body);
        if (size != "chunked")
        {
            content.Headers.ContentLength = size == "declared" ? 1048577 : 1;
        }

        _browser.FetchOnce(
            new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = content }
        );
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            c.Rtc.ConnectAsync(Setup())
        );
        Assert.Contains("answer exceeds the 1 MiB limit", error.Message);
        Assert.True(body.Cancelled);
        Assert.Empty(_browser.Instances[0].RemoteDescriptions);
        Assert.Equal(1, _browser.Track.StopCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "preserves SDP whitespace after validating nonempty trimmed fields",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Preserves_SDP_whitespace_after_validating_nonempty_trimmed_fields()
    {
        var c = Create();
        const string sdp = "v=0\r\ns=-\r\n";
        _browser.FetchOnce(
            FakeBrowser.JsonResponse(
                new JsonObject { ["sdp"] = sdp, ["sessionId"] = " session-1 " }.ToJsonString()
            )
        );
        await c.Rtc.ConnectAsync(Setup(capture: false));
        Assert.Equal([sdp], _browser.Instances[0].RemoteDescriptions);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "preserves the RTC buffer policy independently of the new Live WSS wire caps",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Preserves_the_RTC_buffer_policy_independently_of_the_new_Live_WSS_wire_caps()
    {
        var model = new FakeRealtimeModel
        {
            SerializeClientEventHandler = clientEvent =>
                Task.FromResult<JsonNode?>(
                    new JsonObject
                    {
                        ["type"] = clientEvent.Type,
                        ["content"] = clientEvent.Content,
                        ["delegationId"] = clientEvent.DelegationId,
                    }
                ),
        };
        var c = Create(model);
        await c.Rtc.ConnectAsync(Setup(capture: false));
        var pc = _browser.Instances[0];
        var content = new string('é', 128 * 1024);
        var clientEvent = new RealtimeModelV4ClientEvent("context-append")
        {
            Content = content,
            DelegationId = null,
        };
        var expected = new JsonObject
        {
            ["type"] = "context-append",
            ["content"] = content,
            ["delegationId"] = null,
        };
        pc.Dc.BufferedAmount = 1024 * 1024;
        await c.Rtc.SendEventAsync(clientEvent);
        Assert.True(JsonNode.DeepEquals(expected, Assert.Single(pc.Dc.Sent)));
        pc.Dc.BufferedAmount++;
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            c.Rtc.SendEventAsync(clientEvent)
        );
        Assert.Contains("Realtime data channel buffer is full", error.Message);
        Assert.Single(pc.Dc.Sent);
        Assert.Empty(c.Closed);
        Assert.Equal(0, pc.CloseCount);
    }
}
