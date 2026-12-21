// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.Google;

/// <summary>Visual resolution of one file. Maps to the <c>resolution</c> enum of <c>GoogleInteractionsFileOptions</c>.</summary>
public enum GoogleInteractionsFileResolution
{
    /// <summary><c>low</c>.</summary>
    Low,

    /// <summary><c>medium</c>.</summary>
    Medium,

    /// <summary><c>high</c>.</summary>
    High,
}

/// <summary>Role of an input image in a mask-constrained edit. Maps to the <c>referenceType</c> enum.</summary>
public enum GoogleInteractionsReferenceType
{
    /// <summary><c>base_image</c>: the editable image.</summary>
    BaseImage,

    /// <summary><c>mask</c>: the binary PNG whose white pixels may change.</summary>
    Mask,
}

/// <summary>How Gemini processes a file. Maps to the <c>processing</c> enum and its <c>static</c> object.</summary>
public enum GoogleInteractionsProcessingMode
{
    /// <summary><c>auto</c>.</summary>
    Auto,

    /// <summary><c>agentic</c>: the model explores the file on demand.</summary>
    Agentic,

    /// <summary><c>static</c>: the file is sampled at a fixed rate. Setting any detail implies it.</summary>
    Static,
}

/// <summary>Content layer of a document page. Maps to <c>pageOptions.contentLayers</c>.</summary>
public enum GoogleInteractionsPageLayer
{
    /// <summary><c>page_image</c>.</summary>
    PageImage,

    /// <summary><c>page_text</c>.</summary>
    PageText,
}

/// <summary>Content layer of a spreadsheet. Maps to <c>spreadsheetOptions.contentLayers</c>.</summary>
public enum GoogleInteractionsSpreadsheetLayer
{
    /// <summary><c>data</c>.</summary>
    Data,

    /// <summary><c>formulas</c>.</summary>
    Formulas,

    /// <summary><c>visual</c>.</summary>
    Visual,
}

/// <summary>Content layer of a video. Maps to <c>contentLayers</c> of the static processing object.</summary>
public enum GoogleInteractionsVideoLayer
{
    /// <summary><c>frames</c>.</summary>
    Frames,

    /// <summary><c>audio</c>.</summary>
    Audio,

    /// <summary><c>transcript</c>.</summary>
    Transcript,
}

/// <summary>Page selection of a document. Maps to <c>pageOptions</c> of the static processing object.</summary>
public sealed class GoogleInteractionsPageOptions
{
    /// <summary>The 1-based first page, inclusive.</summary>
    public int? StartPage { get; set; }

    /// <summary>The 1-based last page, inclusive.</summary>
    public int? EndPage { get; set; }

    /// <summary>The content layers.</summary>
    public IReadOnlyList<GoogleInteractionsPageLayer>? ContentLayers { get; set; }
}

/// <summary>Sheet selection of a spreadsheet. Maps to <c>spreadsheetOptions</c> of the static processing object.</summary>
public sealed class GoogleInteractionsSpreadsheetOptions
{
    /// <summary>The 1-based sheet number, in workbook order.</summary>
    public int? SheetIndex { get; set; }

    /// <summary>An A1 cell or range, such as <c>B5</c> or <c>A1:C5</c>, including visual cropping.</summary>
    public string? VisibleCells { get; set; }

    /// <summary>The content layers.</summary>
    public IReadOnlyList<GoogleInteractionsSpreadsheetLayer>? ContentLayers { get; set; }
}

/// <summary>
/// How Gemini processes a file of an interaction. Maps to <c>processing</c> of <c>GoogleInteractionsFileOptions</c>.
/// Setting any of the details below implies <see cref="GoogleInteractionsProcessingMode.Static"/>.
/// </summary>
public sealed class GoogleInteractionsProcessing
{
    /// <summary>The processing mode.</summary>
    public GoogleInteractionsProcessingMode Mode { get; set; }

    /// <summary>Page selection of a document.</summary>
    public GoogleInteractionsPageOptions? PageOptions { get; set; }

    /// <summary>Sheet selection of a spreadsheet.</summary>
    public GoogleInteractionsSpreadsheetOptions? SpreadsheetOptions { get; set; }

    /// <summary>The start of a video clip, in seconds.</summary>
    public double? StartOffset { get; set; }

    /// <summary>The end of a video clip, in seconds.</summary>
    public double? EndOffset { get; set; }

    /// <summary>The frame rate of a video, greater than 0 and at most 24.</summary>
    public double? Fps { get; set; }

    /// <summary>The content layers of a video.</summary>
    public IReadOnlyList<GoogleInteractionsVideoLayer>? ContentLayers { get; set; }

