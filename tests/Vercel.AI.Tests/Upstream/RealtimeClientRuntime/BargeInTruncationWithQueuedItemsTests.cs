// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Text;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.RealtimeFixtures;

namespace Vercel.AI.Tests.Upstream.RealtimeClientRuntime;

/// <summary>
/// Port of <c>realtime-client-runtime.test.ts</c> &gt; <c>client-delegation runtime correctness</c> &gt;
/// <c>barge-in truncation with queued items</c>.
/// </summary>
public sealed class BargeInTruncationWithQueuedItemsTests : IDisposable
{
    private const string Prefix =
        "packages/ai/src/realtime/realtime-client-runtime.test.ts::client-delegation runtime correctness::barge-in truncation with queued items::";

    private const string Commit = "ac22e592ff7e0a92797f8054d2ff5d8cccb5d3a9";

    private static readonly TimeSpan s_timeout = TimeSpan.FromSeconds(10);

    private readonly LiveBrowser _browser = new();
    private readonly List<Session> _sessions = [];

    // One release for each server event the session has handled.
    private readonly SemaphoreSlim _handled = new(0);

    public BargeInTruncationWithQueuedItemsTests()
    {
        _browser.Fetch = _ =>
            Task.FromResult(
                new HttpResponseMessage(System.Net.HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        """{"token":"secret","url":"wss://provider.test"}""",
                        Encoding.UTF8,
                        new MediaTypeHeaderValue("application/json")
                    ),
                }
            );
    }

    public void Dispose()
    {
        foreach (var session in _sessions)
        {
            session.Dispose();
        }

        _handled.Dispose();
    }

    [Fact]
    [UpstreamTest(
        Prefix + "truncates the answer at its own offset when interrupted near its end",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Truncates_the_answer_at_its_own_offset_when_interrupted_near_its_end()
    {
        var (_, playback, errors) = await Setup();
        await AudioDelta("preamble", 1.5);
        await AudioDelta("answer", 12.95);
        playback.CurrentTime = 1.5 + 12.457;
        await Emit("""{"type":"speech-started","raw":{}}""");
        await AssertTruncate("answer", 12457);
        Assert.Empty(errors);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "truncates the item that is playing, not the most recently received one",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Truncates_the_item_that_is_playing_not_the_most_recently_received_one()
    {
        var (_, playback, _) = await Setup();
        await AudioDelta("preamble", 1.5);
        await AudioDelta("answer", 12.95);
        playback.CurrentTime = 1;
        await Emit("""{"type":"speech-started","raw":{}}""");
        await AssertTruncate("preamble", 1000);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "accumulates the offset across chunks of the playing item only",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Accumulates_the_offset_across_chunks_of_the_playing_item_only()
    {
        var (_, playback, _) = await Setup();
        await AudioDelta("preamble", 1.5);
        for (var index = 0; index < 4; index++)
        {
            await AudioDelta("answer", 1);
        }

        playback.CurrentTime = 1.5 + 2.5;
        await Emit("""{"type":"speech-started","raw":{}}""");
        await AssertTruncate("answer", 2500);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "keeps the item offset when playback underruns mid-item",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Keeps_the_item_offset_when_playback_underruns_mid_item()
    {
        var (_, playback, _) = await Setup();
        await AudioDelta("answer", 1);
        playback.CurrentTime = 1.2;
        playback.Sources[0].OnEnded?.Invoke();
        await AudioDelta("answer", 1);
        Assert.Equal(1.2, playback.Sources[1].StartTimes[0]);
        playback.CurrentTime = 1.7;
        await Emit("""{"type":"speech-started","raw":{}}""");
        await AssertTruncate("answer", 1500);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "never truncates past the end of an item whose length is not whole milliseconds",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Never_truncates_past_the_end_of_an_item_whose_length_is_not_whole_milliseconds()
    {
        var (_, playback, errors) = await Setup();
        // 24013 samples at 24 kHz is 1000.54 ms; rounding would report 1001 ms.
        await AudioDelta("answer", 24013d / 24000);
        // Playback finished on the audio thread, but `ended` has not fired yet.
        playback.CurrentTime = 1.05;
        await Emit("""{"type":"speech-started","raw":{}}""");
        await AssertTruncate("answer", 1000);
        Assert.Empty(errors);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "truncates the next item at zero when the previous one ended marginally early",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Truncates_the_next_item_at_zero_when_the_previous_one_ended_marginally_early()
    {
        var (_, playback, _) = await Setup();
        await AudioDelta("preamble", 1);
        playback.CurrentTime = 0.999;
        playback.Sources[0].OnEnded?.Invoke();
        await AudioDelta("answer", 1);
        Assert.Equal(1d, playback.Sources[1].StartTimes[0]);
        await Emit("""{"type":"speech-started","raw":{}}""");
        await AssertTruncate("answer", 0);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "detaches a source stopped by a listener reacting to playback starting",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Detaches_a_source_stopped_by_a_listener_reacting_to_playback_starting()
    {
        var (session, playback, _) = await Setup();
        session.OnPublish = key =>
        {
            if (key == "isPlaying" && session.Snapshot.IsPlaying)
            {
                session.StopPlayback();
            }
        };
        await AudioDelta("answer", 1);
        Assert.Equal(1, playback.Sources[0].StopCount);
        Assert.Null(playback.Sources[0].OnEnded);
    }

    // The session sends the truncation from its outgoing queue, after it has handled the event.
    private async Task AssertTruncate(string itemId, int audioEndMs)
    {
        var sent = _browser.Socket.Sent;
        string Last()
        {
            lock (sent)
            {
                return sent.LastOrDefault()?.ToJsonString() ?? string.Empty;
            }
        }

        var timeout = Stopwatch.StartNew();
        while (
            !Last().Contains("conversation-item-truncate", StringComparison.Ordinal)
            && timeout.Elapsed < s_timeout
        )
        {
            await Task.Delay(10);
        }

        Assert.Equal(
            $$"""{"type":"conversation-item-truncate","itemId":"{{itemId}}","contentIndex":0,"audioEndMs":{{audioEndMs}}}""",
            Last()
        );
    }

    private Task AudioDelta(string itemId, double seconds)
    {
        var samples = (int)Math.Round(seconds * 24000, MidpointRounding.AwayFromZero);
        var delta = AudioUtils.EncodeRealtimeAudio(new float[samples]);
        return Emit(
            $$$"""{"type":"audio-delta","responseId":"response","itemId":"{{{itemId}}}","delta":"{{{delta}}}","raw":{}}"""
        );
    }

    private async Task Emit(string json)
    {
        _browser.Socket.Receive(json);
        // Upstream's flushEvents drains the microtasks. Here the event queue runs on the thread pool.
        Assert.True(await _handled.WaitAsync(s_timeout), "The session did not handle the event");
    }

    private async Task<(
        Session Session,
        FakeLiveAudioContext Playback,
        ConcurrentQueue<Exception> Errors
    )> Setup()
    {
        var errors = new ConcurrentQueue<Exception>();
        var model = FakeRealtimeModel.Live();
        model.Capabilities = null;
        model.SerializeClientEventHandler = clientEvent =>
            Task.FromResult(FakeLiveSerializer.Serialize(clientEvent));
        model.GetWebSocketConfigHandler = (_, url) => new RealtimeModelV4WebSocketConfig(url);
        var session = new Session(
            new RealtimeSessionOptions(model, new RealtimeSessionApi { Token = "/token" })
            {
                OnError = errors.Enqueue,
                OnEvent = _ => _handled.Release(),
                HttpClient = _browser.CreateHttpClient(),
                AudioEnvironment = _browser.Environment,
                CreateWebSocket = _browser.CreateWebSocket,
            }
        );
        _sessions.Add(session);
        await session.Connect(new RealtimeConnectOptions { Capture = false });
        _browser.Socket.Open();
        await Emit("""{"type":"session-created","sessionId":"legacy","raw":{}}""");
        var playback = _browser.Contexts[0];
        playback.State = RealtimeAudioContextState.Running;
        return (session, playback, errors);
    }

    private sealed class Session(RealtimeSessionOptions options) : AbstractRealtimeSession(options)
    {
        public Action<string>? OnPublish { get; set; }

        public RealtimeState Snapshot => State;

        protected override void SetState(string key, object? value) => OnPublish?.Invoke(key);
    }
}
