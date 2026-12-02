// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Vercel.AI.DeepInfra;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.DeepInfraTestSupport;
using ImageModelFile = Vercel.AI.Operations.ImageModelFile;

namespace Vercel.AI.Tests.DeepInfraProviderTests;

/// <summary>Port of <c>deepinfra-provider.test.ts</c> &gt; <c>DeepInfraProvider</c> &gt; <c>chatModel</c>.</summary>
public sealed class ChatModelTests
{
    [Fact]
    [UpstreamTest(
        "packages/deepinfra/src/deepinfra-provider.test.ts::DeepInfraProvider > chatModel::should set supportsStructuredOutputs so response_format json_schema is forwarded",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Chat_structured_outputs_send_json_schema()
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.JsonSchema = ChatTestSupport.Json("{\"type\":\"object\"}");
        var providerOptions = ChatTestSupport.Bag("deepinfra", "{\"responseFormat\":\"json\"}");
        var model = (OpenAICompatibleLanguageModel)
            DeepInfraProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" }, capture)
                .LanguageModel("m");
        await model.DoGenerateAsync(options, CancellationToken.None);
        Assert.Equal(
            "json_schema",
            ChatTestSupport.Body(capture)["response_format"]!["type"]!.GetValue<string>()
        );
        Assert.Equal("api.deepinfra.com", capture.Requests[0].Uri!.Host);
    }

    [Fact]
    [UpstreamTest(
        "packages/deepinfra/src/deepinfra-provider.test.ts::DeepInfraProvider > chatModel::should construct a chat model with correct configuration",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Chat_models_use_the_deepinfra_chat_provider_id()
    {
        var model = DeepInfraProvider
            .Create(new OpenAICompatibleOptions { ApiKey = "secret" })
            .CreateChatModel("deepinfra-chat-model");
        Assert.Equal("deepinfra.chat", model.Provider);
        Assert.Equal("deepinfra-chat-model", model.ModelId);
    }
}
