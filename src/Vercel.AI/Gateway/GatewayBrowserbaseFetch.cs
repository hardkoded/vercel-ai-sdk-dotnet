// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Gateway;

/// <summary>
/// Declares the Gateway Browserbase Fetch tool: fetches a page through Browserbase and returns the raw body, Markdown, or JSON
/// extracted with a schema. The AI Gateway executes it for any model. Maps to <c>gatewayTools.browserbaseFetch</c>.
/// </summary>
public static class GatewayBrowserbaseFetch
{
    private const string InputSchemaJson =
        @"{
  ""type"": ""object"",
  ""properties"": {
    ""url"": { ""type"": ""string"", ""description"": ""URL of the page to fetch."" },
    ""allow_redirects"": { ""type"": ""boolean"", ""description"": ""Whether to follow HTTP redirects (default: false)."" },
    ""allow_insecure_ssl"": { ""type"": ""boolean"", ""description"": ""Whether to bypass TLS certificate verification (default: false). Only use for trusted hosts."" },
    ""proxies"": { ""type"": ""boolean"", ""description"": ""Whether to route the request through Browserbase proxies (default: false)."" },
    ""format"": { ""enum"": [ ""raw"", ""json"", ""markdown"" ], ""description"": ""Output format. raw returns the response body unchanged, markdown returns page content as Markdown, and json returns structured content using schema."" },
    ""schema"": { ""type"": ""object"", ""description"": ""JSON Schema for structured extraction. Only use with format set to json."" }
  },
  ""required"": [ ""url"" ]
}";

    private const string OutputSchemaJson =
        @"{
  ""anyOf"": [
    {
      ""type"": ""object"",
      ""properties"": {
        ""id"": { ""type"": ""string"" },
        ""content"": { ""anyOf"": [ { ""type"": ""string"" }, { ""type"": ""object"" } ] },
        ""contentType"": { ""type"": ""string"" },
        ""encoding"": { ""type"": ""string"" },
        ""headers"": { ""type"": ""object"", ""additionalProperties"": { ""type"": ""string"" } },
        ""statusCode"": { ""type"": ""number"" }
      },
      ""required"": [ ""id"", ""content"", ""contentType"", ""encoding"", ""headers"", ""statusCode"" ]
    },
    {
      ""type"": ""object"",
      ""properties"": {
        ""error"": { ""enum"": [ ""api_error"", ""configuration_error"", ""execution_error"", ""invalid_input"", ""rate_limit"", ""timeout"", ""unknown"" ] },
        ""statusCode"": { ""type"": ""number"" },
        ""message"": { ""type"": ""string"" }
      },
      ""required"": [ ""error"", ""message"" ]
    }
  ]
}";

    /// <summary>Input schema the model fills: <c>url</c> and the optional fetch settings.</summary>
    public static JsonElement InputSchema { get; } = Parse(InputSchemaJson);

    /// <summary>Output schema: a fetch response or an error.</summary>
    public static JsonElement OutputSchema { get; } = Parse(OutputSchemaJson);

    /// <summary>
    /// Creates the Browserbase Fetch tool. The tool is executed by the AI Gateway, so it has no local execute function.
    /// Maps to <c>gatewayTools.browserbaseFetch</c>.
    /// </summary>
    public static Tool Create(GatewayBrowserbaseFetchConfig? config = null)
    {
        return Tool.ProviderExecuted(
            "gateway.browserbase_fetch",
            "browserbase_fetch",
            (config ?? new GatewayBrowserbaseFetchConfig()).ToArgs(),
            InputSchema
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

/// <summary>Configuration of the Gateway Browserbase Fetch tool. Maps to <c>BrowserbaseFetchConfig</c>.</summary>
public sealed class GatewayBrowserbaseFetchConfig
{
    /// <summary>Whether to follow HTTP redirects. The Gateway default is false. Maps to <c>allowRedirects</c>.</summary>
    public bool? AllowRedirects { get; set; }

    /// <summary>Whether to bypass TLS certificate verification. The Gateway default is false. Maps to <c>allowInsecureSsl</c>.</summary>
    public bool? AllowInsecureSsl { get; set; }

    /// <summary>Whether to route the request through Browserbase proxies. The Gateway default is false. Maps to <c>proxies</c>.</summary>
    public bool? Proxies { get; set; }

    /// <summary>Output format: <c>raw</c>, <c>markdown</c> or <c>json</c>. The Gateway default is <c>raw</c>. Maps to <c>format</c>.</summary>
    public string? Format { get; set; }

    /// <summary>JSON Schema for the extracted content. Only used when <see cref="Format"/> is <c>json</c>. Maps to <c>schema</c>.</summary>
    public JsonElement? Schema { get; set; }

    internal JsonElement ToArgs()
    {
        var args = new JsonObject();
        if (AllowRedirects.HasValue)
        {
            args["allowRedirects"] = AllowRedirects.Value;
        }

        if (AllowInsecureSsl.HasValue)
        {
            args["allowInsecureSsl"] = AllowInsecureSsl.Value;
        }

        if (Proxies.HasValue)
        {
            args["proxies"] = Proxies.Value;
        }

        if (Format != null)
        {
            args["format"] = Format;
        }

        if (Schema is { ValueKind: not JsonValueKind.Undefined } schema)
        {
            args["schema"] = schema.ToNode();
        }

        return JsonStrings.SerializeToElement(args);
    }
}
