// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenResponses;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.OpenResponses.ConvertToOpenResponsesInput.ConvertToOpenResponsesInputSupport;

namespace Vercel.AI.Tests.Upstream.OpenResponses.ConvertToOpenResponsesInput;

/// <summary>Port of <c>convert-to-open-responses-input.test.ts</c> &gt; <c>custom tool results</c> &gt; <c>systemMessageMode</c>.</summary>
public sealed class SystemMessageModeTests
{
    private const string Prefix =
        "packages/open-responses/src/responses/convert-to-open-responses-input.test.ts::custom tool results > systemMessageMode::";

    [Fact]
    [UpstreamTest(
        Prefix
            + "should send system messages as developer items when systemMessageMode is developer",
        Coverage = UpstreamCoverage.Covered,
        Commit = "127c573e873093e768295ae93e3b59565d8e5e49"
    )]
    public void Should_send_system_messages_as_developer_items_when_systemMessageMode_is_developer()
    {
        var result = OpenResponsesInput.Convert(
            [new SystemModelMessage("Be concise."), User(new TextContentPart("Hi"))],
            systemMessageMode: OpenResponsesSystemMessageMode.Developer
        );

        Assert.Null(result.Instructions);
        JsonAssert.Equal(
            result.Input,
            """[{"type":"message","role":"developer","content":"Be concise."},{"type":"message","role":"user","content":[{"type":"input_text","text":"Hi"}]}]"""
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send system messages as system items when systemMessageMode is system",
        Coverage = UpstreamCoverage.Covered,
        Commit = "127c573e873093e768295ae93e3b59565d8e5e49"
    )]
    public void Should_send_system_messages_as_system_items_when_systemMessageMode_is_system()
    {
        var result = OpenResponsesInput.Convert(
            [new SystemModelMessage("Be concise."), User(new TextContentPart("Hi"))],
            systemMessageMode: OpenResponsesSystemMessageMode.System
        );

        Assert.Null(result.Instructions);
        JsonAssert.Equal(
            result.Input,
            """[{"type":"message","role":"system","content":"Be concise."},{"type":"message","role":"user","content":[{"type":"input_text","text":"Hi"}]}]"""
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should remove system messages with a warning when systemMessageMode is remove",
        Coverage = UpstreamCoverage.Covered,
        Commit = "127c573e873093e768295ae93e3b59565d8e5e49"
    )]
    public void Should_remove_system_messages_with_a_warning_when_systemMessageMode_is_remove()
    {
        var result = OpenResponsesInput.Convert(
            [new SystemModelMessage("Be concise."), User(new TextContentPart("Hi"))],
            systemMessageMode: OpenResponsesSystemMessageMode.Remove
        );

        Assert.Null(result.Instructions);
        JsonAssert.Equal(
            result.Input,
            """[{"type":"message","role":"user","content":[{"type":"input_text","text":"Hi"}]}]"""
        );
        var warning = Assert.Single(result.Warnings);
        Assert.Equal("other", warning.Type);
        Assert.Equal("system messages are removed for this model", warning.Message);
    }
}
