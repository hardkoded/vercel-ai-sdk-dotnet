// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.DecisionFixtures;
using static Vercel.AI.Tests.Upstream.Subquadratic.SubquadraticDecisionModel.SubquadraticDecisionModelSupport;

namespace Vercel.AI.Tests.Upstream.Subquadratic.SubquadraticDecisionModel;

/// <summary>Port of <c>subquadratic-decision-model.test.ts</c> &gt; <c>request limits</c>.</summary>
public sealed class RequestLimitsTests
{
    private const string Prefix =
        "packages/subquadratic/src/subquadratic-decision-model.test.ts::request limits::";
    private const string Commit = "5af5999435bfe5fbfc84931e92533c67854df99e";

    public static TheoryData<int> InvalidLimits => new() { 0, 1, 2, 3, 4, 5, 6 };

    [Theory]
    [MemberData(nameof(InvalidLimits))]
    [UpstreamTest(
        Prefix + "rejects %s before HTTP",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_invalid_limits_before_HTTP(int index)
    {
        var questions = Invalid(index);
        var (_, model, capture) = Setup();
        await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            model.DoDecideAsync(Call(questions))
        );
        Assert.Equal(0, capture.Calls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "sends Boolean criteria, null Choice descriptions and null Score levels",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Sends_Boolean_criteria_null_Choice_descriptions_and_null_Score_levels()
    {
        var (_, model, capture) = Setup(
            new JsonObject { ["answers"] = Fixture()["answers"]!.DeepClone() }
        );
        await model.DoDecideAsync(
            Call(
                new Dictionary<string, DecisionQuestion>
                {
                    ["department"] = Q(
                        "choice",
                        "Which team?",
                        new Dictionary<string, object?> { ["billing"] = null, ["technical"] = null }
                    ),
                    ["is_urgent"] = Q(
                        "boolean",
                        "Urgent?",
                        new Dictionary<string, object?> { ["true"] = "Needs action today" }
                    ),
                    ["frustration"] = Q(
                        "score",
                        "How frustrated?",
                        new List<object?> { "Calm", null, "Very angry" }
                    ),
                }
            )
        );
        JsonAssert.Equal(
            RequestBody(capture)["questions"],
            """
            {
              "department": {
                "type": "choice",
                "instructions": "Which team?",
                "criteria": { "billing": null, "technical": null }
              },
              "is_urgent": {
                "type": "noul",
                "instructions": "Urgent?",
                "criteria": { "true": "Needs action today" }
              },
              "frustration": {
                "type": "score",
                "instructions": "How frustrated?",
                "criteria": ["Calm", null, "Very angry"]
              }
            }
            """
        );
    }

    private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

    // 0: no questions. 1: more than 128 questions. 2: missing instructions. 3: a single Choice option.
    // 4: more than 255 Choice options. 5: a single Score level. 6: more than 10 Score levels.
    private static Dictionary<string, DecisionQuestion> Invalid(int index)
    {
        Dictionary<string, DecisionQuestion> Single(string id, DecisionQuestion question) =>
            new() { [id] = question };

        switch (index)
        {
            case 0:
                return new Dictionary<string, DecisionQuestion>();
            case 1:
                return Enumerable.Range(0, 129).ToDictionary(Number, _ => IsUrgent());
            case 2:
                return Single(
                    "is_urgent",
                    Q("boolean", null, new Dictionary<string, object?> { ["true"] = "Urgent" })
                );
            case 3:
                return Single(
                    "department",
                    Q(
                        "choice",
                        "Which team should handle this?",
                        new Dictionary<string, object?> { ["billing"] = null }
                    )
                );
            case 4:
                return Single(
                    "department",
                    Q(
                        "choice",
                        "Which team should handle this?",
                        Enumerable.Range(0, 256).ToDictionary(Number, _ => (object?)null)
                    )
                );
            case 5:
                return Single(
                    "frustration",
                    Q("score", "How frustrated is the customer?", new List<object?> { "Calm" })
                );
            default:
                return Single(
                    "frustration",
                    Q(
                        "score",
                        "How frustrated is the customer?",
                        Enumerable.Range(0, 11).Select(i => (object?)Number(i)).ToList()
                    )
                );
        }
    }
}
