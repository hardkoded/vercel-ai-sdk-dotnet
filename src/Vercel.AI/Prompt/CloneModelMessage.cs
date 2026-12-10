// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Prompt;

/// <summary>
/// Clones model messages. Maps to <c>cloneModelMessages</c>. Messages are immutable here, so only
/// the <c>byte[]</c> payloads of user, assistant and tool output file parts can be shared. Those arrays are copied.
/// </summary>
internal static class CloneModelMessage
{
    /// <summary>Clones the messages. The result is a new array and shares no byte payload with <paramref name="messages"/>.</summary>
    internal static ModelMessage[] CloneModelMessages(IReadOnlyList<ModelMessage> messages)
    {
        var copy = new ModelMessage[messages.Count];
        for (var i = 0; i < copy.Length; i++)
        {
            copy[i] = CloneMessage(messages[i]);
            if (!ReferenceEquals(copy[i], messages[i]) && messages[i].Summary != null)
            {
                copy[i].Summary = messages[i].Summary;
            }
        }

        return copy;
    }

    private static ModelMessage CloneMessage(ModelMessage message)
    {
        if (message is UserModelMessage user)
        {
            return CloneUserMessage(user);
        }

        if (message is ToolModelMessage tool)
        {
            return CloneToolMessage(tool);
        }

        if (message is not AssistantModelMessage assistant)
        {
            return message;
        }

        var parts = new AssistantContentPart[assistant.Parts.Count];
        var changed = false;
        for (var i = 0; i < parts.Length; i++)
        {
            parts[i] = ClonePart(assistant.Parts[i]);
            changed |= !ReferenceEquals(parts[i], assistant.Parts[i]);
        }

        if (!changed)
        {
            return message;
        }

        return assistant.CopyWithParts(parts, false);
    }

    private static ModelMessage CloneUserMessage(UserModelMessage user)
    {
        var content = new UserContentPart[user.Content.Count];
        var changed = false;
        for (var i = 0; i < content.Length; i++)
        {
            var part = user.Content[i];
            if (part is FileContentPart { Data: { } data } file)
            {
                part = new FileContentPart(
                    file.MediaType,
                    file.Url,
                    (byte[])data.Clone(),
                    file.FileName
                )
                {
                    ProviderOptions = file.ProviderOptions,
                };
                changed = true;
            }

            content[i] = part;
        }

        return changed ? user.CopyWithContent(content) : user;
    }

    private static ToolModelMessage CloneToolMessage(ToolModelMessage tool)
    {
        if (tool.Results.Count == 1 && ReferenceEquals(tool.Results[0], tool))
        {
            if (tool.OutputContent is null)
            {
                return tool;
            }

            // The snapshot copies every byte payload.
            return tool.CopyWithOutputContent(tool.OutputContent);
        }

        var results = new ToolModelMessage[tool.Results.Count];
        var changed = false;
        for (var i = 0; i < results.Length; i++)
        {
            results[i] = CloneToolMessage(tool.Results[i]);
            changed |= !ReferenceEquals(results[i], tool.Results[i]);
        }

        if (!changed || results.Length == 0)
        {
            return tool;
        }

        return tool.CopyWithResults(results);
    }

    private static AssistantContentPart ClonePart(AssistantContentPart part)
    {
        if (part is AssistantToolResultPart toolResult)
        {
            var output = CloneToolMessage(toolResult.Output);
            return ReferenceEquals(output, toolResult.Output)
                ? part
                : new AssistantToolResultPart(
                    toolResult.ToolCallId,
                    toolResult.ToolName,
                    output,
                    toolResult.ProviderOptions
                );
        }

        if (part is not AssistantFilePart { Data: { } data } file)
        {
            return part;
        }

        var bytes = (byte[])data.Clone();
        return file is AssistantReasoningFilePart
            ? new AssistantReasoningFilePart(file.MediaType, file.Url, bytes, file.ProviderOptions)
            : new AssistantFilePart(
                file.MediaType,
                file.Url,
                bytes,
                file.FileName,
                file.ProviderOptions
            );
    }
}
