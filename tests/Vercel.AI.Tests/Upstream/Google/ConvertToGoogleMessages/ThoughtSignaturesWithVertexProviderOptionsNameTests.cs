// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;
using static Vercel.AI.Tests.ConvertToGoogleMessages.ConvertSupport;

namespace Vercel.AI.Tests.ConvertToGoogleMessages;

/// <summary>Port of <c>convert-to-google-messages.test.ts</c> &gt; <c>thought signatures with vertex providerOptionsName</c>.</summary>
public sealed class ThoughtSignaturesWithVertexProviderOptionsNameTests
{
    private const string Suite = TestFile + "thought signatures with vertex providerOptionsName::";

    private static GoogleMessageOptions Vertex() =>
        new() { ProviderOptionNames = ["googleVertex", "vertex"] };

    [Fact]
    [UpstreamTest(
        Suite
            + "should resolve thoughtSignature from google namespace when using vertex providerOptionsName",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_resolve_thoughtSignature_from_google_namespace_when_using_vertex_providerOptionsName()
    {
        var prompt = Convert(
            Vertex(),
            Assistant(
                new GoogleTextAssistantPart("Regular text")
                {
                    ProviderOptions = GoogleTestSupport.ProviderOptions(
                        "{\"google\":{\"thoughtSignature\":\"sig1\"}}"
                    ),
                },
                new GoogleReasoningAssistantPart("Reasoning text")
                {
                    ProviderOptions = GoogleTestSupport.ProviderOptions(
                        "{\"google\":{\"thoughtSignature\":\"sig2\"}}"
                    ),
                },
                Call(
                    "getWeather",
                    "{\"location\":\"London\"}",
                    "call1",
                    "{\"google\":{\"thoughtSignature\":\"sig3\"}}"
                )
            )
        );

        GoogleTestSupport.JsonEqual(
            prompt.Contents,
            "[{\"role\":\"model\",\"parts\":[{\"text\":\"Regular text\",\"thoughtSignature\":\"sig1\"},{\"text\":\"Reasoning text\",\"thought\":true,\"thoughtSignature\":\"sig2\"},{\"functionCall\":{\"id\":\"call1\",\"name\":\"getWeather\",\"args\":{\"location\":\"London\"}},\"thoughtSignature\":\"sig3\"}]}]"
        );
        Assert.Null(prompt.SystemInstruction);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should prefer vertex namespace over google namespace when both are present",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_prefer_vertex_namespace_over_google_namespace_when_both_are_present()
    {
        var prompt = Convert(
            Vertex(),
            Assistant(
                new GoogleTextAssistantPart("Hello")
                {
                    ProviderOptions = GoogleTestSupport.ProviderOptions(
                        "{\"google\":{\"thoughtSignature\":\"from-google\"},\"vertex\":{\"thoughtSignature\":\"from-vertex\"}}"
                    ),
                }
            )
        );

        GoogleTestSupport.JsonEqual(
            prompt.Contents[0]!["parts"]![0]!,
            "{\"text\":\"Hello\",\"thoughtSignature\":\"from-vertex\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should resolve thoughtSignature from vertex namespace directly",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_resolve_thoughtSignature_from_vertex_namespace_directly()
    {
        var prompt = Convert(
            Vertex(),
            Assistant(
                Call(
                    "getWeather",
                    "{\"location\":\"London\"}",
                    "call1",
                    "{\"vertex\":{\"thoughtSignature\":\"vertex_sig\"}}"
                )
            )
        );

        GoogleTestSupport.JsonEqual(
            prompt.Contents[0]!["parts"]![0]!,
            "{\"functionCall\":{\"id\":\"call1\",\"name\":\"getWeather\",\"args\":{\"location\":\"London\"}},\"thoughtSignature\":\"vertex_sig\"}"
        );
    }
}
