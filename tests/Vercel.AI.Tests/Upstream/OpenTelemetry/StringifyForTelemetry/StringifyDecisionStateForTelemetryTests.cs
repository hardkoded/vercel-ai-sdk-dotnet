// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Operations;
using Vercel.AI.Prompt;
using Stringify = Vercel.AI.OpenTelemetry.StringifyForTelemetry;

namespace Vercel.AI.Tests.Upstream.OpenTelemetry.StringifyForTelemetry;

/// <summary>Port of <c>stringify-for-telemetry.test.ts</c> &gt; <c>stringifyDecisionStateForTelemetry</c>.</summary>
public sealed class StringifyDecisionStateForTelemetryTests
{
    private static readonly byte[] Bytes = [0x89, 0x50, 0x4e, 0x47, 0xff, 0xff];

    public static TheoryData<FilePartInput> ImageInputs =>
        new()
        {
            FilePartInput.FromBytes(Bytes),
            FilePartInput.FromBytes([.. Bytes]),
            FilePartInput.FromArrayBuffer(Bytes),
            FilePartInput.FromString("iVBOR///"),
            FilePartInput.TaggedData(Bytes),
            FilePartInput.TaggedDataBuffer(Bytes),
            FilePartInput.TaggedData("iVBOR///"),
        };

    [Theory]
    [MemberData(nameof(ImageInputs))]
    [UpstreamTest(
        "packages/otel/src/stringify-for-telemetry.test.ts::stringifyDecisionStateForTelemetry::serializes public and normalized image data: %j",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Serializes_public_and_normalized_image_data(FilePartInput data)
    {
        var result = Stringify.StringifyDecisionStateForTelemetry(
            DecisionState.From([
                new DecisionTextPart("Inspect."),
                new DecisionFilePart("image/png", data) { FileName = "image.png" },
                new DecisionJsonPart(JsonDocument.Parse("[1,null]").RootElement.Clone()),
            ])
        );

        Assert.Equal(
            """[{"type":"text","text":"Inspect."},{"type":"file","mediaType":"image/png","filename":"image.png","data":"iVBOR///"},{"type":"json","value":[1,null]}]""",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/otel/src/stringify-for-telemetry.test.ts::stringifyDecisionStateForTelemetry::preserves shorthand state and empty parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Preserves_shorthand_state_and_empty_parts()
    {
        Assert.Equal(
            "\"Inspect.\"",
            Stringify.StringifyDecisionStateForTelemetry(DecisionState.From("Inspect."))
        );
        Assert.Equal(
            """{"message":"Inspect."}""",
            Stringify.StringifyDecisionStateForTelemetry(
                DecisionState.FromJson(
                    JsonDocument.Parse("""{"message":"Inspect."}""").RootElement.Clone()
                )
            )
        );
        Assert.Equal("[]", Stringify.StringifyDecisionStateForTelemetry(DecisionState.From([])));
    }

    [Fact]
    [UpstreamTest(
        "packages/otel/src/stringify-for-telemetry.test.ts::stringifyDecisionStateForTelemetry::serializes file URLs, references, and inline text",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Serializes_file_URLs_references_and_inline_text()
    {
        var reference = new Dictionary<string, string> { ["test"] = "file-1" };
        var url = new Uri("https://example.com/image.png");
        (FilePartInput Data, string Expected)[] cases =
        [
            (FilePartInput.FromUrl(url), "\"https://example.com/image.png\""),
            (FilePartInput.TaggedUrl(url), "\"https://example.com/image.png\""),
            (FilePartInput.TaggedReference(reference), """{"test":"file-1"}"""),
            (FilePartInput.FromReference(reference), """{"test":"file-1"}"""),
            (FilePartInput.TaggedText("Inline text"), "\"Inline text\""),
        ];

        foreach (var (data, expected) in cases)
        {
            Assert.Equal(
                $$"""[{"type":"file","mediaType":"image/png","data":{{expected}}}]""",
                Stringify.StringifyDecisionStateForTelemetry(
                    DecisionState.From([new DecisionFilePart("image/png", data)])
                )
            );
        }
    }
}
