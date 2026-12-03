// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.Google.GoogleFileInspection.GoogleFileInspectionSupport;

namespace Vercel.AI.Tests.Upstream.Google.GoogleFileInspection;

/// <summary>Port of the tests outside any <c>describe</c> of <c>google-file-inspection.test.ts</c>.</summary>
public sealed class GoogleFileInspectionTests
{
    public static TheoryData<string> MalformedOptions =>
        new()
        {
            """{"resolution":"ultra_high"}""",
            """{"resolution":5}""",
            """{"processing":{"type":"static","pageOptions":null}}""",
            """{"processing":{"type":"static","pageOptions":{"startPage":null}}}""",
            """{"processing":{"pageOptions":{"startPage":3}}}""",
            """{"processing":{"type":"static","spreadsheetOptions":[{"sheetIndex":1}]}}""",
            """{"processing":{"type":"static","pageOptions":{"startPage":0}}}""",
        };

    [Fact]
    [UpstreamTest(
        Id + "keeps multiple selections of the same workbook separate",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Keeps_multiple_selections_of_the_same_workbook_separate()
    {
        var sheetIndexes = new[] { 1, 3 };
        var content = sheetIndexes
            .Select(sheetIndex =>
            {
                return (UserContentPart)
                    FileContentPart.FromProviderReference(
                        Xlsx,
                        new Dictionary<string, string> { ["google"] = FileUri },
                        null,
                        GoogleTestSupport.ProviderOptions(
                            """{"google":{"processing":{"type":"static","spreadsheetOptions":{"sheetIndex":"""
                                + sheetIndex
                                + "}}}}"
                        )
                    );
            })
            .ToArray();

        var result = GoogleInteractionsInput.Convert([new UserModelMessage(content)]);

        var blocks = string.Join(
            ",",
            sheetIndexes.Select(sheetIndex =>
                $$"""{"type":"document","uri":"{{FileUri}}","mime_type":"{{Xlsx}}","processing":{"type":"static","spreadsheet_options":{"sheet_index":"""
                + sheetIndex
                + "}}}"
            )
        );
        GoogleTestSupport.JsonEqual(
            result.Input,
            "[{\"type\":\"user_input\",\"content\":[" + blocks + "]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "uses per-file resolution before the call-level default",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Uses_per_file_resolution_before_the_call_level_default()
    {
        var part = FileContentPart.FromBase64(
            "application/pdf",
            "AQID",
            null,
            GoogleTestSupport.ProviderOptions("""{"google":{"resolution":"high"}}""")
        );

        var result = GoogleInteractionsInput.Convert(ToPrompt(part, false), mediaResolution: "low");

        GoogleTestSupport.JsonEqual(
            result.Input,
            """[{"type":"user_input","content":[{"type":"document","data":"AQID","mime_type":"application/pdf","resolution":"high"}]}]"""
        );
    }

    [Theory]
    [MemberData(nameof(MalformedOptions))]
    [UpstreamTest(
        Id + "rejects malformed inspection options before sending the whole file: %j",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Rejects_malformed_inspection_options_before_sending_the_whole_file(string google)
    {
        var part = FileContentPart.FromBase64(
            "application/pdf",
            "AQID",
            null,
            GoogleTestSupport.ProviderOptions("{\"google\":" + google + "}")
        );

        Assert.Throws<InvalidArgumentException>(() =>
            GoogleInteractionsInput.Convert(ToPrompt(part, false))
        );
    }
}
