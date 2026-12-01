// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;
using static Vercel.AI.Tests.ConvertToGoogleMessages.ConvertSupport;

namespace Vercel.AI.Tests.ConvertToGoogleMessages;

/// <summary>Port of <c>convert-to-google-messages.test.ts</c> &gt; <c>thought signatures with google providerOptionsName (gateway failover)</c>.</summary>
public sealed class ThoughtSignaturesWithGoogleProviderOptionsNameGatewayFailoverTests
{
    private const string Suite =
        TestFile + "thought signatures with google providerOptionsName (gateway failover)::";

    [Fact]
    [UpstreamTest(
        Suite
            + "should resolve thoughtSignature from vertex namespace when using google providerOptionsName",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_resolve_thoughtSignature_from_vertex_namespace_when_using_google_providerOptionsName()
    {
        var prompt = Convert(
            new GoogleMessageOptions { ProviderOptionNames = ["google"] },
            Assistant(
                new GoogleTextAssistantPart("Regular text")
                {
                    ProviderOptions = GoogleTestSupport.ProviderOptions(
                        "{\"vertex\":{\"thoughtSignature\":\"sig1\"}}"
                    ),
                },
                new GoogleReasoningAssistantPart("Reasoning text")
                {
                    ProviderOptions = GoogleTestSupport.ProviderOptions(
                        "{\"vertex\":{\"thoughtSignature\":\"sig2\"}}"
                    ),
                },
                Call(
                    "getWeather",
                    "{\"location\":\"London\"}",
                    "call1",
                    "{\"vertex\":{\"thoughtSignature\":\"sig3\"}}"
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
        Suite + "should prefer google namespace over vertex namespace when both are present",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_prefer_google_namespace_over_vertex_namespace_when_both_are_present()
    {
        var prompt = Convert(
            new GoogleMessageOptions { ProviderOptionNames = ["google"] },
            Assistant(
                Call(
                    "getWeather",
                    "{\"location\":\"London\"}",
                    "call1",
                    "{\"google\":{\"thoughtSignature\":\"google_sig\"},\"vertex\":{\"thoughtSignature\":\"vertex_sig\"}}"
                )
            )
        );

        GoogleTestSupport.JsonEqual(
            prompt.Contents[0]!["parts"]![0]!,
            "{\"functionCall\":{\"id\":\"call1\",\"name\":\"getWeather\",\"args\":{\"location\":\"London\"}},\"thoughtSignature\":\"google_sig\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        Suite
            + "should resolve thoughtSignature from vertex namespace when google namespace is absent (default providerOptionsName)",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_resolve_thoughtSignature_from_vertex_namespace_when_google_namespace_is_absent_default_providerOptionsName()
    {
        var prompt = Convert(
            new GoogleMessageOptions(),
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
