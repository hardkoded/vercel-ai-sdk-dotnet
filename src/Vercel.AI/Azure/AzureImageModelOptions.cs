// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Azure;

/// <summary>
/// Azure image options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>AzureImageModelOptions</c> and
/// <c>azureImageModelOptions</c> in <c>azure-image-model-options.ts</c>.
/// </summary>
public sealed class AzureImageModelOptions : AzureImageModelMaiOptions
{
    /// <summary>API to use. Defaults to MAI for MAI-Image models, OpenAI otherwise.</summary>
    public AzureImageApi? Api { get; set; }

    /// <summary>Validates the options and builds the <c>azure</c> provider options entry. Options that are not set are omitted.</summary>
    public override IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = BuildJson();
        if (Api is { } api)
        {
            // `api` comes first on the wire, like the upstream shape.
            var ordered = new JsonObject { ["api"] = ProviderOptionsJson.Lower(api) };
            foreach (var pair in json.ToArray())
            {
                json.Remove(pair.Key);
                ordered[pair.Key] = pair.Value;
            }

            json = ordered;
        }

        return ProviderOptionsJson.Wrap("azure", json);
    }

    /// <summary>True when <paramref name="modelId"/> is a MAI-Image model. Maps to <c>isMAIImageModel</c>.</summary>
    public static bool IsMAIImageModel(string modelId)
    {
        return AzureModelCatalog.GetAzureModelEntry(modelId)?.MaiImage == true;
    }

    /// <summary>
    /// Reads and validates the <c>azure</c> entry of <paramref name="providerOptions"/>. Unknown keys are ignored.
    /// Maps to <c>parseProviderOptions</c> with <c>azureImageModelOptions</c>.
    /// </summary>
    internal static AzureImageModelOptions Parse(JsonElement? providerOptions)
    {
        var options = new AzureImageModelOptions();
        var azure = OpenAI.OpenAIJson.Child(providerOptions, "azure");
        if (azure is not { ValueKind: JsonValueKind.Object } source)
        {
            return options;
        }

        foreach (var property in source.EnumerateObject())
        {
            switch (property.Name)
            {
                case "api" when property.Value.ValueKind != JsonValueKind.Null:
                    var api =
                        property.Value.ValueKind == JsonValueKind.String
                            ? property.Value.GetStringValue()
                            : null;
                    if (api is not ("openai" or "mai"))
                    {
                        throw new InvalidArgumentException(
                            "providerOptions.azure.api",
                            property.Value.ToString(),
                            "api must be 'openai' or 'mai'."
                        );
                    }

                    options.Api = api == "mai" ? AzureImageApi.Mai : AzureImageApi.OpenAI;
                    break;
                case "autoAspectRatio":
                    options.AutoAspectRatio = Flag(property);
                    break;
                case "webGrounding":
                    options.WebGrounding = Flag(property);
                    break;
                case "background" when property.Value.ValueKind != JsonValueKind.Null:
                    var background =
                        property.Value.ValueKind == JsonValueKind.String
                            ? property.Value.GetStringValue()
                            : null;
                    if (background is not ("transparent" or "opaque" or "auto"))
                    {
                        throw new InvalidArgumentException(
                            "providerOptions.azure.background",
                            property.Value.ToString(),
                            "background must be 'transparent', 'opaque' or 'auto'."
                        );
                    }

                    options.Background = background switch
                    {
                        "transparent" => AzureImageBackground.Transparent,
                        "opaque" => AzureImageBackground.Opaque,
                        _ => AzureImageBackground.Auto,
                    };
                    break;
            }
        }

        return options;
    }

    private static bool? Flag(JsonProperty property)
    {
        return property.Value.ValueKind switch
        {
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            JsonValueKind.Null => null,
            _ => throw new InvalidArgumentException(
                "providerOptions.azure." + property.Name,
                property.Value.ToString(),
                property.Name + " must be a boolean."
            ),
        };
    }
}
