// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using Vercel.AI.Provider;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers.mjs</c>.</summary>
internal static class Providers
{
    /// <summary>
    /// Register a provider here to generate its docs from its source catalog. Table IDs match the
    /// model-capabilities markers in the provider's Markdown file. Upstream <c>providers</c>.
    /// </summary>
    public static IReadOnlyList<ProviderDocs> All { get; } =
    [
        TypeSafeAi.TypeSafeAiDocs,
        Parallel.ParallelDocs,
        Topaz.TopazDocs,
        QuiverAI.QuiveraiDocs,
        Tencent.TencentDocs,
        RevAI.RevaiDocs,
        Hume.HumeDocs,
        Inworld.InworldDocs,
        Gladia.GladiaDocs,
        FishAudio.FishAudioDocs,
        ElevenLabs.ElevenLabsDocs,
        Deepgram.DeepgramDocs,
        Cartesia.CartesiaDocs,
        AssemblyAI.AssemblyaiDocs,
        Prodia.ProdiaDocs,
        HeyGen.HeyGenDocs,
        Liquid.LiquidDocs,
        Subquadratic.SubquadraticDocs,
        Meta.MetaDocs,
        GmiCloud.GmicloudDocs,
        ByteDance.ByteDanceDocs,
        KlingAI.KlingAIDocs,
        Luma.LumaDocs,
        BlackForestLabs.BlackForestLabsDocs,
        Replicate.ReplicateDocs,
        Fal.FalDocs,
        Voyage.VoyageDocs,
        HuggingFace.HuggingFaceDocs,
        Baseten.BasetenDocs,
        DeepInfra.DeepInfraDocs,
        Fireworks.FireworksDocs,
        TogetherAi.TogetherAiDocs,
        Zai.ZaiDocs,
        Moonshotai.MoonshotaiDocs,
        Minimax.MinimaxDocs,
        Alibaba.AlibabaDocs,
        OpenResponses.OpenResponsesDocs,
        OpenaiCompatible.OpenaiCompatibleDocs,
        AnthropicAws.AnthropicAwsDocs,
        GoogleVertex.GoogleVertexDocs,
        AmazonBedrock.AmazonBedrockDocs,
        Azure.AzureDocs,
        Perplexity.PerplexityDocs,
        Cerebras.CerebrasDocs,
        DeepSeek.DeepSeekDocs,
        Cohere.CohereDocs,
        Groq.GroqDocs,
        Openai.OpenaiDocs,
        Anthropic.AnthropicDocs,
        Google.GoogleDocs,
        Mistral.MistralDocs,
        Xai.XaiDocs,
    ];
}

/// <summary>
/// A model of a catalog. A catalog keeps the order of its entries. <c>Entry</c> is the catalog's own entry, for a
/// catalog whose capability sections are not held by <see cref="ModelCapabilities"/>.
/// </summary>
internal sealed record CatalogModel(
    string Id,
    ModelCapabilities? Capabilities,
    object? Entry = null
)
{
    /// <summary>The models of a catalog of <see cref="ModelEntry{TRequestConfig}"/>.</summary>
    public static IReadOnlyList<CatalogModel> From<T>(
        IReadOnlyDictionary<string, ModelEntry<T>> catalog
    )
        where T : class =>
        [
            .. catalog.Select(pair => new CatalogModel(
                pair.Key,
                pair.Value.Capabilities,
                pair.Value
            )),
        ];
}

/// <summary>The provider option definitions of one operation.</summary>
internal sealed record ProviderOptionGroup(
    string Operation,
    IReadOnlyDictionary<string, ProviderOptionDefinition> Definitions
);

