// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Compaction;

/// <summary>Machine-readable codes for issues returned by <see cref="ModelMessageValidation.ValidateModelMessages"/>. Maps to <c>MessageValidationIssueCode</c>.</summary>
public enum MessageValidationIssueCode
{
    /// <summary>A message or part is malformed. Maps to <c>invalid-schema</c>.</summary>
    InvalidSchema,

    /// <summary>The history is empty although the previous history was not. Maps to <c>empty-history</c>.</summary>
    EmptyHistory,

    /// <summary>A message has no content. Maps to <c>empty-message</c>.</summary>
    EmptyMessage,

    /// <summary>A system message is not allowed. Maps to <c>system-message-disallowed</c>.</summary>
    SystemMessageDisallowed,

    /// <summary>A tool call id is used again while its call is unresolved. Maps to <c>duplicate-tool-call</c>.</summary>
    DuplicateToolCall,

    /// <summary>A tool result has no matching tool call. Maps to <c>orphaned-tool-result</c>.</summary>
    OrphanedToolResult,

    /// <summary>A tool call has two results. Maps to <c>duplicate-tool-result</c>.</summary>
    DuplicateToolResult,

    /// <summary>A tool call has no result. Maps to <c>missing-tool-result</c>.</summary>
    MissingToolResult,

    /// <summary>A tool result names another tool than its call. Maps to <c>tool-name-mismatch</c>.</summary>
    ToolNameMismatch,

    /// <summary>An approval request references an unknown tool call. Maps to <c>orphaned-approval-request</c>.</summary>
    OrphanedApprovalRequest,

    /// <summary>An approval response has no matching request. Maps to <c>orphaned-approval-response</c>.</summary>
    OrphanedApprovalResponse,

    /// <summary>An approval request has two responses. Maps to <c>duplicate-approval-response</c>.</summary>
    DuplicateApprovalResponse,

    /// <summary>A pending tool call of the previous history changed. Maps to <c>pending-tool-call-changed</c>.</summary>
    PendingToolCallChanged,
}

/// <summary>A single validation issue discovered in a message history. Maps to <c>MessageValidationIssue</c>.</summary>
public sealed class MessageValidationIssue
{
    internal MessageValidationIssue(
        MessageValidationIssueCode code,
        string message,
        int? messageIndex = null,
        int? partIndex = null,
        string? toolCallId = null,
        string? approvalId = null
    )
    {
        Code = code;
        Message = message;
        MessageIndex = messageIndex;
        PartIndex = partIndex;
        ToolCallId = toolCallId;
        ApprovalId = approvalId;
    }

    /// <summary>The issue code.</summary>
    public MessageValidationIssueCode Code { get; }

    /// <summary>A description of the issue.</summary>
    public string Message { get; }

    /// <summary>Index of the message with the issue, when there is one.</summary>
    public int? MessageIndex { get; }

    /// <summary>Index of the part with the issue, when there is one.</summary>
    public int? PartIndex { get; }

    /// <summary>Tool call id of the issue, when there is one.</summary>
    public string? ToolCallId { get; }

    /// <summary>Approval id of the issue, when there is one.</summary>
    public string? ApprovalId { get; }
}

/// <summary>Options of <see cref="ModelMessageValidation.ValidateModelMessages"/>. Maps to <c>ValidateModelMessagesOptions</c>.</summary>
public sealed class ValidateModelMessagesOptions
{
    /// <summary>The message history to validate.</summary>
    public IReadOnlyList<ModelMessage> Messages { get; init; } = Array.Empty<ModelMessage>();

    /// <summary>
    /// When set, verifies that a non-empty history was not reduced to an empty list, that every pending (unresolved) client tool call
    /// from <see cref="PreviousMessages"/> is preserved unchanged, and that no previously completed tool call became pending again.
    /// </summary>
    public IReadOnlyList<ModelMessage>? PreviousMessages { get; init; }

    /// <summary>Whether <c>system</c> messages are allowed inside <see cref="Messages"/>. Default is true.</summary>
    public bool AllowSystemMessages { get; init; } = true;

