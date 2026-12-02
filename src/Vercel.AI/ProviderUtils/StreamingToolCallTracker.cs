// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text.Json;
using System.Text;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.ProviderUtils;

/// <summary>One streamed tool-call delta from an OpenAI-compatible chat completion.</summary>
internal sealed class StreamingToolCallDelta
{
    /// <summary>Creates a delta. A null name or arguments value means that field was omitted or null.</summary>
    public StreamingToolCallDelta(
        int? index,
        string? id,
        string? name,
        string? arguments,
        string? type = null,
        JsonElement? raw = null
    )
    {
        Type = type;
        Raw = raw;
        Index = index;
        Id = id;
        Name = name;
        NameIsString = name != null;
        Arguments = arguments;
        HasArguments = arguments != null;
    }

    /// <summary>The whole wire delta, when the caller kept it. Passed to <c>ExtractMetadata</c>.</summary>
    public JsonElement? Raw { get; }

    /// <summary>Wire <c>type</c>, when the delta included one as a string. Checked by <see cref="StreamingToolCallTypeValidation"/>.</summary>
    public string? Type { get; }

    /// <summary>Wire index, when the delta included one.</summary>
    public int? Index { get; }

    /// <summary>Wire id, including blank text. Null when the field was omitted or null.</summary>
    public string? Id { get; }

    /// <summary>Function name when it was sent as a string, including blank text.</summary>
    public string? Name { get; }

    /// <summary>True when <see cref="Name"/> was a string. False for null and omitted names.</summary>
    public bool NameIsString { get; }

    /// <summary>Argument fragment when it was sent as a string.</summary>
    public string? Arguments { get; }

    /// <summary>True when <see cref="Arguments"/> was a string, including an empty string.</summary>
    public bool HasArguments { get; }
}

/// <summary>What one delta did to a tracked call. Upstream enqueues these as <c>tool-input-start</c> and <c>tool-input-delta</c> parts.</summary>
internal sealed class StreamingToolCallInput
{
    public StreamingToolCallInput(string id, string name, bool started, string? argumentsDelta)
    {
        Id = id;
        Name = name;
        Started = started;
        ArgumentsDelta = argumentsDelta;
    }

    /// <summary>Tool call id.</summary>
    public string Id { get; }

    /// <summary>Tool name.</summary>
    public string Name { get; }

    /// <summary>True when this delta started the call.</summary>
    public bool Started { get; }

    /// <summary>Arguments this delta appended, or null when it appended none.</summary>
    public string? ArgumentsDelta { get; }
}

/// <summary>How a tracker validates the <c>type</c> of a new tool call delta. Maps to <c>typeValidation</c>.</summary>
internal enum StreamingToolCallTypeValidation
{
    /// <summary>No validation. The default.</summary>
    None,

    /// <summary>Throw if the type is present and not <c>function</c>.</summary>
    IfPresent,

    /// <summary>Throw if the type is not exactly <c>function</c>.</summary>
    Required,
}

/// <summary>
/// Correlates streamed Chat Completions tool-call deltas. A non-blank id, an index, and a
/// function name are labels. Blank labels are absent. Calls stay distinct when those labels
/// are omitted, repeated, or changed.
/// </summary>
internal sealed class StreamingToolCallTracker
{
    private readonly List<TrackedToolCall> _calls = new();
    private readonly Dictionary<string, List<TrackedToolCall>> _byId = new(StringComparer.Ordinal);
    private readonly Dictionary<int, List<TrackedToolCall>> _byIndex = new();
    private readonly HashSet<string> _usedIds = new(StringComparer.Ordinal);
    private readonly Dictionary<string, int> _nextSuffix = new(StringComparer.Ordinal);
    private readonly Func<string> _generateId;
    private readonly StreamingToolCallTypeValidation _typeValidation;
    private readonly Func<StreamingToolCallDelta, JsonElement?>? _extractMetadata;
    private readonly Func<JsonElement?, JsonElement?>? _buildToolCallProviderMetadata;

