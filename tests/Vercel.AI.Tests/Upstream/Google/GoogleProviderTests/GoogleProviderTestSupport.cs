// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;
using Vercel.AI.Provider;
using GoogleProviderType = Vercel.AI.Google.GoogleProvider;

namespace Vercel.AI.Tests.Upstream.Google.GoogleProviderTests;

/// <summary>Shared setup for <c>google-provider.test.ts</c>.</summary>
internal static class GoogleProviderTestSupport
{
    public const string DefaultBaseUrl = "https://generativelanguage.googleapis.com/v1beta";

    public static (GoogleProviderType Provider, RecordingHandler Handler) Create(
        Action<GoogleOptions>? configure = null
    )
    {
        var options = new GoogleOptions { ApiKey = "test-api-key" };
        configure?.Invoke(options);
        var handler = new RecordingHandler();
        return (GoogleProviderType.Create(options, handler), handler);
    }

    /// <summary>The URL a model sends to, which shows the base URL the provider passed to it.</summary>
    public static async Task<string> RequestUrlAsync(ILanguageModel model, RecordingHandler handler)
    {
        await model.DoGenerateAsync(GoogleTestSupport.Hello(), CancellationToken.None);
        return handler.Uris[0];
    }

    public static IReadOnlyDictionary<string, string> SupportedUrls(string modelId, string baseUrl)
    {
        var (provider, _) = Create(options => options.BaseUrl = baseUrl);
        return (
            (global::Vercel.AI.Google.GoogleLanguageModel)provider.LanguageModel(modelId)
        ).SupportedUrls;
    }

    public static bool IsSupported(
        IReadOnlyDictionary<string, string> supportedUrls,
        string url,
        string mediaType
    )
    {
        return global::Vercel.AI.ProviderUtils.UrlSupport.IsUrlSupported(
            mediaType,
            url,
            supportedUrls
        );
    }
}
