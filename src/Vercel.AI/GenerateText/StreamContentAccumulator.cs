// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.Json;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.GenerateText;

/// <summary>
/// Glues streamed text and reasoning blocks into content parts. Maps to <c>createBlockAccumulator</c> in
/// <c>stream-content-accumulator.ts</c>.
/// </summary>
internal sealed class BlockAccumulator(
    bool collectContent,
    bool strictPartLifecycle,
    Action<Block> pushPart
)
{
    private readonly Dictionary<string, Block> _text = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Block> _reasoning = new(StringComparer.Ordinal);

    /// <summary>Applies one phase of a block. Returns a lifecycle error message, or null.</summary>
    public string? Update(
        bool reasoning,
        BlockPhase phase,
        string id,
        JsonElement? providerMetadata,
        IReadOnlyList<Citation>? citations = null,
        string? delta = null
    )
    {
        if (!collectContent && !strictPartLifecycle)
        {
            return null;
        }

        var map = reasoning ? _reasoning : _text;
        var type = reasoning ? "reasoning" : "text";
        if (phase == BlockPhase.Start)
        {
            if (!strictPartLifecycle && map.TryGetValue(id, out var existing))
            {
                if (providerMetadata != null)
                {
                    existing.ProviderMetadata = providerMetadata;
                }

                return null;
            }

            var started = new Block(reasoning) { ProviderMetadata = providerMetadata };
            map[id] = started;
            if (collectContent)
            {
                pushPart(started);
            }

            return null;
        }

        if (!map.TryGetValue(id, out var entry))
        {
            if (strictPartLifecycle)
            {
                return $"{type} part {id} not found";
            }

            entry = new Block(reasoning) { ProviderMetadata = providerMetadata };
            if (phase == BlockPhase.Delta)
            {
                map[id] = entry;
            }

            if (collectContent)
            {
                pushPart(entry);
            }
        }

        if (delta != null && collectContent)
        {
            entry.Text.Append(delta);
        }

        if (providerMetadata != null)
        {
            entry.ProviderMetadata = providerMetadata;
        }

        if (phase == BlockPhase.End)
        {
            if (!reasoning && citations != null)
            {
                entry.Citations = citations;
            }

            map.Remove(id);
        }

        return null;
    }

    public void Reset()
    {
        _text.Clear();
        _reasoning.Clear();
    }
}

internal enum BlockPhase
{
    Start,
    Delta,
    End,
}

/// <summary>One streamed text or reasoning block.</summary>
internal sealed class Block(bool reasoning)
{
    public bool Reasoning { get; } = reasoning;

    public StringBuilder Text { get; } = new();

    public IReadOnlyList<Citation>? Citations { get; set; }

    public JsonElement? ProviderMetadata { get; set; }

    public GeneratedContent ToContent() =>
        Reasoning
            ? new GeneratedReasoning(Text.ToString(), ProviderMetadata)
            : new GeneratedText(Text.ToString(), Citations, ProviderMetadata);
}

/// <summary>
/// Accumulates normalized content from stream parts. Maps to <c>createStreamContentAccumulator</c> in
/// <c>stream-content-accumulator.ts</c>. Only the text and reasoning blocks are handled here, as the other parts
/// are already built content in this port. <c>includeUndefinedProviderMetadata</c> has no equivalent: a C# part always has a
/// <c>ProviderMetadata</c> property, so there is no omitted-versus-undefined difference to keep.
/// </summary>
internal sealed class StreamContentAccumulator
{
    private readonly bool _collectContent;
    private readonly bool _includePreliminaryToolResults;
    private readonly BlockAccumulator _blocks;
    private List<object> _content = [];

    public StreamContentAccumulator(
        bool collectContent,
        bool strictPartLifecycle = false,
        bool includePreliminaryToolResults = false
    )
    {
        _collectContent = collectContent;
        _includePreliminaryToolResults = includePreliminaryToolResults;
        _blocks = new BlockAccumulator(collectContent, strictPartLifecycle, block =>
            _content.Add(block)
        );
    }

    /// <summary>The content accumulated so far.</summary>
    public IReadOnlyList<GeneratedContent> Content => Build(_content);

