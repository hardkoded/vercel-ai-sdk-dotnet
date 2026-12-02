// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;

namespace Vercel.AI.Tests.Upstream.Anthropic.AnthropicPrepareTools;

/// <summary>Port of <c>anthropic-prepare-tools.test.ts</c> &gt; <c>prepareTools</c> &gt; <c>strict mode for function tools</c>.</summary>
[Collection("AnthropicParity")]
public sealed class PrepareToolsStrictModeForFunctionToolsTests
{
    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-prepare-tools.test.ts::prepareTools > strict mode for function tools::should include strict and structured-outputs beta when supportsStructuredOutput is true and strict is true",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldIncludeStrictAndStructuredOutputsBetaWhenSupportsStructuredOutputIsTrueAndStrictIsTrue()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-prepare-tools.test.ts::prepareTools > strict mode for function tools::should include strict and structured-outputs beta when supportsStructuredOutput is true and strict is true"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-prepare-tools.test.ts::prepareTools > strict mode for function tools::should omit strict without warning when strict is false and strict tools are unsupported",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Omits_strict_without_warning_when_strict_is_false_and_strict_tools_are_unsupported()
    {
        var schema = AnthropicParity.Json("{\"type\":\"object\",\"properties\":{}}");
        var prepared = AnthropicToolPreparer.Prepare(
            new[]
            {
                new AnthropicToolDefinition
                {
                    Name = "testFunction",
                    Description = "A test function",
                    InputSchema = schema,
                    Strict = false,
                },
            },
            null,
            null,
            null,
            null,
            false,
            false
        );
        Assert.Null(prepared.Tools![0]!["strict"]);
        Assert.Empty(prepared.Warnings);
    }
}
