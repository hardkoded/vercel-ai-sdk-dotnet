// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.Meta.MetaRealtimeModel.MetaRealtimeTestSupport;

namespace Vercel.AI.Tests.Upstream.Meta.MetaRealtimeModel;

/// <summary>Port of <c>meta-realtime-model.test.ts</c> &gt; <c>MetaRealtimeModel &gt; server events</c>.</summary>
public sealed class ServerEventsTests
{
    private const string Id = Prefix + "server events::";

    private static string Wire(string type, string message) =>
        "{\"event_id\":\"evt-1\",\"type\":\""
        + type
        + "\",\"message\":{\"type\":\""
        + type
        + "\""
        + (message.Length == 0 ? string.Empty : "," + message)
        + "}}";

    public static IEnumerable<object[]> Cases() =>
        [
            [
                "session.created",
                Wire("session.created", "\"session\":{\"id\":\"sess-1\"}"),
                """{"type":"session-created","sessionId":"sess-1"}""",
            ],
            [
                "input_audio_buffer.committed",
                Wire(
                    "input_audio_buffer.committed",
                    "\"item_id\":\"msg-2\",\"previous_item_id\":\"msg-1\""
                ),
                """{"type":"audio-committed","itemId":"msg-2","previousItemId":"msg-1"}""",
            ],
            [
                "conversation.item.input_audio_transcription.completed",
                Wire(
                    "conversation.item.input_audio_transcription.completed",
                    "\"item_id\":\"msg-2\",\"transcript\":\"Hi there\""
                ),
                """{"type":"input-transcription-completed","itemId":"msg-2","transcript":"Hi there"}""",
            ],
            [
                "response.output_audio.delta",
                Wire(
                    "response.output_audio.delta",
                    "\"response_id\":\"resp-1\",\"item_id\":\"msg-3\",\"delta\":\"AAAA\""
                ),
                """{"type":"audio-delta","responseId":"resp-1","itemId":"msg-3","delta":"AAAA"}""",
            ],
            [
                "response.output_audio_transcript.done",
                Wire(
                    "response.output_audio_transcript.done",
                    "\"response_id\":\"resp-1\",\"item_id\":\"msg-3\",\"transcript\":\"Hello!\""
                ),
                """{"type":"audio-transcript-done","responseId":"resp-1","itemId":"msg-3","transcript":"Hello!"}""",
            ],
            [
                "response.done",
                Wire(
                    "response.done",
                    "\"response\":{\"id\":\"resp-1\",\"status\":\"cancelled\",\"usage\":{\"total_tokens\":688}}"
                ),
                """{"type":"response-done","responseId":"resp-1","status":"cancelled"}""",
            ],
            [
                "conversation.delegation.created",
                Wire("conversation.delegation.created", "\"delegation_id\":\"dlg_1\""),
                """{"type":"delegation-created","delegationId":"dlg_1"}""",
            ],
            [
                "delegation.response.done",
                Wire(
                    "delegation.response.done",
                    "\"delegation_id\":\"dlg_1\",\"status\":\"completed\",\"output_text\":\"It is sunny.\",\"usage\":{\"input_tokens\":36182,\"output_tokens\":2122}"
                ),
                """{"type":"custom","rawType":"delegation.response.done"}""",
            ],
            [
                "error",
                Wire(
                    "error",
                    "\"error\":{\"type\":\"invalid_request_error\",\"message\":\"Commit is not allowed with native_vad.\",\"event_id\":\"evt_commit_1\"}"
                ),
                """{"type":"error","message":"Commit is not allowed with native_vad.","code":"invalid_request_error","clientEventId":"evt_commit_1"}""",
            ],
            [
                "safety_violation",
                Wire("safety_violation", "\"violation_type\":\"PROMPT\""),
                """{"type":"custom","rawType":"safety_violation"}""",
            ],
        ];

    [Theory]
    [MemberData(nameof(Cases))]
    [UpstreamTest(Id + "parses $raw.type", Coverage = UpstreamCoverage.Covered, Commit = Commit)]
    public void Parses_raw_type(string name, string rawJson, string expectedJson)
    {
        using var document = JsonDocument.Parse(rawJson);

        var parsed = CreateModel().ParseServerEvent(document.RootElement);

        var actual = new JsonObject { ["type"] = parsed.Type };
        foreach (
            var (key, value) in new (string, string?)[]
            {
                ("sessionId", parsed.SessionId),
                ("responseId", parsed.ResponseId),
                ("itemId", parsed.ItemId),
                ("previousItemId", parsed.PreviousItemId),
                ("delta", parsed.Delta),
                ("transcript", parsed.Transcript),
                ("status", parsed.Status),
                ("message", parsed.Message),
                ("code", parsed.Code),
                ("clientEventId", parsed.ClientEventId),
                ("rawType", parsed.RawType),
                ("delegationId", parsed.DelegationId),
            }
        )
        {
            if (value != null)
            {
                actual[key] = value;
            }
        }

        AssertJson(expectedJson, actual);
        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(rawJson),
                JsonNode.Parse(parsed.Raw!.Value.GetRawText())
            )
        );
        Assert.Null(parsed.Usage);
        Assert.NotEmpty(name);
    }
}
