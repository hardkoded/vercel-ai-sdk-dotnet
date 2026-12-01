// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;

namespace Vercel.AI.Tests.ConvertToGoogleMessages;

/// <summary>Helpers shared by the <c>convert-to-google-messages.test.ts</c> ports.</summary>
internal static class ConvertSupport
{
    public const string TestFile = "packages/google/src/convert-to-google-messages.test.ts::";

    public static GooglePrompt Convert(GoogleMessageOptions options, params GoogleTurn[] turns) =>
        GoogleMessages.Convert(turns, options);

    public static GoogleToolCallAssistantPart Call(
        string name,
        string input,
        string id,
        string? providerOptions = null
    ) =>
        new(name, input)
        {
            ToolCallId = id,
            ProviderOptions =
                providerOptions == null ? null : GoogleTestSupport.ProviderOptions(providerOptions),
        };

    public static GoogleAssistantTurn Assistant(params GoogleAssistantPart[] parts) => new(parts);

    public static GoogleUserTurn User(string text) => new([new GoogleTextUserPart(text)]);
}
