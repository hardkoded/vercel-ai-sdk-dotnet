// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.Tests.MoreProviders;

namespace Vercel.AI.Tests.Upstream.RevAI.RevAITranscriptionModel;

/// <summary>Shared fixtures for the ports of <c>revai-transcription-model.test.ts</c>.</summary>
internal static class RevAITranscriptionModelSupport
{
    internal const string RevTranscript =
        "{\"monologues\":[{\"speaker\":0,\"elements\":[{\"type\":\"text\",\"value\":\"Hello\",\"ts\":0.075,\"end_ts\":0.425},{\"type\":\"punct\",\"value\":\" \"},{\"type\":\"text\",\"value\":\"from\",\"ts\":0.425,\"end_ts\":0.665},{\"type\":\"punct\",\"value\":\" \"},{\"type\":\"text\",\"value\":\"the\",\"ts\":0.665,\"end_ts\":0.785},{\"type\":\"punct\",\"value\":\" \"},{\"type\":\"text\",\"value\":\"Sal\",\"ts\":0.945,\"end_ts\":1.105},{\"type\":\"punct\",\"value\":\",\"},{\"type\":\"punct\",\"value\":\" \"},{\"type\":\"text\",\"value\":\"A-I-S-D-K\",\"ts\":1.185,\"end_ts\":2.145},{\"type\":\"punct\",\"value\":\".\"}]}]}";

    internal static AudioInput Audio()
    {
        return new AudioInput(new byte[] { 1, 2, 3, 4 }, "audio/wav", "audio.wav");
    }

    internal static ParityHandler RevaiHandler(params (string Name, string Value)[] headers)
    {
        return new ParityHandler(call =>
        {
            if (call.Uri.AbsolutePath.EndsWith("/transcript", StringComparison.Ordinal))
            {
                return ParityHandler.Json(RevTranscript, headers);
            }

            if (call.Method == HttpMethod.Get)
            {
                return ParityHandler.Json(
                    "{\"id\":\"test-id\",\"status\":\"transcribed\",\"language\":\"en\"}",
                    headers
                );
            }

            return ParityHandler.Json(
                "{\"id\":\"test-id\",\"status\":\"in_progress\",\"language\":\"en\"}",
                headers
            );
        });
    }

    internal static string? Header(IReadOnlyDictionary<string, string> headers, string name)
    {
        foreach (var pair in headers)
        {
            if (string.Equals(pair.Key, name, StringComparison.OrdinalIgnoreCase))
            {
                return pair.Value;
            }
        }

        return null;
    }
}
