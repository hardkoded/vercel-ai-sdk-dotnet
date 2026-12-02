// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Cerebras;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.CerebrasProviderTests;

/// <summary>Port of <c>cerebras-provider.test.ts</c> &gt; <c>CerebrasProvider</c> &gt; <c>chat</c>.</summary>
public sealed class ChatTests
{
    [Fact]
    [UpstreamTest(
        "packages/cerebras/src/cerebras-provider.test.ts::CerebrasProvider > chat::should construct a chat model with correct configuration",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Chat_model_uses_the_chat_provider_id()
    {
        var model = CerebrasProvider
            .Create(new OpenAICompatibleOptions { ApiKey = "secret" })
            .CreateChatModel("gpt-oss-120b");
        Assert.Equal("cerebras.chat", model.Provider);
        Assert.Equal("gpt-oss-120b", model.ModelId);
    }
}
