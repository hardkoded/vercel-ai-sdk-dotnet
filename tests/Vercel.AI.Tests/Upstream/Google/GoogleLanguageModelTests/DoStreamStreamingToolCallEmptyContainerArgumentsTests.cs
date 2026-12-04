// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Google;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.GoogleLanguageModelTests;

/// <summary>Port of <c>google-language-model.test.ts</c> &gt; <c>doStream</c> &gt; <c>streaming-tool-call-empty-container-arguments</c>.</summary>
public sealed class DoStreamStreamingToolCallEmptyContainerArgumentsTests
{
    [Fact]
    [UpstreamTest(
        "packages/google/src/google-language-model.test.ts::doStream > streaming-tool-call-empty-container-arguments::should keep empty arrays and objects in streamed function call arguments",
        Coverage = UpstreamCoverage.Covered,
        Commit = "bbe2bd1163bd251ced45a72610af71a597eca4bf"
    )]
    public async Task Should_keep_empty_arrays_and_objects_in_streamed_function_call_arguments()
    {
        var chunks = new[]
        {
            FunctionCallChunk("{\"name\":\"t\",\"willContinue\":true}"),
            PartialArgsChunk("{\"jsonPath\":\"$.id\",\"stringValue\":\"x\"}", true),
            PartialArgsChunk("{\"jsonPath\":\"$.emptyArr[]\"}", true),
            PartialArgsChunk("{\"jsonPath\":\"$.emptyObj\"}", true),
            PartialArgsChunk("{\"jsonPath\":\"$.nested.tags[]\"}", true),
            PartialArgsChunk("{\"jsonPath\":\"$.zero\",\"numberValue\":0}", false),
            "{\"candidates\":[{\"content\":{\"role\":\"model\",\"parts\":[{\"text\":\"\"}]},\"finishReason\":\"STOP\"}]}",
        };
        var handler = new RecordingHandler
        {
            ResponseText = string.Concat(chunks.Select(chunk => "data: " + chunk + "\n\n")),
            MediaType = "text/event-stream",
        };
        var provider = GoogleVertexProvider.Create(
            new VertexOptions
            {
                Project = "test-project",
                Region = "us-central1",
                ApiKey = "test-api-key",
                GenerateId = () => "test-id",
            },
            handler
        );

        var options = GoogleTestSupport.Hello();
        options.Tools = new[]
        {
            GoogleTestSupport.Function("t", "{\"type\":\"object\",\"properties\":{}}", null),
        };
        options.ProviderOptions = GoogleTestSupport.ProviderOptions(
            "{\"vertex\":{\"streamFunctionCallArguments\":true}}"
        );
        var events = await GoogleTestSupport.Collect(
            await provider
                .LanguageModel("gemini-pro")
                .DoStreamAsync(options, CancellationToken.None)
        );

        var input = string.Concat(
            events.OfType<ToolInputDeltaStreamPart>().Select(part => part.Delta)
        );
        var toolCalls = events.OfType<ToolCallStreamPart>().ToList();

        var expectedInput =
            "{\"id\":\"x\",\"emptyArr\":[],\"emptyObj\":{},\"nested\":{\"tags\":[]},\"zero\":0}";
        Assert.Equal(
            new[] { expectedInput.Length },
            toolCalls.Select(call => call.ArgumentsJson.Length)
        );
        Assert.Equal(new[] { expectedInput }, toolCalls.Select(call => call.ArgumentsJson));
        Assert.Equal(expectedInput, input);
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-language-model.test.ts::doStream > streaming-tool-call-empty-container-arguments::should treat trailing {} object terminators in streamed function call arguments as end of object",
        Coverage = UpstreamCoverage.Covered,
        Commit = "57416636f64a5c255137fbb309f76760061f12a8"
    )]
    public async Task Should_treat_trailing_object_terminators_in_streamed_function_call_arguments_as_end_of_object()
    {
        var chunks = new[]
        {
            FunctionCallChunk("{\"name\":\"t\",\"willContinue\":true}"),
            PartialArgsChunk(
                "{\"jsonPath\":\"$.destination.to\",\"stringValue\":\"board\",\"willContinue\":true}",
                true
            ),
            PartialArgsChunk("{\"jsonPath\":\"$.destination.to\",\"stringValue\":\"\"}", true),
            PartialArgsChunk("{\"jsonPath\":\"$.destination{}\"}", true),
            PartialArgsChunk(
                "{\"jsonPath\":\"$.items[0].name\",\"stringValue\":\"a\",\"willContinue\":true}",
                true
            ),
            PartialArgsChunk("{\"jsonPath\":\"$.items[0].name\",\"stringValue\":\"\"}", true),
            PartialArgsChunk("{\"jsonPath\":\"$.items[0]{}\"}", true),
            PartialArgsChunk("{\"jsonPath\":\"$.options{}\"}", true),
            PartialArgsChunk(
                "{\"jsonPath\":\"$.prompt\",\"stringValue\":\"a fox\",\"willContinue\":true}",
                true
            ),
            PartialArgsChunk("{\"jsonPath\":\"$.prompt\",\"stringValue\":\"\"}", false),
            "{\"candidates\":[{\"content\":{\"role\":\"model\",\"parts\":[{\"text\":\"\"}]},\"finishReason\":\"STOP\"}]}",
        };
        var handler = new RecordingHandler
        {
            ResponseText = string.Concat(chunks.Select(chunk => "data: " + chunk + "\n\n")),
            MediaType = "text/event-stream",
        };
        var provider = GoogleVertexProvider.Create(
            new VertexOptions
            {
                Project = "test-project",
                Region = "us-central1",
                ApiKey = "test-api-key",
                GenerateId = () => "test-id",
            },
            handler
        );

        var options = GoogleTestSupport.Hello();
        options.Tools = new[]
        {
            GoogleTestSupport.Function("t", "{\"type\":\"object\",\"properties\":{}}", null),
        };
        options.ProviderOptions = GoogleTestSupport.ProviderOptions(
            "{\"vertex\":{\"streamFunctionCallArguments\":true}}"
        );
        var events = await GoogleTestSupport.Collect(
            await provider
                .LanguageModel("gemini-pro")
                .DoStreamAsync(options, CancellationToken.None)
        );

        var input = string.Concat(
            events.OfType<ToolInputDeltaStreamPart>().Select(part => part.Delta)
        );
        var toolCalls = events.OfType<ToolCallStreamPart>().ToList();

        var expectedInput =
            "{\"destination\":{\"to\":\"board\"},\"items\":[{\"name\":\"a\"}],\"options\":{},\"prompt\":\"a fox\"}";
        Assert.Equal(
            new[] { expectedInput.Length },
            toolCalls.Select(call => call.ArgumentsJson.Length)
        );
        Assert.Equal(new[] { expectedInput }, toolCalls.Select(call => call.ArgumentsJson));
        Assert.Equal(expectedInput, input);
    }

    private static string PartialArgsChunk(string arg, bool willContinue)
    {
        return FunctionCallChunk(
            "{\"partialArgs\":["
                + arg
                + "]"
                + (willContinue ? ",\"willContinue\":true" : string.Empty)
                + "}"
        );
    }

    private static string FunctionCallChunk(string functionCall)
    {
        return "{\"candidates\":[{\"content\":{\"role\":\"model\",\"parts\":[{\"functionCall\":"
            + functionCall
            + "}]}}]}";
    }
}
