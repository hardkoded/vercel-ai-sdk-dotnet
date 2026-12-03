// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using System.Text.Json.Nodes;
using Vercel.AI.Ui;
using static Vercel.AI.Tests.Upstream.Chat.ChatTestHelpers;

namespace Vercel.AI.Tests.Upstream.Chat;

public sealed class SendHandleAStopAndAnAbortedResponseStreamTests : IAsyncLifetime
{
    private const string Prefix =
        "packages/ai/src/ui/chat.test.ts::Chat > send handle a stop and an aborted response stream::";

    private TestChat _chat = null!;
    private ChatOnFinishOptions? _onFinishArgs;
    private bool _isAborted;
    private ChatStatus _statusAfterStop;
    private bool _onFinishCalledAfterStop;
    private Task _sendTask = Task.CompletedTask;

    public async Task InitializeAsync()
    {
        var responseStream = new ControlledChunkStream();
        responseStream.Enqueue(Json("""{"type":"start"}"""));
        responseStream.Enqueue(Json("""{"type":"start-step"}"""));
        responseStream.Enqueue(Json("""{"type":"text-start","id":"text-1"}"""));
        responseStream.Enqueue(Json("""{"type":"text-delta","id":"text-1","delta":"Hello"}"""));

        var finishPromise = new ResolvablePromise<bool>();
        _onFinishArgs = null;

        _chat = new TestChat(
            new ChatInit
            {
                Id = "123",
                GenerateId = MockId(),
                Transport = new FuncChatTransport
                {
                    SendMessages = options =>
                    {
                        options.AbortSignal?.AddAbortHandler(() =>
                        {
                            _isAborted = true;
                            responseStream.Error(new OperationCanceledException("Aborted"));
                        });
                        return Task.FromResult<IAsyncEnumerable<JsonObject>>(responseStream);
                    },
                    ReconnectToStream = _ => throw new InvalidOperationException("not implemented"),
                },
                OnFinish = args =>
                {
                    _onFinishArgs = args;
                    finishPromise.Resolve(true);
                },
            }
        );

        _sendTask = _chat.SendMessageAsync(new SendMessageInput { Text = "Hello, world!" });

        // wait until the stream is consumed before sending the error
        await WaitUntil(() => PartText(_chat.Messages, 1, 1) == "Hello");

        await _chat.StopAsync();
        _statusAfterStop = _chat.Status;
        _onFinishCalledAfterStop = _onFinishArgs != null;

        await WithTimeout(finishPromise.Promise);
    }

    public async Task DisposeAsync() => await _sendTask;

    [Fact]
    [UpstreamTest(Prefix + "should have been aborted", Coverage = UpstreamCoverage.Covered)]
    public void Should_have_been_aborted()
    {
        Assert.True(_isAborted);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should finish the request pipeline before stop resolves",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_finish_the_request_pipeline_before_stop_resolves()
    {
        Assert.Equal(ChatStatus.Ready, _statusAfterStop);
        Assert.True(_onFinishCalledAfterStop);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should call onFinish with message and messages",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_call_onFinish_with_message_and_messages()
    {
        var args = _onFinishArgs!;
        var argsJson = new JsonObject
        {
            ["isAbort"] = args.IsAbort,
            ["isDisconnect"] = args.IsDisconnect,
            ["isError"] = args.IsError,
            ["message"] = ToJson(args.Message),
            ["messages"] = ToJson(args.Messages),
        };
        if (args.FinishReason != null)
        {
            argsJson["finishReason"] = args.FinishReason;
        }

        AssertJson(
            """
            [
              {
                "isAbort": true,
                "isDisconnect": false,
                "isError": false,
                "message": {
                  "id": "id-1",
                  "parts": [
                    { "type": "step-start" },
                    { "state": "streaming", "text": "Hello", "type": "text" }
                  ],
                  "role": "assistant"
                },
                "messages": [
                  {
                    "id": "id-0",
                    "parts": [ { "text": "Hello, world!", "type": "text" } ],
                    "role": "user"
                  },
                  {
                    "id": "id-1",
                    "parts": [
                      { "type": "step-start" },
                      { "state": "streaming", "text": "Hello", "type": "text" }
                    ],
                    "role": "assistant"
                  }
                ]
              }
            ]
            """,
            new JsonArray(argsJson)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should return the correct final messages",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_return_the_correct_final_messages()
    {
        AssertJson(
            """
            [
              {
                "id": "id-0",
                "parts": [ { "text": "Hello, world!", "type": "text" } ],
                "role": "user"
              },
              {
                "id": "id-1",
                "parts": [
                  { "type": "step-start" },
                  { "state": "streaming", "text": "Hello", "type": "text" }
                ],
                "role": "assistant"
              }
            ]
            """,
            ToJson(_chat.Messages)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should update the messages during the streaming",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_update_the_messages_during_the_streaming()
    {
        AssertJson(
            """
            [
              [],
              [
                {
                  "id": "id-0",
                  "parts": [ { "text": "Hello, world!", "type": "text" } ],
                  "role": "user"
                }
              ],
              [
                {
                  "id": "id-0",
                  "parts": [ { "text": "Hello, world!", "type": "text" } ],
                  "role": "user"
                },
                {
                  "id": "id-1",
                  "parts": [
                    { "type": "step-start" },
                    { "state": "streaming", "text": "", "type": "text" }
                  ],
                  "role": "assistant"
                }
              ],
              [
                {
                  "id": "id-0",
                  "parts": [ { "text": "Hello, world!", "type": "text" } ],
                  "role": "user"
                },
                {
                  "id": "id-1",
                  "parts": [
                    { "type": "step-start" },
                    { "state": "streaming", "text": "Hello", "type": "text" }
                  ],
                  "role": "assistant"
                }
              ]
            ]
            """,
            new JsonArray([.. _chat.History.Select(messages => (JsonNode?)ToJson(messages))])
        );
    }

    private static string? PartText(IReadOnlyList<UIMessage> messages, int message, int part) =>
        messages.Count > message
        && messages[message].Parts.Count > part
        && messages[message].Parts[part] is TextUIPart text
            ? text.Text
            : null;

    private static async Task WaitUntil(Func<bool> condition)
    {
        var stopwatch = Stopwatch.StartNew();
        while (!condition())
        {
            Assert.True(stopwatch.ElapsedMilliseconds < 10000, "Timed out waiting for the stream.");
            await Task.Delay(1);
        }
    }
}
