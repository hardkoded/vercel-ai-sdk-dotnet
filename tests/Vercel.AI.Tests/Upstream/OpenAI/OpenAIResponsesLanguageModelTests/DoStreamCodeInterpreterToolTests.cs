// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>Port of <c>openai-responses-language-model.test.ts</c> &gt; <c>OpenAIResponsesLanguageModel &gt; doStream &gt; code interpreter tool</c>.</summary>
public sealed class DoStreamCodeInterpreterToolTests
{
    private const string Id =
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doStream > code interpreter tool::";

    [Fact]
    [UpstreamTest(
        Id + "should stream code interpreter results with annotations",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_code_interpreter_results_with_annotations()
    {
        var run = await OpenAIResponsesStreamSupport.Run(
            OpenAIResponsesStreamSupport.FixtureSse("openai-code-interpreter-tool.1"),
            "gpt-5-nano",
            OpenAIResponsesStreamSupport.Options(
                new[]
                {
                    OpenAIResponsesStreamSupport.ProviderTool(
                        "openai.code_interpreter",
                        "codeExecution"
                    ),
                }
            )
        );

        OpenAIResponsesSupport.AssertStreamSnapshot(
            run.Parts,
            "openai-responses-do-stream.code-interpreter",
            OpenAIResponsesStreamSupport.SequentialIds(),
            includeCitations: true
        );

        var source = Assert.IsType<DocumentSourceStreamPart>(
            Assert.Single(run.Parts, part => part is SourceStreamPart or DocumentSourceStreamPart)
        );
        Assert.Equal("roll2dice_sums_10000.csv", source.Filename);
        Assert.Equal("text/plain", source.MediaType);
        var openai = source.ProviderMetadata!.Value.GetProperty("openai");
        Assert.Equal(
            "cfile_68c2e7084ab48191a67824aa1f4c90f1",
            openai.GetProperty("fileId").GetString()
        );
        Assert.Equal(
            "cntr_68c2e6f380d881908a57a82d394434ff02f484f5344062e9",
            openai.GetProperty("containerId").GetString()
        );
    }
}
