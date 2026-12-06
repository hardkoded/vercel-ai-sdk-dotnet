// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Google;

/// <summary>Tool capabilities of a model id, as declared in the model catalog.</summary>
public sealed class GoogleModelCapabilities
{
    /// <summary>Creates a capability set.</summary>
    public GoogleModelCapabilities(
        bool supportsProviderTools,
        bool supportsFileSearch,
        bool supportsMixedTools
    )
    {
        SupportsProviderTools = supportsProviderTools;
        SupportsFileSearch = supportsFileSearch;
        SupportsMixedTools = supportsMixedTools;
    }

    /// <summary>Google Search, URL context, code execution, and similar tools.</summary>
    public bool SupportsProviderTools { get; }

    /// <summary>File Search tool.</summary>
    public bool SupportsFileSearch { get; }

    /// <summary>Function tools and provider tools in one request.</summary>
    public bool SupportsMixedTools { get; }
}

/// <summary>Looks up the tool capabilities of a Gemini model id. Maps to <c>getGoogleModelCapabilities</c>.</summary>
public static class GoogleModelCapability
{
    /// <summary>Returns the tool capabilities of <paramref name="modelId"/> from the model catalog.</summary>
    public static GoogleModelCapabilities Get(string modelId)
    {
        var tools = GoogleModelCatalog.GetGoogleLanguageModelEntry(modelId).Capabilities.Tools;
        return new GoogleModelCapabilities(tools.ProviderTools, tools.FileSearch, tools.Mixed);
    }
}
