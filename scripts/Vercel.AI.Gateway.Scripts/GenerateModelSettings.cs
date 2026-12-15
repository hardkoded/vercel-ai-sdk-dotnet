// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.Json;

namespace Vercel.AI.Gateway.Scripts;

/// <summary>
/// Rewrites the generated model definitions block of <c>GatewayModelCatalog.cs</c> from the Gateway model list.
/// Upstream <c>packages/gateway/scripts/generate-model-settings.ts</c>.
/// </summary>
public static class GenerateModelSettings
{
    /// <summary>Upstream <c>API_URL</c>.</summary>
    public const string ApiUrl = "https://ai-gateway.vercel.sh/v1/models";

    /// <summary>Upstream <c>BEGIN_DEFINITIONS_MARKER</c>.</summary>
    public const string BeginDefinitionsMarker = "// BEGIN GENERATED GATEWAY MODEL DEFINITIONS";

    /// <summary>Upstream <c>END_DEFINITIONS_MARKER</c>.</summary>
    public const string EndDefinitionsMarker = "// END GENERATED GATEWAY MODEL DEFINITIONS";

    /// <summary>Upstream <c>main</c>. The host replaces <c>fetch</c>, <c>fs</c> and <c>execFileSync</c>.</summary>
    public static async Task MainAsync(
        GenerateModelSettingsHost host,
        CancellationToken cancellationToken = default
    )
    {
        host.Log($"Fetching models from {ApiUrl}");
        var response = await FetchModelsAsync(host.Http, cancellationToken).ConfigureAwait(false);
        var modelsByType = new Dictionary<GatewayModelType, List<string>>();

        foreach (var model in response)
        {
            // Gateway's catalog migrates evaluation models to decision one at a time.
            // so treat evaluation as decision for now.
            var typeName = model.Type == "evaluation" ? "decision" : model.Type;
            if (!GatewayModelTypes.TryParse(typeName, out var type))
            {
                throw new InvalidOperationException($"Unsupported model type '{typeName}'.");
            }

            if (!modelsByType.TryGetValue(type, out var ids))
            {
                modelsByType[type] = ids = [];
            }

            ids.Add(model.Id);
        }

        if (modelsByType.Count > 0)
        {
            var existingDefs = GatewayModelCatalog.Definitions;
            var mergedByType = new Dictionary<
                GatewayModelType,
                IReadOnlyDictionary<string, GatewayModelRowSpec>
            >(existingDefs);

            foreach (var (type, ids) in modelsByType)
            {
                existingDefs.TryGetValue(type, out var prevForType);
                var nextForType = new Dictionary<string, GatewayModelRowSpec>(
                    StringComparer.Ordinal
                );
                foreach (var id in ids)
                {
                    nextForType[id] =
                        prevForType is not null && prevForType.TryGetValue(id, out var prev)
                            ? prev
                            : new GatewayModelRowSpec();
                }

                mergedByType[type] = nextForType;
            }

            string? existingContent;
            try
            {
                existingContent = host.ReadFile(host.OutputPath);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                existingContent = null;
            }

            // Preserve definitions for modalities omitted from the upstream response.
            var content = GenerateCatalogFile(mergedByType, existingContent);
            host.WriteFile(host.OutputPath, content);
            host.Format([host.OutputPath]);
        }

        host.Log("Model settings updated successfully");
    }

    /// <summary>Upstream <c>generateModelDefinitionsBlock</c>.</summary>
    public static string GenerateModelDefinitionsBlock(
        IReadOnlyDictionary<
            GatewayModelType,
            IReadOnlyDictionary<string, GatewayModelRowSpec>
        > definitionsByType
    )
    {
        var sb = new StringBuilder();
        sb.Append("    /// <summary>\n")
            .Append(
                "    /// Per-model Gateway routing and option specifications, grouped by model type. Maps to <c>gatewayModelDefinitions</c>.\n"
            )
            .Append("    /// </summary>\n")
            .Append("    internal static readonly IReadOnlyDictionary<\n")
            .Append("        GatewayModelType,\n")
            .Append("        IReadOnlyDictionary<string, GatewayModelRowSpec>\n")
            .Append("    > Definitions = new Dictionary<\n")
            .Append("        GatewayModelType,\n")
            .Append("        IReadOnlyDictionary<string, GatewayModelRowSpec>\n")
            .Append("    >\n    {\n");

        foreach (var (type, models) in definitionsByType)
        {
            sb.Append("        [GatewayModelType.")
                .Append(type)
                .Append("] = new Dictionary<string, GatewayModelRowSpec>\n        {\n");
            foreach (var id in models.Keys.OrderBy(k => k, StringComparer.Ordinal))
            {
                sb.Append("            [")
                    .Append(Literal(id))
                    .Append("] = ")
                    .Append(GenerateSpec(models[id]))
                    .Append(",\n");
            }

            sb.Append("        },\n");
        }

        sb.Append("    };");
        return sb.ToString();
    }

