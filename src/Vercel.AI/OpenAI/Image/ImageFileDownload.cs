// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenAICompatible;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenAI;

/// <summary>
/// Downloads an image file named by a URL for an image edit. Maps to <c>downloadBlob</c> called with the
/// <c>downloadFetch</c> transport in <c>openai-image-model.ts</c> and <c>azure-mai-image-model.ts</c>, and with
/// <c>config.fetch</c> in <c>openai-compatible-image-model.ts</c> and <c>deepinfra-image-model.ts</c>.
/// </summary>
internal static class ImageFileDownload
{
    /// <summary>
    /// Maps to <c>config.fetch</c>: the provider's fetch, else the process-wide one unless the caller
    /// supplied a download client.
    /// </summary>
    public static Vercel.AI.Util.DownloadFetch? ConfigFetch(OpenAICompatibleOptions options) =>
        options.DownloadFetch
        ?? (options.DownloadHttpClient == null ? Vercel.AI.Util.Download.Fetch : null);

    /// <summary>
    /// The URL is untrusted. The request carries only the user agent, never the provider credentials or headers,
    /// and every redirect hop is validated before it is requested.
    /// </summary>
    public static async Task<(byte[] Data, string MediaType)> DownloadBlobAsync(
        OpenAICompatibleProvider provider,
        IReadOnlyDictionary<string, string?> providerHeaders,
        string url,
        CancellationToken cancellationToken,
        Vercel.AI.Util.DownloadFetch? fetch = null
    )
    {
        // A data URL is decoded here: HttpClient cannot request one, and upstream's fetch can.
        if (url.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
        {
            var decoded = await Vercel
                .AI.Util.Download.GetAsync(
                    url,
                    Vercel.AI.Util.Download.DefaultMaxBytes,
                    cancellationToken,
                    null
                )
                .ConfigureAwait(false);
            return (decoded.Data, decoded.MediaType ?? "application/octet-stream");
        }

        var download = await ProviderExchange
            .GetResponseUrlAsync(
                provider.SharedHttpClient,
                url,
                null,
                Vercel.AI.GenerateText.DownloadUrls.ValidateDownloadUrl,
                null,
                cancellationToken,
                ProviderExchange.DownloadClient(provider.Options),
                ProviderExchange.UserAgentOnly(providerHeaders),
                fetch
            )
            .ConfigureAwait(false);
        return (
            download.Bytes,
            download.Headers.TryGetValue("content-type", out var type)
                ? type
                : "application/octet-stream"
        );
    }
}
