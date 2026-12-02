// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json.Nodes;
using Vercel.AI.Fireworks;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.FireworksTestSupport;

namespace Vercel.AI.Tests.FireworksProviderTests;

/// <summary>Port of <c>fireworks-provider.test.ts</c> &gt; <c>FireworksProvider</c> &gt; <c>chatModel</c> &gt; <c>errorStructure</c>.</summary>
public sealed class ChatModelErrorStructureTests
{
    [Fact]
    [UpstreamTest(
        "packages/fireworks/src/fireworks-provider.test.ts::FireworksProvider > chatModel > errorStructure::should parse the object error envelope Fireworks returns",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task An_object_error_uses_its_message()
    {
        var capture = Error(
            "{\"error\":{\"message\":\"nope\",\"type\":\"invalid_request_error\",\"param\":null,\"code\":1}}"
        );
        var error = await Assert.ThrowsAsync<BadRequestException>(() =>
            Chat(capture).DoGenerateAsync(ChatTestSupport.Prompt(), CancellationToken.None)
        );
        Assert.Equal("nope", error.Message);
    }

    [Fact]
    [UpstreamTest(
        "packages/fireworks/src/fireworks-provider.test.ts::FireworksProvider > chatModel > errorStructure::should still accept a bare string error",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task A_string_error_is_the_message()
    {
        var capture = Error("{\"error\":\"nope\"}");
        var error = await Assert.ThrowsAsync<BadRequestException>(() =>
            Chat(capture).DoGenerateAsync(ChatTestSupport.Prompt(), CancellationToken.None)
        );
        Assert.Equal("nope", error.Message);
    }

    [Fact]
    [UpstreamTest(
        ProviderTests
            + "chatModel > errorStructure::should parse an error envelope with a null param and numeric code",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task An_error_with_null_param_and_numeric_code_uses_its_message()
    {
        var capture = Error(
            "{\"error\":{\"message\":\"The API key you provided is invalid.\",\"param\":null,\"code\":401,\"type\":\"error\"}}"
        );
        var error = await Assert.ThrowsAsync<BadRequestException>(() =>
            Chat(capture).DoGenerateAsync(ChatTestSupport.Prompt(), CancellationToken.None)
        );
        Assert.Equal("The API key you provided is invalid.", error.Message);
    }

    [Fact]
    [UpstreamTest(
        ProviderTests
            + "chatModel > errorStructure::should ignore unknown keys alongside the error object",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Unknown_keys_next_to_the_error_are_ignored()
    {
        var capture = Error(
            "{\"error\":{\"message\":\"Model not found\",\"code\":\"NOT_FOUND\"},\"request_id\":\"chatcmpl-abc123\"}"
        );
        var error = await Assert.ThrowsAsync<BadRequestException>(() =>
            Chat(capture).DoGenerateAsync(ChatTestSupport.Prompt(), CancellationToken.None)
        );
        Assert.Equal("Model not found", error.Message);
    }

    [Fact]
    [UpstreamTest(
        ProviderTests
            + "chatModel > errorStructure::should reject an error object without a message",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task An_error_object_without_a_message_is_not_used_as_the_message()
    {
        const string body = "{\"error\":{\"code\":\"NOT_FOUND\"}}";
        var error = await Assert.ThrowsAsync<BadRequestException>(() =>
            Chat(Error(body)).DoGenerateAsync(ChatTestSupport.Prompt(), CancellationToken.None)
        );
        Assert.Equal(body, error.Message);
    }
}
