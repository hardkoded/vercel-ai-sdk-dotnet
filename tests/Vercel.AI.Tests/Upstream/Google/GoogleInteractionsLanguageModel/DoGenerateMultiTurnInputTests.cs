// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Google;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.Google.GoogleInteractionsLanguageModel;

/// <summary>
/// Port of <c>google-interactions-language-model.test.ts</c> &gt; <c>GoogleInteractionsLanguageModel.doGenerate</c> &gt; <c>multi-turn input</c>.
/// </summary>
public sealed class DoGenerateMultiTurnInputTests
{
    private const string Prefix = DoGenerateSupport.Id + "multi-turn input::";

    [Fact]
    [UpstreamTest(
        Prefix + "emits Array<Turn> when there is more than one turn",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Emits_Array_Turn_when_there_is_more_than_one_turn()
    {
        var handler = new SequencedHandler().Json(
            GoogleInteractionsStreamSupport.JsonFixture("basic")
        );

        await GoogleInteractionsStreamSupport
            .Model(handler)
            .DoGenerateAsync(
                GoogleTestSupport.Prompt(
                    new SystemModelMessage("You are a helpful assistant."),
                    new UserModelMessage("Hi"),
                    new AssistantModelMessage("Hello!", null, null),
                    new UserModelMessage("How are you?")
                ),
                CancellationToken.None
            );

        GoogleTestSupport.JsonEqual(
            DoGenerateSupport.Body(handler),
            "{\"input\":[{\"content\":[{\"text\":\"Hi\",\"type\":\"text\"}],\"type\":\"user_input\"},{\"content\":[{\"text\":\"Hello!\",\"type\":\"text\"}],\"type\":\"model_output\"},{\"content\":[{\"text\":\"How are you?\",\"type\":\"text\"}],\"type\":\"user_input\"}],\"model\":\"gemini-2.5-flash\",\"system_instruction\":\"You are a helpful assistant.\"}"
        );
    }

    private const string Commit = "d48a06cd03767f8c7dbd45526a2530245700d385";

    private static SystemModelMessage SystemInput(string content, string googleOptionsJson)
    {
        return new SystemModelMessage(
            content,
            GoogleTestSupport.ProviderOptions("{\"google\":" + googleOptionsJson + "}")
        );
    }

    [Theory]
    [InlineData("gemini-4-carbon")]
    [InlineData("gemini-4-neon")]
    [InlineData("gemini-4-hydrogen")]
    [UpstreamTest(
        Prefix
            + "serializes a stateful system update for %s without changing the baseline instructions",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Serializes_a_stateful_system_update_without_changing_the_baseline_instructions(
        string modelId
    )
    {
        var handler = new SequencedHandler().Json(
            GoogleInteractionsStreamSupport.JsonFixture("basic")
        );
        var options = GoogleTestSupport.Prompt(
            new SystemModelMessage("Baseline"),
            SystemInput("Use Spanish", "{\"systemInput\":true}"),
            new UserModelMessage("Hello, how are you?")
        );
        options.ProviderOptions = GoogleTestSupport.ProviderOptions(
            "{\"google\":{\"previousInteractionId\":\"prior\"}}"
        );

        await GoogleInteractionsStreamSupport
            .Model(handler, modelId)
            .DoGenerateAsync(options, CancellationToken.None);

        var body = DoGenerateSupport.Body(handler);
        Assert.Equal("Baseline", (string?)body["system_instruction"]);
        Assert.Equal("prior", (string?)body["previous_interaction_id"]);
        GoogleTestSupport.JsonEqual(
            body["input"],
            "[{\"type\":\"system_input\",\"content\":[{\"type\":\"text\",\"text\":\"Use Spanish\"}]},{\"type\":\"user_input\",\"content\":[{\"type\":\"text\",\"text\":\"Hello, how are you?\"}]}]"
        );
    }

    [Theory]
    [InlineData("gemini-2.5-flash")]
    [InlineData("gemini-4-argon")]
    [InlineData("gemini-99-pro-preview")]
    [InlineData("gemini-4-hydrogen-preview")]
    [UpstreamTest(
        Prefix + "rejects system_input for %s before generating or streaming a request",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_system_input_before_generating_or_streaming_a_request(string modelId)
    {
        var handler = new SequencedHandler().Json(
            GoogleInteractionsStreamSupport.JsonFixture("basic")
        );
        var unsupportedModel = GoogleInteractionsStreamSupport.Model(handler, modelId);
        var options = GoogleTestSupport.Prompt(
            SystemInput("Use Spanish", "{\"systemInput\":true}"),
            new UserModelMessage("Hello, how are you?")
        );

        var generate = await Assert.ThrowsAsync<UnsupportedFunctionalityException>(() =>
            unsupportedModel.DoGenerateAsync(options, CancellationToken.None)
        );
        Assert.Contains("system_input for model \"" + modelId + "\"", generate.Functionality);
        var stream = await Assert.ThrowsAsync<UnsupportedFunctionalityException>(() =>
            unsupportedModel.DoStreamAsync(options, CancellationToken.None)
        );
        Assert.Contains("system_input for model \"" + modelId + "\"", stream.Functionality);
        Assert.Empty(handler.Bodies);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects system_input for agents before sending a request",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_system_input_for_agents_before_sending_a_request()
    {
        var handler = new SequencedHandler().Json(
            GoogleInteractionsStreamSupport.JsonFixture("basic")
        );
        var agent = GoogleProvider
            .Create(
                new GoogleOptions { ApiKey = "test-api-key", GenerateId = () => "test-id" },
                handler
            )
            .Interactions(new GoogleInteractionsAgent("deep-research-max-preview-04-2026"));

        var exception = await Assert.ThrowsAsync<UnsupportedFunctionalityException>(() =>
            agent.DoGenerateAsync(
                GoogleTestSupport.Prompt(
                    SystemInput("Use Spanish", "{\"systemInput\":true}"),
                    new UserModelMessage("Hello, how are you?")
                ),
                CancellationToken.None
            )
        );

        Assert.Contains("system_input for agent interactions", exception.Functionality);
        Assert.Empty(handler.Bodies);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects tool updates when toolChoice is none before sending a request",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_tool_updates_when_toolChoice_is_none_before_sending_a_request()
    {
        var handler = new SequencedHandler().Json(
            GoogleInteractionsStreamSupport.JsonFixture("basic")
        );
        var options = GoogleTestSupport.Prompt(
            SystemInput("Use the escalation tool", "{\"addedTools\":[\"escalate\"]}"),
            new UserModelMessage("Hello, how are you?")
        );
        var schema = GoogleTestSupport.Function(
            "escalate",
            "{\"type\":\"object\",\"properties\":{}}",
            null
        );
        options.Tools =
        [
            new LanguageModelTool("escalate", null, schema.InputSchema)
            {
                ProviderOptions = new GoogleInteractionsToolOptions
                {
                    OmitFromRequestTools = true,
                }.ToProviderOptions(),
            },
        ];
        options.ToolChoice = ToolChoice.None;

        var exception = await Assert.ThrowsAsync<UnsupportedFunctionalityException>(() =>
            GoogleInteractionsStreamSupport
                .Model(handler)
                .DoGenerateAsync(options, CancellationToken.None)
        );

        Assert.Contains("only registered, active function tools", exception.Functionality);
        Assert.Empty(handler.Bodies);
    }
}
