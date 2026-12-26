// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text;
using System.Text.Json;
using Vercel.AI.Gateway;
using Vercel.AI.Gateway.Scripts;
using Catalog = Vercel.AI.Gateway.GatewayModelCatalog;
using Script = Vercel.AI.Gateway.Scripts.GenerateModelSettings;

namespace Vercel.AI.Tests.GenerateModelSettings;

/// <summary>Port of <c>packages/gateway/scripts/generate-model-settings.test.ts</c>.</summary>
public sealed class GenerateModelSettingsTests
{
    private const string Prefix = "packages/gateway/scripts/generate-model-settings.test.ts::";
    private const string Commit = "f95e48f42de475328582adc92ea30e20307ced81";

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
        var run = await RunAsync(
            types.Select(type => new Model($"provider/{type}", type)),
            types.ToDictionary(type => $"provider/{type}", _ => new[] { "provider" })
        );

        Assert.Contains(
            string.Join(
                "\n",
                [
                    "        [GatewayModelType.Decision] = new Dictionary<string, GatewayModelRowSpec>",
                    "        {",
                    .. types
                        .OrderBy(type => type, StringComparer.Ordinal)
                        .Select(type =>
                            $"            [\"provider/{type}\"] = new() {{ Providers = [\"provider\"] }},"
                        ),
                    "        },",
                ]
            ),
            run.Catalog
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "fills new rows from the providers listed by the endpoints route",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Fills_new_rows_from_the_providers_listed_by_the_endpoints_route()
    {
        var run = await RunAsync(
            [
                new("anthropic/claude-new", "language", Tags: ["reasoning"]),
                new("creator/chat", "language", Tags: ["tool-use"]),
                new("provider/extract", "extraction"),
            ],
            new()
            {
                ["anthropic/claude-new"] = ["bedrock", "vertexAnthropic", "anthropic"],
                ["creator/chat"] = ["deepinfra", "bedrock", "deepinfra"],
                ["provider/extract"] = ["provider"],
            }
        );

        Assert.Contains(
            "[\"anthropic/claude-new\"] = new() { Providers = [\"anthropic\", \"bedrock\", \"vertex\"], Reasoning = true, BedrockAnthropic = true, VertexAnthropic = true },",
            run.Catalog
        );
        Assert.Contains(
            "[\"creator/chat\"] = new() { Providers = [\"bedrock\", \"deepinfra\"], Reasoning = false },",
            run.Catalog
        );
        Assert.Contains(
            string.Join(
                "\n",
                [
                    "        [GatewayModelType.Extraction] = new Dictionary<string, GatewayModelRowSpec>",
                    "        {",
                    "            [\"provider/extract\"] = new() { Providers = [\"provider\"] },",
                    "        },",
                ]
            ),
            run.Catalog
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "leaves out new models whose endpoints are not listed",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Leaves_out_new_models_whose_endpoints_are_not_listed()
    {
        var run = await RunAsync(
            [new("creator/chat", "language"), new("creator/chat-batch", "language")],
            new() { ["creator/chat"] = ["creator"] }
        );

        Assert.Contains("[\"creator/chat\"]", run.Catalog);
        Assert.DoesNotContain("\"creator/chat-batch\"", run.Catalog);
        Assert.Contains(run.Log, line =>
            line.StartsWith("::warning::", StringComparison.Ordinal)
            && line.Contains("creator/chat-batch")
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "writes a summary of derived, router, skipped, and removed rows when a path is set",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Writes_a_summary_of_derived_router_skipped_and_removed_rows_when_a_path_is_set()
    {
        var removedIds = Catalog
            .Definitions[GatewayModelType.Extraction]
            .Keys.OrderBy(id => id, StringComparer.Ordinal)
            .ToList();

        var run = await RunAsync(
            [
                new("creator/extract", "extraction"),
                new("creator/router", "extraction", Kind: "router"),
                new("creator/extract-batch", "extraction"),
            ],
            new() { ["creator/extract"] = ["creator", "deepinfra"] },
            summaryPath: "/tmp/summary.md"
        );

        Assert.Contains(
            "[\"creator/router\"] = new() { Providers = [], Router = true },",
            run.Catalog
        );
        Assert.DoesNotContain(run.Requests, url => url.Contains("creator/router"));
        List<string> sections =
        [
            "**New rows derived from public endpoints.** Check them for fields public data can't supply: `autoCache`, `tiers`, `bedrockMantle`, `variant`/`fast`, `overrides`.\n\n- `creator/extract`: `creator`, `deepinfra`",
            "**New router rows**, no options advertised:\n\n- `creator/router`",
            "**Skipped**, no listed endpoints (add these rows by hand):\n\n- `creator/extract-batch`",
        ];
        if (removedIds.Count > 0)
        {
            sections.Add(
                $"**Removed**, no longer listed:\n\n{string.Join("\n", removedIds.Select(id => $"- `{id}`"))}"
            );
        }

        Assert.Equal(
            $"{string.Join("\n\n", ["### Catalog changes", .. sections])}\n",
            Assert.Single(run.Written, write => write.Path == "/tmp/summary.md").Content
        );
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
        var (id, row) = Catalog.Definitions[GatewayModelType.Language].First();

        var run = await RunAsync([new(id, "language")], existing: existing);

        Assert.Contains("// header", run.Catalog);
        Assert.Contains("internal static readonly object Catalog = new();", run.Catalog);
        // The existing row is preserved without fetching its endpoints.
        var line = Script
            .GenerateModelDefinitionsBlock(
                new Dictionary<GatewayModelType, IReadOnlyDictionary<string, GatewayModelRowSpec>>
                {
                    [GatewayModelType.Language] = new Dictionary<string, GatewayModelRowSpec>
                    {
                        [id] = row,
                    },
                }
            )
            .Split('\n')
            .Single(l => l.Contains($"[\"{id}\"]", StringComparison.Ordinal));
        Assert.Contains(line, run.Catalog);
        Assert.Single(run.Requests);
    }

    private static async Task<Run> RunAsync(
        IEnumerable<Model> models,
        Dictionary<string, string[]>? endpoints = null,
        string? existing = null,
        string? summaryPath = null
    )
    {
        using var handler = new StubHandler(models.ToList(), endpoints ?? []);
        using var http = new HttpClient(handler);
        var written = new List<(string Path, string Content)>();
        var log = new List<string>();
        var formatCalls = 0;
        var host = new GenerateModelSettingsHost(http, "out/GatewayModelCatalog.cs")
        {
            ReadFile = _ => existing ?? throw new FileNotFoundException(),
            WriteFile = (path, content) => written.Add((path, content)),
            Format = _ => formatCalls++,
            Log = log.Add,
            SummaryPath = summaryPath,
        };

        await Script.MainAsync(host);
        Assert.Equal(1, formatCalls);
        var catalog = Assert.Single(written, write => write.Path == host.OutputPath).Content;
        return new Run(catalog, written, log, handler.Requests);
    }

    private sealed record Model(string Id, string Type, string? Kind = null, string[]? Tags = null);

    private sealed record Run(
        string Catalog,
        List<(string Path, string Content)> Written,
        List<string> Log,
        List<string> Requests
    );

    // The models list and the per-model endpoints route. Models missing from `endpoints` answer the
    // endpoints route with a 404. Upstream <c>stubApi</c>.
    private sealed class StubHandler(List<Model> models, Dictionary<string, string[]> endpoints)
        : HttpMessageHandler
    {
        public List<string> Requests { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            var url = request.RequestUri!.ToString();
            Requests.Add(url);
            object? body = null;
            if (url == Script.ApiUrl)
            {
                body = new
                {
                    data = models.Select(m => new
                    {
                        id = m.Id,
                        type = m.Type,
                        kind = m.Kind,
                        tags = m.Tags,
                    }),
                };
            }
            else if (
                endpoints.TryGetValue(
                    url[(Script.ApiUrl.Length + 1)..^"/endpoints".Length],
                    out var providers
                )
            )
            {
                body = new
                {
                    data = new { endpoints = providers.Select(p => new { provider_name = p }) },
                };
            }

            return Task.FromResult(
                new HttpResponseMessage(body is null ? HttpStatusCode.NotFound : HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        JsonSerializer.Serialize(body ?? new { }),
                        Encoding.UTF8,
                        "application/json"
                    ),
                }
            );
        }
    }
}
