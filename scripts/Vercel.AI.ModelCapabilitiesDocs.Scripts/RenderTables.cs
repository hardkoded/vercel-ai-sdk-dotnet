// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using Vercel.AI.Provider;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Markdown rendering of the generated tables. Upstream <c>model-capabilities-docs/render-tables.mjs</c>.</summary>
internal static class RenderTables
{
    private const string Unknown = "Unknown";

    /// <summary>Upstream <c>renderCapabilityTable</c>. Empty when no model has a row.</summary>
    public static string RenderCapabilityTable(
        IReadOnlyList<CatalogModel> entries,
        CapabilityTable table
    )
    {
        var rows = RenderCapabilityRows(
            table.Filter is null ? entries : entries.Where(table.Filter),
            table
        );
        return rows.Count == 0
            ? string.Empty
            : RenderTable(["Model", .. table.Columns.Select(column => column.Heading)], rows);
    }

    /// <summary>Upstream <c>renderProviderOptionTable</c>.</summary>
    public static string RenderProviderOptionTable(
        IReadOnlyList<ProviderOptionGroup> options,
        string? section = null
    )
    {
        return RenderTable(
            ["Operation", "Option", "Description"],
            [
                .. options
                    .Where(group => section is null || section == group.Operation)
                    .SelectMany(group =>
                        group.Definitions.Select(definition =>
                            (IReadOnlyList<string>)
                                [
                                    group.Operation,
                                    $"`{definition.Key}`",
                                    string.Join(
                                        " ",
                                        definition.Value.Description.Split(
                                            (char[]?)null,
                                            StringSplitOptions.RemoveEmptyEntries
                                        )
                                    ),
                                ]
                        )
                    ),
            ]
        );
    }

    /// <summary>Upstream <c>replaceGeneratedTable</c>. The markers are HTML comments, because the docs are Markdown.</summary>
    public static string ReplaceGeneratedTable(string source, string id, string table)
    {
        var start = $"<!-- model-capabilities:{id}:start -->";
        var end = $"<!-- model-capabilities:{id}:end -->";
        var startIndex = source.IndexOf(start, StringComparison.Ordinal);
        var endIndex = source.IndexOf(end, StringComparison.Ordinal);
        if (
            startIndex < 0
            || endIndex < startIndex
            || source.IndexOf(start, startIndex + start.Length, StringComparison.Ordinal) != -1
            || source.IndexOf(end, endIndex + end.Length, StringComparison.Ordinal) != -1
        )
        {
            throw new InvalidOperationException(
                $"Missing or duplicate generated table markers: {id}"
            );
        }

        var replacement = table.Length == 0 ? "\n\n" : $"\n\n{table}\n\n";
        return source[..(startIndex + start.Length)] + replacement + source[endIndex..];
    }

    /// <summary>Upstream <c>formatSupport</c>. Takes a <see cref="bool"/> or a <see cref="ModelCapability"/>.</summary>
    public static string FormatSupport(object? value)
    {
        return value switch
        {
            true => "✅",
            false => "❌",
            ModelCapability { IsUnknown: true } => Unknown,
            ModelCapability { Condition: { } condition } => $"Conditional: {condition}",
            ModelCapability capability => FormatSupport(capability.IsSupported),
            _ => throw new InvalidOperationException($"Invalid capability value: {value}"),
        };
    }

    private static List<IReadOnlyList<string>> RenderCapabilityRows(
        IEnumerable<CatalogModel> entries,
        CapabilityTable table
    )
    {
        var rows = new List<IReadOnlyList<string>>();
        foreach (var (modelId, capabilities) in entries)
        {
            var section = table.Capability(capabilities);
            if (section is null)
            {
                continue;
            }

            var values = table.Columns.Select(column => column.Value(section)).ToList();
            if (values.Any(value => value is ModelCapability { IsUnknown: true }))
            {
                continue;
            }

            var cells = table
                .Columns.Select(
                    (column, index) => (column.Format ?? FormatSupport).Invoke(values[index])
                )
                .ToList();
            // Optional capabilities can also be formatted as unknown.
            if (cells.Contains(Unknown))
            {
                continue;
            }

            rows.Add([$"`{table.FormatModelId?.Invoke(modelId) ?? modelId}`", .. cells]);
        }

        return rows;
    }

    private static string FormatCell(string value)
    {
        return value.Replace("|", "\\|", StringComparison.Ordinal).Replace('\n', ' ');
    }

    private static string RenderRow(IReadOnlyList<string> row, IReadOnlyList<int> widths)
    {
        return $"| {string.Join(" | ", row.Select((cell, index) => FormatCell(cell).PadRight(widths[index])))} |";
    }

    private static string RenderTable(
        IReadOnlyList<string> headers,
        IReadOnlyList<IReadOnlyList<string>> rows
    )
    {
        var widths = headers
            .Select(
                (header, index) =>
                    rows.Select(row => FormatCell(row[index]).Length)
                        .Append(header.Length)
                        .Append(3)
                        .Max()
            )
            .ToList();
        var table = new StringBuilder(RenderRow(headers, widths));
        table
            .Append('\n')
            .Append(RenderRow([.. widths.Select(width => new string('-', width))], widths));
        foreach (var row in rows)
        {
            table.Append('\n').Append(RenderRow(row, widths));
        }

        return table.ToString();
    }
}
