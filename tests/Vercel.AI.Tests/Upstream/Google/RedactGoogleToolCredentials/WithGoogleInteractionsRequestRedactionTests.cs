// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Google;
using Vercel.AI.ProviderUtils;
using Redactor = Vercel.AI.Google.RedactGoogleToolCredentials;

namespace Vercel.AI.Tests.Upstream.Google.RedactGoogleToolCredentials;

/// <summary>Ports <c>describe('withGoogleInteractionsRequestRedaction')</c> of <c>redact-google-tool-credentials.test.ts</c>.</summary>
public sealed class WithGoogleInteractionsRequestRedactionTests
{
    private const string Prefix =
        "packages/google/src/redact-google-tool-credentials.test.ts::withGoogleInteractionsRequestRedaction::";

    private static JsonElement Parse(string json) => JsonDocument.Parse(json).RootElement;

    public static TheoryData<string> CredentialFreeBodies() =>
        new()
        {
            "{}",
            """{"input":[]}""",
            """{"tools":[{"type":"google_search"}]}""",
            """{"tools":[{"type":"mcp_server","url":"https://example.com/mcp"}]}""",
        };

    [Fact]
    [UpstreamTest(
        Prefix + "provides a redacted telemetry view of MCP server request headers",
        Coverage = UpstreamCoverage.Covered,
        Commit = "7b2769c71102ff7e7dccb0fd27d3d8eb3e6ea489"
    )]
    public void Provides_a_redacted_telemetry_view_of_MCP_server_request_headers()
    {
        var body = Parse(
            """{"model":"gemini-2.5-flash","input":[{"type":"user_input","content":[]}],"tools":[{"type":"mcp_server","name":"local-mcp","url":"https://example.com/mcp","headers":{"Authorization":"Bearer mcp-private-token","X-Custom-Key":"mcp-private-key"},"allowed_tools":["getWeather"]},{"type":"google_search"}]}"""
        );
        var original = body.GetRawText();

        var value = Redactor.WithGoogleInteractionsRequestRedaction(body);

        // The request keeps the credentials; only the telemetry view is redacted.
        Assert.Contains("mcp-private-token", value.Value.GetRawText());
        Assert.Equal(
            Parse(
                    """{"model":"gemini-2.5-flash","input":[{"type":"user_input","content":[]}],"tools":[{"type":"mcp_server","name":"local-mcp","url":"https://example.com/mcp","headers":{"Authorization":"[redacted]","X-Custom-Key":"[redacted]"},"allowed_tools":["getWeather"]},{"type":"google_search"}]}"""
                )
                .GetRawText(),
            TelemetryRedaction.RedactTelemetryValue(value)!.Value.GetRawText()
        );
        Assert.Equal(original, body.GetRawText());
    }

    [Theory]
    [MemberData(nameof(CredentialFreeBodies))]
    [UpstreamTest(
        Prefix + "preserves bodies without MCP server credentials: %j",
        Coverage = UpstreamCoverage.Covered,
        Commit = "7b2769c71102ff7e7dccb0fd27d3d8eb3e6ea489"
    )]
    public void Preserves_bodies_without_MCP_server_credentials(string json)
    {
        var body = Parse(json);

        var value = Redactor.WithGoogleInteractionsRequestRedaction(body);

        Assert.Null(value.Redact);
        Assert.Equal(body.GetRawText(), value.Value.GetRawText());
    }
}