/// <summary>A column of a capability table. <c>Format</c> defaults to <see cref="RenderTables.FormatSupport"/>.</summary>
internal sealed record CapabilityColumn(
    string Heading,
    Func<object, object?> Value,
    Func<object?, string>? Format = null
)
{
    /// <summary>Upstream <c>String</c>, as a column format.</summary>
    public static string Text(object? value) =>
        value switch
        {
            bool flag => flag ? "true" : "false",
            _ => Convert.ToString(value, CultureInfo.InvariantCulture)
                ?? throw new InvalidOperationException("Missing capability value."),
        };

    /// <summary>Upstream <c>v =&gt; v.join(', ')</c>, as a column format.</summary>
    public static string Join(object? value) =>
        value is System.Collections.IEnumerable values and not string
            ? string.Join(", ", values.Cast<object?>().Select(Text))
            : throw new InvalidOperationException($"Invalid capability list: {value}");

    /// <summary>The video feature columns that upstream providers share, from image input to seed.</summary>
    public static IReadOnlyList<CapabilityColumn> Video =>
        [
            Of<VideoCapabilities>("Image Input", video => video.Inputs.Image),
            Of<VideoCapabilities>("First Frame", video => video.Inputs.FirstFrame),
            Of<VideoCapabilities>("Last Frame", video => video.Inputs.LastFrame),
            Of<VideoCapabilities>("Reference Images", video => video.Inputs.ReferenceImage),
            Of<VideoCapabilities>("Reference Video", video => video.Inputs.ReferenceVideo),
            Of<VideoCapabilities>("Audio", video => video.GenerateAudio),
            Of<VideoCapabilities>("Aspect Ratio", video => video.AspectRatio),
            Of<VideoCapabilities>("Resolution", video => video.Resolution),
            Of<VideoCapabilities>("Duration", video => video.Duration),
            Of<VideoCapabilities>("FPS", video => video.Fps),
            Of<VideoCapabilities>("Seed", video => video.Seed),
        ];

    /// <summary>The language feature columns that upstream providers share, from image input to tool streaming.</summary>
    public static IReadOnlyList<CapabilityColumn> Language =>
        [
            Of<LanguageCapabilities>("Image Input", language => language.Inputs.Image),
            Of<LanguageCapabilities>("Object Generation", language => language.ObjectGeneration),
            Of<LanguageCapabilities>("Tool Usage", language => language.Tools.Usage),
            Of<LanguageCapabilities>("Tool Streaming", language => language.Tools.Streaming),
        ];

    /// <summary>Upstream <c>formatCodeList</c>, as a column format.</summary>
    public static string CodeList(object? value) =>
        value is System.Collections.IEnumerable values and not string
            ? string.Join(", ", values.Cast<object?>().Select(item => $"`{Text(item)}`"))
            : throw new InvalidOperationException($"Invalid capability list: {value}");

    /// <summary>Upstream <c>v =&gt; v ?? 'Not declared'</c>, as a column format.</summary>
    public static string TextOrNotDeclared(object? value) =>
        value is null ? "Not declared" : Text(value);

    /// <summary>Upstream <c>v =&gt; Array.isArray(v) ? v.join(', ') : v.description</c>, as a column format.</summary>
    public static string ListOrDescription(object? value) =>
        value is string description ? description : Join(value);

    /// <summary><see cref="ListOrDescription"/> with <c>?? 'Not declared'</c>, as a column format.</summary>
    public static string ListOrDescriptionOrNotDeclared(object? value) =>
        value is null ? "Not declared" : ListOrDescription(value);

    /// <summary>Upstream <c>v =&gt; v?.toLocaleString('en-US') ?? 'Not declared'</c>, as a column format.</summary>
    public static string Grouped(object? value) =>
        value is int number
            ? number.ToString("N0", CultureInfo.GetCultureInfo("en-US"))
            : TextOrNotDeclared(value);

    /// <summary>Upstream <c>formatOptionalSupport</c>, as a column format.</summary>
    public static string OptionalSupport(object? value) =>
        RenderTables.FormatSupport(value ?? ModelCapability.Unknown);

    /// <summary>A column that reads a member of a capability section of type <typeparamref name="T"/>.</summary>
    public static CapabilityColumn Of<T>(
        string heading,
        Func<T, object?> value,
        Func<object?, string>? format = null
    ) => new(heading, section => value((T)section), format);
}

/// <summary>A generated capability table. <c>Capability</c> selects the section a model must declare.</summary>
internal sealed record CapabilityTable(
    string Id,
    Func<CatalogModel, object?> Capability,
    IReadOnlyList<CapabilityColumn> Columns
)
{
    /// <summary>The catalog of this table, when it is not the provider's own. Upstream <c>catalogExport</c>.</summary>
    public IReadOnlyList<CatalogModel>? Entries { get; init; }

    /// <summary>Upstream <c>filter</c>.</summary>
    public Func<CatalogModel, bool>? Filter { get; init; }

    /// <summary>Upstream <c>formatModelId</c>.</summary>
    public Func<string, string>? FormatModelId { get; init; }
}

/// <summary>A generated provider option table. A null <c>Section</c> lists every operation.</summary>
internal sealed record ProviderOptionTable(string Id, string? Section = null);

/// <summary>The generated tables of one documentation file.</summary>
internal sealed record ProviderDocs(
    string DocsPath,
    IReadOnlyList<CatalogModel> Catalog,
    IReadOnlyList<CapabilityTable> Tables
)
{
    /// <summary>Upstream <c>providerOptionsExport</c>.</summary>
    public IReadOnlyList<ProviderOptionGroup> ProviderOptions { get; init; } = [];

    /// <summary>Upstream <c>providerOptionTables</c>.</summary>
    public IReadOnlyList<ProviderOptionTable> ProviderOptionTables { get; init; } = [];
}
