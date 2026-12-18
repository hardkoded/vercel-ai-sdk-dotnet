// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.RemoveUnsupportedPromptCacheBreakpoints;

/// <summary>Port of <c>remove-unsupported-prompt-cache-breakpoints.test.ts</c> &gt; <c>removeUnsupportedPromptCacheBreakpoints</c>.</summary>
public sealed class RemoveUnsupportedPromptCacheBreakpointsTests
{
    private const string P =
        "packages/openai/src/remove-unsupported-prompt-cache-breakpoints.test.ts::removeUnsupportedPromptCacheBreakpoints > ";

    private const string Commit = "8f41a5189c83a5eda00f3a7795dc5fce1c356513";

    private const string Breakpoint = """{"mode":"explicit"}""";

    private static readonly OpenAICallWarning UnsupportedWarning = new(
        "unsupported",
        "promptCacheBreakpoint",
        "This model does not support prompt cache breakpoints, so they were not sent."
    );

    private static IReadOnlyDictionary<string, JsonElement> Options(string json) =>
        JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json)!;

    private static IReadOnlyDictionary<string, JsonElement> BreakpointOptions(string name) =>
        Options($$$"""{"{{{name}}}":{"promptCacheBreakpoint":{{{Breakpoint}}}}}""");

    private static IReadOnlyList<ModelMessage> CreatePrompt(string providerOptionsName = "openai")
    {
        var providerOptions = BreakpointOptions(providerOptionsName);

        return
        [
            new SystemModelMessage("Instructions", providerOptions),
            new UserModelMessage(
                [
                    new TextContentPart("Hello") { ProviderOptions = providerOptions },
                    FileContentPart.FromBase64(
                        "image/png",
                        "AAECAw==",
                        providerOptions: Options(
                            $$$"""{"{{{providerOptionsName}}}":{"imageDetail":"low","promptCacheBreakpoint":{{{Breakpoint}}}}}"""
                        )
                    ),
                ]
            ),
            new AssistantModelMessage(
                [
                    new AssistantTextPart("Hi", providerOptions),
                    new AssistantToolCallPart(new GeneratedToolCall("call_1", "lookup", "{}")),
                ]
            ),
            new ToolModelMessage(
                [
                    new ToolModelMessage(
                        "call_1",
                        "lookup",
                        "result",
                        isError: false,
                        outputType: "text"
                    )
                    {
                        ProviderOptions = providerOptions,
                        OutputProviderOptions = JsonSerializer.SerializeToElement(providerOptions),
                    },
                    new ToolModelMessage(
                        "call_2",
                        "lookup",
                        [new TextContentPart("result") { ProviderOptions = providerOptions }]
                    ),
                ]
            ),
        ];
    }

    // Everything the function may change, as text. Two prompts that read the same are equal, like toStrictEqual.
    private static string Dump(IReadOnlyList<ModelMessage> prompt)
    {
        var lines = new List<string>();
        foreach (var message in prompt)
        {
            switch (message)
            {
                case SystemModelMessage system:
                    lines.Add($"system {system.Content} {Json(system.ProviderOptions)}");
                    break;
                case UserModelMessage user:
                    lines.Add($"user {Json(user.ProviderOptions)}");
                    lines.AddRange(user.Content.Select(DumpPart));
                    break;
                case AssistantModelMessage assistant:
                    lines.Add($"assistant {Json(assistant.ProviderOptions)}");
                    foreach (var part in assistant.Parts)
                    {
                        lines.Add($"{part.Type} {Json(part.ProviderOptions)}");
                    }

                    break;
                case ToolModelMessage tool:
                    lines.Add($"tool {Json(tool.MessageProviderOptions)}");
                    foreach (var result in tool.Results)
                    {
                        lines.Add(
                            $"tool-result {result.ToolCallId} {result.OutputType} {result.OutputJson} {Json(result.ProviderOptions)} {result.OutputProviderOptions} {result.ProviderMetadata}"
                        );
                        lines.AddRange(
                            (result.OutputContent ?? []).Select(part => "  " + DumpPart(part))
                        );
                    }

                    break;
            }
        }

        return string.Join("\n", lines);
    }

    private static string DumpPart(UserContentPart part) =>
        part switch
        {
            TextContentPart text => $"text {text.Text} {Json(text.ProviderOptions)}",
            FileContentPart file =>
                $"file {file.MediaType} {file.Base64} {Json(file.ProviderOptions)}",
            _ => part.Type,
        };

    private static string Json(IReadOnlyDictionary<string, JsonElement>? options) =>
        options is null ? "undefined" : JsonSerializer.Serialize(options);

    private static ModelCapability Support(string name) =>
        name switch
        {
            "true" => ModelCapability.Supported,
            "unknown" => ModelCapability.Unknown,
            _ => ModelCapability.When("Only in explicit mode."),
        };

    [Theory]
    [InlineData("true")]
    [InlineData("unknown")]
    [InlineData("conditional")]
    [UpstreamTest(
        P + "should return the prompt as is when support is %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Should_return_the_prompt_as_is_when_support_is(string support)
    {
        var prompt = CreatePrompt();
        var warnings = new List<OpenAICallWarning>();

        var result = OpenAIPromptCacheBreakpoints.RemoveUnsupportedPromptCacheBreakpoints(
            prompt,
            ["openai"],
            Support(support),
            warnings
        );

        Assert.Same(prompt, result);
        Assert.Empty(warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should remove every breakpoint and warn once when unsupported",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Should_remove_every_breakpoint_and_warn_once_when_unsupported()
    {
        var prompt = CreatePrompt();
        var warnings = new List<OpenAICallWarning>();

        var result = OpenAIPromptCacheBreakpoints.RemoveUnsupportedPromptCacheBreakpoints(
            prompt,
            ["openai"],
            ModelCapability.Unsupported,
            warnings
        );

        var providerOptions = Options("""{"openai":{}}""");
        var expected = new ModelMessage[]
        {
            new SystemModelMessage("Instructions", providerOptions),
            new UserModelMessage(
                [
                    new TextContentPart("Hello") { ProviderOptions = providerOptions },
                    FileContentPart.FromBase64(
                        "image/png",
                        "AAECAw==",
                        providerOptions: Options("""{"openai":{"imageDetail":"low"}}""")
                    ),
                ]
            ),
            new AssistantModelMessage(
                [
                    new AssistantTextPart("Hi", providerOptions),
                    new AssistantToolCallPart(new GeneratedToolCall("call_1", "lookup", "{}")),
                ]
            ),
            new ToolModelMessage(
                [
                    new ToolModelMessage(
                        "call_1",
                        "lookup",
                        "result",
                        isError: false,
                        outputType: "text"
                    )
                    {
                        ProviderOptions = providerOptions,
                        OutputProviderOptions = JsonSerializer.SerializeToElement(providerOptions),
                    },
                    new ToolModelMessage(
                        "call_2",
                        "lookup",
                        [new TextContentPart("result") { ProviderOptions = providerOptions }]
                    ),
                ]
            ),
        };
        Assert.Equal(Dump(expected), Dump(result));
        var warning = Assert.Single(warnings);
        Assert.Equal(
            (UnsupportedWarning.Type, UnsupportedWarning.Feature, UnsupportedWarning.Details),
            (warning.Type, warning.Feature, warning.Details)
        );
        // the original prompt is left untouched
        Assert.Equal(Dump(CreatePrompt()), Dump(prompt));
    }

    [Fact]
    [UpstreamTest(
        P + "should remove breakpoints under every given key",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Should_remove_breakpoints_under_every_given_key()
    {
        var warnings = new List<OpenAICallWarning>();

        var result = OpenAIPromptCacheBreakpoints.RemoveUnsupportedPromptCacheBreakpoints(
            [
                new SystemModelMessage(
                    "Instructions",
                    Options(
                        $$$"""{"azure":{"promptCacheBreakpoint":{{{Breakpoint}}}},"openai":{"promptCacheBreakpoint":{{{Breakpoint}}}}}"""
                    )
                ),
            ],
            ["azure", "openai"],
            ModelCapability.Unsupported,
            warnings
        );

        Assert.Equal(
            Dump([new SystemModelMessage("Instructions", Options("""{"azure":{},"openai":{}}"""))]),
            Dump(result)
        );
        Assert.Single(warnings);
        Assert.Equal("promptCacheBreakpoint", warnings[0].Feature);
    }

    [Fact]
    [UpstreamTest(
        P + "should keep breakpoints under other keys",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Should_keep_breakpoints_under_other_keys()
    {
        var prompt = CreatePrompt("other");
        var warnings = new List<OpenAICallWarning>();

        var result = OpenAIPromptCacheBreakpoints.RemoveUnsupportedPromptCacheBreakpoints(
            prompt,
            ["openai"],
            ModelCapability.Unsupported,
            warnings
        );

        Assert.Same(prompt, result);
        Assert.Empty(warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should not warn when the prompt has no breakpoint",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Should_not_warn_when_the_prompt_has_no_breakpoint()
    {
        IReadOnlyList<ModelMessage> prompt =
        [
            new UserModelMessage(
                [
                    new TextContentPart("Hello")
                    {
                        ProviderOptions = Options("""{"openai":{"imageDetail":"low"}}"""),
                    },
                ]
            ),
        ];
        var warnings = new List<OpenAICallWarning>();

        var result = OpenAIPromptCacheBreakpoints.RemoveUnsupportedPromptCacheBreakpoints(
            prompt,
            ["openai"],
            ModelCapability.Unsupported,
            warnings
        );

        Assert.Same(prompt, result);
        Assert.Empty(warnings);
    }
}