    /// <summary>
    /// Creates a tracker. <paramref name="generateId"/> supplies an id when the wire id is missing or already used.
    /// <paramref name="extractMetadata"/> reads metadata from the delta that starts a call.
    /// <paramref name="buildToolCallProviderMetadata"/> turns that metadata into the provider metadata of the finished call.
    /// </summary>
    public StreamingToolCallTracker(
        Func<string>? generateId = null,
        StreamingToolCallTypeValidation typeValidation = StreamingToolCallTypeValidation.None,
        Func<StreamingToolCallDelta, JsonElement?>? extractMetadata = null,
        Func<JsonElement?, JsonElement?>? buildToolCallProviderMetadata = null
    )
    {
        _typeValidation = typeValidation;
        _extractMetadata = extractMetadata;
        _buildToolCallProviderMetadata = buildToolCallProviderMetadata;
        _generateId = generateId ?? (() => JsonValues.GenerateId("call_"));
    }

    /// <summary>Applies one tool-call delta. Returns what it did to a call, or null when it was ignored.</summary>
    public StreamingToolCallInput? ProcessDelta(StreamingToolCallDelta toolCallDelta)
    {
        var rawName = toolCallDelta.NameIsString ? toolCallDelta.Name : null;
        var hasBlankName =
            toolCallDelta.NameIsString && string.IsNullOrWhiteSpace(toolCallDelta.Name);
        var wireId = GetNonBlankString(toolCallDelta.Id);
        var name = GetNonBlankString(rawName);
        var index = toolCallDelta.Index;
        var arguments = toolCallDelta.HasArguments ? toolCallDelta.Arguments : null;
        var hasExplicitCallStart =
            name != null && StreamingToolCallArgumentState.StartsWithStructuredValue(arguments);
        var hasEmptyArguments = string.IsNullOrWhiteSpace(arguments);
        var resolution = ResolveToolCall(
            wireId,
            index,
            name,
            hasExplicitCallStart,
            hasEmptyArguments
        );
        if (resolution.Kind == ToolCallResolutionKind.Ambiguous)
        {
            return null;
        }

        TrackedToolCall call;
        StreamingToolCallInput? input;
        if (resolution.Kind == ToolCallResolutionKind.New)
        {
            // A blank name cannot start a call. Match continuations first, then ignore only the unmatched delta.
            if (hasBlankName)
            {
                return null;
            }

            call = ProcessNewToolCall(
                toolCallDelta,
                toolCallDelta.Type,
                wireId,
                index,
                name,
                arguments ?? string.Empty
            );
            input = new StreamingToolCallInput(
                call.Id,
                call.Name,
                true,
                string.IsNullOrEmpty(arguments) ? null : arguments
            );
        }
        else
        {
            call = resolution.Call!;
            if (wireId != null)
            {
                AssociateWireId(call, wireId);
            }

            input = ProcessExistingToolCall(call, arguments)
                ? new StreamingToolCallInput(call.Id, call.Name, false, arguments)
                : null;
        }

        if (index != null)
        {
            AssociateIndex(call, index.Value);
        }

        return input;
    }

    /// <summary>Emits one tool call per unfinished call, in index order when every call has an index.</summary>
    public List<ToolCallStreamPart> Flush()
    {
        var ordered = _calls;
        if (EveryCallHasIndex())
        {
            ordered = new List<TrackedToolCall>(_calls);
            ordered.Sort(CompareByIndex);
        }

        var parts = new List<ToolCallStreamPart>(ordered.Count);
        foreach (var call in ordered)
        {
            if (call.HasFinished)
            {
                continue;
            }

            parts.Add(
                new ToolCallStreamPart(
                    call.Id,
                    call.Name,
                    call.Arguments.ToString(),
                    _buildToolCallProviderMetadata?.Invoke(call.Metadata)
                )
            );
            call.HasFinished = true;
        }

        return parts;
    }

