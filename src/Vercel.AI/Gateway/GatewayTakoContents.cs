// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Gateway;

/// <summary>
/// The Gateway Tako Contents tool. It fetches the data behind one Tako result: a card's rows, or a web page's extracted
/// text. It pairs with <see cref="GatewayTakoSearch"/>. Maps to <c>takoContents</c>.
/// </summary>
public static class GatewayTakoContents
{
    private const string InputSchemaJson =
        @"{ ""type"": ""object"", ""properties"": { ""url"": { ""type"": ""string"", ""description"": ""The result to fetch: a Tako card's webpage_url or a web result's url, usually from Tako Search. A card URL returns the card's data, and any other URL returns the page's extracted text."" }, ""mode"": { ""enum"": [ ""inline"", ""url"" ], ""description"": ""Delivery mode. inline, the default, returns the content in the result. url returns a signed download link that expires after a few minutes; use it only when the application saves the content to a file. A url export without max_rows exports and bills the whole card, up to 100,000 rows."" }, ""content_format"": { ""enum"": [ ""card_json"", ""csv"", ""json_compact"", ""json_records"" ], ""description"": ""Serialization for Tako card data. card_json returns the card's own structure, and not every card type supports it. Web pages always return text."" }, ""max_rows"": { ""type"": ""number"", ""description"": ""Maximum card rows to return and bill. A data surcharge applies per 1,000 exported rows; lower values reduce cost. In inline mode it defaults to and is capped at 2,000. A card with a date column keeps its newest rows. Web pages ignore it."" }, ""offset"": { ""type"": ""number"", ""description"": ""Card rows to skip before the export starts (0-100,000). Use it with max_rows to page through a long list, and stop when a call returns fewer rows than max_rows. Cards with a date column, sports cards, and card_json reject an offset above 0. Web pages ignore it."" }, ""max_chars"": { ""type"": ""number"", ""description"": ""Maximum characters of a web page's full extracted text (1-1,000,000). Omit it to return the whole page. It doesn't apply to highlights, which use highlights.max_characters. Tako cards ignore it."" }, ""highlights"": { ""type"": ""object"", ""description"": ""Return only the passages of a web page that answer query, instead of its full text. Tako cards reject it."", ""properties"": { ""query"": { ""type"": ""string"", ""description"": ""The question the passages should answer. Omit it to get the page's leading passages."" }, ""max_characters"": { ""type"": ""number"", ""description"": ""Total characters across the returned passages (100-20,000). Defaults to 4,000."" } } }, ""quote_only"": { ""type"": ""boolean"", ""description"": ""Return only the export's price (cost and export_pricing), without fetching content or charging for it. The quote is the most the export can cost, including any variable cost. Use it before a large export, or before exporting a card that can carry variable cost."" } }, ""required"": [ ""url"" ] }";

    /// <summary>Input schema. <c>premium</c>, <c>maxCostUsd</c> and <c>extraBody</c> are developer-only and not part of it.</summary>
    public static JsonElement InputSchema { get; } = Parse(InputSchemaJson);

    /// <summary>
    /// Output schema: a <see cref="TakoContentsResponse"/> or a <see cref="GatewayToolError"/>. Each content item is the
    /// Tako Search content shape plus the export fields. Values Tako may extend are plain strings.
    /// </summary>
    public static JsonElement OutputSchema { get; } = BuildOutputSchema();

    /// <summary>
    /// Creates the Tako Contents tool. The tool is executed by the AI Gateway, so it has no local execute function.
    /// Maps to <c>gatewayTools.takoContents</c>.
    /// </summary>
    public static Tool Create(GatewayTakoContentsConfig? config = null)
    {
        return Tool.ProviderExecuted(
            "gateway.tako_contents",
            "tako_contents",
            (config ?? new GatewayTakoContentsConfig()).ToArgs(),
            InputSchema
        );
    }

