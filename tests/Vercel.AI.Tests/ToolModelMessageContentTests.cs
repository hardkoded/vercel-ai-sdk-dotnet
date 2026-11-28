// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Converter = Vercel.AI.OpenAICompatible.ConvertToOpenAICompatibleChatMessages;

namespace Vercel.AI.Tests;

/// <summary>.NET-only: a tool message copies its content parts, so later changes to the caller's data do not reach it. Upstream has no such copy.</summary>
public sealed class ToolModelMessageContentTests
{
    [Fact]
    public void Tool_content_snapshots_file_values()
    {
        using var options = JsonDocument.Parse("{\"custom\":\"value\"}");
        var providerOptions = new Dictionary<string, JsonElement>
        {
            ["openaiCompatible"] = options.RootElement.Clone(),
        };
        var reference = new Dictionary<string, string> { ["custom-provider"] = "file-123" };
        var bytes = new byte[] { 1, 2, 3 };
        var message = new ToolModelMessage(
            "call-1",
            "useImage",
            new UserContentPart[]
            {
                FileContentPart.FromProviderReference(
                    "application/pdf",
                    reference,
                    null,
                    providerOptions
                ),
                new FileContentPart("image/png", null, bytes, null),
            }
        );
        var json = message.OutputJson;

        reference["custom-provider"] = "file-999";
        bytes[0] = 9;
        var result = Converter.Convert(
            new ModelMessage[] { message },
            "custom-provider",
            supportsMultiPartToolContent: true
        );

        Assert.Equal(json, message.OutputJson);
        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    "[{\"type\":\"file\",\"file\":{\"file_id\":\"file-123\"},\"custom\":\"value\"},{\"type\":\"image_url\",\"image_url\":{\"url\":\"data:image/png;base64,AQID\"}}]"
                ),
                result[0]!["content"]
            )
        );
    }
}