    internal JsonNode ToJson()
    {
        var hasDetails =
            PageOptions is not null
            || SpreadsheetOptions is not null
            || StartOffset is not null
            || EndOffset is not null
            || Fps is not null
            || ContentLayers is not null;
        if (!hasDetails)
        {
            return ProviderOptionsJson.Lower(Mode);
        }

        if (Mode != GoogleInteractionsProcessingMode.Static)
        {
            throw new InvalidArgumentException(
                "providerOptions",
                ProviderOptionsJson.Lower(Mode),
                "Processing details need the static mode."
            );
        }

        if (StartOffset < 0 || EndOffset < 0)
        {
            throw new InvalidArgumentException(
                "providerOptions",
                "processing",
                "startOffset and endOffset must not be negative."
            );
        }

        if (Fps is { } fps && !(fps > 0 && fps <= 24))
        {
            throw new InvalidArgumentException(
                "providerOptions",
                fps.ToString(System.Globalization.CultureInfo.InvariantCulture),
                "fps must be in the range (0, 24]."
            );
        }

        var json = new JsonObject { ["type"] = "static" };
        if (PageOptions is { } page)
        {
            var node = new JsonObject();
            AddPositive(node, "startPage", page.StartPage);
            AddPositive(node, "endPage", page.EndPage);
            if (page.ContentLayers is { } layers)
            {
                node["contentLayers"] = ProviderOptionsJson.Array(layers, layer =>
                    (JsonNode?)ProviderOptionsJson.Lower(layer)
                );
            }

            json["pageOptions"] = node;
        }

        if (SpreadsheetOptions is { } sheet)
        {
            var node = new JsonObject();
            AddPositive(node, "sheetIndex", sheet.SheetIndex);
            ProviderOptionsJson.Set(node, "visibleCells", sheet.VisibleCells);
            if (sheet.ContentLayers is { } layers)
            {
                node["contentLayers"] = ProviderOptionsJson.Array(layers, layer =>
                    (JsonNode?)ProviderOptionsJson.Lower(layer)
                );
            }

            json["spreadsheetOptions"] = node;
        }

        if (StartOffset is { } startOffset)
        {
            json["startOffset"] = ProviderOptionsJson.Number(startOffset);
        }

        if (EndOffset is { } endOffset)
        {
            json["endOffset"] = ProviderOptionsJson.Number(endOffset);
        }

        if (Fps is { } frameRate)
        {
            json["fps"] = ProviderOptionsJson.Number(frameRate);
        }

        if (ContentLayers is { } videoLayers)
        {
            json["contentLayers"] = ProviderOptionsJson.Array(videoLayers, layer =>
                (JsonNode?)ProviderOptionsJson.Lower(layer)
            );
        }

        return json;
    }

    private static void AddPositive(JsonObject node, string name, int? value)
    {
        if (value is null)
        {
            return;
        }

        node[name] =
            value >= 1
                ? value
                : throw new InvalidArgumentException(
                    "providerOptions",
                    value.Value.ToString(System.Globalization.CultureInfo.InvariantCulture),
                    name + " must be at least 1."
                );
    }
}

/// <summary>
/// Per-file options of the Gemini Interactions API. Assign it to the <c>ProviderOptions</c> of a file part as it is.
/// Maps to <c>GoogleInteractionsFileOptions</c> of <c>google-interactions-file-options.ts</c>.
/// </summary>
public sealed class GoogleInteractionsFileOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>The visual resolution of this file.</summary>
    public GoogleInteractionsFileResolution? Resolution { get; set; }

    /// <summary>
    /// The role of an input image in a mask-constrained edit: the editable <c>BaseImage</c>, or the binary PNG
    /// <c>Mask</c> whose white pixels may change.
    /// </summary>
    public GoogleInteractionsReferenceType? ReferenceType { get; set; }

    /// <summary>How Gemini processes the file.</summary>
    public GoogleInteractionsProcessing? Processing { get; set; }

    /// <summary>Validates the options and builds the <c>google</c> provider options entry. Options that are not set are omitted.</summary>
    /// <exception cref="InvalidArgumentException">An option has a value the Interactions API does not accept.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (Resolution is { } resolution)
        {
            json["resolution"] = ProviderOptionsJson.Lower(resolution);
        }

        if (ReferenceType is { } referenceType)
        {
            json["referenceType"] = ProviderOptionsJson.Lower(referenceType);
        }

        if (Processing is { } processing)
        {
            json["processing"] = processing.ToJson();
        }

        return ProviderOptionsJson.Wrap(GoogleProvider.ProviderName, json);
    }
}
