// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Operations;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.AmazonBedrock;

/// <summary>
/// Injects custom headers and the <c>ai-sdk-amazon-bedrock</c> user agent into a fetch request.
/// Maps to <c>injectFetchHeaders</c> in <c>inject-fetch-headers.ts</c>.
/// </summary>
public static class InjectFetchHeaders
{
    /// <summary>
    /// Wraps <paramref name="fetch"/> so every call sends the init headers (lower-cased), then
    /// <paramref name="customHeaders"/> on top, then the user agent suffix.
    /// </summary>
    /// <param name="customHeaders">The headers to inject. They win over the init headers.</param>
    /// <param name="fetch">The wrapped fetch. It receives the URL and the merged headers.</param>
    /// <param name="runtimeEnvironmentUserAgent">
    /// The runtime segment of the user agent. A null value means <c>dotnet/{version}</c>.
    /// Maps to <c>getRuntimeEnvironmentUserAgent()</c>.
    /// </param>
    /// <param name="version">The SDK version in the user agent. Defaults to the SDK version. Maps to <c>VERSION</c>.</param>
    public static Func<
        string,
        IReadOnlyDictionary<string, string?>?,
        Task<TResponse>
    > Create<TResponse>(
        IReadOnlyDictionary<string, string> customHeaders,
        Func<string, IReadOnlyDictionary<string, string>, Task<TResponse>> fetch,
        string? runtimeEnvironmentUserAgent = null,
        string? version = null
    )
    {
        if (customHeaders is null)
        {
            throw new ArgumentNullException(nameof(customHeaders));
        }

        if (fetch is null)
        {
            throw new ArgumentNullException(nameof(fetch));
        }

        return (input, initHeaders) =>
        {
            var merged = ProviderValues.NormalizeHeaders(initHeaders);
            foreach (var header in customHeaders)
            {
                merged[header.Key] = header.Value;
            }

            var headers = ProviderValues.WithUserAgentSuffix(
                merged.ToDictionary(pair => pair.Key, pair => (string?)pair.Value),
                "ai-sdk-amazon-bedrock/" + (version ?? AiSdkVersion.Version),
                runtimeEnvironmentUserAgent ?? ApiCall.GetRuntimeEnvironmentUserAgent()
            );
            return fetch(input, headers);
        };
    }
}