    /// <summary>
    /// Whether trailing unresolved client tool calls at the end of <see cref="Messages"/> are permitted (for example, when pausing
    /// for client-side tool execution or human approval). Default is true.
    /// </summary>
    public bool AllowTrailingPendingToolCalls { get; init; } = true;
}

/// <summary>Structured validation result returned by <see cref="ModelMessageValidation.ValidateModelMessages"/>. Maps to <c>ValidateModelMessagesResult</c>.</summary>
public sealed class ValidateModelMessagesResult
{
    internal ValidateModelMessagesResult(
        bool valid,
        IReadOnlyList<ModelMessage> messages,
        IReadOnlyList<MessageValidationIssue> issues
    )
    {
        Valid = valid;
        Messages = messages;
        Issues = issues;
    }

    /// <summary>Whether the history is valid.</summary>
    public bool Valid { get; }

    /// <summary>A copy of the validated messages when <see cref="Valid"/> is true, otherwise empty.</summary>
    public IReadOnlyList<ModelMessage> Messages { get; }

    /// <summary>The issues found. Empty when <see cref="Valid"/> is true.</summary>
    public IReadOnlyList<MessageValidationIssue> Issues { get; }
}

/// <summary>Validates a message history. Maps to <c>validate-model-messages.ts</c>.</summary>
public static class ModelMessageValidation
{
    private static readonly HashSet<string> ValidUserPartTypes = ["text", "image", "file"];

    private static readonly HashSet<string> ValidAssistantPartTypes =
    [
        "text",
        "custom",
        "file",
        "reasoning",
        "reasoning-file",
        "tool-call",
        "tool-result",
        "tool-approval-request",
    ];

    /// <summary>
    /// Validates that a message history is structurally sound and obeys tool-call and result pairing, approval pairing, and pending-call preservation.
    /// Returns a result with structured issues instead of throwing. Maps to <c>validateModelMessages</c>.
    /// </summary>
    public static ValidateModelMessagesResult ValidateModelMessages(
        ValidateModelMessagesOptions options
    )
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        var messages = options.Messages;
        var previousMessages = options.PreviousMessages;
        var issues = new List<MessageValidationIssue>();

        if (previousMessages is { Count: > 0 } && messages.Count == 0)
        {
            issues.Add(
                new MessageValidationIssue(
                    MessageValidationIssueCode.EmptyHistory,
                    "Rewritten history cannot be empty when the previous history was non-empty."
                )
            );
        }

        var calls = new Dictionary<string, CallInfo>(StringComparer.Ordinal);
        var resolvedResults = new HashSet<string>(StringComparer.Ordinal);
        var pendingCalls = new Dictionary<string, PendingCall>(StringComparer.Ordinal);
        var pendingOrder = new List<string>();
        var approvalRequests = new Dictionary<string, string>(StringComparer.Ordinal);
        var approvalResponses = new HashSet<string>(StringComparer.Ordinal);

        void AddPending(string toolCallId, PendingCall call)
        {
            if (pendingCalls.ContainsKey(toolCallId) == false)
            {
                pendingOrder.Add(toolCallId);
            }

            pendingCalls[toolCallId] = call;
        }

        void RemovePending(string toolCallId)
        {
            pendingCalls.Remove(toolCallId);
            pendingOrder.Remove(toolCallId);
        }

        void FlushPending(string before, int messageIndex)
        {
            foreach (var toolCallId in pendingOrder)
            {
                issues.Add(
                    new MessageValidationIssue(
                        MessageValidationIssueCode.MissingToolResult,
                        $"Tool call \"{toolCallId}\" has no tool result before {before} message at index {messageIndex}.",
                        messageIndex,
                        toolCallId: toolCallId
                    )
                );
            }

            pendingCalls.Clear();
            pendingOrder.Clear();
        }

