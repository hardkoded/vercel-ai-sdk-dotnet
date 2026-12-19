// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Subquadratic;
using static Vercel.AI.Tests.DecisionFixtures;
using static Vercel.AI.Tests.Upstream.Subquadratic.SubquadraticDecisionModel.SubquadraticDecisionModelSupport;

namespace Vercel.AI.Tests.Upstream.Subquadratic.SubquadraticDecisionModel;

/// <summary>Port of the tests outside any <c>describe</c> in <c>subquadratic-decision-model.test.ts</c>.</summary>
public sealed class SubquadraticDecisionModelTests
{
    private const string Prefix = "packages/subquadratic/src/subquadratic-decision-model.test.ts::";
    private const string Commit = "5af5999435bfe5fbfc84931e92533c67854df99e";

    public static TheoryData<int> StatesSent => new() { 0, 1 };

    public static TheoryData<int> RejectedInputs => new() { 0, 1, 2, 3 };

    public static TheoryData<int> BadAnswerSets => new() { 0, 1, 2 };

    public static TheoryData<int> MalformedAnswers => new() { 0, 1, 2 };

    [Fact]
    [UpstreamTest(
        Prefix + "sends one native request with configured headers",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Sends_one_native_request_with_configured_headers()
    {
        var (_, model, capture) = Setup();
        await model.DoDecideAsync(
            Call(headers: new Dictionary<string, string> { ["shared"] = "call" })
        );
        Assert.Equal("v4", model.SpecificationVersion);
        Assert.Equal("subquadratic.decision", model.Provider);
        Assert.Equal("subq-snap-1.2", model.ModelId);
        Assert.Equal(new[] { "choice", "score", "boolean" }, model.SupportedQuestionTypes);
        Assert.Equal(1, capture.Calls);
        Assert.Equal("https://example.com/v1/systemone", capture.Uri);
        Assert.Equal("Bearer test-key", capture.Headers["Authorization"]);
        Assert.Contains("application/json", capture.Headers["Content-Type"]);
        Assert.Equal("custom", capture.Headers["x-provider"]);
        Assert.Equal("call", capture.Headers["shared"]);
        JsonAssert.Equal(
            RequestBody(capture),
            """
            {
              "model": "subq-snap-1.2",
              "state": "I was charged twice for my subscription this month and nobody has answered my emails for a week. Fix this now.",
              "questions": {
                "department": {
                  "type": "choice",
                  "instructions": "Which team should handle this?",
                  "criteria": {
                    "billing": "Payments, invoicing, refunds",
                    "technical": "Bugs, outages, integrations",
                    "sales": "Pricing, upgrades, new accounts"
                  }
                },
                "is_urgent": { "type": "noul", "instructions": "Does this convey urgency?" },
                "frustration": {
                  "type": "score",
                  "instructions": "How frustrated is the customer?",
                  "criteria": ["Calm", "Frustrated", "Very angry"]
                }
              }
            }
            """
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "maps answers and preserves confidence, legends, usage and response metadata",
        Coverage = UpstreamCoverage.Covered,
        Commit = "36252ae0d0168af0e359d67d53a3403a2f1305f2"
    )]
    public async Task Maps_answers_and_preserves_confidence_legends_usage_and_response_metadata()
    {
        var fixture = Fixture();
        var result = await Setup().Model.DoDecideAsync(Call());
        Assert.Equal(3, result.Answers.Count);
        var department = result.Answers["department"];
        Assert.Equal("choice", department.Type);
        Assert.Equal("billing", department.Choice);
        Assert.Equal(
            Distribution(fixture["answers"]!["department"]!["probabilities"]!),
            department.Probabilities
        );
        var urgent = result.Answers["is_urgent"];
        Assert.Equal("boolean", urgent.Type);
        Assert.Equal(
            fixture["answers"]!["is_urgent"]!["noul"]!.GetValue<double>(),
            urgent.Probability
        );
        var frustration = result.Answers["frustration"];
        Assert.Equal("score", frustration.Type);
        Assert.Equal(
            fixture["answers"]!["frustration"]!["score"]!.GetValue<double>(),
            frustration.Score
        );
        Assert.Equal(
            Distribution(fixture["answers"]!["frustration"]!["probabilities"]!),
            frustration.Probabilities
        );
        Assert.Null(result.Rounding);
        Assert.Equal(177, result.Usage!.InputTokens);
        Assert.Equal(0, result.Usage.OutputTokens);
        Assert.Empty(result.Warnings);
        JsonAssert.Equal(
            result.ProviderMetadata!.Value,
            new JsonObject
            {
                ["subquadratic"] = new JsonObject
                {
                    ["usage"] = new JsonObject { ["input_tokens"] = 177, ["output_tokens"] = 0 },
                    ["confidence"] = new JsonObject
                    {
                        ["department"] = fixture["answers"]!["department"]![
                            "confidence"
                        ]!.DeepClone(),
                        ["frustration"] = fixture["answers"]!["frustration"]![
                            "confidence"
                        ]!.DeepClone(),
                    },
                    ["legend"] = new JsonObject
                    {
                        ["frustration"] = fixture["answers"]!["frustration"]![
                            "legend"
                        ]!.DeepClone(),
                    },
                },
            }.ToJsonString()
        );
        Assert.Equal("subq-snap-1.2", result.Response!.ModelId);
        Assert.Equal("trace-1", result.Response.Headers!["x-trace"]);
        JsonAssert.Equal(result.Response.Body!.Value, fixture.ToJsonString());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "sends images as top-level plain base64 and joins the remaining state",
        Coverage = UpstreamCoverage.Covered,
        Commit = "36252ae0d0168af0e359d67d53a3403a2f1305f2"
    )]
    public async Task Sends_images_as_top_level_plain_base64_and_joins_the_remaining_state()
    {
        var (_, model, capture) = Setup(ImageFixture());
        var result = await model.DoDecideAsync(
            Call(
                new Dictionary<string, DecisionQuestion>
                {
                    ["animal"] = Q(
                        "choice",
                        "Which animal is shown?",
                        new Dictionary<string, object?>
                        {
                            ["cat"] = null,
                            ["dog"] = null,
                            ["bird"] = null,
                        }
                    ),
                },
                [
                    new DecisionModelTextPart("Classify the animal."),
                    Data("image", Png),
                    Base64("image/webp", "UklGRg=="),
                    new DecisionModelJsonPart(
                        JsonDocument.Parse("""{"source":"upload"}""").RootElement.Clone()
                    ),
                ]
            )
        );
        var body = RequestBody(capture);
        Assert.Equal(
            "Classify the animal.\n{\"source\":\"upload\"}",
            body["state"]!.GetValue<string>()
        );
        JsonAssert.Equal(
            body["images"],
            """
            [
              { "mediaType": "image/png", "base64": "iVBORw0KGgo=" },
              { "mediaType": "image/webp", "base64": "UklGRg==" }
            ]
            """
        );
        Assert.Equal(345, result.Usage!.InputTokens);
        Assert.Equal(0, result.Usage.OutputTokens);
        JsonAssert.Equal(
            result.ProviderMetadata!.Value.GetProperty("subquadratic").GetProperty("usage"),
            """
            {
              "input_tokens": 345,
              "output_tokens": 0,
              "input_tokens_details": { "multimodal_tokens": { "image": 64 } }
            }
            """
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "omits usage from provider metadata when the response has none",
        Coverage = UpstreamCoverage.Covered,
        Commit = "36252ae0d0168af0e359d67d53a3403a2f1305f2"
    )]
    public async Task Omits_usage_from_provider_metadata_when_the_response_has_none()
    {
        var withoutUsage = Fixture();
        withoutUsage.Remove("usage");
        var result = await Setup(withoutUsage).Model.DoDecideAsync(Call());
        Assert.Null(result.Usage);
        Assert.False(
            result
                .ProviderMetadata!.Value.GetProperty("subquadratic")
                .TryGetProperty("usage", out _)
        );
    }

    [Theory]
    [MemberData(nameof(StatesSent))]
    [UpstreamTest(Prefix + "sends %s", Coverage = UpstreamCoverage.Covered, Commit = Commit)]
    public async Task Sends_state(int index)
    {
        // 0: a single JSON object as structured state. 1: image-only state as null.
        IReadOnlyList<DecisionModelStatePart> state =
            index == 0
                ?
                [
                    new DecisionModelJsonPart(
                        JsonDocument.Parse("""{"message":"Refund me"}""").RootElement.Clone()
                    ),
                ]
                : [Data("image/png", Png)];
        var (_, model, capture) = Setup(
            new JsonObject
            {
                ["answers"] = new JsonObject
                {
                    ["is_urgent"] = Fixture()["answers"]!["is_urgent"]!.DeepClone(),
                },
            }
        );
        await model.DoDecideAsync(
            Call(new Dictionary<string, DecisionQuestion> { ["is_urgent"] = IsUrgent() }, state)
        );
        var sent = RequestBody(capture)["state"];
        if (index == 0)
        {
            JsonAssert.Equal(sent, """{"message":"Refund me"}""");
        }
        else
        {
            Assert.Null(sent);
        }
    }

    [Theory]
    [MemberData(nameof(RejectedInputs))]
    [UpstreamTest(
        Prefix + "rejects %s before HTTP",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_input_before_HTTP(int index)
    {
        // 0: unsupported image types. 1: undetectable media types. 2: non-image media. 3: URL file data.
        IReadOnlyList<DecisionModelStatePart> state = index switch
        {
            0 => [Base64("image/gif", "R0lGOD==")],
            1 => [Data("image", [1, 2, 3])],
            2 => [Base64("audio/wav", "UklGRg==")],
            _ => [Url("image/png", "https://example.com/a.png")],
        };
        var (_, model, capture) = Setup();
        await Assert.ThrowsAsync<UnsupportedFunctionalityException>(() =>
            model.DoDecideAsync(Call(state: state))
        );
        Assert.Equal(0, capture.Calls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects Box questions before HTTP",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_Box_questions_before_HTTP()
    {
        var (_, model, capture) = Setup();
        await Assert.ThrowsAsync<UnsupportedFunctionalityException>(() =>
            model.DoDecideAsync(
                Call(
                    new Dictionary<string, DecisionQuestion>
                    {
                        ["subject"] = Q("box", "The animal."),
                    }
                )
            )
        );
        Assert.Equal(0, capture.Calls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "warns about unsupported settings without adding fields to the request",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Warns_about_unsupported_settings_without_adding_fields_to_the_request()
    {
        var (_, model, capture) = Setup();
        var result = await model.DoDecideAsync(
            Call(
                providerOptions: "{\"subquadratic\":{\"temperature\":0}}",
                maxOutputTokens: 10,
                reasoning: "low"
            )
        );
        Assert.Collection(
            result.Warnings,
            warning =>
            {
                Assert.Equal("unsupported", warning.Type);
                Assert.Equal("maxOutputTokens", warning.Feature);
            },
            warning =>
            {
                Assert.Equal("unsupported", warning.Type);
                Assert.Equal("reasoning", warning.Feature);
            },
            warning =>
            {
                Assert.Equal("unsupported", warning.Type);
                Assert.Equal("providerOptions.subquadratic.temperature", warning.Feature);
            }
        );
        Assert.Equal(
            new[] { "model", "state", "questions" },
            RequestBody(capture).Select(pair => pair.Key)
        );
    }

    [Theory]
    [MemberData(nameof(BadAnswerSets))]
    [UpstreamTest(
        Prefix + "rejects missing and unexpected answers",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_missing_and_unexpected_answers(int index)
    {
        var fixture = Fixture();
        var answers = (JsonObject)fixture["answers"]!.DeepClone();
        switch (index)
        {
            case 0:
                answers = new JsonObject();
                break;
            case 1:
                answers["extra"] = answers["is_urgent"]!.DeepClone();
                break;
            default:
                answers.Remove("is_urgent");
                break;
        }

        fixture["answers"] = answers;
        await Assert.ThrowsAsync<InvalidResponseDataException>(() =>
            Setup(fixture).Model.DoDecideAsync(Call())
        );
    }

    [Theory]
    [MemberData(nameof(MalformedAnswers))]
    [UpstreamTest(
        Prefix + "rejects malformed native responses",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_malformed_native_responses(int index)
    {
        var fixture = Fixture();
        var answers = (JsonObject)fixture["answers"]!.DeepClone();
        switch (index)
        {
            case 0:
                answers["is_urgent"] = new JsonObject { ["type"] = "noul", ["noul"] = 1.01 };
                break;
            case 1:
                answers["department"] = new JsonObject
                {
                    ["type"] = "choice",
                    ["choice"] = "technical",
                };
                break;
            default:
                answers["is_urgent"] = new JsonObject { ["type"] = "text", ["text"] = "yes" };
                break;
        }

        fixture["answers"] = answers;
        await Assert.ThrowsAnyAsync<ApiException>(() => Setup(fixture).Model.DoDecideAsync(Call()));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "preserves SubQ error messages and types",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Preserves_SubQ_error_messages_and_types()
    {
        var body = new JsonObject
        {
            ["detail"] = new JsonObject
            {
                ["error_type"] = "validation_error",
                ["message"] = "Unknown model 'subq-snap-x'.",
            },
        };
        var exception = await Assert.ThrowsAnyAsync<ApiException>(() =>
            Setup(body, HttpStatusCode.UnprocessableEntity).Model.DoDecideAsync(Call())
        );
        Assert.Equal("Unknown model 'subq-snap-x'. (validation_error)", exception.Message);
        Assert.Equal(422, exception.StatusCode);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "restores the endpoint and authentication across workflow serialization",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Restores_the_endpoint_and_authentication_across_workflow_serialization()
    {
        var (_, model, _) = Setup();
        var serialized = model.Serialize();
        Assert.False(serialized.Config.ContainsKey("fetch"));
        Assert.False(serialized.Config.ContainsKey("httpClient"));
        var headers = Assert.IsAssignableFrom<IDictionary<string, object?>>(
            serialized.Config["headers"]
        );
        Assert.Equal(
            "Bearer test-key",
            Assert
                .Single(headers, pair =>
                    pair.Key.Equals("Authorization", StringComparison.OrdinalIgnoreCase)
                )
                .Value
        );
        var capture = new OpenAICapture { ResponseJson = Fixture().ToJsonString() };
        await DecisionSubquadraticModel
            .Deserialize(serialized, new HttpClient(capture))
            .DoDecideAsync(Call());
        Assert.Equal("https://example.com/v1/systemone", capture.Uri);
        Assert.Equal("Bearer test-key", capture.Headers["Authorization"]);

        // A workflow runtime rehydrates the config from JSON, so values arrive as JsonElement.
        var rehydrated = new SerializedModelOptions(
            serialized.ModelId,
            JsonSerializer
                .Deserialize<Dictionary<string, JsonElement>>(
                    JsonSerializer.Serialize(serialized.Config)
                )!
                .ToDictionary(pair => pair.Key, pair => (object?)pair.Value)
        );
        var second = new OpenAICapture { ResponseJson = Fixture().ToJsonString() };
        await DecisionSubquadraticModel
            .Deserialize(rehydrated, new HttpClient(second))
            .DoDecideAsync(Call());
        Assert.Equal("https://example.com/v1/systemone", second.Uri);
        Assert.Equal("Bearer test-key", second.Headers["Authorization"]);
    }

    private static Dictionary<string, double> Distribution(JsonNode probabilities)
    {
        return probabilities
            .AsObject()
            .ToDictionary(pair => pair.Key, pair => pair.Value!.GetValue<double>());
    }
}
