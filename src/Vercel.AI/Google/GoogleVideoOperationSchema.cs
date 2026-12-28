// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Google;

/// <summary>
/// The fields <c>googleOperationSchema</c> and <c>googleVertexOperationSchema</c> share. .NET-only: each upstream schema
/// declares them inline.
/// </summary>
internal static class GoogleVideoOperationSchema
{
    public static void Validate(JsonElement operation)
    {
        ZodFields.Object(operation, "operation");
        ZodFields.NullishString(operation, "name");
        if (
            operation.TryGetProperty("done", out var done)
            && done.ValueKind
                is not (JsonValueKind.True or JsonValueKind.False or JsonValueKind.Null)
        )
        {
            throw ZodFields.Expected("done", "boolean");
        }

        if (ZodFields.NullishObject(operation, "error") is { } error)
        {
            ZodFields.NullishNumber(error, "code");
            ZodFields.String(error, "message");
            ZodFields.NullishString(error, "status");
        }
    }

    public static JsonElement.ArrayEnumerator Items(JsonElement value, string name) =>
        value.ValueKind == JsonValueKind.Array
            ? value.EnumerateArray()
            : throw ZodFields.Expected(name, "array");
}
