// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Gateway;
using Vercel.AI.Util;

namespace Vercel.AI.Tests.Upstream.Gateway.GatewayProviderOptionsTests;

/// <summary>
/// Port of <c>gateway-provider-options.test-d.ts</c>. The <c>@ts-expect-error</c> checks on a wrong property type become
/// compile-time checks: an assignment that does not compile stands for a failed <c>expectTypeOf</c>. The string
/// options (<c>sort</c>, <c>speed</c>, <c>serviceTier</c>) are checked when the options are built.
/// </summary>
public sealed class GatewayProviderOptionsTests
{
    private const string Commit = "ec3590a26ffada1432066e76f19d2108ad09df5e";
    private const string Prefix = "packages/gateway/src/gateway-provider-options.test-d.ts::";

    private static JsonElement Gateway(GatewayProviderOptions options) =>
        options.ToProviderOptions()["gateway"];

    [Fact]
    [UpstreamTest(
        Prefix + "types conditional decision model fallbacks",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Types_conditional_decision_model_fallbacks()
    {
        var confidence = new DecisionFallbackCondition
        {
            Question = "department",
            ConfidenceBelow = 0.6,
        };
        var probability = new DecisionFallbackCondition
        {
            Question = "requestsRefund",
            ProbabilityBetween = (0.4, 0.6),
        };
        var any = new DecisionFallbackCondition { Any = [confidence, probability] };
        var options = new GatewayProviderOptions
        {
            Models =
            [
                new GatewayModelFallback { Model = "openai/gpt-5.6-sol", When = any },
                "anthropic/claude-haiku-4.5",
            ],
            Order = ["openai"],
            AdditionalProperties = new Dictionary<string, JsonNode?>
            {
                ["serviceOwnedOption"] = true,
            },
        };

        var gateway = Gateway(options);

        Assert.Equal(
            2,
            gateway.GetProperty("models")[0].GetProperty("when").GetProperty("any").GetArrayLength()
        );
        Assert.Equal("anthropic/claude-haiku-4.5", gateway.GetProperty("models")[1].GetString());
        Assert.True(gateway.GetProperty("serviceOwnedOption").GetBoolean());
        Assert.Throws<InvalidArgumentError>(() =>
            new GatewayProviderOptions
            {
                Models =
                [
                    "anthropic/claude-haiku-4.5",
                    new GatewayModelFallback { Model = "a", When = confidence },
                ],
            }.ToProviderOptions()
        );
        Assert.Throws<InvalidArgumentError>(() =>
            new GatewayProviderOptions
            {
                Models =
                [
                    new GatewayModelFallback
                    {
                        Model = "a",
                        When = new DecisionFallbackCondition { Any = [] },
                    },
                ],
            }.ToProviderOptions()
        );
        Assert.Throws<InvalidArgumentError>(() =>
            new GatewayProviderOptions { Sort = (GatewaySort)99 }.ToProviderOptions()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "types the headquarters country list",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Types_the_headquarters_country_list()
    {
        Assert.Equal(
            "[\"US\",\"DE\"]",
            Gateway(new GatewayProviderOptions { Headquarters = ["US", "DE"] })
                .GetProperty("headquarters")
                .GetRawText()
        );
        Assert.Equal(
            "[\"!US\"]",
            Gateway(new GatewayProviderOptions { Headquarters = ["!US"] })
                .GetProperty("headquarters")
                .GetRawText()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "types the session affinity options",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Types_the_session_affinity_options()
    {
        var gateway = Gateway(
            new GatewayProviderOptions { SessionId = "sess_8f3KQ2vXr9mT", SessionAffinity = false }
        );

        Assert.Equal("sess_8f3KQ2vXr9mT", gateway.GetProperty("sessionId").GetString());
        Assert.False(gateway.GetProperty("sessionAffinity").GetBoolean());
        Assert.Empty(Gateway(new GatewayProviderOptions()).EnumerateObject());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "types the speed and service tier options",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Types_the_speed_and_service_tier_options()
    {
        var gateway = Gateway(
            new GatewayProviderOptions
            {
                Speed = GatewaySpeed.Fast,
                AllowFallbackFromFast = false,
                ServiceTier = GatewayServiceTier.Fast,
            }
        );

        Assert.Equal("fast", gateway.GetProperty("speed").GetString());
        Assert.False(gateway.GetProperty("allowFallbackFromFast").GetBoolean());
        Assert.Equal("fast", gateway.GetProperty("serviceTier").GetString());
        Assert.Throws<InvalidArgumentError>(() =>
            new GatewayProviderOptions { Speed = (GatewaySpeed)99 }.ToProviderOptions()
        );
        Assert.Throws<InvalidArgumentError>(() =>
            new GatewayProviderOptions { ServiceTier = (GatewayServiceTier)99 }.ToProviderOptions()
        );
    }
}
