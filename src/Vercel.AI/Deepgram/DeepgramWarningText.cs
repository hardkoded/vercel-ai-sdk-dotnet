// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text;

namespace Vercel.AI.Deepgram;

/// <summary>
/// Warnings are written to plain-text logs, so caller-controlled values interpolated into warning text must not be
/// able to add log lines. Maps to <c>deepgram-warning-text.ts</c>.
/// </summary>
internal static class DeepgramWarningText
{
    /// <summary>
    /// Replaces control characters (C0, C1, U+2028 and U+2029) with their visible escape sequences. Other text is
    /// returned unchanged. Maps to <c>sanitizeWarningText</c>.
    /// </summary>
    internal static string SanitizeWarningText(string value)
    {
        StringBuilder? builder = null;
        for (var index = 0; index < value.Length; index++)
        {
            var character = value[index];
            var unsafeCharacter =
                char.IsControl(character) || character == '\u2028' || character == '\u2029';
            if (!unsafeCharacter)
            {
                builder?.Append(character);
                continue;
            }

            builder ??= new StringBuilder(value.Length + 8).Append(value, 0, index);
            builder.Append(
                character switch
                {
                    '\n' => "\\n",
                    '\r' => "\\r",
                    '\t' => "\\t",
                    _ => "\\u" + ((int)character).ToString("x4", CultureInfo.InvariantCulture),
                }
            );
        }

        return builder?.ToString() ?? value;
    }
}
