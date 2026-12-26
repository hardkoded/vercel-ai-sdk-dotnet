// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Meta;
using Vercel.AI.OpenAI;
using Vercel.AI.OpenResponses;

namespace Vercel.AI.Tests.MetaResponsesProviderMetadata;

/// <summary>Port of <c>meta-responses-provider-metadata.test-d.ts</c> &gt; <c>meta responses provider metadata types</c>.</summary>
public sealed class MetaResponsesProviderMetadataTypesTests
{
    private const string Id =
        "packages/meta/src/meta-responses-provider-metadata.test-d.ts::meta responses provider metadata types::";

    private const string Commit = "2d84511b9fd51c1f54b6041c8b120ad8419d7e3c";

    [Fact]
    [UpstreamTest(
        Id + "preserves optional reasoning fields and nullable encrypted content",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Preserves_optional_reasoning_fields_and_nullable_encrypted_content()
    {
        var encrypted = new MetaResponsesReasoningProviderMetadata
        {
            Meta = new OpenResponsesReasoningProviderMetadata
            {
                ItemId = "rs_1",
                ReasoningEncryptedContent = "Q-PaDgexample",
            },
        };
        var nullable = new MetaResponsesReasoningProviderMetadata
        {
            Meta = new OpenResponsesReasoningProviderMetadata
            {
                ItemId = "rs_2",
                ReasoningEncryptedContent = null,
            },
        };

        Assert.Equal("Q-PaDgexample", encrypted.Meta.ReasoningEncryptedContent);
        Assert.Null(nullable.Meta.ReasoningEncryptedContent);
    }

    [Fact]
    [UpstreamTest(
        Id + "preserves nullable phase and responseId fields",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Preserves_nullable_phase_and_responseId_fields()
    {
        var response = new Vercel.AI.Meta.MetaResponsesProviderMetadata
        {
            Meta = new OpenResponsesProviderMetadata { ResponseId = null },
        };
        var text = new MetaResponsesTextProviderMetadata
        {
            Meta = new OpenResponsesTextProviderMetadata { ItemId = "msg_1", Phase = null },
        };

        Assert.Null(response.Meta.ResponseId);
        Assert.Null(text.Meta.Phase);
    }

    [Fact]
    [UpstreamTest(
        Id + "preserves deprecated document source metadata union",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Preserves_deprecated_document_source_metadata_union()
    {
        var source = new MetaResponsesSourceDocumentProviderMetadata
        {
            Meta = new ResponsesSourceDocumentProviderMetadata
            {
                Type = "file_search",
                FileId = "file_1",
            },
        };

        Assert.Equal("file_search", source.Meta.Type);
        Assert.Equal("file_1", source.Meta.FileId);
    }
}
