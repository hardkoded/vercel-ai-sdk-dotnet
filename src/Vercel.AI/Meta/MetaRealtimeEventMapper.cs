// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Meta;

/// <summary>
/// Maps Muse Realtime Voice wire events to normalized events and back. Maps to the exported functions of
/// <c>meta-realtime-event-mapper.ts</c>: <c>parseMetaRealtimeServerEvent</c> and <c>serializeMetaRealtimeClientEvent</c>.
/// Every event, in both directions, wraps its fields in <c>message</c>.
/// </summary>
public static class MetaRealtimeEventMapper
{
    /// <summary>Maps one Meta server event. Maps to <c>parseMetaRealtimeServerEvent</c>.</summary>
    public static RealtimeModelV4ServerEvent ParseMetaRealtimeServerEvent(JsonElement raw)
    {
        var clone = raw.Clone();
        var type = String(clone, "type");
        var message = Object(clone, "message");
        var responseId = String(message, "response_id") ?? string.Empty;
        var item = Object(message, "item");
        var itemId = String(message, "item_id") ?? String(item, "id") ?? string.Empty;

        switch (type)
        {
            case "session.created":
                return new RealtimeModelV4ServerEvent("session-created")
                {
                    SessionId = String(Object(message, "session"), "id"),
                    Raw = clone,
                };

            case "input_audio_buffer.speech_started":
                return new RealtimeModelV4ServerEvent("speech-started")
                {
                    ItemId = String(message, "item_id"),
                    Raw = clone,
                };

            case "input_audio_buffer.speech_stopped":
                return new RealtimeModelV4ServerEvent("speech-stopped")
                {
                    ItemId = String(message, "item_id"),
                    Raw = clone,
                };

            case "input_audio_buffer.committed":
                return new RealtimeModelV4ServerEvent("audio-committed")
                {
                    ItemId = String(message, "item_id"),
                    PreviousItemId = String(message, "previous_item_id"),
                    Raw = clone,
                };

            case "conversation.item.added":
                return new RealtimeModelV4ServerEvent("conversation-item-added")
                {
                    ItemId = itemId,
                    Item = item,
                    Raw = clone,
                };

            case "conversation.item.input_audio_transcription.completed":
                return new RealtimeModelV4ServerEvent("input-transcription-completed")
                {
                    ItemId = itemId,
                    Transcript = String(message, "transcript") ?? string.Empty,
                    Raw = clone,
                };

            case "response.created":
                return new RealtimeModelV4ServerEvent("response-created")
                {
                    ResponseId = String(Object(message, "response"), "id") ?? responseId,
                    Raw = clone,
                };

            // `response.done` reports only a total token count for the voice model,
            // with no input or output split, so no normalized usage is attached.
            case "response.done":
            {
                var response = Object(message, "response");
                return new RealtimeModelV4ServerEvent("response-done")
                {
                    ResponseId = String(response, "id") ?? responseId,
                    Status = String(response, "status") ?? "completed",
                    Raw = clone,
                };
            }

            case "response.output_item.added":
                return Response("output-item-added", responseId, itemId, clone);

            case "response.output_item.done":
                return Response("output-item-done", responseId, itemId, clone);

            case "response.content_part.added":
                return Response("content-part-added", responseId, itemId, clone);

            case "response.content_part.done":
                return Response("content-part-done", responseId, itemId, clone);

            case "response.output_audio.delta":
                return Response(
                    "audio-delta",
                    responseId,
                    itemId,
                    clone,
                    delta: String(message, "delta") ?? string.Empty
                );

            case "response.output_audio.done":
                return Response("audio-done", responseId, itemId, clone);

            case "response.output_audio_transcript.delta":
                return Response(
                    "audio-transcript-delta",
                    responseId,
                    itemId,
                    clone,
                    delta: String(message, "delta") ?? string.Empty
                );

            case "response.output_audio_transcript.done":
                return Response(
                    "audio-transcript-done",
                    responseId,
                    itemId,
                    clone,
                    transcript: String(message, "transcript")
                );

            case "conversation.delegation.created":
                return String(message, "delegation_id") is { } delegationId
                    ? new RealtimeModelV4ServerEvent("delegation-created")
                    {
                        DelegationId = delegationId,
                        Raw = clone,
                    }
                    : new RealtimeModelV4ServerEvent("custom") { RawType = type, Raw = clone };

            case "error":
            {
                var error = Object(message, "error");
                var clientEventId = String(error, "event_id");
                return new RealtimeModelV4ServerEvent("error")
                {
                    Message = String(error, "message") ?? "Unknown Meta realtime error",
                    Code = String(error, "code") ?? String(error, "type"),
                    ClientEventId = string.IsNullOrEmpty(clientEventId) ? null : clientEventId,
                    Raw = clone,
                };
            }

            default:
                return new RealtimeModelV4ServerEvent("custom")
                {
                    RawType = type ?? "unknown",
                    Raw = clone,
                };
        }
    }

