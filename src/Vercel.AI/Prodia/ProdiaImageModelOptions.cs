// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.Prodia;

/// <summary>Visual theme of an image.</summary>
public enum ProdiaStylePreset
{
    /// <summary><c>3d-model</c>.</summary>
    Model3D,

    /// <summary><c>analog-film</c>.</summary>
    AnalogFilm,

    /// <summary><c>anime</c>.</summary>
    Anime,

    /// <summary><c>cinematic</c>.</summary>
    Cinematic,

    /// <summary><c>comic-book</c>.</summary>
    ComicBook,

    /// <summary><c>digital-art</c>.</summary>
    DigitalArt,

    /// <summary><c>enhance</c>.</summary>
    Enhance,

    /// <summary><c>fantasy-art</c>.</summary>
    FantasyArt,

    /// <summary><c>isometric</c>.</summary>
    Isometric,

    /// <summary><c>line-art</c>.</summary>
    LineArt,

    /// <summary><c>low-poly</c>.</summary>
    LowPoly,

    /// <summary><c>neon-punk</c>.</summary>
    NeonPunk,

    /// <summary><c>origami</c>.</summary>
    Origami,

    /// <summary><c>photographic</c>.</summary>
    Photographic,

    /// <summary><c>pixel-art</c>.</summary>
    PixelArt,

    /// <summary><c>texture</c>.</summary>
    Texture,

    /// <summary><c>craft-clay</c>.</summary>
    CraftClay,
}

/// <summary>
/// Prodia image options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>ProdiaImageModelOptions</c>.
/// </summary>
public sealed class ProdiaImageModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Number of iterations, 1 to 4.</summary>
    public int? Steps { get; set; }

    /// <summary>Width in pixels, 256 to 1920.</summary>
    public int? Width { get; set; }

    /// <summary>Height in pixels, 256 to 1920.</summary>
    public int? Height { get; set; }

    /// <summary>Visual theme.</summary>
    public ProdiaStylePreset? StylePreset { get; set; }

    /// <summary>Up to 3 LoRa models.</summary>
    public IReadOnlyList<string>? Loras { get; set; }

    /// <summary>Returns a progressive JPEG.</summary>
    public bool? Progressive { get; set; }

    /// <summary>Returns the options under <c>prodia</c>. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (Steps is { } stepsValue)
        {
            json["steps"] = stepsValue;
        }

        if (Width is { } widthValue)
        {
            json["width"] = widthValue;
        }

        if (Height is { } heightValue)
        {
            json["height"] = heightValue;
        }

        if (StylePreset is { } stylePresetValue)
        {
            json["stylePreset"] = Wire(stylePresetValue);
        }

        if (Loras is { } lorasValue)
        {
            json["loras"] = ProviderOptionsJson.Strings(lorasValue);
        }

        if (Progressive is { } progressiveValue)
        {
            json["progressive"] = progressiveValue;
        }

        return ProviderOptionsJson.Wrap(ProdiaProvider.ProviderId, json);
    }

    private static string Wire(ProdiaStylePreset value) =>
        value switch
        {
            ProdiaStylePreset.Model3D => "3d-model",
            ProdiaStylePreset.AnalogFilm => "analog-film",
            ProdiaStylePreset.Anime => "anime",
            ProdiaStylePreset.Cinematic => "cinematic",
            ProdiaStylePreset.ComicBook => "comic-book",
            ProdiaStylePreset.DigitalArt => "digital-art",
            ProdiaStylePreset.Enhance => "enhance",
            ProdiaStylePreset.FantasyArt => "fantasy-art",
            ProdiaStylePreset.Isometric => "isometric",
            ProdiaStylePreset.LineArt => "line-art",
            ProdiaStylePreset.LowPoly => "low-poly",
            ProdiaStylePreset.NeonPunk => "neon-punk",
            ProdiaStylePreset.Origami => "origami",
            ProdiaStylePreset.Photographic => "photographic",
            ProdiaStylePreset.PixelArt => "pixel-art",
            ProdiaStylePreset.Texture => "texture",
            ProdiaStylePreset.CraftClay => "craft-clay",
            _ => throw new ArgumentOutOfRangeException(nameof(value)),
        };
}
