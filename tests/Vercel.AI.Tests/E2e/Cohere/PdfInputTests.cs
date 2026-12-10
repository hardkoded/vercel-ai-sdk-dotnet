// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Tests.E2e.Cohere;

[Trait("Category", CohereFeatureSuite.Category)]
public sealed class PdfInputTests
{
    [SkippableTheory]
    [MemberData(
        nameof(CohereFeatureSuite.LanguageModels),
        MemberType = typeof(CohereFeatureSuite)
    )]
    public async Task Should_generate_text_with_PDF_input(string modelId)
    {
        CohereFeatureSuite.SkipWithoutApiKey();
        var result = await CohereFeatureSuite
            .Client()
            .GenerateTextAsync(
                new GenerateTextOptions
                {
                    Model = CohereFeatureSuite.Chat(modelId),
                    Messages = new ModelMessage[]
                    {
                        new UserModelMessage(
                            new UserContentPart[]
                            {
                                new TextContentPart("Summarize the contents of this PDF."),
                                new FileContentPart(
                                    "application/pdf",
                                    null,
                                    CohereFeatureSuite.Fixture("ai.pdf"),
                                    "ai.pdf"
                                ),
                            }
                        ),
                    },
                }
            );

        Assert.False(string.IsNullOrEmpty(result.Text));
        Assert.Contains("embedding", result.Text.ToLowerInvariant());
        Assert.True(result.Usage.TotalTokens > 0);
    }
}
