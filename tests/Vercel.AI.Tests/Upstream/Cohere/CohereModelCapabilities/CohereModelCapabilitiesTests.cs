// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Cohere;

namespace Vercel.AI.Tests.Upstream.Cohere.CohereModelCapabilities;

/// <summary>Port of <c>cohere-model-capabilities.test.ts</c> &gt; <c>cohereModelCapabilities</c>.</summary>
public sealed class CohereModelCapabilitiesTests
{
    private const string Suite =
        "packages/cohere/src/cohere-model-capabilities.test.ts::cohereModelCapabilities::";

    [Fact]
    [UpstreamTest(
        Suite + "should report the chat provider options that a model accepts",
        Coverage = UpstreamCoverage.Covered,
        Commit = "5c49190864c434db3220173a3d7139256de71e5e"
    )]
    public void Should_report_the_chat_provider_options_that_a_model_accepts()
    {
        var options = CohereModelCapabilitiesLookup
            .Get("command-a-03-2025")!
            .Endpoints["chat"]
            .ProviderOptions!;

        Assert.Equal(6, options.Count);

        Assert.Equal(
            "How citations are generated for documents.",
            options["citationOptions"].Description
        );
        Assert.True(options["citationOptions"].Support.IsSupported);

        Assert.Equal(
            "Return the log probabilities of the generated tokens.",
            options["logprobs"].Description
        );
        Assert.False(options["logprobs"].Support.IsSupported);
        Assert.False(options["logprobs"].Support.IsUnknown);

        Assert.Equal("Request processing priority.", options["priority"].Description);
        Assert.True(options["priority"].Support.IsSupported);

        Assert.Equal(
            "Safety instruction that is inserted into the prompt.",
            options["safetyMode"].Description
        );
        Assert.False(options["safetyMode"].Support.IsSupported);
        Assert.Equal("'OFF' is not supported.", options["safetyMode"].Support.Condition);

        Assert.Equal(
            "Force tool calls to follow the tool definitions strictly.",
            options["strictTools"].Description
        );
        Assert.True(options["strictTools"].Support.IsSupported);

        Assert.Equal(
            "Enable or disable reasoning and set its token budget.",
            options["thinking"].Description
        );
        Assert.False(options["thinking"].Support.IsSupported);
        Assert.False(options["thinking"].Support.IsUnknown);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should report log probabilities as a sampling capability",
        Coverage = UpstreamCoverage.Covered,
        Commit = "5c49190864c434db3220173a3d7139256de71e5e"
    )]
    public void Should_report_log_probabilities_as_a_sampling_capability()
    {
        Assert.True(
            CohereModelCapabilitiesLookup
                .Get("command-r-08-2024")!
                .Endpoints["chat"]
                .Capabilities.Language!.Sampling!.Logprobs.IsSupported
        );
        Assert.False(
            CohereModelCapabilitiesLookup
                .Get("command-a-03-2025")!
                .Endpoints["chat"]
                .Capabilities.Language!.Sampling!.Logprobs.IsSupported
        );
    }
}
