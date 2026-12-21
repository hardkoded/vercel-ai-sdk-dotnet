// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.Azure;

/// <summary>Image background. Maps to the <c>background</c> enum of <c>azure-image-model-options.ts</c>.</summary>
public enum AzureImageBackground
{
    /// <summary><c>transparent</c>: returns a PNG with an alpha channel.</summary>
    Transparent,

    /// <summary><c>opaque</c>: the default of the MAI image API.</summary>
    Opaque,

    /// <summary><c>auto</c>: accepted by OpenAI image deployments only.</summary>
    Auto,
}

/// <summary>API that serves an image request. Maps to the <c>api</c> enum of <c>azure-image-model-options.ts</c>.</summary>
public enum AzureImageApi
{
    /// <summary><c>openai</c>.</summary>
    OpenAI,

    /// <summary><c>mai</c>.</summary>
    Mai,
}

/// <summary>
/// MAI image options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>AzureImageModelMaiOptions</c> and
/// <c>azureMaiImageModelOptionsShape</c> in <c>azure-mai-image-model-options.ts</c>.
/// </summary>
public class AzureImageModelMaiOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>
    /// Let the model pick the output aspect ratio from the prompt and any reference images. MAI-Image-2.6 and MAI-Image-2.7 models only.
    /// </summary>
    public bool? AutoAspectRatio { get; set; }

    /// <summary>Ground generation in Bing web search results. MAI-Image-2.6 and MAI-Image-2.7 models only.</summary>
    public bool? WebGrounding { get; set; }

    /// <summary>
    /// Image background: <see cref="AzureImageBackground.Transparent"/> returns a PNG with an alpha channel, the API defaults
    /// to <see cref="AzureImageBackground.Opaque"/>. MAI-Image-2.7 models only. The MAI image API does not send
    /// <see cref="AzureImageBackground.Auto"/>.
    /// </summary>
    public AzureImageBackground? Background { get; set; }

    /// <summary>Validates the options and builds the <c>azure</c> provider options entry. Options that are not set are omitted.</summary>
    /// <exception cref="InvalidArgumentException">The background is <see cref="AzureImageBackground.Auto"/>.</exception>
    public virtual IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        if (Background == AzureImageBackground.Auto)
        {
            throw new InvalidArgumentException(
                "providerOptions.azure.background",
                "auto",
                "The MAI image API supports 'transparent' and 'opaque' backgrounds."
            );
        }

        return ProviderOptionsJson.Wrap("azure", BuildJson());
    }

    private protected JsonObject BuildJson()
    {
        var json = new JsonObject();
        if (AutoAspectRatio is { } autoAspectRatio)
        {
            json["autoAspectRatio"] = autoAspectRatio;
        }

        if (WebGrounding is { } webGrounding)
        {
            json["webGrounding"] = webGrounding;
        }

        if (Background is { } background)
        {
            json["background"] = ProviderOptionsJson.Lower(background);
        }

        return json;
    }
}