    /// <summary>
    /// Serializes a normalized client event into Meta's envelope. <c>session-update</c> is handled by the model,
    /// because it becomes the session handshake. Maps to <c>serializeMetaRealtimeClientEvent</c>.
    /// </summary>
    public static JsonObject SerializeMetaRealtimeClientEvent(
        RealtimeModelV4ClientEvent clientEvent
    )
    {
        switch (clientEvent.Type)
        {
            case "input-audio-append":
                return Envelope(
                    clientEvent,
                    "input_audio_buffer.append",
                    new JsonObject { ["audio"] = clientEvent.Audio }
                );

            case "input-audio-commit":
                return Envelope(clientEvent, "input_audio_buffer.commit");

            case "response-create":
                if (
                    clientEvent.Options is { } options
                    && (
                        options.Modalities != null
                        || options.Instructions != null
                        || options.Metadata != null
                    )
                )
                {
                    throw MetaRealtimeSessionConfig.Unsupported(
                        "Meta realtime response options; settings are fixed in the session handshake"
                    );
                }

                return Envelope(clientEvent, "response.create");

            case "response-cancel":
                return Envelope(clientEvent, "response.cancel");

            case "context-append":
            {
                var content = new JsonArray(
                    new JsonObject { ["type"] = "input_text", ["text"] = clientEvent.Content }
                );
                var item =
                    clientEvent.DelegationId != null
                        ? new JsonObject
                        {
                            ["type"] = "commentary",
                            ["role"] = "delegation_output",
                            ["delegation_id"] = clientEvent.DelegationId,
                            ["content"] = content,
                        }
                        : new JsonObject
                        {
                            ["type"] = "instruction",
                            ["role"] = "developer",
                            ["content"] = content,
                        };
                return Envelope(
                    clientEvent,
                    "conversation.item.create",
                    new JsonObject { ["item"] = item }
                );
            }

            case "session-start":
                throw MetaRealtimeSessionConfig.Unsupported(
                    "Meta realtime session-start; send session-update as the first event"
                );

            case "input-audio-clear":
            case "conversation-item-truncate":
                throw MetaRealtimeSessionConfig.Unsupported(
                    "Meta realtime "
                        + clientEvent.Type
                        + "; the server trims interrupted replies itself"
                );

            case "conversation-item-create":
                throw MetaRealtimeSessionConfig.Unsupported(
                    "Meta realtime conversation-item-create; use context-append to add instructions or delegation results"
                );

            default:
                throw MetaRealtimeSessionConfig.Unsupported(
                    "Meta realtime client event: " + clientEvent.Type
                );
        }
    }

    private static JsonObject Envelope(
        RealtimeModelV4ClientEvent clientEvent,
        string type,
        JsonObject? fields = null
    )
    {
        var message = new JsonObject { ["type"] = type };
        if (fields != null)
        {
            foreach (var pair in fields)
            {
                message[pair.Key] = pair.Value?.DeepClone();
            }
        }

        var envelope = new JsonObject();
        if (clientEvent.EventId != null)
        {
            envelope["event_id"] = clientEvent.EventId;
        }

        envelope["type"] = type;
        envelope["message"] = message;
        return envelope;
    }

    private static RealtimeModelV4ServerEvent Response(
        string type,
        string responseId,
        string itemId,
        JsonElement raw,
        string? delta = null,
        string? transcript = null
    ) =>
        new(type)
        {
            ResponseId = responseId,
            ItemId = itemId,
            Delta = delta,
            Transcript = transcript,
            Raw = raw,
        };

    private static string? String(JsonElement? element, string name) =>
        element is { ValueKind: JsonValueKind.Object } value
        && value.TryGetProperty(name, out var property)
        && property.ValueKind == JsonValueKind.String
            ? property.GetStringValue()
            : null;

    private static JsonElement? Object(JsonElement? element, string name) =>
        element is { ValueKind: JsonValueKind.Object } value
        && value.TryGetProperty(name, out var property)
        && property.ValueKind == JsonValueKind.Object
            ? property
            : null;
}
