// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.Meta.MetaRealtimeModel.MetaRealtimeTestSupport;

namespace Vercel.AI.Tests.Upstream.Meta.MetaRealtimeModel;

/// <summary>Port of <c>meta-realtime-model.test.ts</c> &gt; <c>MetaRealtimeModel &gt; client events</c>.</summary>
public sealed class ClientEventsTests
{
    private const string Id = Prefix + "client events::";

    [Theory]
    [InlineData("input-audio-append")]
    [InlineData("input-audio-commit")]
    [InlineData("response-create")]
    [InlineData("response-cancel")]
    [InlineData("context-append")]
    [InlineData("context-append with delegation")]
    [UpstreamTest(
        Id + "serializes $event.type",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Serializes_event_type(string name)
    {
        var (clientEvent, expected) = name switch
        {
            "input-audio-append" => (
                new RealtimeModelV4ClientEvent("input-audio-append")
                {
                    Audio = "AAAA",
                    EventId = "e1",
                },
                """
                {"event_id":"e1","type":"input_audio_buffer.append",
                "message":{"type":"input_audio_buffer.append","audio":"AAAA"}}
                """
            ),
            "input-audio-commit" => (
                new RealtimeModelV4ClientEvent("input-audio-commit"),
                """
                {"type":"input_audio_buffer.commit","message":{"type":"input_audio_buffer.commit"}}
                """
            ),
            "response-create" => (
                new RealtimeModelV4ClientEvent("response-create"),
                """{"type":"response.create","message":{"type":"response.create"}}"""
            ),
            "response-cancel" => (
                new RealtimeModelV4ClientEvent("response-cancel"),
                """{"type":"response.cancel","message":{"type":"response.cancel"}}"""
            ),
            "context-append" => (
                new RealtimeModelV4ClientEvent("context-append")
                {
                    Content = "Greet the user.",
                    DelegationId = null,
                },
                """
                {"type":"conversation.item.create","message":{"type":"conversation.item.create",
                "item":{"type":"instruction","role":"developer",
                "content":[{"type":"input_text","text":"Greet the user."}]}}}
                """
            ),
            _ => (
                new RealtimeModelV4ClientEvent("context-append")
                {
                    Content = "It is sunny.",
                    DelegationId = "dlg_1",
                },
                """
                {"type":"conversation.item.create","message":{"type":"conversation.item.create",
                "item":{"type":"commentary","role":"delegation_output","delegation_id":"dlg_1",
                "content":[{"type":"input_text","text":"It is sunny."}]}}}
                """
            ),
        };

        AssertJson(expected, await CreateModel().SerializeClientEventAsync(clientEvent));
    }

    [Theory]
    [InlineData("session-start")]
    [InlineData("input-audio-clear")]
    [InlineData("conversation-item-truncate")]
    [InlineData("conversation-item-create")]
    [InlineData("response-create with options")]
    [UpstreamTest(
        Id + "rejects $type without a Meta equivalent",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_type_without_a_Meta_equivalent(string name)
    {
        var clientEvent = name switch
        {
            "session-start" => new RealtimeModelV4ClientEvent("session-start")
            {
                Config = new RealtimeModelV4SessionConfig(),
            },
            "input-audio-clear" => new RealtimeModelV4ClientEvent("input-audio-clear"),
            "conversation-item-truncate" => new RealtimeModelV4ClientEvent(
                "conversation-item-truncate"
            )
            {
                ItemId = "i",
                ContentIndex = 0,
                AudioEndMs = 0,
            },
            "conversation-item-create" => new RealtimeModelV4ClientEvent("conversation-item-create")
            {
                Item = new RealtimeModelV4ConversationItem("text-message")
                {
                    Role = "user",
                    Text = "Hi",
                },
            },
            _ => new RealtimeModelV4ClientEvent("response-create")
            {
                Options = new RealtimeModelV4ResponseOptions { Instructions = "Be brief." },
            },
        };

        var error =
            await Assert.ThrowsAsync<Vercel.AI.Operations.UnsupportedFunctionalityException>(() =>
                CreateModel().SerializeClientEventAsync(clientEvent)
            );
        Assert.Contains("not supported", error.Message);
    }
}
