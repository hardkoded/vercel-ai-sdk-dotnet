// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>Port of <c>openai-responses-language-model.test.ts</c> &gt; <c>OpenAIResponsesLanguageModel &gt; mixed citation types</c>.</summary>
public sealed class MixedCitationTypesTests
{
    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > mixed citation types::should retain streamed citation sources when retrieved sources are unavailable",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_retain_streamed_citation_sources_when_retrieved_sources_are_unavailable()
    {
        var annotations = """
            [
              { "type": "url_citation", "start_index": 0, "end_index": 10, "url": "https://example.com", "title": "Example URL" },
              { "type": "file_citation", "index": 123, "file_id": "file-abc123", "filename": "resource1.json" }
            ]
            """;
        var events = new List<JsonNode>
        {
            JsonNode.Parse(
                """{"type":"response.content_part.added","item_id":"msg_123","output_index":0,"content_index":0,"part":{"type":"output_text","text":"","annotations":[]}}"""
            )!,
            JsonNode.Parse(
                """{"type":"response.output_text.annotation.added","item_id":"msg_123","output_index":0,"content_index":0,"annotation_index":0,"annotation":{"type":"url_citation","url":"https://example.com","title":"Example URL","start_index":123,"end_index":234}}"""
            )!,
            JsonNode.Parse(
                """{"type":"response.output_text.annotation.added","item_id":"msg_123","output_index":0,"content_index":0,"annotation_index":1,"annotation":{"type":"file_citation","index":123,"file_id":"file-abc123","filename":"resource1.json"}}"""
            )!,
            JsonNode.Parse(
                "{\"type\":\"response.content_part.done\",\"item_id\":\"msg_123\",\"output_index\":0,\"content_index\":0,\"part\":{\"type\":\"output_text\",\"text\":\"Based on web search and file content.\",\"annotations\":"
                    + annotations
                    + "}}"
            )!,
            JsonNode.Parse(
                "{\"type\":\"response.output_item.done\",\"output_index\":0,\"item\":{\"id\":\"msg_123\",\"type\":\"message\",\"status\":\"completed\",\"role\":\"assistant\",\"content\":[{\"type\":\"output_text\",\"text\":\"Based on web search and file content.\",\"annotations\":"
                    + annotations
                    + "}]}}"
            )!,
            JsonNode.Parse(
                """{"type":"response.completed","response":{"id":"resp_123","object":"response","created_at":1234567890,"status":"completed","error":null,"incomplete_details":null,"model":"gpt-4o","output":[],"usage":{"input_tokens":100,"input_tokens_details":{"cached_tokens":0},"output_tokens":50,"output_tokens_details":{"reasoning_tokens":0},"total_tokens":150}}}"""
            )!,
        };

        var parts = await OpenAIResponsesSupport.Stream(OpenAIResponsesSupport.Sse(events));

        var kinds = parts.Select(part => part.GetType().Name).ToList();
        Assert.Equal(
            new[]
            {
                nameof(StreamStartStreamPart),
                nameof(TextEndStreamPart),
                nameof(SourceStreamPart),
                nameof(DocumentSourceStreamPart),
                nameof(FinishStreamPart),
            },
            kinds
        );

        var end = Assert.IsType<TextEndStreamPart>(parts[1]);
        Assert.Equal("msg_123", end.Id);
        JsonAssert.Equal(
            OpenAIResponsesSupport.CitationsJson(end.Citations),
            """
            [
              {
                "source": { "type": "source", "sourceType": "url", "id": "https://example.com", "url": "https://example.com", "title": "Example URL" },
                "startIndex": 123,
                "endIndex": 234
              },
              {
                "source": {
                  "type": "source",
                  "sourceType": "document",
                  "id": "file-abc123",
                  "mediaType": "text/plain",
                  "title": "resource1.json",
                  "filename": "resource1.json",
                  "providerMetadata": { "openai": { "type": "file_citation", "fileId": "file-abc123", "index": 123 } }
                }
              }
            ]
            """
        );
        JsonAssert.Equal(
            end.ProviderMetadata!.Value,
            """
            {
              "openai": {
                "itemId": "msg_123",
                "annotations": [
                  { "type": "url_citation", "start_index": 123, "end_index": 234, "url": "https://example.com", "title": "Example URL" },
                  { "type": "file_citation", "index": 123, "file_id": "file-abc123", "filename": "resource1.json" }
                ]
              }
            }
            """
        );

        var url = Assert.IsType<SourceStreamPart>(parts[2]);
        Assert.Equal("https://example.com", url.Url);
        Assert.Equal("Example URL", url.Title);
        var document = Assert.IsType<DocumentSourceStreamPart>(parts[3]);
        Assert.Equal("text/plain", document.MediaType);
        Assert.Equal("resource1.json", document.Title);
        Assert.Equal("resource1.json", document.Filename);
        JsonAssert.Equal(
            document.ProviderMetadata!.Value,
            """{ "openai": { "type": "file_citation", "fileId": "file-abc123", "index": 123 } }"""
        );

        var finish = Assert.IsType<FinishStreamPart>(parts[4]);
        Assert.Equal(FinishReason.Stop, finish.FinishReason);
        Assert.Equal(100, finish.Usage.InputTokens);
        Assert.Equal(50, finish.Usage.OutputTokens);
    }

