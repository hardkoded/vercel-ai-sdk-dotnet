// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Immutable;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

namespace Vercel.AI.Tests.NoDirectJsonParse;

/// <summary>Port of <c>tools/oxlint-plugin-ai-sdk/no-direct-json-parse.test.mjs</c> &gt; <c>no-direct-json-parse</c>.</summary>
// The catalog lists only packages/*.test.ts files, so these methods carry no UpstreamTest attribute.
public sealed class NoDirectJsonParseTests
{
    [Fact]
    public async Task Reports_direct_JSON_parsing()
    {
        foreach (
            var source in new[]
            {
                "JsonDocument.Parse(text);",
                "JsonNode.Parse(text);",
                "JsonElement.Parse(text);",
                "JsonSerializer.Deserialize<string>(text);",
                "Func<string, JsonDocumentOptions, JsonDocument> parse = JsonDocument.Parse;",
                "var data = await response.Content.ReadFromJsonAsync<string>();",
                "var data = await new HttpClient().GetFromJsonAsync<string>(text);",
                "var data = await ((HttpRequest)null!).ReadFromJsonAsync<string>();",
                "JsonStrings.ParseDocument(text);",
                "JsonStrings.ParseNode(text);",
            }
        )
        {
            var diagnostics = await LintCodeAsync(source);
            Assert.True(diagnostics.Length == 1, source);
        }
    }

    [Fact]
    public async Task Allows_the_helpers_schema_builders_and_response_creation()
    {
        foreach (
            var source in new[]
            {
                "SecureJson.Parse(text);",
                "SecureJson.ParseDocument(text);",
                "JsonSerializer.Serialize(text);",
                "JsonStrings.ParseLiteral(\"{}\");",
                "new JsonObject().ToElement();",
                "Results.Json(new { ok = true });",
            }
        )
        {
            var diagnostics = await LintCodeAsync(source);
            Assert.True(diagnostics.Length == 0, source);
        }
    }

    private static async Task<ImmutableArray<Diagnostic>> LintCodeAsync(string source)
    {
        var code = $$"""
            using System;
            using System.Net.Http;
            using System.Net.Http.Json;
            using System.Text.Json;
            using System.Text.Json.Nodes;
            using System.Threading.Tasks;
            using Microsoft.AspNetCore.Http;
            using Vercel.AI.ProviderUtils;

            internal static class Code
            {
                internal static async Task Run(string text, HttpResponseMessage response)
                {
                    await Task.Yield();
                    {{source}}
                }
            }
            """;

        // The name lets the snippet see the SDK's internal helpers, as InternalsVisibleTo does for this assembly.
        var compilation = CSharpCompilation.Create(
            typeof(NoDirectJsonParseTests).Assembly.GetName().Name,
            [CSharpSyntaxTree.ParseText(code)],
            ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
                .Split(Path.PathSeparator)
                .Select(path => MetadataReference.CreateFromFile(path)),
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
        );
        Assert.Empty(
            compilation.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error)
        );

        var directory = typeof(NoDirectJsonParseTests)
            .Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .Single(attribute => attribute.Key == "BannedApiAnalyzers")
            .Value!;
        var analyzers = Directory
            .GetFiles(directory, "*BannedApiAnalyzers.dll")
            .SelectMany(path => Assembly.LoadFrom(path).GetTypes())
            .Where(type => !type.IsAbstract && typeof(DiagnosticAnalyzer).IsAssignableFrom(type))
            .Select(type => (DiagnosticAnalyzer)Activator.CreateInstance(type)!)
            .ToImmutableArray();
        var options = new AnalyzerOptions([new BannedSymbols()]);
        var diagnostics = await compilation
            .WithAnalyzers(analyzers, options)
            .GetAnalyzerDiagnosticsAsync();
        return [.. diagnostics.Where(d => d.Id is "RS0030" or "AD0001")];
    }

    private sealed class BannedSymbols : AdditionalText
    {
        public override string Path { get; } =
            System.IO.Path.Combine(AppContext.BaseDirectory, "BannedSymbols.txt");

        public override SourceText GetText(CancellationToken cancellationToken = default) =>
            SourceText.From(File.ReadAllText(Path));
    }
}
