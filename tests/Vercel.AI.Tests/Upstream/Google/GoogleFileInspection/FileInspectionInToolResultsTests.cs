// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Google;
using static Vercel.AI.Tests.Upstream.Google.GoogleFileInspection.GoogleFileInspectionSupport;

namespace Vercel.AI.Tests.Upstream.Google.GoogleFileInspection;

/// <summary>
/// Port of <c>google-file-inspection.test.ts</c> &gt; <c>file inspection in tool results: %s</c> &gt; <c>$name</c>.
/// </summary>
public sealed class FileInspectionInToolResultsTests
{
    private const string Prefix = Id + "file inspection in tool results: %s > $name::";

    public static TheoryData<bool, string, string> Matrix
    {
        get
        {
            var data = new TheoryData<bool, string, string>();
            foreach (var toolResult in new[] { false, true })
            {
                foreach (var (name, _) in DataCases)
                {
                    foreach (var inspectionCase in Cases)
                    {
                        data.Add(toolResult, name, inspectionCase.Name);
                    }
                }
            }

            return data;
        }
    }

    [Theory]
    [MemberData(nameof(Matrix))]
    [UpstreamTest(Prefix + "serializes GenerateContent $name", Coverage = UpstreamCoverage.Covered)]
    public void Serializes_GenerateContent_name(bool toolResult, string dataCase, string caseName)
    {
        var inspectionCase = Cases.Single(c => c.Name == caseName);
        var inline = DataCases.Single(c => c.Name == dataCase).Inline;
        var prompt = ToPrompt(
            File(dataCase, inspectionCase.MediaType, inspectionCase.Metadata),
            toolResult
        );

        var result = GoogleMessages.Convert(prompt);

        var expected = new JsonObject
        {
            [inline ? "inlineData" : "fileData"] = inline
                ? Json($$"""{"mimeType":"{{inspectionCase.MediaType}}","data":"AQID"}""")
                : Json($$"""{"mimeType":"{{inspectionCase.MediaType}}","fileUri":"{{FileUri}}"}"""),
        };
        Merge(expected, inspectionCase.Metadata);
        var part = result.Contents[0]!["parts"]![0];
        if (toolResult)
        {
            var functionResponse = new JsonObject
            {
                ["id"] = "call-1",
                ["name"] = "view_file",
                ["response"] = Json(
                    """{"name":"view_file","content":"Tool executed successfully."}"""
                ),
                ["parts"] = new JsonArray(expected),
            };
            GoogleTestSupport.JsonEqual(
                part,
                new JsonObject { ["functionResponse"] = functionResponse }.ToJsonString()
            );
        }
        else
        {
            GoogleTestSupport.JsonEqual(part, expected.ToJsonString());
        }
    }

    [Theory]
    [MemberData(nameof(Matrix))]
    [UpstreamTest(Prefix + "serializes Interactions $name", Coverage = UpstreamCoverage.Covered)]
    public void Serializes_Interactions_name(bool toolResult, string dataCase, string caseName)
    {
        var inspectionCase = Cases.Single(c => c.Name == caseName);
        var inline = DataCases.Single(c => c.Name == dataCase).Inline;
        var prompt = ToPrompt(
            File(dataCase, inspectionCase.MediaType, inspectionCase.Options),
            toolResult
        );

        var result = GoogleInteractionsInput.Convert(prompt);

        var block = Merge(
            Json(inspectionCase.Expected).AsObject(),
            $$"""{"mime_type":"{{inspectionCase.MediaType}}",{{(
                inline ? "\"data\":\"AQID\"" : $"\"uri\":\"{FileUri}\""
            )}}}"""
        );
        var expected = toolResult
            ? new JsonObject
            {
                ["type"] = "function_result",
                ["call_id"] = "call-1",
                ["name"] = "view_file",
                ["result"] = new JsonArray(block),
            }
            : new JsonObject { ["type"] = "user_input", ["content"] = new JsonArray(block) };
        GoogleTestSupport.JsonEqual(result.Input, new JsonArray(expected).ToJsonString());
        Assert.Empty(result.Warnings);
    }
}