    private static JsonElement BuildOutputSchema()
    {
        // Overrides the Search shape, which doesn't allow array columns or premium_class.
        var cell = JsonStrings.ParseLiteral(
            """
            { "type": [ "boolean", "number", "string", "null", "array" ], "items": { "type": "object" } }
            """
        )!;
        var item = GatewayTakoSearch.ResultContentSchema.ToNode()!.AsObject();
        item["type"] = "object";
        var properties = item["properties"]!.AsObject();
        properties["records"] = new JsonObject
        {
            ["type"] = new JsonArray("array", "null"),
            ["items"] = new JsonObject
            {
                ["type"] = "object",
                ["additionalProperties"] = cell.DeepClone(),
            },
        };
        properties["dataset"] = JsonStrings.ParseLiteral(
            """
            {
              "type": [ "object", "null" ],
              "properties": {
                "columns": {
                  "type": "array",
                  "items": {
                    "type": "object",
                    "properties": { "name": { "type": "string" }, "type": { "type": "string" }, "unit": { "type": [ "string", "null" ] } },
                    "required": [ "name", "type" ]
                  }
                },
                "rows": { "type": "array", "items": { "type": "array", "items": { "type": [ "boolean", "number", "string", "null", "array" ], "items": { "type": "object" } } } },
                "total_rows": { "type": "number" },
                "truncated": { "type": "boolean" },
                "ref": { "type": "string" },
                "sources": {
                  "type": "array",
                  "items": { "type": "object", "properties": { "name": { "type": "string" }, "index": { "type": "string" } }, "required": [ "name" ] }
                },
                "provenance": { "type": "string" }
              },
              "required": [ "columns", "rows", "total_rows", "truncated", "ref", "sources" ]
            }
            """
        );
        properties["manifest"] = JsonStrings.ParseLiteral(
            """
            {
              "type": [ "array", "null" ],
              "items": {
                "type": "object",
                "properties": {
                  "dtype": { "type": [ "string", "null" ] },
                  "entity": { "type": [ "string", "null" ] },
                  "metric": { "type": [ "string", "null" ] },
                  "name": { "type": [ "string", "null" ] },
                  "unit": { "type": [ "string", "null" ] },
                  "premium_class": { "type": [ "string", "null" ] }
                }
              }
            }
            """
        );
        properties["source_url"] = new JsonObject { ["type"] = "string" };
        properties["delivery"] = new JsonObject { ["type"] = "string" };
        properties["description"] = new JsonObject { ["type"] = new JsonArray("string", "null") };
        properties["offset"] = new JsonObject { ["type"] = new JsonArray("number", "null") };
        properties["premium"] = new JsonObject { ["type"] = "boolean" };
        item["required"] = new JsonArray("source_url");

        var response = JsonStrings
            .ParseLiteral(
                """
                {
                  "type": "object",
                  "properties": {
                    "request_id": { "type": "string" },
                    "contents": { "type": "array" },
                    "usage": {
                      "type": [ "object", "null" ],
                      "properties": {
                        "total_cost_usd": { "type": "number" },
                        "compute": { "type": [ "object", "null" ], "properties": { "cost_usd": { "type": "number" } }, "required": [ "cost_usd" ] },
                        "data": {
                          "type": [ "object", "null" ],
                          "properties": {
                            "cost_usd": { "type": "number" },
                            "datasets": { "type": "number" },
                            "data_points": { "type": [ "number", "null" ] }
                          },
                          "required": [ "cost_usd", "datasets" ]
                        },
                        "variable_cost": { "type": [ "object", "null" ], "properties": { "cost_usd": { "type": "number" } }, "required": [ "cost_usd" ] }
                      },
                      "required": [ "total_cost_usd" ]
                    }
                  },
                  "required": [ "request_id" ]
                }
                """
            )!
            .AsObject();
        response["properties"]!["contents"]!["items"] = item;

        var error = JsonStrings.ParseLiteral(
            """
            {
              "type": "object",
              "properties": {
                "error": { "enum": [ "api_error", "configuration_error", "execution_error", "gateway_rate_limit", "invalid_input", "rate_limit", "timeout", "unknown", "unknown_tool" ] },
                "message": { "type": "string" },
                "statusCode": { "type": "number" },
                "retryAfter": { "type": "string" },
                "statusText": { "type": "string" }
              },
              "required": [ "error", "message" ]
            }
            """
        );
        return JsonStrings.SerializeToElement(
            new JsonObject { ["anyOf"] = new JsonArray(response, error) }
        );
    }

