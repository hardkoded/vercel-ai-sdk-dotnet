// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Serialization;
using Vercel.AI;
using Vercel.AI.Anthropic;

namespace UIMessageStreamAnthropicAsyncToolCalling;

/// <summary>The agent of the chat. Port of <c>agent/anthropic/async-tool-calling-agent.ts</c>.</summary>
internal static class AnthropicAsyncToolCallingAgent
{
    public static Agent Create()
    {
        var runTests = Tool.Function(
            "run_tests",
            "Run the test suite for a package. This may take a while.",
            async (RunTestsInput input, CancellationToken cancellationToken) =>
            {
                // Simulate a slow test suite while Claude continues working.
                await Task.Delay(TimeSpan.FromSeconds(10), cancellationToken);
                return input.Package == Package.Api
                    ? "api: 227 passed, 1 failed (test_login)"
                    : "web: 142 passed, 0 failed";
            }
        );
        runTests.ProviderOptions = new AnthropicToolOptions { Async = true };

        var listPackages = Tool.Function(
            "list_packages",
            "List the packages in the repository.",
            (NoInput _, CancellationToken _) => Task.FromResult(new[] { "api", "web" })
        );

        return new Agent(
            new AgentOptions
            {
                Model = AnthropicProvider.Create().LanguageModel("claude-opus-5-5"),
                Tools = [runTests, listPackages, AnthropicTools.Wait20261101(maxWaitSeconds: 600)],
            }
        );
    }

    private sealed record RunTestsInput(Package Package);

    private sealed record NoInput;

    private enum Package
    {
        [JsonStringEnumMemberName("api")]
        Api,

        [JsonStringEnumMemberName("web")]
        Web,
    }
}