    private ToolCallResolution ResolveToolCall(
        string? wireId,
        int? index,
        string? name,
        bool hasExplicitCallStart,
        bool hasEmptyArguments
    )
    {
        List<TrackedToolCall>? indexed = null;
        if (index != null && _byIndex.TryGetValue(index.Value, out var indexedCalls))
        {
            indexed = indexedCalls;
        }

        var matchingIndexed = FilterToolCallsByName(indexed, name);
        if (wireId != null)
        {
            if (_byId.TryGetValue(wireId, out var withId))
            {
                if (index != null)
                {
                    var matching = new List<TrackedToolCall>();
                    foreach (var call in matchingIndexed)
                    {
                        if (withId.Contains(call))
                        {
                            matching.Add(call);
                        }
                    }

                    var resolved = ResolveMatchingToolCall(matching, hasExplicitCallStart);
                    if (resolved.Kind != ToolCallResolutionKind.New)
                    {
                        return resolved;
                    }

                    // A named delta at a different index is a new call even when the id repeats.
                    if (name != null)
                    {
                        return ToolCallResolution.New();
                    }

                    if (indexed != null)
                    {
                        return ToolCallResolution.Ambiguous();
                    }

                    return ResolveMatchingToolCall(withId, false);
                }

                if (name != null)
                {
                    var matching = new List<TrackedToolCall>();
                    foreach (var call in withId)
                    {
                        if (call.Name == name)
                        {
                            matching.Add(call);
                        }
                    }

                    return ResolveMatchingToolCall(matching, hasExplicitCallStart);
                }

                return ResolveMatchingToolCall(withId, false);
            }

            if (matchingIndexed.Count > 0)
            {
                // An unseen id plus a fresh object or array is a new call. Empty arguments can
                // also occur when a continuation changes its id. Keep the incomplete matching
                // call then, and start a new call only after its structured arguments are complete.
                return hasExplicitCallStart
                    ? ToolCallResolution.New()
                    : ResolveMatchingToolCall(matchingIndexed, name != null && hasEmptyArguments);
            }

            return ToolCallResolution.New();
        }

        if (indexed != null)
        {
            return ResolveMatchingToolCall(matchingIndexed, hasExplicitCallStart);
        }

        if (name != null)
        {
            return ToolCallResolution.New();
        }

        var unfinished = new List<TrackedToolCall>();
        foreach (var call in _calls)
        {
            if (!call.HasFinished)
            {
                unfinished.Add(call);
            }
        }

        return ResolveMatchingToolCall(unfinished, false);
    }

    private static ToolCallResolution ResolveMatchingToolCall(
        List<TrackedToolCall> calls,
        bool hasExplicitCallStart
    )
    {
        if (calls.Count == 0)
        {
            return ToolCallResolution.New();
        }

        // A repeated name can occur on continuations. A fresh structured argument prefix is
        // evidence of another call only after the matching call has completed its own structured
        // argument payload. A sole call is the only viable continuation target when labels are missing.
        var continuable = new List<TrackedToolCall>();
        foreach (var call in calls)
        {
            if (!call.ArgumentState.HasCompleteStructuredValue)
            {
                continuable.Add(call);
            }
        }

        if (!hasExplicitCallStart && calls.Count == 1)
        {
            return ToolCallResolution.Existing(calls[0]);
        }

        if (continuable.Count == 1)
        {
            return ToolCallResolution.Existing(continuable[0]);
        }

        return continuable.Count > 1 || !hasExplicitCallStart
            ? ToolCallResolution.Ambiguous()
            : ToolCallResolution.New();
    }

    private static List<TrackedToolCall> FilterToolCallsByName(
        List<TrackedToolCall>? calls,
        string? name
    )
    {
        var result = new List<TrackedToolCall>();
        if (calls == null)
        {
            return result;
        }

        foreach (var call in calls)
        {
            if (name == null || call.Name == name)
            {
                result.Add(call);
            }
        }

        return result;
    }

    private TrackedToolCall ProcessNewToolCall(
        StreamingToolCallDelta toolCallDelta,
        string? type,
        string? wireId,
        int? index,
        string? name,
        string arguments
    )
    {
        if (
            _typeValidation == StreamingToolCallTypeValidation.Required && type != "function"
            || _typeValidation == StreamingToolCallTypeValidation.IfPresent
                && type != null
                && type != "function"
        )
        {
            throw new InvalidResponseDataException(
                new
                {
                    index,
                    id = wireId,
                    type,
                    arguments,
                },
                "Expected 'function' type."
            );
        }

        if (name == null)
        {
            throw new InvalidResponseDataException(
                new
                {
                    index,
                    id = wireId,
                    arguments,
                },
                "Expected 'function.name' to be a string."
            );
        }

        var call = new TrackedToolCall(
            CreateToolCallId(wireId),
            index,
            _calls.Count,
            name,
            arguments
        )
        {
            Metadata = _extractMetadata?.Invoke(toolCallDelta),
        };
        _calls.Add(call);
        if (wireId != null)
        {
            AssociateWireId(call, wireId);
        }

        return call;
    }