    private const string Prefix =
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > mixed citation types::";

    private static async Task<List<LanguageModelStreamPart>> StreamFixture(
        string name,
        string model = "gpt-5"
    )
    {
        var events = OpenAIResponsesSupport
            .Fixture("openai-responses-" + name + ".chunks.txt")
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(line => JsonNode.Parse(line)!);
        var capture = new OpenAICapture { ServerSentEvents = OpenAIResponsesSupport.Sse(events) };
        return await OpenAITestSupport.Read(
            await OpenAITestSupport
                .Provider(capture)
                .ResponsesModel(model)
                .DoStreamAsync(OpenAITestSupport.Hello(), CancellationToken.None)
        );
    }

    private static void AssertFinish(
        LanguageModelStreamPart part,
        int input,
        int cacheRead,
        int noCache,
        int output,
        int reasoning,
        int text
    )
    {
        var finish = Assert.IsType<FinishStreamPart>(part);
        Assert.Equal(FinishReason.Stop, finish.FinishReason);
        Assert.Null(finish.RawFinishReason);
        JsonAssert.Equal(finish.ProviderMetadata!.Value, """{"openai":{"responseId":null}}""");
        Assert.Equal(input, finish.Usage.InputTokens);
        Assert.Equal(cacheRead, finish.Usage.CacheReadTokens);
        Assert.Null(finish.Usage.CacheWriteTokens);
        Assert.Equal(noCache, finish.Usage.NoCacheInputTokens);
        Assert.Equal(output, finish.Usage.OutputTokens);
        Assert.Equal(reasoning, finish.Usage.ReasoningTokens);
        Assert.Equal(text, finish.Usage.TextTokens);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle file_citation annotations without optional fields in streaming",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_file_citation_annotations_without_optional_fields_in_streaming()
    {
        var parts = await StreamFixture("mixed-citation-file-citation-no-optional");

        Assert.Equal(
            new[]
            {
                nameof(StreamStartStreamPart),
                nameof(TextEndStreamPart),
                nameof(DocumentSourceStreamPart),
                nameof(DocumentSourceStreamPart),
                nameof(FinishStreamPart),
            },
            parts.Select(part => part.GetType().Name).ToList()
        );
        var end = Assert.IsType<TextEndStreamPart>(parts[1]);
        Assert.Equal("msg_456", end.Id);
        JsonAssert.Equal(
            OpenAIResponsesSupport.CitationsJson(end.Citations),
            """
            [
              {
                "source": {
                  "type": "source", "sourceType": "document", "id": "file-YRcoCqn3Fo2K4JgraG",
                  "mediaType": "text/plain", "title": "resource1.json", "filename": "resource1.json",
                  "providerMetadata": { "openai": { "fileId": "file-YRcoCqn3Fo2K4JgraG", "index": 145, "type": "file_citation" } }
                }
              },
              {
                "source": {
                  "type": "source", "sourceType": "document", "id": "file-YRcoCqn3Fo2K4JgraG",
                  "mediaType": "text/plain", "title": "resource1.json", "filename": "resource1.json",
                  "providerMetadata": { "openai": { "fileId": "file-YRcoCqn3Fo2K4JgraG", "index": 192, "type": "file_citation" } }
                }
              }
            ]
            """
        );
        JsonAssert.Equal(
            end.ProviderMetadata!.Value,
            """
            {
              "openai": {
                "annotations": [
                  { "file_id": "file-YRcoCqn3Fo2K4JgraG", "filename": "resource1.json", "index": 145, "type": "file_citation" },
                  { "file_id": "file-YRcoCqn3Fo2K4JgraG", "filename": "resource1.json", "index": 192, "type": "file_citation" }
                ],
                "itemId": "msg_456"
              }
            }
            """
        );
        var indexes = new[] { 145, 192 };
        for (var i = 0; i < 2; i++)
        {
            var document = Assert.IsType<DocumentSourceStreamPart>(parts[2 + i]);
            Assert.False(string.IsNullOrEmpty(document.Id));
            Assert.Equal("resource1.json", document.Filename);
            Assert.Equal("text/plain", document.MediaType);
            Assert.Equal("resource1.json", document.Title);
            JsonAssert.Equal(
                document.ProviderMetadata!.Value,
                "{\"openai\":{\"fileId\":\"file-YRcoCqn3Fo2K4JgraG\",\"index\":"
                    + indexes[i]
                    + ",\"type\":\"file_citation\"}}"
            );
        }

        Assert.NotEqual(
            Assert.IsType<DocumentSourceStreamPart>(parts[2]).Id,
            Assert.IsType<DocumentSourceStreamPart>(parts[3]).Id
        );
        AssertFinish(parts[4], 50, 0, 50, 25, 0, 25);
        JsonAssert.Equal(
            ((FinishStreamPart)parts[4]).Usage.Raw!.Value,
            """{"input_tokens":50,"input_tokens_details":{"cached_tokens":0},"output_tokens":25,"output_tokens_details":{"reasoning_tokens":0},"total_tokens":75}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle container_file_citation annotations in streaming",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_container_file_citation_annotations_in_streaming()
    {
        var parts = await StreamFixture("mixed-citation-container-file-citation");

        Assert.Equal(
            new[]
            {
                nameof(StreamStartStreamPart),
                nameof(DocumentSourceStreamPart),
                nameof(TextEndStreamPart),
                nameof(FinishStreamPart),
            },
            parts.Select(part => part.GetType().Name).ToList()
        );
        const string Metadata =
            """{"openai":{"containerId":"cntr_68c2e6f380d881908a57a82d394434ff02f484f5344062e9","fileId":"cfile_68c2e7084ab48191a67824aa1f4c90f1","type":"container_file_citation"}}""";
        var document = Assert.IsType<DocumentSourceStreamPart>(parts[1]);
        Assert.False(string.IsNullOrEmpty(document.Id));
        Assert.Equal("roll2dice_sums_10000.csv", document.Filename);
        Assert.Equal("text/plain", document.MediaType);
        Assert.Equal("roll2dice_sums_10000.csv", document.Title);
        JsonAssert.Equal(document.ProviderMetadata!.Value, Metadata);

        var end = Assert.IsType<TextEndStreamPart>(parts[2]);
        Assert.Equal("msg_68c2e7054ae481938354ab3e4e77abad02d3a5742c7ddae9", end.Id);
        JsonAssert.Equal(
            OpenAIResponsesSupport.CitationsJson(end.Citations),
            $$"""
            [
              {
                "source": {
                  "type": "source", "sourceType": "document", "id": "cfile_68c2e7084ab48191a67824aa1f4c90f1",
                  "mediaType": "text/plain", "title": "roll2dice_sums_10000.csv", "filename": "roll2dice_sums_10000.csv",
                  "providerMetadata": {{Metadata}}
                },
                "startIndex": 423,
                "endIndex": 465
              }
            ]
            """
        );
        JsonAssert.Equal(
            end.ProviderMetadata!.Value,
            """
            {
              "openai": {
                "annotations": [
                  {
                    "container_id": "cntr_68c2e6f380d881908a57a82d394434ff02f484f5344062e9",
                    "end_index": 465,
                    "file_id": "cfile_68c2e7084ab48191a67824aa1f4c90f1",
                    "filename": "roll2dice_sums_10000.csv",
                    "start_index": 423,
                    "type": "container_file_citation"
                  }
                ],
                "itemId": "msg_68c2e7054ae481938354ab3e4e77abad02d3a5742c7ddae9"
              }
            }
            """
        );
        AssertFinish(parts[3], 6047, 2944, 3103, 1623, 1408, 215);
        JsonAssert.Equal(
            ((FinishStreamPart)parts[3]).Usage.Raw!.Value,
            """{"input_tokens":6047,"input_tokens_details":{"cached_tokens":2944},"output_tokens":1623,"output_tokens_details":{"reasoning_tokens":1408},"total_tokens":7670}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle file_path annotations in streaming",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_file_path_annotations_in_streaming()
    {
        var parts = await StreamFixture("mixed-citation-file-path", "gpt-4o");

        Assert.Equal(
            new[]
            {
                nameof(StreamStartStreamPart),
                nameof(DocumentSourceStreamPart),
                nameof(TextEndStreamPart),
                nameof(FinishStreamPart),
            },
            parts.Select(part => part.GetType().Name).ToList()
        );
        var document = Assert.IsType<DocumentSourceStreamPart>(parts[1]);
        Assert.False(string.IsNullOrEmpty(document.Id));
        Assert.Equal("cfile_68c2e7084ab48191a67824aa1f4c90f1", document.Filename);
        Assert.Equal("application/octet-stream", document.MediaType);
        Assert.Equal("cfile_68c2e7084ab48191a67824aa1f4c90f1", document.Title);
        JsonAssert.Equal(
            document.ProviderMetadata!.Value,
            """{"openai":{"fileId":"cfile_68c2e7084ab48191a67824aa1f4c90f1","index":123,"type":"file_path"}}"""
        );

        var end = Assert.IsType<TextEndStreamPart>(parts[2]);
        Assert.Equal("msg_68c2e7054ae481938354ab3e4e77abad02d3a5742c7ddae9", end.Id);
        Assert.True(end.Citations == null || end.Citations.Count == 0);
        JsonAssert.Equal(
            end.ProviderMetadata!.Value,
            """
            {
              "openai": {
                "annotations": [
                  { "file_id": "cfile_68c2e7084ab48191a67824aa1f4c90f1", "index": 123, "type": "file_path" }
                ],
                "itemId": "msg_68c2e7054ae481938354ab3e4e77abad02d3a5742c7ddae9"
              }
            }
            """
        );
        AssertFinish(parts[3], 6047, 2944, 3103, 1623, 1408, 215);
        JsonAssert.Equal(
            ((FinishStreamPart)parts[3]).Usage.Raw!.Value,
            """{"input_tokens":6047,"input_tokens_details":{"cached_tokens":2944},"output_tokens":1623,"output_tokens_details":{"reasoning_tokens":1408},"total_tokens":7670}"""
        );
    }
}
