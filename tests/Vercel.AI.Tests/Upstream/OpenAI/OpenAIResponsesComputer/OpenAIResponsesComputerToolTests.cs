// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.OpenAIResponsesComputer;

/// <summary>Port of <c>openai-responses-computer.test.ts</c> &gt; <c>OpenAI Responses computer tool</c>.</summary>
public sealed class OpenAIResponsesComputerToolTests
{
    private const string Prefix =
        "packages/openai/src/responses/openai-responses-computer.test.ts::OpenAI Responses computer tool::";

    private const string ComputerCall = """
        {
          "type": "computer_call",
          "id": "computer_item_123",
          "call_id": "computer_call_123",
          "status": "completed",
          "pending_safety_checks": [
            { "id": "safety_123", "code": "confirm_action", "message": "Confirm this action." }
          ],
          "actions": [
            { "type": "click", "button": "left", "x": 100, "y": 200, "keys": ["CTRL"] },
            { "type": "double_click", "x": 110, "y": 210, "keys": null },
            { "type": "drag", "path": [{ "x": 10, "y": 20 }, { "x": 30, "y": 40 }] },
            { "type": "keypress", "keys": ["CTRL", "L"] },
            { "type": "move", "x": 120, "y": 220 },
            { "type": "screenshot" },
            { "type": "scroll", "x": 130, "y": 230, "scroll_x": 0, "scroll_y": 500 },
            { "type": "type", "text": "hello" },
            { "type": "wait" }
          ]
        }
        """;

    private const string ExpectedInput =
        """{"actions":[{"type":"click","button":"left","x":100,"y":200,"keys":["CTRL"]},{"type":"double_click","x":110,"y":210},{"type":"drag","path":[{"x":10,"y":20},{"x":30,"y":40}]},{"type":"keypress","keys":["CTRL","L"]},{"type":"move","x":120,"y":220},{"type":"screenshot"},{"type":"scroll","x":130,"y":230,"scrollX":0,"scrollY":500},{"type":"type","text":"hello"},{"type":"wait"}],"pendingSafetyChecks":[{"id":"safety_123","code":"confirm_action","message":"Confirm this action."}],"status":"completed"}""";

    private static readonly ToolNameMapping Mapping = ToolNames.CreateToolNameMapping(
        new[] { new MappedTool("provider", "computer", "openai.computer") },
        new Dictionary<string, string> { ["openai.computer"] = "computer" }
    );

    private static LanguageModelCallOptions Options()
    {
        var options = OpenAITestSupport.Hello();
        options.Tools = new[]
        {
            LanguageModelTool.ProviderDefined(
                "openai.computer",
                "computer",
                OpenAITestSupport.Json("{}")
            ),
        };
        return options;
    }