    /// <summary>Upstream <c>generateCatalogFile</c>.</summary>
    public static string GenerateCatalogFile(
        IReadOnlyDictionary<
            GatewayModelType,
            IReadOnlyDictionary<string, GatewayModelRowSpec>
        > definitionsByType,
        string? existingContent = null
    )
    {
        var definitionsBlock = GenerateModelDefinitionsBlock(definitionsByType);

        if (!string.IsNullOrEmpty(existingContent))
        {
            var startIdx = existingContent!.IndexOf(
                BeginDefinitionsMarker,
                StringComparison.Ordinal
            );
            var endIdx = existingContent.IndexOf(EndDefinitionsMarker, StringComparison.Ordinal);
            if (startIdx != -1 && endIdx != -1 && endIdx > startIdx)
            {
                // Keep the indentation of the end marker line.
                var lineStart = existingContent.LastIndexOf('\n', endIdx) + 1;
                var indent = existingContent.Substring(lineStart, endIdx - lineStart);
                var keepStart = string.IsNullOrWhiteSpace(indent) ? lineStart : endIdx;
                return existingContent.Substring(0, startIdx + BeginDefinitionsMarker.Length)
                    + "\n"
                    + definitionsBlock
                    + "\n\n"
                    + existingContent.Substring(keepStart);
            }
        }

        return string.Join(
            "\n",
            "// Copyright 2023 Vercel, Inc.",
            "// Copyright 2026 Darío Kondratiuk",
            "// SPDX-License-Identifier: Apache-2.0",
            "",
            "namespace Vercel.AI.Gateway;",
            "",
            "internal static class GatewayModelCatalog",
            "{",
            "    " + BeginDefinitionsMarker,
            definitionsBlock,
            "",
            "    " + EndDefinitionsMarker,
            "}",
            ""
        );
    }

