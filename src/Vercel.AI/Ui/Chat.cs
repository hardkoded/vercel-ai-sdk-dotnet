// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;

namespace Vercel.AI.Ui;

/// <summary>Per-request options of a chat. Maps to <c>ChatRequestOptions</c> of <c>chat.ts</c>.</summary>
public class ChatRequestOptions
{
    /// <summary>Additional headers to pass to the API endpoint.</summary>
    public IReadOnlyDictionary<string, string>? Headers { get; init; }

    /// <summary>Additional body JSON properties to send to the API endpoint.</summary>
    public JsonObject? Body { get; init; }

    /// <summary>Custom metadata to attach to the request.</summary>
    public object? Metadata { get; init; }
}
