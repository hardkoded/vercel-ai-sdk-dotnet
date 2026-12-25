// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Testing;

namespace Vercel.AI.Tests.Upstream.ToolSearch;

/// <summary>A test helper that scripts one response per model call, for both <c>doGenerate</c> and <c>doStream</c>.</summary>
internal sealed class ScriptedToolModel(IReadOnlyList<IReadOnlyList<GeneratedContent>> steps)
    : ILanguageModel
{
    public List<LanguageModelCallOptions> Calls { get; } = [];

    public string SpecificationVersion => "V4";

    public string Provider => "test";

    public string ModelId => "test";

    public IReadOnlyDictionary<string, string> SupportedUrls { get; } = UrlSupport.None;

    public Action<int>? OnCall { get; set; }

    public Task<LanguageModelGenerateResult> DoGenerateAsync(
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    )
    {
        var step = Calls.Count;
        Calls.Add(options);
        OnCall?.Invoke(step);
        return Task.FromResult(
            new LanguageModelGenerateResult(
                steps[step],
                Finish(step),
                new LanguageModelUsage(1, 1, 2),
                "stop"
            )
        );
    }

    public Task<LanguageModelStreamResult> DoStreamAsync(
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    )
    {
        var step = Calls.Count;
        Calls.Add(options);
        OnCall?.Invoke(step);
        return Task.FromResult(new LanguageModelStreamResult(Stream(step)));
    }

    // As the upstream mocks: a response with a tool call finishes with "tool-calls", a text response with "stop".
    private FinishReason Finish(int step) =>
        steps[step].OfType<GeneratedToolCall>().Any() ? FinishReason.ToolCalls : FinishReason.Stop;

    private async IAsyncEnumerable<LanguageModelStreamPart> Stream(int step)
    {
        foreach (var content in steps[step])
        {
            switch (content)
            {
                case GeneratedToolCall call:
                    yield return new ToolCallStreamPart(
                        call.ToolCallId,
                        call.ToolName,
                        call.ArgumentsJson
                    );
                    break;
                case GeneratedText text:
                    yield return new TextStartStreamPart("text");
                    yield return new TextDeltaStreamPart("text", text.Text);
                    yield return new TextEndStreamPart("text");
                    break;
            }
        }

        yield return new FinishStreamPart(Finish(step), new LanguageModelUsage(1, 1, 2), "stop");
        await Task.CompletedTask;
    }
}

/// <summary>Builds the tools that the tool-search tests share.</summary>
internal static class ToolSearchSupport
{
    internal const string EmptySchema = "{\"type\":\"object\"}";

    internal static Tool Weather(
        string name = "getWeather",
        string? description = "Weather forecast.",
        Func<JsonElement, CancellationToken, Task<string>>? execute = null
    )
    {
        var tool = Tool.Function(
            name,
            description,
            "{\"type\":\"object\",\"properties\":{\"secretSchemaField\":{\"type\":\"string\"}},\"required\":[\"secretSchemaField\"]}",
            execute ?? ((_, _) => Task.FromResult("\"sunny\""))
        );
        tool.DeferLoading = true;
        return tool;
    }

    internal static Tool Deferred(string name, string? description = null)
    {
        var tool = Tool.Function(name, description, EmptySchema, null);
        tool.DeferLoading = true;
        return tool;
    }

    internal static Tool Caller(string name = "code", bool withMessage = true)
    {
        var tool = Tool.Function(name, null, EmptySchema, null);
        return ToolCallerUtils.ToolCaller(
            tool,
            ToolCallerDefinition.CreateLocal(
                _ => Tool.Function(name, null, EmptySchema, null),
                withMessage ? _ => "catalog" : null
            )
        );
    }

    internal static IReadOnlyDictionary<string, IReadOnlyList<string>> Callers(
        params (string Tool, string[] Callers)[] entries
    ) =>
        entries.ToDictionary(
            entry => entry.Tool,
            entry => (IReadOnlyList<string>)entry.Callers,
            StringComparer.Ordinal
        );

    /// <summary>Runs the search tool of a prepared step, as the generation does.</summary>
    internal static async Task<IReadOnlyList<(string Name, string? Description)>> Search(
        IReadOnlyList<Tool> prepared,
        string query,
        string tool = "search"
    )
    {
        var searchTool = prepared.Single(candidate => candidate.Name == tool);
        var input = JsonSerializer.SerializeToElement(new { query });
        var output = await searchTool.ExecuteWithOptions!(
            input,
            new ToolExecutionOptions("search", [], CancellationToken.None)
        );
        using var document = JsonDocument.Parse(output);
        return
        [
            .. document
                .RootElement.GetProperty("tools")
                .EnumerateArray()
                .Select(match =>
                    (
                        match.GetProperty("name").GetString()!,
                        match.TryGetProperty("description", out var description)
                            ? description.GetString()
                            : null
                    )
                ),
        ];
    }

    internal static string[] Names(IReadOnlyList<Tool> tools) => [.. tools.Select(t => t.Name)];
}