    /// <summary>
    /// The raw entries, where a text or reasoning block is still a <see cref="Block"/>. .NET-only: upstream's
    /// <c>content</c> getter in <c>createStreamContentAccumulator</c> returns built content, but this port finishes
    /// tool calls and file URLs in <c>StreamTextEventProcessor</c> while it builds the step, so it needs the entries.
    /// </summary>
    internal IReadOnlyList<object> Entries => _content;

    /// <summary>Adds a part. Returns a lifecycle error message, or null.</summary>
    public string? AddPart(TextStreamPart part) =>
        part switch
        {
            TextStartPart p => _blocks.Update(false, BlockPhase.Start, p.Id, p.ProviderMetadata),
            TextDeltaPart p => _blocks.Update(
                false,
                BlockPhase.Delta,
                p.Id,
                p.ProviderMetadata,
                delta: p.Text
            ),
            TextEndPart p => _blocks.Update(
                false,
                BlockPhase.End,
                p.Id,
                p.ProviderMetadata,
                p.Citations
            ),
            ReasoningStartPart p => _blocks.Update(
                true,
                BlockPhase.Start,
                p.Id,
                p.ProviderMetadata
            ),
            ReasoningDeltaPart p => _blocks.Update(
                true,
                BlockPhase.Delta,
                p.Id,
                p.ProviderMetadata,
                delta: p.Text
            ),
            ReasoningEndPart p => _blocks.Update(true, BlockPhase.End, p.Id, p.ProviderMetadata),
            FilePart p => Add(ToFileContent(p.File, p.ProviderMetadata)),
            SourcePart p => Add(p.Source),
            DocumentSourcePart p => Add(p.Source),
            ToolResultPart p => AddToolResult(p.Result),
            ToolErrorPart p => AddToolResult(p.Result),
            _ => null,
        };

    // .NET-only: upstream's file content part holds the file and the part's metadata. A GeneratedFile is both here,
    // so the content gets a copy with the metadata and the stream part's file stays without it, as upstream's does.
    internal static GeneratedFile ToFileContent(
        GeneratedFile file,
        JsonElement? providerMetadata
    ) =>
        providerMetadata is null
            ? file
            : new GeneratedFile(file.Data, file.MediaType) { ProviderMetadata = providerMetadata };

    // A preliminary result is content only when includePreliminaryToolResults is set.
    private string? AddToolResult(ExecutedTool result)
    {
        if (result.Preliminary == true && !_includePreliminaryToolResults)
        {
            return null;
        }

        AddContent(
            result.ProviderExecuted
                ? ToProviderToolResult(result)
                : Generation.ToGeneratedToolResult(result)
        );
        return null;
    }

    // .NET-only: the port keeps ExecutedTool apart from GeneratedToolResult, where upstream has one tool-result part.
    internal static GeneratedToolResult ToProviderToolResult(ExecutedTool result) =>
        new(result.ToolCallId, result.ToolName, result.OutputJson, result.IsError)
        {
            ProviderMetadata = result.ProviderMetadata,
            InputJson = result.InputJson,
            Dynamic = result.Dynamic,
            ToolMetadata = result.ToolMetadata,
            Preliminary = result.Preliminary,
        };

    private string? Add(GeneratedContent content)
    {
        AddContent(content);
        return null;
    }

    /// <summary>Adds already built content, such as a file, a source or a tool call.</summary>
    public void AddContent(GeneratedContent content)
    {
        if (_collectContent)
        {
            _content.Add(content);
        }
    }

    /// <summary>Replaces the content list, so lists already handed out are never mutated.</summary>
    public void Reset()
    {
        _content = [];
        _blocks.Reset();
    }

    internal static List<GeneratedContent> Build(IEnumerable<object> entries)
    {
        var content = new List<GeneratedContent>();
        foreach (var entry in entries)
        {
            switch (entry)
            {
                case Block block:
                    content.Add(block.ToContent());
                    break;
                case GeneratedContent generated:
                    content.Add(generated);
                    break;
            }
        }

        return content;
    }
}

/// <summary>
/// Accumulates content from raw language model stream parts, using the same text and reasoning rules. Maps to
/// <c>createRawLanguageModelContentAccumulator</c> in <c>stream-content-accumulator.ts</c>.
/// </summary>
internal sealed class RawLanguageModelContentAccumulator
{
    private readonly bool _collectContent;
    private readonly List<object> _content = [];
    private readonly BlockAccumulator _blocks;

