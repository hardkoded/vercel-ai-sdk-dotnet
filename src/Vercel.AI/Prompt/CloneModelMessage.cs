// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Prompt;

/// <summary>
/// Clones model messages. Maps to <c>cloneModelMessages</c>. Messages are immutable here, so only
/// the <c>byte[]</c> payloads of assistant file parts can be shared. Those arrays are copied.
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
        }

        return copy;
    }

    private static ModelMessage CloneMessage(ModelMessage message)
    {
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

        return new AssistantModelMessage(
            assistant.Text,
            assistant.ToolCalls,
            assistant.Reasoning,
            assistant.ReasoningProviderOptions,
            parts
        )
        {
            ProviderOptions = assistant.ProviderOptions,
        };
    }

    private static AssistantContentPart ClonePart(AssistantContentPart part)
    {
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