    private static bool ProcessExistingToolCall(TrackedToolCall call, string? arguments)
    {
        if (call.HasFinished || arguments == null)
        {
            return false;
        }

        call.ArgumentState.Append(arguments);
        call.Arguments.Append(arguments);
        return true;
    }

    private string CreateToolCallId(string? wireId)
    {
        if (wireId != null && _usedIds.Add(wireId))
        {
            return wireId;
        }

        var generated = GetNonBlankString(_generateId()) ?? "tool-call";
        if (_usedIds.Add(generated))
        {
            return generated;
        }

        var suffix = 1;
        if (_nextSuffix.TryGetValue(generated, out var storedSuffix))
        {
            suffix = storedSuffix;
        }

        var lastSuffix = suffix + _usedIds.Count;
        for (; suffix <= lastSuffix; suffix++)
        {
            var candidate = generated + "-" + suffix.ToString(CultureInfo.InvariantCulture);
            if (_usedIds.Add(candidate))
            {
                _nextSuffix[generated] = suffix + 1;
                return candidate;
            }
        }

        throw new InvalidOperationException("Failed to create a unique tool call id.");
    }

    private static string? GetNonBlankString(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return value;
    }

    private void AssociateWireId(TrackedToolCall call, string wireId)
    {
        if (!_byId.TryGetValue(wireId, out var calls))
        {
            calls = new List<TrackedToolCall>();
            _byId[wireId] = calls;
        }

        if (!calls.Contains(call))
        {
            calls.Add(call);
        }
    }

    private void AssociateIndex(TrackedToolCall call, int index)
    {
        if (!_byIndex.TryGetValue(index, out var calls))
        {
            calls = new List<TrackedToolCall>();
            _byIndex[index] = calls;
        }

        if (!calls.Contains(call))
        {
            calls.Add(call);
        }
    }

    private bool EveryCallHasIndex()
    {
        foreach (var call in _calls)
        {
            if (call.Index == null)
            {
                return false;
            }
        }

        return true;
    }

    private static int CompareByIndex(TrackedToolCall left, TrackedToolCall right)
    {
        var compared = left.Index.GetValueOrDefault().CompareTo(right.Index.GetValueOrDefault());
        if (compared != 0)
        {
            return compared;
        }

        return left.Sequence.CompareTo(right.Sequence);
    }

    private enum ToolCallResolutionKind
    {
        Existing,
        New,
        Ambiguous,
    }

    private readonly struct ToolCallResolution
    {
        private ToolCallResolution(ToolCallResolutionKind kind, TrackedToolCall? call)
        {
            Kind = kind;
            Call = call;
        }

        public ToolCallResolutionKind Kind { get; }

        public TrackedToolCall? Call { get; }

        public static ToolCallResolution Existing(TrackedToolCall call)
        {
            return new ToolCallResolution(ToolCallResolutionKind.Existing, call);
        }

        public static ToolCallResolution New()
        {
            return new ToolCallResolution(ToolCallResolutionKind.New, null);
        }

        public static ToolCallResolution Ambiguous()
        {
            return new ToolCallResolution(ToolCallResolutionKind.Ambiguous, null);
        }
    }

    private sealed class TrackedToolCall
    {
        public TrackedToolCall(string id, int? index, int sequence, string name, string arguments)
        {
            Id = id;
            Index = index;
            Sequence = sequence;
            Name = name;
            Arguments = new StringBuilder(arguments);
            ArgumentState = new StreamingToolCallArgumentState(arguments);
        }

        public string Id { get; }

        public int? Index { get; }

        public int Sequence { get; }

        public string Name { get; }

        public StringBuilder Arguments { get; }

        public StreamingToolCallArgumentState ArgumentState { get; }

        public bool HasFinished { get; set; }

        public JsonElement? Metadata { get; init; }
    }
}
