// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.Google.GoogleFileInspection;

/// <summary>Shared data and prompt builders of <c>google-file-inspection.test.ts</c>.</summary>
internal static class GoogleFileInspectionSupport
{
    public const string Id = "packages/google/src/google-file-inspection.test.ts::";

    public const string ModelId = "gemini-4-hydrogen";

    public const string FileUri =
        "https://generativelanguage.googleapis.com/v1beta/files/inspection";

    public const string Docx =
        "application/vnd.openxmlformats-officedocument.wordprocessingml.document";

    public const string Pptx =
        "application/vnd.openxmlformats-officedocument.presentationml.presentation";

    public const string Xlsx = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    /// <summary>One entry of upstream <c>cases</c>.</summary>
    public sealed record InspectionCase(
        string Name,
        string MediaType,
        string Metadata,
        string Options,
        string Expected
    );

    // Expected fields follow the EAP documentation and live-validated request shapes.
    public static readonly InspectionCase[] Cases =
    [
        new(
            "PDF pages",
            "application/pdf",
            """{"mediaResolution":{"level":"MEDIA_RESOLUTION_HIGH"},"documentMetadata":{"startPage":3,"endPage":4}}""",
            """{"processing":{"type":"static","pageOptions":{"startPage":3,"endPage":4}}}""",
            """{"type":"document","processing":{"type":"static","page_options":{"start_page":3,"end_page":4}}}"""
        ),
        new(
            "Word text layers",
            Docx,
            """{"documentMetadata":{"startPage":2,"endPage":3,"contentLayers":["PAGE_TEXT"]}}""",
            """{"processing":{"type":"static","pageOptions":{"startPage":2,"endPage":3,"contentLayers":["page_text"]}}}""",
            """{"type":"document","processing":{"type":"static","page_options":{"start_page":2,"end_page":3,"content_layers":["page_text"]}}}"""
        ),
        new(
            "PowerPoint visual layers",
            Pptx,
            """{"documentMetadata":{"startPage":4,"endPage":5,"contentLayers":["PAGE_IMAGE"]}}""",
            """{"resolution":"high","processing":{"type":"static","pageOptions":{"startPage":4,"endPage":5,"contentLayers":["page_image"]}}}""",
            """{"type":"document","resolution":"high","processing":{"type":"static","page_options":{"start_page":4,"end_page":5,"content_layers":["page_image"]}}}"""
        ),
        new(
            "spreadsheet cells and formulas",
            Xlsx,
            """{"spreadsheetMetadata":{"sheetIndex":3,"visibleCells":"A1:C5","contentLayers":["DATA","FORMULAS"]}}""",
            """{"processing":{"type":"static","spreadsheetOptions":{"sheetIndex":3,"visibleCells":"A1:C5","contentLayers":["data","formulas"]}}}""",
            """{"type":"document","processing":{"type":"static","spreadsheet_options":{"sheet_index":3,"visible_cells":"A1:C5","content_layers":["data","formulas"]}}}"""
        ),
        new(
            "OpenDocument sheet rendering",
            "application/vnd.oasis.opendocument.spreadsheet",
            """{"spreadsheetMetadata":{"sheetIndex":1,"visibleCells":"B5","contentLayers":["VISUAL"]}}""",
            """{"resolution":"medium","processing":{"type":"static","spreadsheetOptions":{"sheetIndex":1,"visibleCells":"B5","contentLayers":["visual"]}}}""",
            """{"type":"document","resolution":"medium","processing":{"type":"static","spreadsheet_options":{"sheet_index":1,"visible_cells":"B5","content_layers":["visual"]}}}"""
        ),
        new(
            "video frames",
            "video/mp4",
            """{"videoMetadata":{"startOffset":"10s","endOffset":"20s","fps":2,"contentLayers":["FRAMES"]}}""",
            """{"processing":{"type":"static","startOffset":10,"endOffset":20,"fps":2,"contentLayers":["frames"]}}""",
            """{"type":"video","processing":{"type":"static","start_offset":"10s","end_offset":"20s","fps":2,"content_layers":["frames"]}}"""
        ),
        new(
            "audio clip starting at zero",
            "audio/mpeg",
            """{"audioMetadata":{"startOffset":"0s","endOffset":"30.5s"}}""",
            """{"processing":{"type":"static","startOffset":0,"endOffset":30.5}}""",
            """{"type":"audio","processing":{"type":"static","start_offset":"0s","end_offset":"30.5s"}}"""
        ),
    ];

    /// <summary>The <c>dataCases</c>: name, and whether the part is sent inline.</summary>
    public static readonly (string Name, bool Inline)[] DataCases =
    [
        ("bytes", true),
        ("base64", true),
        ("uploaded URL", false),
        ("provider reference", false),
    ];

    public static FileContentPart File(
        string dataCase,
        string mediaType,
        string providerOptionsJson
    )
    {
        var options = GoogleTestSupport.ProviderOptions("{\"google\":" + providerOptionsJson + "}");
        return dataCase switch
        {
            "bytes" => new FileContentPart(mediaType, null, [1, 2, 3], null)
            {
                ProviderOptions = options,
            },
            "base64" => FileContentPart.FromBase64(mediaType, "AQID", null, options),
            "uploaded URL" => new FileContentPart(mediaType, FileUri, null, null)
            {
                ProviderOptions = options,
            },
            _ => FileContentPart.FromProviderReference(
                mediaType,
                new Dictionary<string, string> { ["google"] = FileUri },
                null,
                options
            ),
        };
    }

    /// <summary>Upstream <c>toPrompt</c>.</summary>
    public static ModelMessage[] ToPrompt(FileContentPart part, bool toolResult)
    {
        return toolResult
            ? [new ToolModelMessage("call-1", "view_file", new UserContentPart[] { part })]
            : [new UserModelMessage(new UserContentPart[] { part })];
    }

    public static JsonNode Json(string json) => JsonNode.Parse(json)!;

    public static JsonObject Merge(JsonObject target, string extraJson)
    {
        foreach (var (key, value) in Json(extraJson).AsObject())
        {
            target[key] = value?.DeepClone();
        }

        return target;
    }

    public static string Compact(JsonElement element) => element.GetRawText();
}