    private static JsonElement Parse(string json)
    {
#pragma warning disable RS0030 // An SDK constant.
        using var document = JsonStrings.ParseDocument(json);
#pragma warning restore RS0030
        return document.RootElement.Clone();
    }
}

/// <summary>
/// Developer configuration for Tako Contents. Each value overrides the value the model sends in a tool call.
/// <see cref="Premium"/>, <see cref="MaxCostUsd"/> and <see cref="ExtraBody"/> are developer-only: they are not in the
/// input schema, so the model can't see or set them. The SDK sets no defaults; the Gateway applies them. A card export is
/// billed at the card's <c>content.export_pricing</c>: a baseline plus a rate per 1,000 rows. Premium cells, and cards
/// whose <c>export_pricing.variable_cost_max_usd</c> is set, can cost more. Use <c>quote_only</c> to get an export's
/// price first. Maps to <c>TakoContentsConfig</c>.
/// </summary>
public sealed class GatewayTakoContentsConfig
{
    /// <summary>
    /// Delivery mode: <c>inline</c>, the default in AI Gateway, returns the content in the tool result. <c>url</c> returns a
    /// signed download link that expires after a few minutes. A <c>url</c> export without <see cref="MaxRows"/> exports and
    /// bills the whole card, up to 100,000 rows. Maps to <c>mode</c>.
    /// </summary>
    public string? Mode { get; set; }

    /// <summary>Serialization for Tako card data: <c>csv</c>, <c>json_compact</c>, <c>json_records</c> or <c>card_json</c>. Web pages always return text. Maps to <c>contentFormat</c>.</summary>
    public string? ContentFormat { get; set; }

    /// <summary>
    /// Maximum card rows to return and bill. A data surcharge applies per 1,000 exported rows. A model value is capped at
    /// 2,000 in inline mode; this value isn't. Web pages ignore it. Maps to <c>maxRows</c>.
    /// </summary>
    public int? MaxRows { get; set; }

    /// <summary>Maximum characters of a web page's full extracted text. It doesn't apply to highlights. Tako cards ignore it. Maps to <c>maxChars</c>.</summary>
    public int? MaxChars { get; set; }

    /// <summary>
    /// Reveal a card's premium cells and bill them. Off by default, and the model can't set it. <c>card_json</c> rejects it,
    /// and web pages ignore it. Maps to <c>premium</c>.
    /// </summary>
    public bool? Premium { get; set; }

    /// <summary>
    /// Limit on each export's quoted price, in USD (0-1,000,000). The Gateway defaults it to 1. When the quote is above this
    /// limit, the call fails with <c>invalid_input</c> and nothing is charged. A <c>quote_only</c> call ignores it. Maps to <c>maxCostUsd</c>.
    /// </summary>
    public double? MaxCostUsd { get; set; }

    /// <summary>
    /// Extra Tako request fields in snake_case, deep-merged into the body last. Can't set fields this tool models;
    /// Tako rejects unknown keys (<c>invalid_input</c>). Maps to <c>extraBody</c>.
    /// </summary>
    public IDictionary<string, JsonNode?>? ExtraBody { get; set; }

    internal JsonElement ToArgs()
    {
        var args = new JsonObject();
        TakoJson.Set(args, "mode", Mode);
        TakoJson.Set(args, "contentFormat", ContentFormat);
        TakoJson.Set(args, "maxRows", MaxRows);
        TakoJson.Set(args, "maxChars", MaxChars);
        TakoJson.Set(args, "premium", Premium);
        if (MaxCostUsd is { } maxCostUsd)
        {
            args["maxCostUsd"] = maxCostUsd;
        }

        if (ExtraBody != null)
        {
            var extra = new JsonObject();
            foreach (var pair in ExtraBody)
            {
                extra[pair.Key] = pair.Value?.DeepClone();
            }

            args["extraBody"] = extra;
        }

        return JsonStrings.SerializeToElement(args);
    }
}

