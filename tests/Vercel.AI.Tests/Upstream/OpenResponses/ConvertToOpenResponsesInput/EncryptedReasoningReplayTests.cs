// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenResponses;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.OpenResponses.ConvertToOpenResponsesInput.ConvertToOpenResponsesInputSupport;

namespace Vercel.AI.Tests.Upstream.OpenResponses.ConvertToOpenResponsesInput;

/// <summary>Port of <c>convert-to-open-responses-input.test.ts</c> &gt; <c>custom tool results</c> &gt; <c>encrypted reasoning replay</c>.</summary>
public sealed class EncryptedReasoningReplayTests
{
    private const string Prefix =
        "packages/open-responses/src/responses/convert-to-open-responses-input.test.ts::custom tool results > encrypted reasoning replay::";

    private static AssistantReasoningPart Reasoning(string text, string providerData) =>
        new(text, ChatTestSupport.Bag("test-provider", providerData));

    [Fact]
    [UpstreamTest(
        Prefix
            + "should replay encrypted reasoning with text as summary_text without reasoning_text content",
        Coverage = UpstreamCoverage.Covered,
        Commit = "127c573e873093e768295ae93e3b59565d8e5e49"
    )]
    public void Should_replay_encrypted_reasoning_with_text_as_summary_text_without_reasoning_text_content()
    {
        var result = OpenResponsesInput.Convert(
            [
                Assistant(
                    Reasoning("Step 1.", """{"itemId":"rs_1"}"""),
                    Reasoning(
                        "Step 2.",
                        """{"itemId":"rs_1","reasoningEncryptedContent":"enc-payload"}"""
                    )
                ),
            ],
            "test-provider"
        );

        JsonAssert.Equal(
            result.Input,
            """[{"type":"reasoning","id":"rs_1","summary":[{"type":"summary_text","text":"Step 2."}],"content":[{"type":"reasoning_text","text":"Step 1."}],"encrypted_content":"enc-payload"}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should replay single encrypted reasoning item with summary text and no content",
        Coverage = UpstreamCoverage.Covered,
        Commit = "127c573e873093e768295ae93e3b59565d8e5e49"
    )]
    public void Should_replay_single_encrypted_reasoning_item_with_summary_text_and_no_content()
    {
        var result = OpenResponsesInput.Convert(
            [
                Assistant(
                    Reasoning(
                        "Summary text.",
                        """{"itemId":"rs_1","reasoningEncryptedContent":"enc-payload"}"""
                    )
                ),
            ],
            "test-provider"
        );

        JsonAssert.Equal(
            result.Input,
            """[{"type":"reasoning","id":"rs_1","summary":[{"type":"summary_text","text":"Summary text."}],"encrypted_content":"enc-payload"}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should skip summary-only reasoning items without encrypted_content when store is false",
        Coverage = UpstreamCoverage.Covered,
        Commit = "127c573e873093e768295ae93e3b59565d8e5e49"
    )]
    public void Should_skip_summary_only_reasoning_items_without_encrypted_content_when_store_is_false()
    {
        var result = OpenResponsesInput.Convert(
            [
                Assistant(
                    Reasoning(
                        "Unencrypted summary",
                        """{"itemId":"rs_unencrypted","reasoningSummary":[{"type":"summary_text","text":"Unencrypted summary"}],"reasoningContent":null}"""
                    ),
                    Reasoning(
                        "Empty content summary",
                        """{"itemId":"rs_empty_content","reasoningSummary":[{"type":"summary_text","text":"Empty content summary"}],"reasoningContent":[]}"""
                    ),
                    Reasoning(
                        "Encrypted summary",
                        """{"itemId":"rs_encrypted","reasoningSummary":[{"type":"summary_text","text":"Encrypted summary"}],"reasoningContent":null,"reasoningEncryptedContent":"enc-payload"}"""
                    ),
                    new AssistantReasoningPart("Plaintext reasoning"),
                    new AssistantTextPart("Answer.")
                ),
            ],
            "test-provider",
            store: false
        );

        JsonAssert.Equal(
            result.Input,
            """[{"type":"reasoning","id":"rs_encrypted","summary":[{"type":"summary_text","text":"Encrypted summary"}],"encrypted_content":"enc-payload"},{"type":"reasoning","summary":[],"content":[{"type":"reasoning_text","text":"Plaintext reasoning"}]},{"type":"message","role":"assistant","content":[{"type":"output_text","text":"Answer."}]}]"""
        );
        var warning = Assert.Single(result.Warnings);
        Assert.Equal("other", warning.Type);
        Assert.Equal(
            "Reasoning parts without encrypted content are not supported when store is false. Skipping reasoning parts.",
            warning.Message
        );
    }
}