    /// <summary>Upstream <c>fetchModels</c>, including the <c>modelsResponseSchema</c> check.</summary>
    internal static async Task<IReadOnlyList<ModelEntry>> FetchModelsAsync(
        HttpClient http,
        CancellationToken cancellationToken
    )
    {
        using var response = await http.GetAsync(ApiUrl, cancellationToken).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                $"Failed to fetch models: HTTP {(int)response.StatusCode} from {ApiUrl}"
            );
        }

        var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        using var document = JsonDocument.Parse(json);
        if (
            document.RootElement.ValueKind != JsonValueKind.Object
            || !document.RootElement.TryGetProperty("data", out var data)
            || data.ValueKind != JsonValueKind.Array
        )
        {
            throw new InvalidOperationException($"Invalid models response from {ApiUrl}");
        }

        var models = new List<ModelEntry>();
        foreach (var item in data.EnumerateArray())
        {
            if (
                item.ValueKind != JsonValueKind.Object
                || !item.TryGetProperty("id", out var id)
                || id.ValueKind != JsonValueKind.String
                || !item.TryGetProperty("type", out var type)
                || type.ValueKind != JsonValueKind.String
            )
            {
                throw new InvalidOperationException($"Invalid models response from {ApiUrl}");
            }

            models.Add(new ModelEntry(id.GetString()!, type.GetString()!));
        }

        return models;
    }

    // .NET-only: upstream serializes a spec with JSON.stringify. C# needs object-initializer source.
    private static string GenerateSpec(GatewayModelRowSpec spec)
    {
        var parts = new List<string>
        {
            "Providers = [" + string.Join(", ", spec.Providers.Select(Literal)) + "]",
        };
        if (spec.Variant is { } variant)
        {
            parts.Add($"Variant = GatewayModelVariant.{variant}");
        }

        if (spec.Reasoning is { } reasoning)
        {
            parts.Add($"Reasoning = {Bool(reasoning)}");
        }

        if (spec.Fast is { } fast)
        {
            parts.Add($"Fast = {Bool(fast)}");
        }

        if (spec.Tiers is { } tiers)
        {
            parts.Add(
                "Tiers = new Dictionary<string, ServiceTierSupport> { "
                    + string.Join(
                        ", ",
                        tiers.Select(t => $"[{Literal(t.Key)}] = ServiceTierSupport.{t.Value}")
                    )
                    + " }"
            );
        }

        if (spec.AutoCache is { } autoCache)
        {
            parts.Add($"AutoCache = AutoCacheKind.{autoCache}");
        }

        AddFlag(parts, nameof(spec.GeminiInteractions), spec.GeminiInteractions);
        AddFlag(parts, nameof(spec.BedrockMantle), spec.BedrockMantle);
        AddFlag(parts, nameof(spec.BedrockAnthropic), spec.BedrockAnthropic);
        AddFlag(parts, nameof(spec.VertexAnthropic), spec.VertexAnthropic);
        AddFlag(parts, nameof(spec.VertexMaas), spec.VertexMaas);
        AddFlag(parts, nameof(spec.VertexXai), spec.VertexXai);
        AddFlag(parts, nameof(spec.AzureDeepSeek), spec.AzureDeepSeek);
        AddFlag(parts, nameof(spec.AzureMai), spec.AzureMai);
        AddFlag(parts, nameof(spec.AzureTypesafe), spec.AzureTypesafe);
        AddFlag(parts, nameof(spec.OpenaiLive), spec.OpenaiLive);

        if (spec.Overrides is { } overrides)
        {
            parts.Add(
                "Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>> { "
                    + string.Join(
                        ", ",
                        overrides.Select(ns =>
                            $"[{Literal(ns.Key)}] = new Dictionary<string, ModelCapability> {{ "
                            + string.Join(
                                ", ",
                                ns.Value.Select(o => $"[{Literal(o.Key)}] = {Capability(o.Value)}")
                            )
                            + " }"
                        )
                    )
                    + " }"
            );
        }

        return "new() { " + string.Join(", ", parts) + " }";
    }

    private static void AddFlag(List<string> parts, string name, bool value)
    {
        if (value)
        {
            parts.Add($"{name} = true");
        }
    }

    private static string Bool(bool value) => value ? "true" : "false";

    private static string Capability(ModelCapability capability) =>
        capability.Condition is { } condition ? $"ModelCapability.When({Literal(condition)})"
        : capability.IsUnknown ? "ModelCapability.Unknown"
        : capability.IsSupported ? "ModelCapability.Supported"
        : "ModelCapability.Unsupported";

    private static string Literal(string value)
    {
        var sb = new StringBuilder("\"");
        foreach (var c in value)
        {
            switch (c)
            {
                case '\\':
                    sb.Append("\\\\");
                    break;
                case '"':
                    sb.Append("\\\"");
                    break;
                case '\n':
                    sb.Append("\\n");
                    break;
                case '\r':
                    sb.Append("\\r");
                    break;
                case '\t':
                    sb.Append("\\t");
                    break;
                default:
                    if (c < ' ')
                    {
                        sb.Append("\\u")
                            .Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                    }
                    else
                    {
                        sb.Append(c);
                    }

                    break;
            }
        }

        return sb.Append('"').ToString();
    }

    /// <summary>Entry of the <c>data</c> array. Upstream <c>modelSchema</c>.</summary>
    internal sealed record ModelEntry(string Id, string Type);
}

/// <summary>The side effects of <see cref="GenerateModelSettings"/>, replaceable in tests.</summary>
public sealed class GenerateModelSettingsHost
{
    public GenerateModelSettingsHost(HttpClient http, string outputPath)
    {
        Http = http;
        OutputPath = outputPath;
    }

    public HttpClient Http { get; }

    /// <summary>Upstream <c>OUTPUT_PATH</c>.</summary>
    public string OutputPath { get; }

    public Func<string, string> ReadFile { get; init; } = path => File.ReadAllText(path);

    public Action<string, string> WriteFile { get; init; } =
        (path, content) => File.WriteAllText(path, content, new UTF8Encoding(false));

    /// <summary>Upstream <c>execFileSync('oxfmt', …)</c>. Runs CSharpier here.</summary>
    public Action<IReadOnlyList<string>> Format { get; init; } = FormatWithCSharpier;

    public Action<string> Log { get; init; } = Console.WriteLine;

    private static void FormatWithCSharpier(IReadOnlyList<string> paths)
    {
        var info = new ProcessStartInfo("dotnet") { UseShellExecute = false };
        info.ArgumentList.Add("csharpier");
        info.ArgumentList.Add("format");
        foreach (var path in paths)
        {
            info.ArgumentList.Add(path);
        }

        using var process = Process.Start(info)
            ?? throw new InvalidOperationException("Could not start csharpier");
        if (!process.WaitForExit(TimeSpan.FromMinutes(2)))
        {
            process.Kill(entireProcessTree: true);
            throw new TimeoutException("csharpier did not finish within 2 minutes");
        }

        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException($"csharpier exited with code {process.ExitCode}");
        }
    }
}