/// <summary>A card data cell: a boolean, number, string, null, or an array of objects. Maps to <c>TakoContentsCell</c>.</summary>
[JsonConverter(typeof(TakoContentsCellConverter))]
public readonly struct TakoContentsCell
{
    internal TakoContentsCell(
        bool? boolean,
        double? number,
        string? text,
        IList<IDictionary<string, JsonElement>>? array
    )
    {
        Boolean = boolean;
        Number = number;
        String = text;
        Array = array;
    }

    /// <summary>The value when the cell is a boolean.</summary>
    public bool? Boolean { get; }

    /// <summary>The value when the cell is a number.</summary>
    public double? Number { get; }

    /// <summary>The value when the cell is a string.</summary>
    public string? String { get; }

    /// <summary>The value when the cell is an array of objects (a column of type <c>array</c>).</summary>
    public IList<IDictionary<string, JsonElement>>? Array { get; }

    /// <summary>True when the cell is null.</summary>
    public bool IsNull => Boolean is null && Number is null && String is null && Array is null;
}

internal sealed class TakoContentsCellConverter : JsonConverter<TakoContentsCell>
{
    public override TakoContentsCell Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        switch (reader.TokenType)
        {
            case JsonTokenType.Null:
                return default;
            case JsonTokenType.True:
                return new TakoContentsCell(true, null, null, null);
            case JsonTokenType.False:
                return new TakoContentsCell(false, null, null, null);
            case JsonTokenType.Number:
                return new TakoContentsCell(null, reader.GetDouble(), null, null);
            case JsonTokenType.String:
                return new TakoContentsCell(null, null, reader.GetString(), null);
            case JsonTokenType.StartArray:
                var array = JsonSerializer.Deserialize<List<IDictionary<string, JsonElement>>>(
                    ref reader,
                    options
                );
                return new TakoContentsCell(null, null, null, array);
            default:
                throw new JsonException(
                    "A Tako Contents cell must be a boolean, number, string, null or an array of objects."
                );
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        TakoContentsCell value,
        JsonSerializerOptions options
    )
    {
        if (value.Boolean is { } boolean)
        {
            writer.WriteBooleanValue(boolean);
        }
        else if (value.Number is { } number)
        {
            writer.WriteNumberValue(number);
        }
        else if (value.String is { } text)
        {
            writer.WriteStringKeepingSurrogates(text);
        }
        else if (value.Array is { } array)
        {
            JsonSerializer.Serialize(writer, array, options);
        }
        else
        {
            writer.WriteNullValue();
        }
    }
}

/// <summary>A column of a <see cref="TakoContentsDataset"/>. <c>Type</c> is a string because Tako may add types (<c>array</c>, <c>boolean</c>, <c>date</c>, <c>datetime</c>, <c>number</c>, <c>string</c>).</summary>
public sealed class TakoContentsDatasetColumn
{
    /// <summary>Column name.</summary>
    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    /// <summary>Column type.</summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "";

    /// <summary>Unit of the values.</summary>
    [JsonPropertyName("unit")]
    public string? Unit { get; set; }
}

/// <summary>Source of a <see cref="TakoContentsDataset"/>. <c>Index</c> is <c>data</c> or <c>web</c>, and any other string.</summary>
public sealed class TakoContentsDatasetSource
{
    /// <summary>Source name.</summary>
    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    /// <summary>Source index.</summary>
    [JsonPropertyName("index")]
    public string? Index { get; set; }
}

/// <summary>Inline dataset of a Tako Contents item. Columns of type <c>array</c> hold arrays of objects. Maps to <c>TakoContentItem['dataset']</c>.</summary>
public sealed class TakoContentsDataset
{
    /// <summary>Columns.</summary>
    [JsonPropertyName("columns")]
    public IList<TakoContentsDatasetColumn> Columns { get; set; } = [];

    /// <summary>Rows.</summary>
    [JsonPropertyName("rows")]
    public IList<IList<TakoContentsCell>> Rows { get; set; } = [];

    /// <summary>Total rows.</summary>
    [JsonPropertyName("total_rows")]
    public double TotalRows { get; set; }

    /// <summary>Whether the rows were truncated.</summary>
    [JsonPropertyName("truncated")]
    public bool Truncated { get; set; }

    /// <summary>Dataset reference.</summary>
    [JsonPropertyName("ref")]
    public string Ref { get; set; } = "";

    /// <summary>Sources.</summary>
    [JsonPropertyName("sources")]
    public IList<TakoContentsDatasetSource> Sources { get; set; } = [];

    /// <summary>Provenance: <c>query</c> or <c>web_extraction</c>, and any other string.</summary>
    [JsonPropertyName("provenance")]
    public string? Provenance { get; set; }