    [Fact]
    [UpstreamTest(
        Prefix + "decodes batched actions in non-streaming responses",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Decodes_batched_actions_in_non_streaming_responses()
    {
        var capture = new OpenAICapture
        {
            ResponseJson =
                """{"id":"resp_computer_test","object":"response","created_at":1741630255,"status":"completed","error":null,"incomplete_details":null,"instructions":null,"max_output_tokens":null,"model":"gpt-5.4","output":["""
                + ComputerCall
                + """],"usage":{"input_tokens":100,"output_tokens":50}}""",
        };

        var result = await OpenAITestSupport
            .Provider(capture)
            .ResponsesModel("gpt-5.4")
            .DoGenerateAsync(Options(), CancellationToken.None);

        var body = JsonNode.Parse(capture.Body)!;
        JsonAssert.Equal(body["tools"], """[{"type":"computer"}]""");
        var call = Assert.IsType<GeneratedToolCall>(Assert.Single(result.Content));
        Assert.Equal("computer_call_123", call.ToolCallId);
        Assert.Equal("computer", call.ToolName);
        Assert.Equal(ExpectedInput, call.ArgumentsJson);
        JsonAssert.Equal(
            call.ProviderMetadata!.Value,
            """{"openai":{"itemId":"computer_item_123"}}"""
        );
        Assert.False(call.ProviderExecuted);
        Assert.Equal(FinishReason.ToolCalls, result.FinishReason);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "decodes batched actions in streaming responses",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Decodes_batched_actions_in_streaming_responses()
    {
        var events = new List<JsonNode>
        {
            JsonNode.Parse(
                """{"type":"response.created","response":{"id":"resp_computer_test","created_at":1741630255,"model":"gpt-5.4","service_tier":null}}"""
            )!,
            JsonNode.Parse(
                """{"type":"response.output_item.added","output_index":0,"item":{"type":"computer_call","id":"computer_item_123","call_id":"computer_call_123","status":"in_progress"}}"""
            )!,
            JsonNode.Parse(
                """{"type":"response.output_item.done","output_index":0,"item":"""
                    + ComputerCall
                    + "}"
            )!,
            JsonNode.Parse(
                """{"type":"response.completed","response":{"incomplete_details":null,"reasoning":null,"service_tier":null,"usage":{"input_tokens":100,"input_tokens_details":{"cached_tokens":0},"output_tokens":50,"output_tokens_details":{"reasoning_tokens":0}}}}"""
            )!,
        };
        var capture = new OpenAICapture { ServerSentEvents = OpenAIResponsesSupport.Sse(events) };

        var parts = await OpenAITestSupport.Read(
            await OpenAITestSupport
                .Provider(capture)
                .ResponsesModel("gpt-5.4")
                .DoStreamAsync(Options(), CancellationToken.None)
        );

        Assert.Contains(parts, part =>
            part is ToolInputStartStreamPart start
            && start.Id == "computer_call_123"
            && start.ToolName == "computer"
        );
        Assert.Contains(parts, part =>
            part is ToolInputDeltaStreamPart delta
            && delta.Id == "computer_call_123"
            && delta.Delta == ExpectedInput
        );
        var call = Assert.Single(parts.OfType<ToolCallStreamPart>());
        Assert.Equal("computer_call_123", call.ToolCallId);
        Assert.Equal("computer", call.ToolName);
        Assert.Equal(ExpectedInput, call.ArgumentsJson);
        JsonAssert.Equal(
            call.ProviderMetadata!.Value,
            """{"openai":{"itemId":"computer_item_123"}}"""
        );
        var finish = Assert.IsType<FinishStreamPart>(parts[^1]);
        Assert.Equal(FinishReason.ToolCalls, finish.FinishReason);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [UpstreamTest(
        Prefix
            + "serializes screenshot output (store: $store, previous response: $hasPreviousResponseId)",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Serializes_screenshot_output(bool store, bool hasPreviousResponseId)
    {
        var messages = new List<ModelMessage>
        {
            new AssistantModelMessage(
                new AssistantContentPart[]
                {
                    new AssistantToolCallPart(
                        new GeneratedToolCall(
                            "computer_call_123",
                            "computer",
                            """{"actions":[{"type":"scroll","x":10,"y":20,"scrollX":0,"scrollY":100}],"pendingSafetyChecks":[{"id":"safety_123","code":"confirm_action"}],"status":"completed"}""",
                            OpenAITestSupport.Json("""{"openai":{"itemId":"computer_item_123"}}""")
                        )
                    ),
                }
            ),
            new ToolModelMessage(
                "computer_call_123",
                "computer",
                """{"output":{"type":"computer_screenshot","imageUrl":"data:image/png;base64,c2NyZWVuc2hvdA==","detail":"original"},"acknowledgedSafetyChecks":[{"id":"safety_123","code":"confirm_action"}]}""",
                false,
                "json"
            ),
        };

        var result = OpenAIResponsesLanguageModel.ConvertInput(
            messages,
            "system",
            false,
            null,
            "openai",
            hasPreviousResponseId,
            store,
            toolNameMapping: Mapping,
            hasPreviousResponseId: hasPreviousResponseId,
            hasComputerTool: true
        );

        var expectedCall = (store, hasPreviousResponseId) switch
        {
            (true, false) => """{"type":"item_reference","id":"computer_item_123"},""",
            (false, _) =>
                """{"type":"computer_call","id":"computer_item_123","call_id":"computer_call_123","status":"completed","actions":[{"type":"scroll","x":10,"y":20,"scroll_x":0,"scroll_y":100}],"pending_safety_checks":[{"id":"safety_123","code":"confirm_action"}]},""",
            _ => "",
        };
        JsonAssert.Equal(
            result.Input,
            "["
                + expectedCall
                + """{"type":"computer_call_output","call_id":"computer_call_123","output":{"type":"computer_screenshot","image_url":"data:image/png;base64,c2NyZWVuc2hvdA==","detail":"original"},"acknowledged_safety_checks":[{"id":"safety_123","code":"confirm_action"}]}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "serializes file ID screenshot output",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Serializes_file_ID_screenshot_output()
    {
        var messages = new List<ModelMessage>
        {
            new ToolModelMessage(
                "computer_call_123",
                "computer",
                """{"output":{"type":"computer_screenshot","fileId":"file_screenshot_123"}}""",
                false,
                "json"
            ),
        };

        var result = OpenAIResponsesLanguageModel.ConvertInput(
            messages,
            "system",
            false,
            null,
            "openai",
            false,
            true,
            toolNameMapping: Mapping,
            hasComputerTool: true
        );

        JsonAssert.Equal(
            result.Input,
            """[{"type":"computer_call_output","call_id":"computer_call_123","output":{"type":"computer_screenshot","file_id":"file_screenshot_123"}}]"""
        );
    }
}
