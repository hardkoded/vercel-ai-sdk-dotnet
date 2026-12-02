// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.OpenTelemetry;

/// <summary>Maps to <c>assemble-operation-name.ts</c>. The class name has a suffix because a member cannot share the name of its type.</summary>
internal static class AssembleOperationNameHelpers
{
    /// <summary>Maps to <c>assembleOperationName</c>.</summary>
    public static Dictionary<string, object?> AssembleOperationName(
        string operationId,
        string? functionId
    ) =>
        new(StringComparer.Ordinal)
        {
            // standardized operation and resource name:
            ["operation.name"] = operationId + (functionId is not null ? " " + functionId : ""),
            ["resource.name"] = functionId,

            // detailed, AI SDK specific data:
            ["ai.operationId"] = operationId,
            ["ai.telemetry.functionId"] = functionId,
        };
}
