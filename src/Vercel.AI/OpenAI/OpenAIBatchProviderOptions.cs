// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.OpenAI;

/// <summary>
/// OpenAI batch options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>openaiBatchProviderOptionsSchema</c>.
/// </summary>
public sealed class OpenAIBatchProviderOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Seconds the uploaded batch input file is kept, from 3600 to 2592000. The default is 48 hours.</summary>
    public int? InputFileExpiresAfter { get; set; }

    /// <summary>Seconds the output and error files are kept, from 3600 to 2592000.</summary>
    public int? OutputFileExpiresAfter { get; set; }

    /// <summary>Builds the provider options entry. Options that are not set are omitted.</summary>
    /// <exception cref="InvalidArgumentException">A value is out of range.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        Check(InputFileExpiresAfter, "inputFileExpiresAfter");
        Check(OutputFileExpiresAfter, "outputFileExpiresAfter");
        ProviderOptionsJson.Set(json, "inputFileExpiresAfter", InputFileExpiresAfter);
        ProviderOptionsJson.Set(json, "outputFileExpiresAfter", OutputFileExpiresAfter);

        return ProviderOptionsJson.Wrap("openai", json);
    }

    private static void Check(int? seconds, string name)
    {
        if (seconds is < 3600 or > 2_592_000)
        {
            throw new InvalidArgumentException(
                "providerOptions",
                name,
                name + " must be between 3600 and 2592000."
            );
        }
    }
}
