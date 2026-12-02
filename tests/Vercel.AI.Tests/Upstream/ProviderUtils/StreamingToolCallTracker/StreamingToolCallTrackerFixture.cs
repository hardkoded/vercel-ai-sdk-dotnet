// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Tracker = Vercel.AI.ProviderUtils.StreamingToolCallTracker;
using Delta = Vercel.AI.ProviderUtils.StreamingToolCallDelta;
using TypeValidation = Vercel.AI.ProviderUtils.StreamingToolCallTypeValidation;

namespace Vercel.AI.Tests.Upstream.ProviderUtils.StreamingToolCallTracker;

/// <summary>One part upstream's tracker enqueues on its controller.</summary>
internal sealed record Part(
    string Type,
    string Id,
    string? ToolName = null,
    string? Delta = null,
    string? Input = null,
    string? ProviderMetadata = null
);

/// <summary>Port of <c>createCollector</c> in <c>streaming-tool-call-tracker.test.ts</c>. Records the parts upstream enqueues.</summary>
internal sealed class Collector
{
    public Collector(
        Func<string>? generateId = null,
        TypeValidation typeValidation = TypeValidation.None,
        Func<Delta, JsonElement?>? extractMetadata = null,
        Func<JsonElement?, JsonElement?>? buildToolCallProviderMetadata = null
    )
    {
        Inner = new Tracker(
            generateId,
            typeValidation,
            extractMetadata,
            buildToolCallProviderMetadata
        );
    }

    public Tracker Inner { get; }

    public List<Part> Parts { get; } = [];

    public void ProcessDelta(Delta delta)
    {
        var input = Inner.ProcessDelta(delta);
        if (input == null)
        {
            return;
        }

        if (input.Started)
        {
            Parts.Add(new Part("tool-input-start", input.Id, ToolName: input.Name));
        }

        if (input.ArgumentsDelta != null)
        {
            Parts.Add(new Part("tool-input-delta", input.Id, Delta: input.ArgumentsDelta));
        }
    }

    public void Flush()
    {
        foreach (var call in Inner.Flush())
        {
            Parts.Add(new Part("tool-input-end", call.ToolCallId));
            Parts.Add(
                new Part(
                    "tool-call",
                    call.ToolCallId,
                    ToolName: call.ToolName,
                    Input: call.ArgumentsJson,
                    ProviderMetadata: call.ProviderMetadata?.GetRawText()
                )
            );
        }
    }

    public List<Part> ToolCalls() => Parts.Where(part => part.Type == "tool-call").ToList();

    public static Part Call(string id, string toolName, string input) =>
        new("tool-call", id, ToolName: toolName, Input: input);

    public static Delta D(
        int? index,
        string? id,
        string? name,
        string? arguments,
        string? type = "function",
        JsonElement? raw = null
    ) => new(index, id, name, arguments, type, raw);

    public static Func<string> Sequence(params string[] ids)
    {
        var queue = new Queue<string>(ids);
        return () => queue.Dequeue();
    }
}
