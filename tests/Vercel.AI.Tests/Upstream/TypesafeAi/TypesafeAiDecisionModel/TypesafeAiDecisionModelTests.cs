// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.ProviderUtils;
using Vercel.AI.TypeSafeAi;
using Vercel.AI.Util;
using static Vercel.AI.Tests.DecisionFixtures;
using static Vercel.AI.Tests.Upstream.TypesafeAi.TypesafeAiDecisionModel.TypesafeAiDecisionModelSupport;

namespace Vercel.AI.Tests.Upstream.TypesafeAi.TypesafeAiDecisionModel;

/// <summary>Port of the tests outside any <c>describe</c> in <c>typesafe-ai-decision-model.test.ts</c>.</summary>
public sealed class TypesafeAiDecisionModelTests
{
    private const string Prefix = "packages/typesafe-ai/src/typesafe-ai-decision-model.test.ts::";
    private const string UpstreamCommit = "c70adf670be399319e6d06633501aab39e033600";

    [Fact]
    [UpstreamTest(
        Prefix + "sends all three question types and structured rubrics in one request",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Sends_all_three_question_types_and_structured_rubrics_in_one_request()
    {
        var server = Server();
        var questions = Questions();
        await CreateProvider(server)
            .DecisionModel("jev-latest")
            .DoDecideAsync(Call(questions), CancellationToken.None);
        var call = Assert.Single(server.Calls);
        Assert.True(JsonNode.DeepEquals(NativeRequest, JsonNode.Parse(call.Body)), call.Body);
        Assert.Equal("boolean", questions["requestsRefund"].Type);
        Assert.Equal("Bearer test-api-key", call.Headers["authorization"]);
        Assert.Equal("application/json", call.Headers["content-type"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "exposes Jev 1.16 decision capabilities and long context support",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a4d3a8c230d52628bf0cf959ef6eaf1001b8e26b"
    )]
    public void Exposes_Jev_1_16_decision_capabilities_and_long_context_support()
    {
        var decision = TypeSafeAiModelCapabilitiesLookup.Get("jev-1.16.0")!.Endpoints["decision"];
        var capabilities = decision.Capabilities.Decision!;
        Assert.True(capabilities.QuestionTypes!.Boolean.IsSupported);
        Assert.True(capabilities.QuestionTypes.Choice.IsSupported);
        Assert.True(capabilities.QuestionTypes.Score.IsSupported);
        Assert.True(capabilities.QuestionTypes.Box.IsSupported);
        Assert.True(capabilities.Inputs!.Image.IsSupported);
        Assert.True(decision.ProviderOptions!["longContext"].Support.IsSupported);
    }

    [Theory]
    [InlineData("jev-1.13.0")]
    [InlineData("jev-1.14.0")]
    [InlineData("jev-1.16.0")]
    [InlineData("jev-latest")]
    [InlineData("jev-preview")]
    [UpstreamTest(
        Prefix + "sends the model ID or alias unchanged: %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Sends_the_model_ID_or_alias_unchanged(string modelId)
    {
        var server = Server();
        await CreateProvider(server)
            .DecisionModel(modelId)
            .DoDecideAsync(Call(), CancellationToken.None);
        var body = JsonNode.Parse(Assert.Single(server.Calls).Body)!.AsObject();
        Assert.Equal(modelId, body["model"]!.GetValue<string>());
        var expected = NativeRequest;
        expected["model"] = modelId;
        Assert.True(JsonNode.DeepEquals(expected, body), body.ToJsonString());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "preserves native scores, probabilities, confidence metadata, and usage",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Preserves_native_scores_probabilities_confidence_metadata_and_usage()
    {
        var result = await CreateProvider(Server())
            .DecisionModel("jev-latest")
            .DoDecideAsync(Call(), CancellationToken.None);
        Assert.Equal(3, result.Answers.Count);
        var department = result.Answers["department"];
        Assert.Equal("choice", department.Type);
        Assert.Equal("billing", department.Choice);
        AssertProbabilities(
            new Dictionary<string, double>
            {
                ["technical"] = 0,
                ["other"] = 0,
                ["billing"] = 1,
            },
            department.Probabilities
        );
        var severity = result.Answers["severity"];
        Assert.Equal("score", severity.Type);
        Assert.Equal(0.97, severity.Score);
        AssertProbabilities(
            new Dictionary<string, double>
            {
                ["0"] = 0.13,
                ["1"] = 0.76,
                ["2"] = 0.11,
            },
            severity.Probabilities
        );
        var requestsRefund = result.Answers["requestsRefund"];
        Assert.Equal("boolean", requestsRefund.Type);
        Assert.Equal(0.99, requestsRefund.Probability);
        Assert.Equal(2, result.Rounding!.ProbabilityDecimals);
        Assert.Equal(2, result.Rounding.ScoreDecimals);
        JsonAssert.Equal(
            result.ProviderMetadata!.Value,
            "{\"typesafe\":{\"confidence\":{\"department\":1,\"severity\":0.64},\"legend\":{\"severity\":{\"0\":{\"meaning\":\"Cosmetic; functionality works\"},\"1\":\"Functionality impaired; workaround exists\",\"2\":\"Blocking; no workaround\"}}}}"
        );
        Assert.Equal(471, result.Usage!.InputTokens);
        Assert.Equal(71, result.Usage.OutputTokens);
        Assert.Equal("jev-1.13.0", result.Response!.ModelId);
        JsonAssert.Equal(result.Response.Body!.Value, NativeResponseJson);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "passes custom fetch, headers, base URL, and future model IDs",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Passes_custom_fetch_headers_base_URL_and_future_model_IDs()
    {
        var server = Server();
        server.ResponseHeaders["x-request-id"] = "test-id";
        var custom = TypeSafeAiProvider.Create(
            new TypeSafeAiOptions
            {
                ApiKey = "custom-key",
                BaseUrl = "https://custom.example/v1/",
                Headers = new Dictionary<string, string>
                {
                    ["custom"] = "provider",
                    ["shared"] = "provider",
                },
            },
            server
        );
        var result = await custom
            .DecisionModel("jev-future")
            .DoDecideAsync(
                Call(headers: new Dictionary<string, string> { ["shared"] = "call" }),
                CancellationToken.None
            );
        var call = Assert.Single(server.Calls);
        Assert.Equal("https://custom.example/v1/systemone", call.Url);
        Assert.Equal("Bearer custom-key", call.Headers["authorization"]);
        Assert.Equal("provider", call.Headers["custom"]);
        Assert.Equal("call", call.Headers["shared"]);
        Assert.Contains("ai-sdk/typesafe-ai/" + AiSdkVersion.Version, call.Headers["user-agent"]);
        Assert.Equal("jev-future", JsonNode.Parse(call.Body)!["model"]!.GetValue<string>());
        Assert.Equal("test-id", result.Response!.Headers!["x-request-id"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "loads TYPESAFE_AI_API_KEY lazily from the environment",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Loads_TYPESAFE_AI_API_KEY_lazily_from_the_environment()
    {
        var server = Server();
        var environmentModel = TypeSafeAiProvider.Create(null, server).DecisionModel("jev-latest");
        var previous = Environment.GetEnvironmentVariable(
            TypeSafeAiProvider.ApiKeyEnvironmentVariable
        );
        Environment.SetEnvironmentVariable(
            TypeSafeAiProvider.ApiKeyEnvironmentVariable,
            "environment-key"
        );
        try
        {
            await environmentModel.DoDecideAsync(Call(), CancellationToken.None);
        }
        finally
        {
            Environment.SetEnvironmentVariable(
                TypeSafeAiProvider.ApiKeyEnvironmentVariable,
                previous
            );
        }

        Assert.Equal("Bearer environment-key", server.Calls[0].Headers["authorization"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "reports unsupported provider options without passing them through",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Reports_unsupported_provider_options_without_passing_them_through()
    {
        var server = Server();
        var result = await CreateProvider(server)
            .DecisionModel("jev-latest")
            .DoDecideAsync(
                Call(providerOptions: "{\"typesafe\":{\"temperature\":0}}"),
                CancellationToken.None
            );
        var warning = Assert.Single(result.Warnings);
        Assert.Equal("unsupported", warning.Type);
        Assert.Equal("providerOptions.typesafe.temperature", warning.Feature);
        Assert.True(
            JsonNode.DeepEquals(NativeRequest, JsonNode.Parse(server.Calls[0].Body)),
            server.Calls[0].Body
        );
    }

    public static IEnumerable<object[]> ProviderLimitQuestions()
    {
        var options = new Dictionary<string, object?>();
        for (var index = 0; index < 256; index++)
        {
            options[index.ToString()] = null;
        }

        yield return new object[] { Q("choice", null, new Dictionary<string, object?>()) };
        yield return new object[] { Q("choice", "Pick", options) };
        yield return new object[]
        {
            Q(
                "score",
                "Rate",
                Enumerable.Range(0, 11).Select(index => (object?)("Level " + index)).ToList()
            ),
        };
        yield return new object[] { Q("score", null, new List<object?>()) };
        yield return new object[] { Q("score", null, new List<object?> { null }) };
        yield return new object[] { Q("score", null, new List<object?> { "Low", null }) };
    }

    [Theory]
    [MemberData(nameof(ProviderLimitQuestions))]
    [UpstreamTest(
        Prefix + "rejects provider limits before HTTP for $type",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rejects_provider_limits_before_HTTP_for_type(DecisionQuestion question)
    {
        var server = Server();
        await Assert.ThrowsAsync<InvalidArgumentError>(() =>
            CreateProvider(server)
                .DecisionModel("jev-latest")
                .DoDecideAsync(
                    Call(
                        new Dictionary<string, DecisionQuestion> { ["question"] = question },
                        state: JsonState("test")
                    ),
                    CancellationToken.None
                )
        );
        Assert.Empty(server.Calls);
    }

    private static string RequestBody(TypeSafeAiServer server)
    {
        return server.Calls[0].Body;
    }

    private static JsonNode? RequestState(TypeSafeAiServer server)
    {
        return JsonNode.Parse(RequestBody(server))!["state"];
    }

    [Theory]
    [InlineData("null")]
    [InlineData("true")]
    [InlineData("false")]
    [InlineData("0")]
    [InlineData("42")]
    [UpstreamTest(
        Prefix + "serializes a primitive JSON state part as text: %j",
        Coverage = UpstreamCoverage.Covered,
        Commit = UpstreamCommit
    )]
    public async Task Serializes_a_primitive_JSON_state_part_as_text(string valueJson)
    {
        var server = Server();
        var value = JsonNode.Parse(valueJson);
        await CreateProvider(server)
            .DecisionModel("jev-latest")
            .DoDecideAsync(Call(state: JsonState(ToObject(value))), CancellationToken.None);
        Assert.Equal(valueJson, RequestState(server)!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "preserves a single JSON string state without adding quotes",
        Coverage = UpstreamCoverage.Covered,
        Commit = UpstreamCommit
    )]
    public async Task Preserves_a_single_JSON_string_state_without_adding_quotes()
    {
        var server = Server();
        await CreateProvider(server)
            .DecisionModel("jev-latest")
            .DoDecideAsync(
                Call(state: JsonState("Customer requests a refund.")),
                CancellationToken.None
            );
        Assert.Equal("Customer requests a refund.", RequestState(server)!.GetValue<string>());
    }

    [Theory]
    [InlineData("{\"nested\":{\"amount\":49},\"history\":[\"refund\"]}")]
    [InlineData("[1,null]")]
    [UpstreamTest(
        Prefix + "preserves a single JSON state part as native JSON: %j",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Preserves_a_single_JSON_state_part_as_native_JSON(string valueJson)
    {
        var server = Server();
        await CreateProvider(server)
            .DecisionModel("jev-latest")
            .DoDecideAsync(
                Call(state: JsonState(ToObject(JsonNode.Parse(valueJson)))),
                CancellationToken.None
            );
        Assert.True(
            JsonNode.DeepEquals(JsonNode.Parse(valueJson), RequestState(server)),
            RequestBody(server)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "maps text and JSON parts to native text state",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Maps_text_and_JSON_parts_to_native_text_state()
    {
        var server = Server();
        await CreateProvider(server)
            .DecisionModel("jev-latest")
            .DoDecideAsync(
                Call(
                    state: new List<object?>
                    {
                        new Dictionary<string, object?>
                        {
                            ["type"] = "text",
                            ["text"] = "Inspect.",
                        },
                        JsonPart(new List<object?> { 1, null }),
                    }
                ),
                CancellationToken.None
            );
        Assert.Equal("Inspect.\n[1,null]", RequestState(server)!.GetValue<string>());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(10)]
    [UpstreamTest(
        Prefix + "supports %i non-null score levels",
        Coverage = UpstreamCoverage.Covered,
        Commit = UpstreamCommit
    )]
    public async Task Supports_non_null_score_levels(int length)
    {
        var server = Server();
        var criteria = Enumerable
            .Range(0, length)
            .Select(index => (object?)("Level " + index))
            .ToList();
        var legend = new JsonObject();
        var probabilities = new JsonObject();
        for (var index = 0; index < length; index++)
        {
            legend[index.ToString()] = "Level " + index;
            probabilities[index.ToString()] = index == 0 ? 1 : 0;
        }

        var response = JsonNode.Parse(NativeResponseJson)!.AsObject();
        response["answers"] = new JsonObject
        {
            ["rating"] = new JsonObject
            {
                ["type"] = "score",
                ["score"] = 0,
                ["probabilities"] = probabilities,
                ["confidence"] = 1,
                ["legend"] = legend.DeepClone(),
            },
        };
        server.ResponseBody = response.ToJsonString();
        var result = await CreateProvider(server)
            .DecisionModel("jev-latest")
            .DoDecideAsync(
                Call(
                    new Dictionary<string, DecisionQuestion>
                    {
                        ["rating"] = Q("score", null, criteria),
                    }
                ),
                CancellationToken.None
            );
        var rating = JsonNode.Parse(RequestBody(server))!["questions"]!["rating"]!;
        Assert.Equal("score", rating["type"]!.GetValue<string>());
        Assert.Equal(length, rating["criteria"]!.AsArray().Count);
        Assert.Equal("score", result.Answers["rating"].Type);
        Assert.Equal(0, result.Answers["rating"].Score);
        JsonAssert.Equal(
            result.ProviderMetadata!.Value.GetProperty("typesafe").GetProperty("legend"),
            new JsonObject { ["rating"] = legend }.ToJsonString()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "forwards null boolean criteria",
        Coverage = UpstreamCoverage.Covered,
        Commit = UpstreamCommit
    )]
    public async Task Forwards_null_boolean_criteria()
    {
        var server = Server();
        var questions = Questions();
        questions["requestsRefund"] = new DecisionQuestion("boolean", In("Refund?"))
        {
            HasCriteria = true,
        };
        await CreateProvider(server)
            .DecisionModel("jev-latest")
            .DoDecideAsync(Call(questions), CancellationToken.None);
        var refund = JsonNode.Parse(RequestBody(server))!["questions"]![
            "requestsRefund"
        ]!.AsObject();
        Assert.Equal("noul", refund["type"]!.GetValue<string>());
        Assert.Equal("Refund?", refund["instructions"]!.GetValue<string>());
        Assert.True(refund.ContainsKey("criteria"));
        Assert.Null(refund["criteria"]);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"instructions\":undefined}")]
    [InlineData("{\"instructions\":null}")]
    [UpstreamTest(
        Prefix + "forwards optional box instructions: %j",
        Coverage = UpstreamCoverage.Covered,
        Commit = UpstreamCommit
    )]
    public async Task Forwards_optional_box_instructions(string questionFields)
    {
        var server = Server();
        var box = new JsonObject
        {
            ["top"] = 0.25,
            ["bottom"] = 0.82,
            ["left"] = 0.44,
            ["right"] = 0.84,
        };
        var response = JsonNode.Parse(NativeResponseJson)!.AsObject();
        response["answers"] = new JsonObject
        {
            ["target"] = new JsonObject
            {
                ["type"] = "box",
                ["box"] = box.DeepClone(),
                ["confidence"] = null,
            },
        };
        server.ResponseBody = response.ToJsonString();
        var explicitNull = questionFields == "{\"instructions\":null}";
        var question = explicitNull
            ? new DecisionQuestion("box", null) { HasInstructions = true }
            : new DecisionQuestion("box", null);
        var result = await CreateProvider(server)
            .DecisionModel("jev-latest")
            .DoDecideAsync(
                Call(new Dictionary<string, DecisionQuestion> { ["target"] = question }),
                CancellationToken.None
            );
        var target = JsonNode.Parse(RequestBody(server))!["questions"]!["target"]!.AsObject();
        var expected = new JsonObject { ["type"] = "box" };
        if (explicitNull)
        {
            expected["instructions"] = null;
        }

        Assert.True(JsonNode.DeepEquals(expected, target), target.ToJsonString());
        Assert.Equal("true", server.Calls[0].Headers["typesafe-danger-zone-images"]);
        var answer = result.Answers["target"];
        Assert.Equal("box", answer.Type);
        Assert.Equal(
            (0.25, 0.82, 0.44, 0.84),
            (answer.Box!.Top, answer.Box.Bottom, answer.Box.Left, answer.Box.Right)
        );
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    [UpstreamTest(
        Prefix + "accepts a nullish score legend: %j",
        Coverage = UpstreamCoverage.Covered,
        Commit = UpstreamCommit
    )]
    public async Task Accepts_a_nullish_score_legend(bool legendIsNull)
    {
        var server = Server();
        var response = JsonNode.Parse(NativeResponseJson)!.AsObject();
        var severity = response["answers"]!["severity"]!.AsObject();
        if (legendIsNull)
        {
            severity["legend"] = null;
        }
        else
        {
            severity.Remove("legend");
        }

        server.ResponseBody = response.ToJsonString();
        var result = await CreateProvider(server)
            .DecisionModel("jev-latest")
            .DoDecideAsync(Call(), CancellationToken.None);
        JsonAssert.Equal(
            result.ProviderMetadata!.Value.GetProperty("typesafe").GetProperty("legend"),
            "{}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "preserves structured score legends in provider metadata and the raw response",
        Coverage = UpstreamCoverage.Covered,
        Commit = UpstreamCommit
    )]
    public async Task Preserves_structured_score_legends_in_provider_metadata_and_the_raw_response()
    {
        var server = Server();
        var legend =
            "{\"0\":{\"meaning\":\"Cosmetic\",\"examples\":[\"Color mismatch\"]},\"1\":[\"Workaround exists\",{\"impact\":\"Limited\"}],\"2\":\"Blocking\"}";
        var response = JsonNode.Parse(NativeResponseJson)!.AsObject();
        response["answers"]!["severity"]!["legend"] = JsonNode.Parse(legend);
        server.ResponseBody = response.ToJsonString();
        var result = await CreateProvider(server)
            .DecisionModel("jev-latest")
            .DoDecideAsync(Call(), CancellationToken.None);
        JsonAssert.Equal(
            result.ProviderMetadata!.Value.GetProperty("typesafe").GetProperty("legend"),
            "{\"severity\":" + legend + "}"
        );
        JsonAssert.Equal(result.Response!.Body!.Value, response.ToJsonString());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    [UpstreamTest(
        Prefix + "rejects undefined score levels before HTTP: $criteria",
        Coverage = UpstreamCoverage.Partial,
        Note = "C# has no undefined, so a null level stands in for an undefined one.",
        Commit = UpstreamCommit
    )]
    public async Task Rejects_undefined_score_levels_before_HTTP(bool withLeadingLevel)
    {
        var server = Server();
        var criteria = withLeadingLevel
            ? new List<object?> { "Low", null }
            : new List<object?> { null };
        await Assert.ThrowsAsync<InvalidArgumentError>(() =>
            CreateProvider(server)
                .DecisionModel("jev-latest")
                .DoDecideAsync(
                    Call(
                        new Dictionary<string, DecisionQuestion>
                        {
                            ["rating"] = Q("score", null, criteria),
                        },
                        state: JsonState("test")
                    ),
                    CancellationToken.None
                )
        );
        Assert.Empty(server.Calls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "accepts null optional metadata without inventing usage",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Accepts_null_optional_metadata_without_inventing_usage()
    {
        var server = Server();
        server.ResponseBody =
            "{\"model\":null,\"usage\":null,\"answers\":{\"topic\":{\"type\":\"choice\",\"choice\":\"a\",\"probabilities\":{\"a\":1},\"confidence\":null}}}";
        var result = await CreateProvider(server)
            .DecisionModel("jev-latest")
            .DoDecideAsync(Call(), CancellationToken.None);
        Assert.Null(result.Usage!.InputTokens);
        Assert.Null(result.Usage.OutputTokens);
        Assert.Equal("jev-latest", result.Response!.ModelId);
        JsonAssert.Equal(
            result.ProviderMetadata!.Value,
            "{\"typesafe\":{\"confidence\":{},\"legend\":{}}}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "forwards cancellation to fetch",
        Coverage = UpstreamCoverage.Partial,
        Note = "HttpClient hands the handler a linked token, so the test checks that cancelling the caller's token cancels the token the handler sees instead of comparing token identity."
    )]
    public async Task Forwards_cancellation_to_fetch()
    {
        using var controller = new CancellationTokenSource();
        var handler = new CancellingHandler(controller);
        var model = TypeSafeAiProvider
            .Create(new TypeSafeAiOptions { ApiKey = "test" }, handler)
            .DecisionModel("jev-latest");
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            model.DoDecideAsync(Call(), controller.Token)
        );
        Assert.Equal(1, handler.Calls);
        Assert.True(handler.TokenCanBeCanceled);
        Assert.True(handler.TokenCancelledAfterAbort);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "serializes and restores a model for workflow boundaries",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Serializes_and_restores_a_model_for_workflow_boundaries()
    {
        var original = new TypeSafeAiDecisionModel(
            "jev-latest",
            new TypeSafeAiDecisionModelConfig
            {
                Provider = "typesafe.decision",
                BaseUrl = "https://api.typesafe.ai/v1",
                Headers = _ =>
                    Task.FromResult<IReadOnlyDictionary<string, string?>>(
                        new Dictionary<string, string?>
                        {
                            ["Authorization"] = "Bearer restored-key",
                        }
                    ),
                HttpClient = new HttpClient(Server()),
            }
        );
        var serialized = original.Serialize();
        Assert.False(serialized.Config.ContainsKey("fetch"));
        Assert.False(serialized.Config.ContainsKey("httpClient"));
        var server = Server();
        var restored = TypeSafeAiDecisionModel.Deserialize(serialized, new HttpClient(server));
        await restored.DoDecideAsync(Call(), CancellationToken.None);
        Assert.Equal("Bearer restored-key", server.Calls[0].Headers["authorization"]);
        Assert.Equal(
            new[] { "choice", "score", "boolean", "box" },
            restored.SupportedQuestionTypes
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "restores authentication from the environment when no headers are serialized",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Restores_authentication_from_the_environment_when_no_headers_are_serialized()
    {
        var server = Server();
        var previous = Environment.GetEnvironmentVariable(
            TypeSafeAiProvider.ApiKeyEnvironmentVariable
        );
        Environment.SetEnvironmentVariable(
            TypeSafeAiProvider.ApiKeyEnvironmentVariable,
            "workflow-key"
        );
        try
        {
            var restored = TypeSafeAiDecisionModel.Deserialize(
                new SerializedModelOptions(
                    "jev-latest",
                    new Dictionary<string, object?>
                    {
                        ["provider"] = "typesafe.decision",
                        ["baseURL"] = "https://api.typesafe.ai/v1",
                    }
                ),
                new HttpClient(server)
            );
            await restored.DoDecideAsync(Call(), CancellationToken.None);
        }
        finally
        {
            Environment.SetEnvironmentVariable(
                TypeSafeAiProvider.ApiKeyEnvironmentVariable,
                previous
            );
        }

        Assert.Equal("Bearer workflow-key", server.Calls[0].Headers["authorization"]);
    }

    private static void AssertProbabilities(
        Dictionary<string, double> expected,
        IReadOnlyDictionary<string, double>? actual
    )
    {
        Assert.NotNull(actual);
        Assert.Equal(expected.Count, actual!.Count);
        foreach (var pair in expected)
        {
            Assert.Equal(pair.Value, actual[pair.Key]);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [UpstreamTest(
        Prefix + "sends box questions and enables the images header (image: %s)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Sends_box_questions_and_enables_the_images_header(bool withImage)
    {
        var server = Server();
        var response = JsonNode.Parse(NativeResponseJson)!.AsObject();
        response["answers"]!["target"] = JsonNode.Parse(
            "{\"type\":\"box\",\"box\":{\"top\":0.25,\"bottom\":0.82,\"left\":0.44,\"right\":0.84},\"confidence\":0.92}"
        );
        server.ResponseBody = response.ToJsonString();
        var questions = Questions();
        questions["target"] = Q("box", "The mug");
        var model = CreateProvider(server).DecisionModel("jev-latest");
        var state = withImage ? new List<object?> { FilePart("image/png", "AQID") } : null;
        var result = await model.DoDecideAsync(Call(questions, state), CancellationToken.None);
        Assert.Contains("box", model.SupportedQuestionTypes);
        var box = result.Answers["target"].Box!;
        Assert.Equal("box", result.Answers["target"].Type);
        Assert.Equal((0.25, 0.82, 0.44, 0.84), (box.Top, box.Bottom, box.Left, box.Right));
        Assert.Equal(
            0.92,
            result
                .ProviderMetadata!.Value.GetProperty("typesafe")
                .GetProperty("confidence")
                .GetProperty("target")
                .GetDouble()
        );
        var call = Assert.Single(server.Calls);
        Assert.Equal("true", call.Headers["typesafe-danger-zone-images"]);
        var body = withImage
            ? JsonNode.Parse(call.Form.Single(part => part.Name == "request").Text)!
            : JsonNode.Parse(call.Body)!;
        var target = body["questions"]!["target"]!.AsObject();
        Assert.Equal(2, target.Count);
        Assert.Equal("box", target["type"]!.GetValue<string>());
        Assert.Equal("The mug", target["instructions"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "warns about unsupported maxOutputTokens without sending it",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Warns_about_unsupported_maxOutputTokens_without_sending_it()
    {
        var server = Server();
        var model = CreateProvider(server).DecisionModel("jev-latest");
        var result = await model.DoDecideAsync(Call(maxOutputTokens: 512), CancellationToken.None);
        var warning = Assert.Single(result.Warnings);
        Assert.Equal("unsupported", warning.Type);
        Assert.Equal("maxOutputTokens", warning.Feature);
        var body = JsonNode.Parse(Assert.Single(server.Calls).Body);
        Assert.True(JsonNode.DeepEquals(NativeRequest, body), body?.ToJsonString());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("none")]
    [InlineData("provider-default")]
    [InlineData("high")]
    [UpstreamTest(
        Prefix + "warns about unsupported reasoning without sending it: %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Warns_about_unsupported_reasoning_without_sending_it(string? reasoning)
    {
        var server = Server();
        var model = CreateProvider(server).DecisionModel("jev-latest");
        var result = await model.DoDecideAsync(Call(reasoning: reasoning), CancellationToken.None);
        if (reasoning == null)
        {
            Assert.Empty(result.Warnings);
        }
        else
        {
            var warning = Assert.Single(result.Warnings);
            Assert.Equal("unsupported", warning.Type);
            Assert.Equal("reasoning", warning.Feature);
        }

        var body = JsonNode.Parse(Assert.Single(server.Calls).Body);
        Assert.True(JsonNode.DeepEquals(NativeRequest, body), body?.ToJsonString());
    }

    private sealed class CancellingHandler : HttpMessageHandler
    {
        private readonly CancellationTokenSource _controller;

        public CancellingHandler(CancellationTokenSource controller)
        {
            _controller = controller;
        }

        public int Calls { get; private set; }

        public bool TokenCanBeCanceled { get; private set; }

        public bool TokenCancelledAfterAbort { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            Calls++;
            TokenCanBeCanceled = cancellationToken.CanBeCanceled;
            _controller.Cancel();
            TokenCancelledAfterAbort = cancellationToken.IsCancellationRequested;
            throw new OperationCanceledException("cancelled", cancellationToken);
        }
    }
}
