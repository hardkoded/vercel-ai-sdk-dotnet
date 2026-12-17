// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Anthropic;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using static Vercel.AI.Tests.Upstream.Anthropic.AnthropicBatch.AnthropicBatchTestSupport;

namespace Vercel.AI.Tests.Upstream.Anthropic.AnthropicMcpTelemetry;

/// <summary>Ports <c>describe('Anthropic MCP token telemetry redaction')</c> of <c>anthropic-mcp-telemetry.test.ts</c>.</summary>
public sealed class AnthropicMCPTokenTelemetryRedactionTests
{
    private const string Prefix =
        "packages/anthropic/src/anthropic-mcp-telemetry.test.ts::Anthropic MCP token telemetry redaction::";

    private const string Commit = "799c600fe9063a4c8afd6461c81724278eea41e9";

    private const string McpSecret = "mcp-telemetry-secret-token";

    private const string ErrorBody =
        """{"type":"error","error":{"type":"invalid_request_error","message":"bad request"}}""";

    private const string MessageBody =
        """{"id":"msg_123","type":"message","role":"assistant","model":"claude-sonnet-4-6","content":[{"type":"text","text":"hello"}],"stop_reason":"end_turn","stop_sequence":null,"usage":{"input_tokens":10,"output_tokens":5}}""";

    private static readonly string[] StreamChunks =
    [
        "event: message_start\ndata: {\"type\":\"message_start\",\"message\":{\"id\":\"msg_123\",\"type\":\"message\",\"role\":\"assistant\",\"model\":\"claude-sonnet-4-6\",\"content\":[],\"stop_reason\":null,\"stop_sequence\":null,\"usage\":{\"input_tokens\":10,\"output_tokens\":0}}}\n\n",
        "event: content_block_start\ndata: {\"type\":\"content_block_start\",\"index\":0,\"content_block\":{\"type\":\"text\",\"text\":\"\"}}\n\n",
        "event: content_block_delta\ndata: {\"type\":\"content_block_delta\",\"index\":0,\"delta\":{\"type\":\"text_delta\",\"text\":\"hi\"}}\n\n",
        "event: content_block_stop\ndata: {\"type\":\"content_block_stop\",\"index\":0}\n\n",
        "event: message_delta\ndata: {\"type\":\"message_delta\",\"delta\":{\"stop_reason\":\"end_turn\",\"stop_sequence\":null},\"usage\":{\"output_tokens\":2}}\n\n",
        "event: message_stop\ndata: {\"type\":\"message_stop\"}\n\n",
    ];

    private const string McpProviderOptions =
        """{"mcpServers":[{"type":"url","name":"my-mcp","url":"https://mcp.example.com/sse","authorizationToken":"mcp-telemetry-secret-token"}]}""";

    private static LanguageModelCallOptions CallOptions() =>
        AnthropicParity.WithProvider(McpProviderOptions);

    private static CaptureHandler ErrorHandler() =>
        new() { Status = HttpStatusCode.BadRequest, ResponseBody = ErrorBody };

    private static void ExpectRequestCarriesToken(CaptureHandler handler)
    {
        var sent = JsonNode.Parse(handler.Body)!;
        Assert.Equal(McpSecret, (string?)sent["mcp_servers"]![0]!["authorization_token"]);
    }

    /// <summary>The application-facing value keeps the token; only the telemetry view hides it.</summary>
    private static void ExpectTelemetryViewRedacted(
        JsonElement body,
        Func<JsonElement, JsonElement>? redact
    )
    {
        Assert.Contains(McpSecret, body.GetRawText());

        var telemetryView = TelemetryRedaction
            .RedactTelemetryValue(body, redact)!
            .Value.GetRawText();
        Assert.DoesNotContain(McpSecret, telemetryView);
        Assert.Contains("[redacted]", telemetryView);
    }

    private static void ExpectErrorBodyRedacted(Exception error)
    {
        var api = Assert.IsAssignableFrom<ApiException>(error);
        var annotated = Assert.IsType<TelemetryRedactedValue>(api.RequestBodyValues);
        ExpectTelemetryViewRedacted(annotated.Value, annotated.Redact);
    }

    private static async Task<Exception> CaptureApiCallError(Func<Task> call)
    {
        try
        {
            await call();
        }
        catch (ApiException error)
        {
            return error;
        }

        throw new InvalidOperationException("expected the call to throw");
    }

