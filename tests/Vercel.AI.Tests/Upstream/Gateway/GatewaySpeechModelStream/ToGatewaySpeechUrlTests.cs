// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Tests.Upstream.Gateway.GatewaySpeechModelStream;

/// <summary>Port of <c>gateway-speech-model-stream.test.ts</c> &gt; <c>toGatewaySpeechUrl</c>.</summary>
public sealed class ToGatewaySpeechUrlTests
{
    private const string Prefix =
        "packages/gateway/src/gateway-speech-model-stream.test.ts::toGatewaySpeechUrl::";

    [Fact]
    [UpstreamTest(
        Prefix + "should upgrade http(s) and carry the model id in the query",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_upgrade_http_and_carry_the_model_id_in_the_query()
    {
        Assert.Equal(
            "ws://localhost:3000/v4/ai/speech-model?ai-model-id=a%2Fb",
            Vercel.AI.Gateway.GatewaySpeechModel.ToGatewaySpeechUrl(
                "http://localhost:3000/v4/ai",
                "a/b"
            )
        );
    }
}