    public RawLanguageModelContentAccumulator(bool collectContent)
    {
        _collectContent = collectContent;
        _blocks = new BlockAccumulator(collectContent, false, block => _content.Add(block));
    }

    /// <summary>The content accumulated so far.</summary>
    public IReadOnlyList<GeneratedContent> Content => StreamContentAccumulator.Build(_content);

    /// <summary>Adds a raw chunk. Text and reasoning use <c>Delta</c>, never a stray text field.</summary>
    public void AddPart(LanguageModelStreamPart chunk)
    {
        if (!_collectContent)
        {
            return;
        }

        switch (chunk)
        {
            case TextStartStreamPart p:
                _blocks.Update(false, BlockPhase.Start, p.Id, p.ProviderMetadata);
                break;
            case TextDeltaStreamPart p:
                _blocks.Update(false, BlockPhase.Delta, p.Id, p.ProviderMetadata, delta: p.Delta);
                break;
            case TextEndStreamPart p:
                _blocks.Update(false, BlockPhase.End, p.Id, p.ProviderMetadata, p.Citations);
                break;
            case ReasoningStartStreamPart p:
                _blocks.Update(true, BlockPhase.Start, p.Id, p.ProviderMetadata);
                break;
            case ReasoningDeltaStreamPart p:
                _blocks.Update(true, BlockPhase.Delta, p.Id, p.ProviderMetadata, delta: p.Delta);
                break;
            case ReasoningEndStreamPart p:
                _blocks.Update(true, BlockPhase.End, p.Id, p.ProviderMetadata);
                break;
            case FileStreamPart p:
                AddContent(
                    p.Url is null
                        ? new GeneratedFile(p.Data!, p.MediaType)
                        {
                            ProviderMetadata = p.ProviderMetadata,
                        }
                        : new GeneratedFileUrl(p.Url, p.MediaType)
                        {
                            ProviderMetadata = p.ProviderMetadata,
                        }
                );
                break;
            case ReasoningFileStreamPart p:
                AddContent(
                    p.Url is null
                        ? new GeneratedReasoningFile(p.Data!, p.MediaType, p.ProviderMetadata)
                        : new GeneratedReasoningFileUrl(p.Url, p.MediaType, p.ProviderMetadata)
                );
                break;
            case ToolCallStreamPart p:
                AddContent(
                    new GeneratedToolCall(
                        p.ToolCallId,
                        p.ToolName,
                        p.ArgumentsJson,
                        p.ProviderMetadata
                    )
                    {
                        ProviderExecuted = p.ProviderExecuted,
                        Dynamic = p.Dynamic,
                    }
                );
                break;
            case ToolApprovalRequestStreamPart p:
                AddContent(
                    new GeneratedToolApprovalRequest(p.ApprovalId, p.ToolCallId)
                    {
                        ProviderMetadata = p.ProviderMetadata,
                    }
                );
                break;
            case ToolResultStreamPart p:
                AddContent(
                    new GeneratedToolResult(
                        p.ToolCallId,
                        p.ToolName,
                        p.Result.StringifyJson(),
                        p.IsError
                    )
                    {
                        ProviderMetadata = p.ProviderMetadata,
                        Dynamic = p.Dynamic ?? false,
                        Preliminary = p.Preliminary,
                    }
                );
                break;
            case CustomStreamPart p:
                AddContent(new GeneratedCustom(p.Kind, p.ProviderMetadata));
                break;
            case SourceStreamPart p:
                AddContent(new GeneratedSource(p.Id, p.Url, p.Title, p.ProviderMetadata));
                break;
            case DocumentSourceStreamPart p:
                AddContent(
                    new GeneratedDocumentSource(
                        p.Id,
                        p.MediaType,
                        p.Title,
                        p.Filename,
                        p.ProviderMetadata
                    )
                );
                break;
        }
    }

    /// <summary>Adds already built content, such as a file, a source or a tool call.</summary>
    public void AddContent(GeneratedContent content)
    {
        if (_collectContent)
        {
            _content.Add(content);
        }
    }
}
