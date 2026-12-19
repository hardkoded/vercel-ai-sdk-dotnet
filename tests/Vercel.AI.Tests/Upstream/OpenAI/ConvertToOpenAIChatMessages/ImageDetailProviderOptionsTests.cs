// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.ConvertToOpenAIChatMessages;

/// <summary>Port of <c>convert-to-openai-chat-messages.test.ts</c> &gt; <c>imageDetail providerOptions</c>.</summary>
public sealed class ImageDetailProviderOptionsTests
{
    private const string Prefix =
        "packages/openai/src/chat/convert-to-openai-chat-messages.test.ts::imageDetail providerOptions::";

    private const string Commit = "293c9208ba0681fe017cd6cd22b2469b6dc8fa6a";

    private static ModelMessage[] Prompt(string optionsJson)
    {
        var options = new Dictionary<string, JsonElement>();
        using (var document = JsonDocument.Parse(optionsJson))
        {
            foreach (var property in document.RootElement.EnumerateObject())
            {
                options[property.Name] = property.Value.Clone();
            }
        }

        return new ModelMessage[]
        {
            new UserModelMessage(
                new UserContentPart[]
                {
                    new FileContentPart("image/png", "https://example.com/a.png", null, null)
                    {
                        ProviderOptions = options,
                    },
                }
            ),
        };
    }

    private static void AssertMessages(string expectedJson, OpenAIChatMessageResult result) =>
        Assert.True(
            JsonNode.DeepEquals(JsonNode.Parse(expectedJson), result.Messages),
            result.Messages.ToJsonString()
        );

    [Fact]
    [UpstreamTest(
        Prefix + "should read imageDetail from configured providerOptionsNames",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Should_read_imageDetail_from_configured_providerOptionsNames()
    {
        var result = OpenAIChatMessages.Convert(
            Prompt("""{"azure":{"imageDetail":"low"}}"""),
            "system",
            new[] { "openai", "azure" }
        );

        AssertMessages(
            """[{"role":"user","content":[{"type":"image_url","image_url":{"url":"https://example.com/a.png","detail":"low"}}]}]""",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should prefer the later key when several keys set imageDetail",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Should_prefer_the_later_key_when_several_keys_set_imageDetail()
    {
        var result = OpenAIChatMessages.Convert(
            Prompt("""{"openai":{"imageDetail":"high"},"azure":{"imageDetail":"low"}}"""),
            "system",
            new[] { "openai", "azure" }
        );

        AssertMessages(
            """[{"role":"user","content":[{"type":"image_url","image_url":{"url":"https://example.com/a.png","detail":"low"}}]}]""",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should read imageDetail under the openai key only by default",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit,
        Note = "The undefined detail is an absent property."
    )]
    public void Should_read_imageDetail_under_the_openai_key_only_by_default()
    {
        var result = OpenAIChatMessages.Convert(Prompt("""{"azure":{"imageDetail":"low"}}"""));

        AssertMessages(
            """[{"role":"user","content":[{"type":"image_url","image_url":{"url":"https://example.com/a.png"}}]}]""",
            result
        );
    }
}
