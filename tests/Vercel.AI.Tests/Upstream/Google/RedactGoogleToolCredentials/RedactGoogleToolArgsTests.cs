// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Google;
using Redactor = Vercel.AI.Google.RedactGoogleToolCredentials;

namespace Vercel.AI.Tests.Upstream.Google.RedactGoogleToolCredentials;

/// <summary>Ports <c>describe('redactGoogleToolArgs')</c> of <c>redact-google-tool-credentials.test.ts</c>.</summary>
public sealed class RedactGoogleToolArgsTests
{
    private const string Prefix =
        "packages/google/src/redact-google-tool-credentials.test.ts::redactGoogleToolArgs::";

    private static JsonElement Parse(string json) => JsonDocument.Parse(json).RootElement;

    public static TheoryData<string, string> NoHeaderCases() =>
        new()
        {
            { "google.mcp_server", """{"url":"https://example.com/mcp"}""" },
            { "google.mcp_server", """{"headers":null}""" },
            { "google.google_search", """{"headers":{"Authorization":"Bearer token"}}""" },
            { "other.tool", """{"headers":{"Authorization":"Bearer token"}}""" },
        };

    [Fact]
    [UpstreamTest(
        Prefix + "redacts every header value without mutating provider arguments",
        Coverage = UpstreamCoverage.Covered,
        Commit = "7b2769c71102ff7e7dccb0fd27d3d8eb3e6ea489"
    )]
    public void Redacts_every_header_value_without_mutating_provider_arguments()
    {
        var args = Parse(
            """{"name":"local-mcp","url":"https://example.com/mcp","headers":{"Authorization":"Bearer mcp-private-token","X-Custom-Key":"mcp-private-key"},"allowedTools":["getWeather"]}"""
        );
        var original = args.GetRawText();

        var redacted = Redactor.RedactGoogleToolArgs("google.mcp_server", args);

        Assert.Equal(
            Parse(
                    """{"name":"local-mcp","url":"https://example.com/mcp","headers":{"Authorization":"[redacted]","X-Custom-Key":"[redacted]"},"allowedTools":["getWeather"]}"""
                )
                .GetRawText(),
            redacted.GetRawText()
        );
        Assert.Equal(original, args.GetRawText());
    }

    [Theory]
    [MemberData(nameof(NoHeaderCases))]
    [UpstreamTest(
        Prefix + "preserves %s definitions without MCP server headers",
        Coverage = UpstreamCoverage.Covered,
        Commit = "7b2769c71102ff7e7dccb0fd27d3d8eb3e6ea489"
    )]
    public void Preserves_definitions_without_MCP_server_headers(string id, string json)
    {
        var args = Parse(json);

        Assert.Equal(args.GetRawText(), Redactor.RedactGoogleToolArgs(id, args).GetRawText());
    }
}
