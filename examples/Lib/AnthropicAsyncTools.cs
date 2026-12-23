// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.Anthropic;

namespace Examples.Lib;

/// <summary>Tools of the Anthropic async tool examples. Port of <c>tools/anthropic-async-tools.ts</c>.</summary>
public static class AnthropicAsyncTools
{
    /// <summary>The prompt of the examples.</summary>
    public const string Prompt =
        "Run the tests of the api package and tell me what failed. While they run, list the packages.";

    /// <summary>A slow async tool, a fast tool, and the wait tool.</summary>
    public static IReadOnlyList<Tool> Create()
    {
        var runTests = Tool.Function(
            "run_tests",
            "Run a package test suite. A run takes minutes.",
            async (RunTestsInput input, CancellationToken cancellationToken) =>
            {
                // Simulate a slow, cancellable test run.
                await Task.Delay(TimeSpan.FromSeconds(10), cancellationToken);
                return $"{input.Package}: 227 passed, 1 failed (test_login)";
            }
        );
        runTests.ProviderOptions = new AnthropicToolOptions { Async = true };

        var listPackages = Tool.Function(
            "list_packages",
            "List the packages in the repository.",
            (NoInput _, CancellationToken _) => Task.FromResult(new[] { "api", "web" })
        );

        return [runTests, listPackages, AnthropicTools.Wait20261101(maxWaitSeconds: 600)];
    }

    private sealed record RunTestsInput(string Package);

    private sealed record NoInput;
}
