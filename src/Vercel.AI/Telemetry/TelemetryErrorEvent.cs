// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI;

/// <summary>
/// The event an integration receives in <see cref="ITelemetry.OnError"/>. Upstream passes the plain object
/// <c>{ callId, error, aiVersion }</c> to <c>onError</c>; the port needs a type for it.
/// </summary>
public sealed class TelemetryErrorEvent
{
    /// <summary>Creates an event.</summary>
    public TelemetryErrorEvent(string? callId, object error)
    {
        CallId = callId;
        Error = error;
    }

    /// <summary>Unique identifier of the failed call.</summary>
    public string? CallId { get; }

    /// <summary>
    /// The error. Upstream types it <c>unknown</c>: usually an <see cref="Exception"/>, but a plain value such as a string is allowed.
    /// A download error arrives without its URL.
    /// </summary>
    public object Error { get; }

    /// <summary>The version of the AI SDK that emitted this event.</summary>
    public string? AiVersion { get; init; }

    /// <summary>Time at which the event occurred, in milliseconds since the Unix epoch. Maps to <c>timestamp</c>.</summary>
    public long? Timestamp { get; init; }

    /// <summary>Copied from <see cref="TelemetryOptions.RecordInputs"/>.</summary>
    public bool? RecordInputs { get; init; }

    /// <summary>Copied from <see cref="TelemetryOptions.RecordOutputs"/>.</summary>
    public bool? RecordOutputs { get; init; }

    /// <summary>Copied from <see cref="TelemetryOptions.FunctionId"/>.</summary>
    public string? FunctionId { get; init; }
}
