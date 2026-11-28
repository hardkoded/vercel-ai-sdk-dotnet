// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests;

public sealed class OpenAICompatibleChatUpstreamTests
{
    [Fact]
    [UpstreamTest(
        "packages/openai-compatible/src/chat/convert-openai-compatible-chat-usage.test.ts::convertOpenAICompatibleChatUsage::returns null usage when usage is missing",
        Coverage = UpstreamCoverage.Partial,
        Note = "Input and output stay unset. LanguageModelUsage computes a zero total when both counts are unset."
    )]
    public void Missing_usage_leaves_token_counts_unset()
    {
        var usage = OpenAICompatibleChat.ConvertUsage(null);
        Assert.Null(usage.Usage.InputTokens);
        Assert.Null(usage.Usage.OutputTokens);
        Assert.Null(usage.Usage.CacheWriteTokens);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai-compatible/src/chat/convert-openai-compatible-chat-usage.test.ts::convertOpenAICompatibleChatUsage::splits completion tokens into text and reasoning",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Usage_splits_text_and_reasoning_tokens()
    {
        using var document = JsonDocument.Parse(
            "{\"prompt_tokens\":11,\"completion_tokens\":7,\"completion_tokens_details\":{\"reasoning_tokens\":3}}"
        );
        var usage = OpenAICompatibleChat.ConvertUsage(document.RootElement);
        Assert.Equal(11, usage.Usage.InputTokens);
        Assert.Equal(7, usage.Usage.OutputTokens);
        Assert.Equal(3, usage.Usage.ReasoningTokens);
        Assert.Equal(4, usage.Usage.TextTokens);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai-compatible/src/chat/convert-openai-compatible-chat-usage.test.ts::convertOpenAICompatibleChatUsage::clamps text tokens at 0 when reasoning exceeds completion",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Usage_clamps_text_tokens_at_zero()
    {
        using var document = JsonDocument.Parse(
            "{\"prompt_tokens\":1,\"completion_tokens\":2,\"completion_tokens_details\":{\"reasoning_tokens\":9}}"
        );
        var usage = OpenAICompatibleChat.ConvertUsage(document.RootElement);
        Assert.Equal(0, usage.Usage.TextTokens);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai-compatible/src/chat/convert-to-openai-compatible-chat-messages.test.ts::user messages::should convert messages with only a text part to a string content",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task User_text_is_a_string()
    {
        var capture = new UpstreamCapture();
        await UpstreamChat
            .Model(capture)
            .DoGenerateAsync(UpstreamChat.Prompt("Hello"), CancellationToken.None);
        Assert.Equal(
            "Hello",
            UpstreamChat.Body(capture)["messages"]![0]!["content"]!.GetValue<string>()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai-compatible/src/chat/convert-to-openai-compatible-chat-messages.test.ts::user messages::should convert messages with image parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Image_bytes_become_a_data_url()
    {
        var capture = new UpstreamCapture();
        var options = UpstreamChat.Prompt();
        options.Prompt = new ModelMessage[]
        {
            new UserModelMessage(
                new UserContentPart[]
                {
                    new TextContentPart("see"),
                    new FileContentPart("image/png", null, new byte[] { 1, 2, 3 }, null),
                }
            ),
        };
        await UpstreamChat.Model(capture).DoGenerateAsync(options, CancellationToken.None);
        var part = UpstreamChat.Body(capture)["messages"]![0]!["content"]![1]!;
        Assert.Equal("image_url", part["type"]!.GetValue<string>());
        Assert.Equal(
            "data:image/png;base64," + Convert.ToBase64String(new byte[] { 1, 2, 3 }),
            part["image_url"]!["url"]!.GetValue<string>()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai-compatible/src/chat/convert-to-openai-compatible-chat-messages.test.ts::user messages::should handle URL-based images",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Image_urls_pass_through()
    {
        var capture = new UpstreamCapture();
        var options = UpstreamChat.Prompt();
        options.Prompt = new ModelMessage[]
        {
            new UserModelMessage(
                new UserContentPart[]
                {
                    new FileContentPart("image/png", "https://example.test/cat.png", null, null),
                }
            ),
        };
        await UpstreamChat.Model(capture).DoGenerateAsync(options, CancellationToken.None);
        Assert.Equal(
            "https://example.test/cat.png",
            UpstreamChat.Body(capture)["messages"]![0]!["content"]![0]!["image_url"]![
                "url"
            ]!.GetValue<string>()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai-compatible/src/chat/convert-to-openai-compatible-chat-messages.test.ts::user messages::should convert messages with audio/wav parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Wav_audio_uses_input_audio()
    {
        var capture = new UpstreamCapture();
        var options = UpstreamChat.Prompt();
        options.Prompt = new ModelMessage[]
        {
            new UserModelMessage(
                new UserContentPart[]
                {
                    new FileContentPart("audio/wav", null, new byte[] { 9 }, null),
                }
            ),
        };
        await UpstreamChat.Model(capture).DoGenerateAsync(options, CancellationToken.None);
        var audio = UpstreamChat.Body(capture)["messages"]![0]!["content"]![0]!["input_audio"]!;
        Assert.Equal("wav", audio["format"]!.GetValue<string>());
        Assert.Equal(Convert.ToBase64String(new byte[] { 9 }), audio["data"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        "packages/openai-compatible/src/chat/convert-to-openai-compatible-chat-messages.test.ts::user messages::should convert messages with audio/mpeg parts to mp3 format",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Mpeg_audio_is_mp3()
    {
        var capture = new UpstreamCapture();
        var options = UpstreamChat.Prompt();
        options.Prompt = new ModelMessage[]
        {
            new UserModelMessage(
                new UserContentPart[]
                {
                    new FileContentPart("audio/mpeg", null, new byte[] { 4 }, null),
                }
            ),
        };
        await UpstreamChat.Model(capture).DoGenerateAsync(options, CancellationToken.None);
        Assert.Equal(
            "mp3",
            UpstreamChat.Body(capture)["messages"]![0]!["content"]![0]!["input_audio"]![
                "format"
            ]!.GetValue<string>()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai-compatible/src/chat/convert-to-openai-compatible-chat-messages.test.ts::user messages::should throw error for audio parts with URLs",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Audio_urls_are_rejected()
    {
        var options = UpstreamChat.Prompt();
        options.Prompt = new ModelMessage[]
        {
            new UserModelMessage(
                new UserContentPart[]
                {
                    new FileContentPart("audio/wav", "https://example.test/a.wav", null, null),
                }
            ),
        };
        var error = await Assert.ThrowsAsync<AiSdkException>(() =>
            UpstreamChat
                .Model(new UpstreamCapture())
                .DoGenerateAsync(options, CancellationToken.None)
        );
        Assert.Contains("audio file parts with URLs", error.Message);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai-compatible/src/chat/convert-to-openai-compatible-chat-messages.test.ts::user messages::should throw error for unsupported audio format",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Unsupported_audio_is_rejected()
    {
        var options = UpstreamChat.Prompt();
        options.Prompt = new ModelMessage[]
        {
            new UserModelMessage(
                new UserContentPart[]
                {
                    new FileContentPart("audio/flac", null, new byte[] { 1 }, null),
                }
            ),
        };
        var error = await Assert.ThrowsAsync<AiSdkException>(() =>
            UpstreamChat
                .Model(new UpstreamCapture())
                .DoGenerateAsync(options, CancellationToken.None)
        );
        Assert.Contains("audio/flac", error.Message);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai-compatible/src/chat/convert-to-openai-compatible-chat-messages.test.ts::user messages::should convert messages with PDF parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Pdf_bytes_use_the_default_filename()
    {
        var capture = new UpstreamCapture();
        var options = UpstreamChat.Prompt();
        options.Prompt = new ModelMessage[]
        {
            new UserModelMessage(
                new UserContentPart[]
                {
                    new FileContentPart("application/pdf", null, new byte[] { 7 }, null),
                }
            ),
        };
        await UpstreamChat.Model(capture).DoGenerateAsync(options, CancellationToken.None);
        var file = UpstreamChat.Body(capture)["messages"]![0]!["content"]![0]!["file"]!;
        Assert.Equal("document.pdf", file["filename"]!.GetValue<string>());
        Assert.StartsWith("data:application/pdf;base64,", file["file_data"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        "packages/openai-compatible/src/chat/convert-to-openai-compatible-chat-messages.test.ts::user messages::should throw error for PDF parts with URLs",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Pdf_urls_are_rejected()
    {
        var options = UpstreamChat.Prompt();
        options.Prompt = new ModelMessage[]
        {
            new UserModelMessage(
                new UserContentPart[]
                {
                    new FileContentPart(
                        "application/pdf",
                        "https://example.test/a.pdf",
                        null,
                        null
                    ),
                }
            ),
        };
        var error = await Assert.ThrowsAsync<AiSdkException>(() =>
            UpstreamChat
                .Model(new UpstreamCapture())
                .DoGenerateAsync(options, CancellationToken.None)
        );
        Assert.Contains("PDF file parts with URLs", error.Message);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai-compatible/src/chat/convert-to-openai-compatible-chat-messages.test.ts::user messages::should convert inline text file parts",
        Coverage = UpstreamCoverage.Covered,
        Commit = "5f19ea5c61310c2a929cbbeb1e565c5344392209"
    )]
    public async Task Inline_text_file_parts_are_converted()
    {
        var capture = new UpstreamCapture();
        var options = UpstreamChat.Prompt();
        var providerOptions = new Dictionary<string, JsonElement>
        {
            ["openaiCompatible"] = JsonDocument
                .Parse("{\"cache_control\":{\"type\":\"ephemeral\"}}")
                .RootElement.Clone(),
        };
        options.Prompt = new ModelMessage[]
        {
            new UserModelMessage(
                new UserContentPart[]
                {
                    FileContentPart.FromText(
                        "text/plain",
                        "Résumé: café, 日本語",
                        null,
                        providerOptions
                    ),
                }
            ),
        };
        await UpstreamChat.Model(capture).DoGenerateAsync(options, CancellationToken.None);
        var part = UpstreamChat.Body(capture)["messages"]![0]!["content"]![0]!;
        Assert.Equal("text", part["type"]!.GetValue<string>());
        Assert.Equal("Résumé: café, 日本語", part["text"]!.GetValue<string>());
        Assert.Equal("ephemeral", part["cache_control"]!["type"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        "packages/openai-compatible/src/chat/convert-to-openai-compatible-chat-messages.test.ts::user messages::should convert messages with text/plain parts from Uint8Array",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Text_file_bytes_are_decoded()
    {
        var capture = new UpstreamCapture();
        var options = UpstreamChat.Prompt();
        options.Prompt = new ModelMessage[]
        {
            new UserModelMessage(
                new UserContentPart[]
                {
                    new FileContentPart(
                        "text/plain",
                        null,
                        Encoding.UTF8.GetBytes("notes"),
                        "notes.txt"
                    ),
                }
            ),
        };
        await UpstreamChat.Model(capture).DoGenerateAsync(options, CancellationToken.None);
        Assert.Equal(
            "notes",
            UpstreamChat.Body(capture)["messages"]![0]!["content"]![0]!["text"]!.GetValue<string>()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai-compatible/src/chat/convert-to-openai-compatible-chat-messages.test.ts::user messages::should convert text file URL to string",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Text_file_urls_are_sent_as_text()
    {
        var capture = new UpstreamCapture();
        var options = UpstreamChat.Prompt();
        options.Prompt = new ModelMessage[]
        {
            new UserModelMessage(
                new UserContentPart[]
                {
                    new FileContentPart("text/plain", "https://example.test/notes.txt", null, null),
                }
            ),
        };
        await UpstreamChat.Model(capture).DoGenerateAsync(options, CancellationToken.None);
        Assert.Equal(
            "https://example.test/notes.txt",
            UpstreamChat.Body(capture)["messages"]![0]!["content"]![0]!["text"]!.GetValue<string>()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai-compatible/src/chat/convert-to-openai-compatible-chat-messages.test.ts::user messages::should throw error for unsupported file types",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Zip_files_are_rejected()
    {
        var options = UpstreamChat.Prompt();
        options.Prompt = new ModelMessage[]
        {
            new UserModelMessage(
                new UserContentPart[]
                {
                    new FileContentPart("application/zip", null, new byte[] { 1 }, null),
                }
            ),
        };
        var error = await Assert.ThrowsAsync<AiSdkException>(() =>
            UpstreamChat
                .Model(new UpstreamCapture())
                .DoGenerateAsync(options, CancellationToken.None)
        );
        Assert.Equal(
            "'file part media type application/zip' functionality not supported.",
            error.Message
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai-compatible/src/chat/convert-to-openai-compatible-chat-messages.test.ts::tool calls::should stringify arguments to tool calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Tool_call_arguments_stay_json_text()
    {
        var capture = new UpstreamCapture();
        var options = UpstreamChat.Prompt();
        options.Prompt = new ModelMessage[]
        {
            new AssistantModelMessage(
                null,
                new[] { new GeneratedToolCall("call_1", "weather", "{\"city\":\"Paris\"}") },
                null
            ),
        };
        await UpstreamChat.Model(capture).DoGenerateAsync(options, CancellationToken.None);
        var message = UpstreamChat.Body(capture)["messages"]![0]!;
        var call = message["tool_calls"]![0]!;
        Assert.Equal("{\"city\":\"Paris\"}", call["function"]!["arguments"]!.GetValue<string>());
        Assert.True(message.AsObject().ContainsKey("content"));
        Assert.Null(message["content"]);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai-compatible/src/chat/convert-to-openai-compatible-chat-messages.test.ts::tool calls::should send empty string content for assistant messages with no tool calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Assistant_without_tools_keeps_empty_content()
    {
        var capture = new UpstreamCapture();
        var options = UpstreamChat.Prompt();
        options.Prompt = new ModelMessage[] { new AssistantModelMessage(string.Empty, null, null) };
        await UpstreamChat.Model(capture).DoGenerateAsync(options, CancellationToken.None);
        Assert.Equal(
            string.Empty,
            UpstreamChat.Body(capture)["messages"]![0]!["content"]!.GetValue<string>()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai-compatible/src/chat/convert-to-openai-compatible-chat-messages.test.ts::tool calls::should handle text output type in tool results",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Tool_results_send_output_json()
    {
        var capture = new UpstreamCapture();
        var options = UpstreamChat.Prompt();
        options.Prompt = new ModelMessage[]
        {
            new ToolModelMessage("call_1", "weather", "\"sunny\"", false),
        };
        await UpstreamChat.Model(capture).DoGenerateAsync(options, CancellationToken.None);
        var message = UpstreamChat.Body(capture)["messages"]![0]!;
        Assert.Equal("tool", message["role"]!.GetValue<string>());
        Assert.Equal("\"sunny\"", message["content"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        "packages/openai-compatible/src/chat/convert-to-openai-compatible-chat-messages.test.ts::Google Gemini thought signatures (OpenAI compatibility)::should serialize thought signature from a custom provider namespace",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Thought_signature_uses_the_provider_metadata_key()
    {
        var capture = new UpstreamCapture();
        using var metadata = JsonDocument.Parse(
            "{\"openai-compatible\":{\"thoughtSignature\":\"sig-1\"}}"
        );
        var options = UpstreamChat.Prompt();
        options.Prompt = new ModelMessage[]
        {
            new AssistantModelMessage(
                null,
                new[]
                {
                    new GeneratedToolCall("call_1", "weather", "{}", metadata.RootElement.Clone()),
                },
                null
            ),
        };
        await UpstreamChat.Model(capture).DoGenerateAsync(options, CancellationToken.None);
        Assert.Equal(
            "sig-1",
            UpstreamChat.Body(capture)["messages"]![0]!["tool_calls"]![0]!["extra_content"]![
                "google"
            ]!["thought_signature"]!.GetValue<string>()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai-compatible/src/chat/convert-to-openai-compatible-chat-messages.test.ts::Google Gemini thought signatures (OpenAI compatibility)::should fall back to the google namespace",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Thought_signature_falls_back_to_google()
    {
        var capture = new UpstreamCapture();
        using var metadata = JsonDocument.Parse("{\"google\":{\"thoughtSignature\":\"sig-g\"}}");
        var options = UpstreamChat.Prompt();
        options.Prompt = new ModelMessage[]
        {
            new AssistantModelMessage(
                null,
                new[]
                {
                    new GeneratedToolCall("call_1", "weather", "{}", metadata.RootElement.Clone()),
                },
                null
            ),
        };
        await UpstreamChat.Model(capture).DoGenerateAsync(options, CancellationToken.None);
        Assert.Equal(
            "sig-g",
            UpstreamChat.Body(capture)["messages"]![0]!["tool_calls"]![0]!["extra_content"]![
                "google"
            ]!["thought_signature"]!.GetValue<string>()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai-compatible/src/chat/convert-to-openai-compatible-chat-messages.test.ts::Google Gemini thought signatures (OpenAI compatibility)::should not include extra_content when no thought signature is present",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Missing_thought_signature_omits_extra_content()
    {
        var capture = new UpstreamCapture();
        var options = UpstreamChat.Prompt();
        options.Prompt = new ModelMessage[]
        {
            new AssistantModelMessage(
                null,
                new[] { new GeneratedToolCall("call_1", "weather", "{}") },
                null
            ),
        };
        await UpstreamChat.Model(capture).DoGenerateAsync(options, CancellationToken.None);
        Assert.Null(
            UpstreamChat.Body(capture)["messages"]![0]!["tool_calls"]![0]!["extra_content"]
        );
    }
}