    [Fact]
    [UpstreamTest(
        Prefix + "redacts MCP authorization token in doGenerate request metadata",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Redacts_MCP_authorization_token_in_doGenerate_request_metadata()
    {
        var handler = AnthropicParity.Ok(MessageBody);

        var result = await AnthropicParity.Generate(
            AnthropicParity.Client(handler),
            "claude-sonnet-4-6",
            CallOptions()
        );

        ExpectRequestCarriesToken(handler);
        ExpectTelemetryViewRedacted(result.Request!.Body!.Value, result.Request.RedactBody);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "redacts MCP authorization token in failed doGenerate error body",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Redacts_MCP_authorization_token_in_failed_doGenerate_error_body()
    {
        var handler = ErrorHandler();

        var error = await CaptureApiCallError(() =>
            AnthropicParity.Generate(
                AnthropicParity.Client(handler),
                "claude-sonnet-4-6",
                CallOptions()
            )
        );

        ExpectRequestCarriesToken(handler);
        ExpectErrorBodyRedacted(error);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "preserves telemetry redaction after transformRequestBody clones args",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Preserves_telemetry_redaction_after_transformRequestBody_clones_args()
    {
        var handler = ErrorHandler();
        var provider = AnthropicParity.Client(
            handler,
            new AnthropicOptions
            {
                ApiKey = "test-api-key",
                TransformRequestBody = (args, _) =>
                {
                    var clone = (JsonObject)args.DeepClone();
                    clone["anthropic_version"] = "custom-2023-10-16";
                    return clone;
                },
            }
        );

        var error = await CaptureApiCallError(() =>
            AnthropicParity.Generate(provider, "claude-sonnet-4-6", CallOptions())
        );

        Assert.Equal(
            "custom-2023-10-16",
            (string?)JsonNode.Parse(handler.Body)!["anthropic_version"]
        );
        ExpectRequestCarriesToken(handler);
        ExpectErrorBodyRedacted(error);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "redacts MCP authorization token in doStream request metadata",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Redacts_MCP_authorization_token_in_doStream_request_metadata()
    {
        var handler = new CaptureHandler
        {
            ContentType = "text/event-stream",
            ResponseBody = string.Concat(StreamChunks),
        };

        var result = await AnthropicParity
            .Client(handler)
            .LanguageModel("claude-sonnet-4-6")
            .DoStreamAsync(CallOptions(), CancellationToken.None);
        await foreach (var _ in result.Stream) { }

        ExpectRequestCarriesToken(handler);
        ExpectTelemetryViewRedacted(result.Request!.Body!.Value, result.Request.RedactBody);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "redacts MCP authorization token in failed doStream HTTP error body",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Redacts_MCP_authorization_token_in_failed_doStream_HTTP_error_body()
    {
        var handler = ErrorHandler();

        var error = await CaptureApiCallError(() =>
            AnthropicParity
                .Client(handler)
                .LanguageModel("claude-sonnet-4-6")
                .DoStreamAsync(CallOptions(), CancellationToken.None)
        );

        ExpectRequestCarriesToken(handler);
        ExpectErrorBodyRedacted(error);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "redacts MCP authorization token in doStream first-chunk SSE error body",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Redacts_MCP_authorization_token_in_doStream_first_chunk_SSE_error_body()
    {
        var handler = new CaptureHandler
        {
            ContentType = "text/event-stream",
            ResponseBody =
                "event: error\ndata: {\"type\":\"error\",\"error\":{\"type\":\"overloaded_error\",\"message\":\"Overloaded\"}}\n\n",
        };

        var error = await CaptureApiCallError(() =>
            AnthropicParity
                .Client(handler)
                .LanguageModel("claude-sonnet-4-6")
                .DoStreamAsync(CallOptions(), CancellationToken.None)
        );

        ExpectErrorBodyRedacted(error);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "redacts MCP authorization token in failed batch start error body",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Redacts_MCP_authorization_token_in_failed_batch_start_error_body()
    {
        var handler = ErrorHandler();
        var batch = AnthropicParity.Client(handler).ExperimentalBatch()!;

        var error = await CaptureApiCallError(() =>
            batch.DoStartAsync(
                StartCall(
                    TextRequest(
                        "req-1",
                        "Hello",
                        new JsonObject
                        {
                            ["providerOptions"] = new JsonObject
                            {
                                ["anthropic"] = JsonNode.Parse(McpProviderOptions),
                            },
                        },
                        "claude-sonnet-4-6"
                    )
                ),
                CancellationToken.None
            )
        );

        var sent = JsonNode.Parse(handler.Body)!;
        Assert.Equal("req-1", (string?)sent["requests"]![0]!["custom_id"]);
        Assert.Equal(
            McpSecret,
            (string?)sent["requests"]![0]!["params"]!["mcp_servers"]![0]!["authorization_token"]
        );
        ExpectErrorBodyRedacted(error);
    }
}