    /// <summary>Fields the schema does not declare.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}

/// <summary>A column of the manifest of a Tako Contents item. Maps to <c>TakoContentItem['manifest']</c>.</summary>
public sealed class TakoContentsManifestColumn
{
    /// <summary>Data type. Tako may add types, so any string is accepted.</summary>
    [JsonPropertyName("dtype")]
    public string? Dtype { get; set; }

    /// <summary>Entity.</summary>
    [JsonPropertyName("entity")]
    public string? Entity { get; set; }

    /// <summary>Metric.</summary>
    [JsonPropertyName("metric")]
    public string? Metric { get; set; }

    /// <summary>Name.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>Unit.</summary>
    [JsonPropertyName("unit")]
    public string? Unit { get; set; }

    /// <summary>Set on a premium column, such as <c>company_record</c> or <c>person_contact</c>.</summary>
    [JsonPropertyName("premium_class")]
    public string? PremiumClass { get; set; }

    /// <summary>Fields the schema does not declare.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}

/// <summary>
/// One content item: the Tako Search content shape (<see cref="TakoResultContent"/>) plus export fields. Card data also
/// allows <c>array</c> columns, whose cells are arrays of objects. Maps to <c>TakoContentItem</c>.
/// </summary>
public sealed class TakoContentItem
{
    /// <summary><c>card_json</c>, <c>csv</c>, <c>json_compact</c> or <c>json_records</c>.</summary>
    [JsonPropertyName("content_format")]
    public string? ContentFormat { get; set; }

    /// <summary>Cost. For a quote, a price rather than a charge.</summary>
    [JsonPropertyName("cost")]
    public double? Cost { get; set; }

    /// <summary>Serialized data.</summary>
    [JsonPropertyName("data")]
    public string? Data { get; set; }

    /// <summary>Records. Cells of an <c>array</c> column are arrays of objects.</summary>
    [JsonPropertyName("records")]
    public IList<IDictionary<string, TakoContentsCell>>? Records { get; set; }

    /// <summary>Inline dataset.</summary>
    [JsonPropertyName("dataset")]
    public TakoContentsDataset? Dataset { get; set; }

    /// <summary>Card data.</summary>
    [JsonPropertyName("card_data")]
    public IDictionary<string, JsonElement>? CardData { get; set; }

    /// <summary>Card data schema.</summary>
    [JsonPropertyName("card_data_schema")]
    public IDictionary<string, JsonElement>? CardDataSchema { get; set; }

    /// <summary>Signed download link of a <c>url</c> delivery.</summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    /// <summary>Expiry of <see cref="Url"/>.</summary>
    [JsonPropertyName("expires_at")]
    public string? ExpiresAt { get; set; }

    /// <summary>Total rows.</summary>
    [JsonPropertyName("total_rows")]
    public double? TotalRows { get; set; }

    /// <summary>Whether the rows were truncated.</summary>
    [JsonPropertyName("truncated")]
    public bool? Truncated { get; set; }

    /// <summary>Distinct records per premium class among delivered rows.</summary>
    [JsonPropertyName("premium_rows")]
    public IDictionary<string, double>? PremiumRows { get; set; }

    /// <summary>Column header to the 0-based delivered-row positions whose premium value was withheld.</summary>
    [JsonPropertyName("redacted_cells")]
    public IDictionary<string, IList<double>>? RedactedCells { get; set; }

    /// <summary>Full set size when the card lists only a capped slice of it.</summary>
    [JsonPropertyName("total_matching")]
    public double? TotalMatching { get; set; }

    /// <summary>Export pricing.</summary>
    [JsonPropertyName("export_pricing")]
    public TakoExportPricing? ExportPricing { get; set; }

    /// <summary>Manifest. Premium columns carry <c>premium_class</c>.</summary>
    [JsonPropertyName("manifest")]
    public IList<TakoContentsManifestColumn>? Manifest { get; set; }

    /// <summary>The URL the call fetched.</summary>
    [JsonPropertyName("source_url")]
    public string SourceUrl { get; set; } = "";

    /// <summary>How Tako answered: <c>inline</c>, <c>url</c> or <c>quote</c> (its cost is a price, not a charge). New values may be added.</summary>
    [JsonPropertyName("delivery")]
    public string? Delivery { get; set; }