        for (var messageIndex = 0; messageIndex < messages.Count; messageIndex++)
        {
            var message = messages[messageIndex];
            if (message is null)
            {
                issues.Add(
                    new MessageValidationIssue(
                        MessageValidationIssueCode.InvalidSchema,
                        $"Message at index {messageIndex} must be an object with a string \"role\".",
                        messageIndex
                    )
                );
                continue;
            }

            switch (message)
            {
                case SystemModelMessage:
                    if (!options.AllowSystemMessages)
                    {
                        issues.Add(
                            new MessageValidationIssue(
                                MessageValidationIssueCode.SystemMessageDisallowed,
                                $"System message at index {messageIndex} is not allowed when allowSystemMessages is false.",
                                messageIndex
                            )
                        );
                    }

                    FlushPending("system", messageIndex);
                    break;

                case UserModelMessage user:
                    FlushPending("user", messageIndex);
                    ValidateUserMessage(user, messageIndex, issues);
                    break;

                case AssistantModelMessage assistant:
                    ValidateAssistantMessage(
                        assistant,
                        messageIndex,
                        issues,
                        calls,
                        resolvedResults,
                        approvalRequests,
                        approvalResponses,
                        AddPending,
                        RemovePending,
                        pendingCalls
                    );
                    break;

                case ToolModelMessage tool:
                    ValidateToolMessage(
                        tool,
                        messageIndex,
                        issues,
                        calls,
                        resolvedResults,
                        approvalRequests,
                        approvalResponses,
                        RemovePending
                    );
                    break;

                case ToolApprovalResponseModelMessage response:
                    ValidateApprovalResponse(
                        response.ApprovalId,
                        response.ProviderExecuted,
                        messageIndex,
                        0,
                        issues,
                        approvalRequests,
                        approvalResponses
                    );
                    if (response.DeniedToolResult is { } denied)
                    {
                        ValidateToolResult(
                            denied,
                            messageIndex,
                            1,
                            issues,
                            calls,
                            resolvedResults,
                            RemovePending
                        );
                    }

                    break;

                default:
                    issues.Add(
                        new MessageValidationIssue(
                            MessageValidationIssueCode.InvalidSchema,
                            $"Unsupported message role \"{message.Role}\" at index {messageIndex}.",
                            messageIndex
                        )
                    );
                    break;
            }
        }

        if (!options.AllowTrailingPendingToolCalls)
        {
            foreach (var toolCallId in pendingOrder)
            {
                var info = pendingCalls[toolCallId];
                issues.Add(
                    new MessageValidationIssue(
                        MessageValidationIssueCode.MissingToolResult,
                        $"Trailing tool call \"{toolCallId}\" at message index {info.MessageIndex} has no matching tool result.",
                        info.MessageIndex,
                        toolCallId: toolCallId
                    )
                );
            }
        }

        if (previousMessages is not null)
        {
            var previousPending = CollectPendingClientToolCalls(previousMessages);
            foreach (var toolCallId in previousPending.Order)
            {
                var previous = previousPending.Calls[toolCallId];
                pendingCalls.TryGetValue(toolCallId, out var current);
                if (
                    current is null
                    || current.ToolName != previous.ToolName
                    || !AreInputsEqual(current.ArgumentsJson, previous.ArgumentsJson)
                )
                {
                    issues.Add(
                        new MessageValidationIssue(
                            MessageValidationIssueCode.PendingToolCallChanged,
                            current is null
                                ? $"Pending tool call \"{toolCallId}\" from previous history must remain pending after rewriting."
                                : $"Pending tool call \"{toolCallId}\" from previous history was modified during rewriting.",
                            current?.MessageIndex,
                            toolCallId: toolCallId
                        )
                    );
                }
            }

            foreach (var toolCallId in pendingOrder)
            {
                if (!previousPending.Calls.ContainsKey(toolCallId))
                {
                    issues.Add(
                        new MessageValidationIssue(
                            MessageValidationIssueCode.PendingToolCallChanged,
                            $"Tool call \"{toolCallId}\" became pending after rewriting history.",
                            pendingCalls[toolCallId].MessageIndex,
                            toolCallId: toolCallId
                        )
                    );
                }
            }
        }

