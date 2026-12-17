// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.ProviderUtils;
using Redactor = Vercel.AI.Anthropic.RedactAnthropicRequestCredentials;

namespace Vercel.AI.Tests.Upstream.Anthropic.RedactAnthropicRequestCredentials;

/// <summary>Ports <c>describe('withAnthropicRequestTelemetryRedaction')</c> of <c>redact-anthropic-request-credentials.test.ts</c>.</summary>
public sealed class WithAnthropicRequestTelemetryRedactionTests
{
    private const string Prefix =
        "packages/anthropic/src/redact-anthropic-request-credentials.test.ts::withAnthropicRequestTelemetryRedaction::";

    private const string Commit = "799c600fe9063a4c8afd6461c81724278eea41e9";

    private static JsonElement Parse(string json) => JsonDocument.Parse(json).RootElement;

    private static string Telemetry(TelemetryRedactedValue value) =>
        TelemetryRedaction.RedactTelemetryValue(value)!.Value.GetRawText();

    private static string Canonical(string json) => Parse(json).GetRawText();

    [Fact]
    [UpstreamTest(
        Prefix + "redacts mcp_servers authorization tokens in the telemetry view",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Redacts_mcp_servers_authorization_tokens_in_the_telemetry_view()
    {
        var body = Parse(
            """
            {"model":"claude-sonnet-4-6","messages":[{"role":"user","content":[{"type":"text","text":"hello"}]}],"mcp_servers":[{"type":"url","name":"authed-mcp","url":"https://mcp.example.com/sse","authorization_token":"mcp-secret-token-1","tool_configuration":{"enabled":true}},{"type":"url","name":"public-mcp","url":"https://public.example.com/sse"},{"type":"url","name":"null-token-mcp","url":"https://null.example.com/sse","authorization_token":null}]}
            """
        );

        var telemetryView = Telemetry(Redactor.WithAnthropicRequestTelemetryRedaction(body));

        Assert.Equal(
            Canonical(
                """
                {"model":"claude-sonnet-4-6","messages":[{"role":"user","content":[{"type":"text","text":"hello"}]}],"mcp_servers":[{"type":"url","name":"authed-mcp","url":"https://mcp.example.com/sse","authorization_token":"[redacted]","tool_configuration":{"enabled":true}},{"type":"url","name":"public-mcp","url":"https://public.example.com/sse"},{"type":"url","name":"null-token-mcp","url":"https://null.example.com/sse","authorization_token":null}]}
                """
            ),
            telemetryView
        );

        // The request sent to Anthropic keeps the real token unchanged.
        Assert.Contains("mcp-secret-token-1", body.GetRawText());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "keeps the serialized request body unchanged",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Keeps_the_serialized_request_body_unchanged()
    {
        var body = Parse(
            """{"model":"claude-sonnet-4-6","mcp_servers":[{"type":"url","name":"authed-mcp","url":"https://mcp.example.com/sse","authorization_token":"mcp-secret-token"}]}"""
        );

        var annotated = Redactor.WithAnthropicRequestTelemetryRedaction(body);

        Assert.Equal(body.GetRawText(), annotated.Value.GetRawText());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "redacts mcp_servers authorization tokens nested in batch requests",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Redacts_mcp_servers_authorization_tokens_nested_in_batch_requests()
    {
        var body = Parse(
            """
            {"requests":[{"custom_id":"req-1","params":{"model":"claude-sonnet-4-6","messages":[{"role":"user","content":[{"type":"text","text":"hi"}]}],"mcp_servers":[{"type":"url","name":"batch-mcp","url":"https://mcp.example.com/sse","authorization_token":"mcp-batch-secret"}]}},{"custom_id":"req-2","params":{"model":"claude-sonnet-4-6","messages":[{"role":"user","content":[{"type":"text","text":"plain"}]}]}}]}
            """
        );

        var telemetryView = Telemetry(Redactor.WithAnthropicRequestTelemetryRedaction(body));

        Assert.Equal(
            Canonical(
                """
                {"requests":[{"custom_id":"req-1","params":{"model":"claude-sonnet-4-6","messages":[{"role":"user","content":[{"type":"text","text":"hi"}]}],"mcp_servers":[{"type":"url","name":"batch-mcp","url":"https://mcp.example.com/sse","authorization_token":"[redacted]"}]}},{"custom_id":"req-2","params":{"model":"claude-sonnet-4-6","messages":[{"role":"user","content":[{"type":"text","text":"plain"}]}]}}]}
                """
            ),
            telemetryView
        );
        Assert.Contains("mcp-batch-secret", body.GetRawText());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "returns bodies without MCP authorization tokens unchanged",
        Coverage = UpstreamCoverage.Partial,
        Commit = Commit,
        Note = "The port returns an annotation with a null redactor instead of the same object, and has no undefined value."
    )]
    public void Returns_bodies_without_MCP_authorization_tokens_unchanged()
    {
        var withoutMcp = Parse("""{"model":"claude-sonnet-4-6","messages":[]}""");
        Assert.Null(Redactor.WithAnthropicRequestTelemetryRedaction(withoutMcp).Redact);

        var withoutToken = Parse(
            """{"model":"claude-sonnet-4-6","mcp_servers":[{"type":"url","name":"public-mcp","url":"https://public.example.com/sse"}]}"""
        );
        Assert.Null(Redactor.WithAnthropicRequestTelemetryRedaction(withoutToken).Redact);

        var batchWithoutToken = Parse(
            """{"requests":[{"custom_id":"req-1","params":{"model":"claude-sonnet-4-6","messages":[]}}]}"""
        );
        Assert.Null(Redactor.WithAnthropicRequestTelemetryRedaction(batchWithoutToken).Redact);
    }
}