    /// <summary>Describes the whole card, not only the delivered rows. Null for a web page; may be null on a quote.</summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>The request's offset, echoed on a card export.</summary>
    [JsonPropertyName("offset")]
    public double? Offset { get; set; }

    /// <summary>True when premium cells are revealed.</summary>
    [JsonPropertyName("premium")]
    public bool? Premium { get; set; }

    /// <summary>Fields the schema does not declare.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}

/// <summary>Output of the Tako Contents tool. Deserialize the tool output into <see cref="TakoContentsOutput"/>. Maps to <c>TakoContentsResponse</c>.</summary>
public sealed class TakoContentsResponse
{
    /// <summary>Request id.</summary>
    [JsonPropertyName("request_id")]
    public string RequestId { get; set; } = "";

    /// <summary>One item per call today.</summary>
    [JsonPropertyName("contents")]
    public IList<TakoContentItem>? Contents { get; set; }

    /// <summary>Usage. <c>TotalCostUsd</c> is the call's charge.</summary>
    [JsonPropertyName("usage")]
    public TakoUsage? Usage { get; set; }

    /// <summary>Fields the schema does not declare.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}

/// <summary>
/// Output of the Tako Contents tool: a <see cref="TakoContentsResponse"/> or a <see cref="GatewayToolError"/>. Maps to
/// <c>TakoContentsOutput</c> (<c>TakoContentsError | TakoContentsResponse</c>, where <c>TakoContentsError</c> is <c>GatewayToolError</c>).
/// </summary>
[JsonConverter(typeof(TakoContentsOutputConverter))]
public sealed class TakoContentsOutput
{
    /// <summary>The response. Null when the tool returned an error.</summary>
    public TakoContentsResponse? Response { get; set; }

    /// <summary>The error (<c>TakoContentsError</c>). Null when the tool returned a response.</summary>
    public GatewayToolError? Error { get; set; }
}

internal sealed class TakoContentsOutputConverter : JsonConverter<TakoContentsOutput>
{
    private static readonly string[] GatewayToolErrorCodes =
    [
        "api_error",
        "configuration_error",
        "execution_error",
        "gateway_rate_limit",
        "invalid_input",
        "rate_limit",
        "timeout",
        "unknown",
        "unknown_tool",
    ];

    public override TakoContentsOutput? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        if (root.ValueKind != JsonValueKind.Object)
        {
            throw new JsonException("The Tako Contents output must be an object.");
        }

        // Upstream tries the response branch first: a response has request_id and keeps `error` and `message` as extra fields.
        var raw = root.GetRawText();
        if (
            root.TryGetProperty("request_id", out var requestId)
            && requestId.ValueKind == JsonValueKind.String
        )
        {
            return new TakoContentsOutput
            {
#pragma warning disable RS0030 // Text that was already parsed and checked.
                Response = JsonSerializer.Deserialize<TakoContentsResponse>(raw, options),
#pragma warning restore RS0030
            };
        }

        if (
            root.TryGetProperty("error", out var code)
            && code.ValueKind == JsonValueKind.String
            && Array.IndexOf(GatewayToolErrorCodes, code.GetStringValue()) >= 0
            && root.TryGetProperty("message", out var message)
            && message.ValueKind == JsonValueKind.String
        )
        {
            return new TakoContentsOutput
            {
#pragma warning disable RS0030 // Text that was already parsed and checked.
                Error = JsonSerializer.Deserialize<GatewayToolError>(raw, options),
#pragma warning restore RS0030
            };
        }

        throw new JsonException(
            "The Tako Contents output must be a response (request_id) or a gateway tool error."
        );
    }

    public override void Write(
        Utf8JsonWriter writer,
        TakoContentsOutput value,
        JsonSerializerOptions options
    )
    {
        if (value.Error is not null && value.Response is not null)
        {
            throw new JsonException(
                "A Tako Contents output holds a Response or an Error, not both."
            );
        }

        if (value.Error is { } error)
        {
            JsonSerializer.Serialize(writer, error, options);
        }
        else if (value.Response is { } response)
        {
            JsonSerializer.Serialize(writer, response, options);
        }
        else
        {
            writer.WriteNullValue();
        }
    }
}
