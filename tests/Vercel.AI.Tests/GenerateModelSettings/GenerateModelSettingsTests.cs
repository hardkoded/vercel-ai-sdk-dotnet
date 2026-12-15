// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text;
using System.Text.Json;
using Vercel.AI.Gateway.Scripts;
using Script = Vercel.AI.Gateway.Scripts.GenerateModelSettings;

namespace Vercel.AI.Tests.GenerateModelSettings;

/// <summary>Port of <c>packages/gateway/scripts/generate-model-settings.test.ts</c>.</summary>
public sealed class GenerateModelSettingsTests
{
    private const string Prefix = "packages/gateway/scripts/generate-model-settings.test.ts::";
    private const string Commit = "400bedd59ddae3f428bdd28378d834f485a38e52";

    public static TheoryData<string[]> DecisionTypes =>
        new()
        {
            new[] { "evaluation" },
            new[] { "decision" },
            new[] { "evaluation", "decision" },
            new[] { "decision", "evaluation" },
        };

    [Theory]
    [MemberData(nameof(DecisionTypes))]
    [UpstreamTest(
        Prefix + "writes decision catalog definitions for upstream types $types",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Writes_decision_catalog_definitions_for_upstream_types(string[] types)
    {
        var run = await RunAsync(types.Select(type => ($"provider/{type}", type)));

        var written = Assert.Single(run.Written);
        Assert.Contains("GatewayModelCatalog.cs", written.Path);
        Assert.Contains(
            string.Join(
                "\n",
                [
                    "        [GatewayModelType.Decision] = new Dictionary<string, GatewayModelRowSpec>",
                    "        {",
                    .. types
                        .OrderBy(type => type, StringComparer.Ordinal)
                        .Select(type =>
                            $"            [\"provider/{type}\"] = new() {{ Providers = [] }},"
                        ),
                    "        },",
                ]
            ),
            written.Content
        );
        Assert.Equal(1, run.FormatCalls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "writes extraction catalog definitions for upstream extraction models",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Writes_extraction_catalog_definitions_for_upstream_extraction_models()
    {
        var run = await RunAsync([("provider/extract", "extraction")]);

        var written = Assert.Single(run.Written);
        Assert.Contains("GatewayModelCatalog.cs", written.Path);
        Assert.Contains(
            string.Join(
                "\n",
                [
                    "        [GatewayModelType.Extraction] = new Dictionary<string, GatewayModelRowSpec>",
                    "        {",
                    "            [\"provider/extract\"] = new() { Providers = [] },",
                    "        },",
                ]
            ),
            written.Content
        );
        Assert.Equal(1, run.FormatCalls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "preserves surrounding catalog code and existing model specs between markers",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Preserves_surrounding_catalog_code_and_existing_model_specs_between_markers()
    {
        var existing = string.Join(
            "\n",
            "// header",
            "// BEGIN GENERATED GATEWAY MODEL DEFINITIONS",
            "internal static readonly object Definitions = new();",
            "// END GENERATED GATEWAY MODEL DEFINITIONS",
            "internal static readonly object Catalog = new();"
        );

        var run = await RunAsync([("scaledown/extract-1", "extraction")], existing);

        Assert.Equal(1, run.FormatCalls);
        var written = Assert.Single(run.Written).Content;
        Assert.Contains("// header", written);
        Assert.Contains("internal static readonly object Catalog = new();", written);
        // Existing spec for scaledown/extract-1 is preserved rather than reset.
        Assert.Contains(
            "[\"scaledown/extract-1\"] = new() { Providers = [\"scaledown\"] }",
            written
        );
    }

    private static async Task<Run> RunAsync(
        IEnumerable<(string Id, string Type)> models,
        string? existing = null
    )
    {
        var body = JsonSerializer.Serialize(
            new { data = models.Select(m => new { id = m.Id, type = m.Type }) }
        );
        using var http = new HttpClient(new StubHandler(body));
        var written = new List<(string Path, string Content)>();
        var formatCalls = 0;
        var host = new GenerateModelSettingsHost(http, "out/GatewayModelCatalog.cs")
        {
            ReadFile = _ => existing ?? throw new FileNotFoundException(),
            WriteFile = (path, content) => written.Add((path, content)),
            Format = _ => formatCalls++,
            Log = _ => { },
        };

        await Script.MainAsync(host);
        return new Run(written, formatCalls);
    }

    private sealed record Run(List<(string Path, string Content)> Written, int FormatCalls);

    private sealed class StubHandler(string body) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        ) =>
            Task.FromResult(
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(body, Encoding.UTF8, "application/json"),
                }
            );
    }
}
