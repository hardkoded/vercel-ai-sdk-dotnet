// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenAICompatible;
using XaiProviderType = Vercel.AI.Xai.XaiProvider;

namespace Vercel.AI.Tests.Upstream.Xai.XaiProvider;

internal static class XaiProviderTestSupport
{
    public const string DefaultBaseUrl = "https://api.x.ai/v1";

    public const string CustomBaseUrl = "https://custom.xai.api";

    public static XaiProviderType Create(
        string? baseUrl = null,
        Dictionary<string, string?>? headers = null
    )
    {
        var options = new OpenAICompatibleOptions { ApiKey = "mock-api-key" };
        if (baseUrl != null)
        {
            options.BaseUrl = baseUrl;
        }

        if (headers != null)
        {
            foreach (var pair in headers)
            {
                options.Headers[pair.Key] = pair.Value!;
            }
        }

        return XaiProviderType.Create(options);
    }

    public static void AssertHeaders(IReadOnlyDictionary<string, string?> headers)
    {
        var lookup = new Dictionary<string, string?>(headers, StringComparer.OrdinalIgnoreCase);
        Assert.Equal("Bearer mock-api-key", lookup["authorization"]);
        Assert.Equal("test-value", lookup["custom-header"]);
        Assert.StartsWith("ai-sdk/xai/", lookup["user-agent"], StringComparison.Ordinal);
    }
}