        return issues.Count > 0
            ? new ValidateModelMessagesResult(false, [], issues)
            : new ValidateModelMessagesResult(true, [.. messages], []);
    }

    private static void ValidateUserMessage(
        UserModelMessage user,
        int messageIndex,
        List<MessageValidationIssue> issues
    )
    {
        if (user.Content is null)
        {
            issues.Add(
                new MessageValidationIssue(
                    MessageValidationIssueCode.InvalidSchema,
                    $"User message at index {messageIndex} must have string or array content.",
                    messageIndex
                )
            );
            return;
        }

        if (user.Content.Count == 0)
        {
            issues.Add(
                new MessageValidationIssue(
                    MessageValidationIssueCode.EmptyMessage,
                    $"User message at index {messageIndex} has empty content.",
                    messageIndex
                )
            );
            return;
        }

        for (var partIndex = 0; partIndex < user.Content.Count; partIndex++)
        {
            ValidatePartShape(
                "user",
                user.Content[partIndex]?.Type,
                user.Content[partIndex],
                messageIndex,
                partIndex,
                issues
            );
        }
    }

    private static void ValidateAssistantMessage(
        AssistantModelMessage assistant,
        int messageIndex,
        List<MessageValidationIssue> issues,
        Dictionary<string, CallInfo> calls,
        HashSet<string> resolvedResults,
        Dictionary<string, string> approvalRequests,
        HashSet<string> approvalResponses,
        Action<string, PendingCall> addPending,
        Action<string> removePending,
        Dictionary<string, PendingCall> pendingCalls
    )
    {
        if (assistant.Parts is null)
        {
            issues.Add(
                new MessageValidationIssue(
                    MessageValidationIssueCode.InvalidSchema,
                    $"Assistant message at index {messageIndex} must have string or array content.",
                    messageIndex
                )
            );
            return;
        }

        if (assistant.Parts.Count == 0)
        {
            issues.Add(
                new MessageValidationIssue(
                    MessageValidationIssueCode.EmptyMessage,
                    $"Assistant message at index {messageIndex} has empty content.",
                    messageIndex
                )
            );
            return;
        }

        for (var partIndex = 0; partIndex < assistant.Parts.Count; partIndex++)
        {
            var part = assistant.Parts[partIndex];
            if (!ValidatePartShape("assistant", part?.Type, part, messageIndex, partIndex, issues))
            {
                continue;
            }

            switch (part)
            {
                case AssistantToolCallPart callPart:
                {
                    var call = callPart.ToolCall;
                    if (pendingCalls.ContainsKey(call.ToolCallId))
                    {
                        issues.Add(
                            new MessageValidationIssue(
                                MessageValidationIssueCode.DuplicateToolCall,
                                $"Duplicate unresolved tool call \"{call.ToolCallId}\" at message index {messageIndex}.",
                                messageIndex,
                                partIndex,
                                call.ToolCallId
                            )
                        );
                        continue;
                    }

                    resolvedResults.Remove(call.ToolCallId);
                    calls[call.ToolCallId] = new CallInfo(call.ToolName, call.ProviderExecuted);

                    if (!call.ProviderExecuted)
                    {
                        addPending(
                            call.ToolCallId,
                            new PendingCall(call.ToolName, call.ArgumentsJson, messageIndex)
                        );
                    }

                    break;
                }

                case AssistantToolResultPart result:
                {
                    if (!calls.TryGetValue(result.ToolCallId, out var call))
                    {
                        issues.Add(OrphanedToolResult(result.ToolCallId, messageIndex, partIndex));
                        continue;
                    }

                    if (call.ToolName != result.ToolName)
                    {
                        issues.Add(
                            ToolNameMismatch(
                                result.ToolCallId,
                                result.ToolName,
                                call.ToolName,
                                messageIndex,
                                partIndex
                            )
                        );
                    }

                    if (!call.ProviderExecuted)
                    {
                        issues.Add(
                            new MessageValidationIssue(
                                MessageValidationIssueCode.OrphanedToolResult,
                                $"Client-executed tool call \"{result.ToolCallId}\" must receive its tool result in a \"tool\" message, not an \"assistant\" message.",
                                messageIndex,
                                partIndex,
                                result.ToolCallId
                            )
                        );
                    }

                    if (resolvedResults.Contains(result.ToolCallId))
                    {
                        issues.Add(DuplicateToolResult(result.ToolCallId, messageIndex, partIndex));
                    }

                    resolvedResults.Add(result.ToolCallId);
                    removePending(result.ToolCallId);
                    break;
                }

                case AssistantToolApprovalRequestPart request:
                    if (!calls.ContainsKey(request.ToolCallId))
                    {
                        issues.Add(
                            new MessageValidationIssue(
                                MessageValidationIssueCode.OrphanedApprovalRequest,
                                $"Tool approval request \"{request.ApprovalId}\" references unknown tool call \"{request.ToolCallId}\".",
                                messageIndex,
                                partIndex,
                                request.ToolCallId,
                                request.ApprovalId
                            )
                        );
                    }
                    else
                    {
                        approvalResponses.Remove(request.ApprovalId);
                        approvalRequests[request.ApprovalId] = request.ToolCallId;
                    }

                    break;
            }
        }
    }

    private static void ValidateToolMessage(
        ToolModelMessage tool,
        int messageIndex,
        List<MessageValidationIssue> issues,
        Dictionary<string, CallInfo> calls,
        HashSet<string> resolvedResults,
        Dictionary<string, string> approvalRequests,
        HashSet<string> approvalResponses,
        Action<string> removePending
    )
    {
        var approvals = tool.ApprovalResponses;
        var results = tool.Results;
        if (approvals.Count + results.Count == 0)
        {
            issues.Add(
                new MessageValidationIssue(
                    MessageValidationIssueCode.EmptyMessage,
                    $"Tool message at index {messageIndex} has empty content.",
                    messageIndex
                )
            );
            return;
        }

        var partIndex = 0;
        foreach (var response in approvals)
        {
            if (response is null)
            {
                issues.Add(InvalidPart(messageIndex, partIndex));
            }
            else if (response.ApprovalId.Length == 0)
            {
                issues.Add(
                    new MessageValidationIssue(
                        MessageValidationIssueCode.InvalidSchema,
                        "\"tool-approval-response\" part must have a non-empty \"approvalId\" and boolean \"approved\".",
                        messageIndex,
                        partIndex
                    )
                );
            }
            else
            {
                ValidateApprovalResponse(
                    response.ApprovalId,
                    response.ProviderExecuted,
                    messageIndex,
                    partIndex,
                    issues,
                    approvalRequests,
                    approvalResponses
                );
            }

            partIndex++;
        }

        foreach (var result in results)
        {
            if (result is null)
            {
                issues.Add(InvalidPart(messageIndex, partIndex));
            }
            else if (result.ToolCallId.Length == 0 || result.ToolName.Length == 0)
            {
                issues.Add(
                    new MessageValidationIssue(
                        MessageValidationIssueCode.InvalidSchema,
                        "\"tool-result\" part must have non-empty \"toolCallId\", \"toolName\", and a valid \"output\" object.",
                        messageIndex,
                        partIndex
                    )
                );
            }
            else
            {
                ValidateToolResult(
                    result,
                    messageIndex,
                    partIndex,
                    issues,
                    calls,
                    resolvedResults,
                    removePending
                );
            }

            partIndex++;
        }
    }

    private static void ValidateToolResult(
        ToolModelMessage result,
        int messageIndex,
        int partIndex,
        List<MessageValidationIssue> issues,
        Dictionary<string, CallInfo> calls,
        HashSet<string> resolvedResults,
        Action<string> removePending
    )
    {
        if (!calls.TryGetValue(result.ToolCallId, out var call))
        {
            issues.Add(OrphanedToolResult(result.ToolCallId, messageIndex, partIndex));
            return;
        }

        if (call.ToolName != result.ToolName)
        {
            issues.Add(
                ToolNameMismatch(
                    result.ToolCallId,
                    result.ToolName,
                    call.ToolName,
                    messageIndex,
                    partIndex
                )
            );
        }

        if (resolvedResults.Contains(result.ToolCallId))
        {
            issues.Add(DuplicateToolResult(result.ToolCallId, messageIndex, partIndex));
        }

        resolvedResults.Add(result.ToolCallId);
        removePending(result.ToolCallId);
    }

    private static void ValidateApprovalResponse(
        string approvalId,
        bool providerExecuted,
        int messageIndex,
        int partIndex,
        List<MessageValidationIssue> issues,
        Dictionary<string, string> approvalRequests,
        HashSet<string> approvalResponses
    )
    {
        if (!approvalRequests.ContainsKey(approvalId) && !providerExecuted)
        {
            issues.Add(
                new MessageValidationIssue(
                    MessageValidationIssueCode.OrphanedApprovalResponse,
                    $"Tool approval response \"{approvalId}\" at message index {messageIndex} has no matching approval request.",
                    messageIndex,
                    partIndex,
                    approvalId: approvalId
                )
            );
            return;
        }

        if (!approvalResponses.Add(approvalId))
        {
            issues.Add(
                new MessageValidationIssue(
                    MessageValidationIssueCode.DuplicateApprovalResponse,
                    $"Duplicate tool approval response for \"{approvalId}\" at message index {messageIndex}.",
                    messageIndex,
                    partIndex,
                    approvalId: approvalId
                )
            );
        }
    }

    private static bool ValidatePartShape(
        string role,
        string? type,
        object? part,
        int messageIndex,
        int partIndex,
        List<MessageValidationIssue> issues
    )
    {
        if (part is null || string.IsNullOrEmpty(type))
        {
            issues.Add(InvalidPart(messageIndex, partIndex));
            return false;
        }

        var allowed = role == "user" ? ValidUserPartTypes : ValidAssistantPartTypes;
        if (!allowed.Contains(type!))
        {
            issues.Add(
                new MessageValidationIssue(
                    MessageValidationIssueCode.InvalidSchema,
                    $"Part type \"{type}\" is not valid in a \"{role}\" message.",
                    messageIndex,
                    partIndex
                )
            );
            return false;
        }

        string? error = part switch
        {
            AssistantCustomPart { Kind.Length: 0 } =>
                "\"custom\" part must have a non-empty string \"kind\" field.",
            AssistantToolCallPart
            {
                ToolCall: { ToolCallId.Length: 0 } or { ToolName.Length: 0 }
            } => "\"tool-call\" part must have non-empty string \"toolCallId\" and \"toolName\".",
            AssistantToolResultPart { ToolCallId.Length: 0 }
            or AssistantToolResultPart { ToolName.Length: 0 } =>
                "\"tool-result\" part must have non-empty \"toolCallId\", \"toolName\", and a valid \"output\" object.",
            AssistantToolApprovalRequestPart { ApprovalId.Length: 0 }
            or AssistantToolApprovalRequestPart { ToolCallId.Length: 0 } =>
                "\"tool-approval-request\" part must have non-empty \"approvalId\" and \"toolCallId\".",
            _ => null,
        };

        if (error is null)
        {
            return true;
        }

        issues.Add(
            new MessageValidationIssue(
                MessageValidationIssueCode.InvalidSchema,
                error,
                messageIndex,
                partIndex
            )
        );
        return false;
    }

    private static MessageValidationIssue InvalidPart(int messageIndex, int partIndex)
    {
        return new MessageValidationIssue(
            MessageValidationIssueCode.InvalidSchema,
            $"Message at index {messageIndex} part {partIndex} must be an object with a string \"type\".",
            messageIndex,
            partIndex
        );
    }

    private static MessageValidationIssue OrphanedToolResult(
        string toolCallId,
        int messageIndex,
        int partIndex
    )
    {
        return new MessageValidationIssue(
            MessageValidationIssueCode.OrphanedToolResult,
            $"Tool result \"{toolCallId}\" at message index {messageIndex} has no matching preceding tool call.",
            messageIndex,
            partIndex,
            toolCallId
        );
    }

    private static MessageValidationIssue ToolNameMismatch(
        string toolCallId,
        string toolName,
        string callToolName,
        int messageIndex,
        int partIndex
    )
    {
        return new MessageValidationIssue(
            MessageValidationIssueCode.ToolNameMismatch,
            $"Tool result \"{toolCallId}\" has toolName \"{toolName}\" but call had \"{callToolName}\".",
            messageIndex,
            partIndex,
            toolCallId
        );
    }

    private static MessageValidationIssue DuplicateToolResult(
        string toolCallId,
        int messageIndex,
        int partIndex
    )
    {
        return new MessageValidationIssue(
            MessageValidationIssueCode.DuplicateToolResult,
            $"Duplicate tool result for \"{toolCallId}\" at message index {messageIndex}.",
            messageIndex,
            partIndex,
            toolCallId
        );
    }

    private static (
        Dictionary<string, PendingCall> Calls,
        List<string> Order
    ) CollectPendingClientToolCalls(IReadOnlyList<ModelMessage> messages)
    {
        var pending = new Dictionary<string, PendingCall>(StringComparer.Ordinal);
        var order = new List<string>();

        foreach (var message in messages)
        {
            switch (message)
            {
                case AssistantModelMessage assistant:
                    foreach (var part in assistant.Parts)
                    {
                        if (part is AssistantToolCallPart { ToolCall.ProviderExecuted: false } call)
                        {
                            if (!pending.ContainsKey(call.ToolCall.ToolCallId))
                            {
                                order.Add(call.ToolCall.ToolCallId);
                            }

                            pending[call.ToolCall.ToolCallId] = new PendingCall(
                                call.ToolCall.ToolName,
                                call.ToolCall.ArgumentsJson,
                                0
                            );
                        }
                        else if (part is AssistantToolResultPart result)
                        {
                            pending.Remove(result.ToolCallId);
                            order.Remove(result.ToolCallId);
                        }
                    }

                    break;
                case ToolModelMessage tool:
                    foreach (var result in tool.Results)
                    {
                        pending.Remove(result.ToolCallId);
                        order.Remove(result.ToolCallId);
                    }

                    break;
            }
        }

        return (pending, order);
    }

    // Tool inputs are equal when their JSON is deeply equal, whatever the order of object keys.
    private static bool AreInputsEqual(string left, string right)
    {
        try
        {
#pragma warning disable RS0030 // Tool JSON held as a string. Upstream passes it as a value.
            using var leftDocument = JsonStrings.ParseDocument(left);
            using var rightDocument = JsonStrings.ParseDocument(right);
#pragma warning restore RS0030
            return AreEqual(leftDocument.RootElement, rightDocument.RootElement);
        }
        catch (JsonException)
        {
            return string.Equals(left, right, StringComparison.Ordinal);
        }
    }

    private static bool AreEqual(JsonElement left, JsonElement right)
    {
        if (left.ValueKind != right.ValueKind)
        {
            return false;
        }

        switch (left.ValueKind)
        {
            case JsonValueKind.Object:
                var leftProperties = left.EnumerateObject().ToList();
                var rightProperties = right.EnumerateObject().ToList();
                if (leftProperties.Count != rightProperties.Count)
                {
                    return false;
                }

                foreach (var property in leftProperties)
                {
                    if (
                        !right.TryGetProperty(property.Name, out var other)
                        || !AreEqual(property.Value, other)
                    )
                    {
                        return false;
                    }
                }

                return true;
            case JsonValueKind.Array:
                var leftItems = left.EnumerateArray().ToList();
                var rightItems = right.EnumerateArray().ToList();
                if (leftItems.Count != rightItems.Count)
                {
                    return false;
                }

                for (var i = 0; i < leftItems.Count; i++)
                {
                    if (!AreEqual(leftItems[i], rightItems[i]))
                    {
                        return false;
                    }
                }

                return true;
            case JsonValueKind.String:
                return string.Equals(
                    left.GetStringValue(),
                    right.GetStringValue(),
                    StringComparison.Ordinal
                );
            case JsonValueKind.Number:
                return left.GetDouble().Equals(right.GetDouble());
            default:
                return true;
        }
    }

    private sealed record CallInfo(string ToolName, bool ProviderExecuted);

    private sealed record PendingCall(string ToolName, string ArgumentsJson, int MessageIndex);
}
