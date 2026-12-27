// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Gateway;

/// <summary>
/// Declares the Gateway Browserbase Search tool: a web search through Browserbase. The AI Gateway executes it for any
/// model. Maps to <c>gatewayTools.browserbaseSearch</c>.
/// </summary>
public static class GatewayBrowserbaseSearch
{
    private const string InputSchemaJson =
        @"{
  ""type"": ""object"",
  ""properties"": {
    ""query"": { ""type"": ""string"", ""minLength"": 1, ""maxLength"": 200, ""description"": ""Web search query. Must be between 1 and 200 characters."" },
    ""num_results"": { ""type"": ""integer"", ""minimum"": 1, ""maximum"": 25, ""description"": ""Maximum number of results to return (1-25, default: 10)."" }
  },
  ""required"": [ ""query"" ]
}";

    private const string OutputSchemaJson =
        @"{
  ""anyOf"": [
    {
      ""type"": ""object"",
      ""properties"": {
        ""query"": { ""type"": ""string"" },
        ""requestId"": { ""type"": ""string"" },
        ""results"": {
          ""type"": ""array"",
          ""items"": {
            ""type"": ""object"",
            ""properties"": {
              ""id"": { ""type"": ""string"" },
              ""title"": { ""type"": ""string"" },
              ""url"": { ""type"": ""string"" },
              ""author"": { ""type"": ""string"" },
              ""favicon"": { ""type"": ""string"" },
              ""image"": { ""type"": ""string"" },
              ""publishedDate"": { ""type"": ""string"" }
            },
            ""required"": [ ""id"", ""title"", ""url"" ]
          }
        }
      },
      ""required"": [ ""query"", ""requestId"", ""results"" ]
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

    /// <summary>Input schema the model fills: <c>query</c> and <c>num_results</c>.</summary>
    public static JsonElement InputSchema { get; } = Parse(InputSchemaJson);

    /// <summary>Output schema: a search response or an error.</summary>
    public static JsonElement OutputSchema { get; } = Parse(OutputSchemaJson);

    /// <summary>
    /// Creates the Browserbase Search tool. The tool is executed by the AI Gateway, so it has no local execute function.
    /// Maps to <c>gatewayTools.browserbaseSearch</c>.
    /// </summary>
    public static Tool Create(GatewayBrowserbaseSearchConfig? config = null)
    {
        return Tool.ProviderExecuted(
            "gateway.browserbase_search",
            "browserbase_search",
            (config ?? new GatewayBrowserbaseSearchConfig()).ToArgs(),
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

/// <summary>Configuration of the Gateway Browserbase Search tool. Maps to <c>BrowserbaseSearchConfig</c>.</summary>
public sealed class GatewayBrowserbaseSearchConfig
{
    /// <summary>Default maximum number of results to return (1-25, default: 10). Maps to <c>numResults</c>.</summary>
    public int? NumResults { get; set; }

    internal JsonElement ToArgs()
    {
        var args = new JsonObject();
        if (NumResults.HasValue)
        {
            args["numResults"] = NumResults.Value;
        }

        return JsonStrings.SerializeToElement(args);
    }
}
