// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>
/// Generates capability tables from the catalogs used by providers. <c>--check</c> verifies the checked-in files without
/// writing them. Upstream <c>tools/generate-model-capabilities-docs.mjs</c>.
/// </summary>
internal static class GenerateModelCapabilitiesDocs
{
    /// <summary>Upstream <c>main</c> (the top level of the script).</summary>
    public static async Task<int> MainAsync(string[] args, string repoRoot)
    {
        var check = args.Contains("--check");
        var unexpectedArguments = args.Where(arg => arg != "--check").ToList();
        if (unexpectedArguments.Count > 0)
        {
            throw new ArgumentException(
                $"Unknown arguments: {string.Join(", ", unexpectedArguments)}"
            );
        }

        // Finish generating and validating every document before writing files.
        var documents = await Task.WhenAll(
                Providers
                    .All.GroupBy(provider => provider.DocsPath, StringComparer.Ordinal)
                    .Select(providers => GenerateProviderDocsAsync(providers, repoRoot))
            )
            .ConfigureAwait(false);
        var updates = documents
            .Append(
                await GenerateGoogleVertexModelIds.GenerateAsync(repoRoot).ConfigureAwait(false)
            )
            .Where(document => document.Source != document.Content)
            .ToList();

        foreach (var (path, _, content) in updates)
        {
            if (check)
            {
                Console.Error.WriteLine($"Outdated model capabilities: {path}");
            }
            else
            {
                await WriteAsync(Path.Combine(repoRoot, path), content).ConfigureAwait(false);
                Console.WriteLine($"Updated {path}");
            }
        }

        if (check && updates.Count > 0)
        {
            Console.Error.WriteLine(
                "Run dotnet run --project scripts/Vercel.AI.ModelCapabilitiesDocs.Scripts to update these files."
            );
            return 1;
        }

        Console.WriteLine("Model capability documentation is up to date.");
        return 0;
    }

    // A unique temp file and a move, so that an interrupted run leaves no half-written document.
    private static async Task WriteAsync(string path, string content)
    {
        var temporary = $"{path}.{Guid.NewGuid():N}.tmp";
        try
        {
            await File.WriteAllTextAsync(temporary, content).ConfigureAwait(false);
            File.Move(temporary, path, overwrite: true);
        }
        finally
        {
            File.Delete(temporary);
        }
    }

    // Providers can share a document, as Google and Google Vertex AI do, so each document is written once.
    private static async Task<GeneratedDocument> GenerateProviderDocsAsync(
        IGrouping<string, ProviderDocs> providers,
        string repoRoot
    )
    {
        var source = await File.ReadAllTextAsync(Path.Combine(repoRoot, providers.Key))
            .ConfigureAwait(false);
        var content = source;
        foreach (var provider in providers)
        {
            foreach (var table in provider.Tables)
            {
                content = RenderTables.ReplaceGeneratedTable(
                    content,
                    table.Id,
                    RenderTables.RenderCapabilityTable(table.Entries ?? provider.Catalog, table)
                );
            }

            if (provider.ProviderOptionTables.Count > 0 && provider.ProviderOptions.Count == 0)
            {
                throw new InvalidOperationException(
                    $"Missing provider options for {provider.DocsPath}"
                );
            }

            foreach (var table in provider.ProviderOptionTables)
            {
                content = RenderTables.ReplaceGeneratedTable(
                    content,
                    table.Id,
                    RenderTables.RenderProviderOptionTable(provider.ProviderOptions, table.Section)
                );
            }
        }

        return new(providers.Key, source, content);
    }
}

/// <summary>A checked-in file, as it is and as it should be. <c>Path</c> is relative to the repo root.</summary>
internal sealed record GeneratedDocument(string Path, string Source, string Content);
