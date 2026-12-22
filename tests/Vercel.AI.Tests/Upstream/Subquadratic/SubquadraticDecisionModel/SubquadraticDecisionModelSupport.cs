// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Prompt;
using Vercel.AI.Subquadratic;
using static Vercel.AI.Tests.DecisionFixtures;
using SubquadraticChatLanguageModelType = Vercel.AI.Subquadratic.SubquadraticChatLanguageModel;
using SubquadraticProviderType = Vercel.AI.Subquadratic.SubquadraticProvider;

namespace Vercel.AI.Tests.Upstream.Subquadratic.SubquadraticDecisionModel;

/// <summary>Fixtures and helpers shared by the <c>subquadratic-decision-model.test.ts</c> port.</summary>
internal static class SubquadraticDecisionModelSupport
{
    internal static readonly byte[] Png = [0x89, 0x50, 0x4e, 0x47, 0x0d, 0x0a, 0x1a, 0x0a];

    /// <summary>The upstream <c>fixture</c>: <c>decisions.json</c>, captured from the live SubQ API.</summary>
    internal static JsonObject Fixture() => Load("decisions.json");

    /// <summary>The upstream <c>imageFixture</c>: <c>decisions-image.json</c>.</summary>
    internal static JsonObject ImageFixture() => Load("decisions-image.json");

    internal static string Message { get; } =
        "I was charged twice for my subscription this month and nobody has answered my emails for a week. Fix this now.";

    /// <summary>The upstream <c>options.questions</c>.</summary>
    internal static Dictionary<string, DecisionQuestion> Questions()
    {
        return new Dictionary<string, DecisionQuestion>
        {
            ["department"] = Department(),
            ["is_urgent"] = IsUrgent(),
            ["frustration"] = Frustration(),
        };
    }

    internal static DecisionQuestion Department()
    {
        return Q(
            "choice",
            "Which team should handle this?",
            new Dictionary<string, object?>
            {
                ["billing"] = "Payments, invoicing, refunds",
                ["technical"] = "Bugs, outages, integrations",
                ["sales"] = "Pricing, upgrades, new accounts",
            }
        );
    }

    internal static DecisionQuestion IsUrgent() => Q("boolean", "Does this convey urgency?");

    internal static DecisionQuestion Frustration()
    {
        return Q(
            "score",
            "How frustrated is the customer?",
            new List<object?> { "Calm", "Frustrated", "Very angry" }
        );
    }

    internal static IReadOnlyList<DecisionModelStatePart> DefaultState { get; } =
    [new DecisionModelTextPart(Message)];

    /// <summary>The upstream <c>options</c> plus overrides.</summary>
    internal static DecisionModelCall Call(
        IReadOnlyDictionary<string, DecisionQuestion>? questions = null,
        IReadOnlyList<DecisionModelStatePart>? state = null,
        string providerOptions = "{}",
        IReadOnlyDictionary<string, string>? headers = null,
        double? maxOutputTokens = null,
        string? reasoning = null
    )
    {
        using var document = JsonDocument.Parse(providerOptions);
        return new DecisionModelCall(
            state ?? DefaultState,
            questions ?? Questions(),
            OperationJson.ToDictionary(document.RootElement.Clone()),
            headers ?? new Dictionary<string, string>(),
            CancellationToken.None,
            maxOutputTokens,
            reasoning
        );
    }

    /// <summary>The upstream <c>setup</c>.</summary>
    internal static (
        SubquadraticProviderType Provider,
        DecisionSubquadraticModel Model,
        OpenAICapture Capture
    ) Setup(JsonNode? body = null, HttpStatusCode status = HttpStatusCode.OK)
    {
        var capture = new OpenAICapture
        {
            ResponseJson = (body ?? Fixture()).ToJsonString(),
            Status = status,
        };
        capture.ResponseHeaders["x-trace"] = "trace-1";
        var options = new OpenAICompatibleOptions
        {
            ApiKey = "test-key",
            BaseUrl = "https://example.com/v1/",
        };
        options.Headers["x-provider"] = "custom";
        options.Headers["shared"] = "provider";
        var provider = SubquadraticProviderType.Create(options, capture);
        return (provider, provider.DecisionModel("subq-snap-1.2"), capture);
    }

    internal static JsonObject RequestBody(OpenAICapture capture) =>
        (JsonObject)JsonNode.Parse(capture.Body)!;

    internal static DecisionModelFilePart Data(string mediaType, byte[] bytes)
    {
        return new DecisionModelFilePart(
            mediaType,
            new LanguageModelFilePart("data", mediaType) { Bytes = bytes }
        );
    }

    internal static DecisionModelFilePart Base64(string mediaType, string base64)
    {
        return new DecisionModelFilePart(
            mediaType,
            new LanguageModelFilePart("data", mediaType) { Base64 = base64 }
        );
    }

    internal static DecisionModelFilePart Url(string mediaType, string url)
    {
        return new DecisionModelFilePart(
            mediaType,
            new LanguageModelFilePart("url", mediaType) { Url = new Uri(url) }
        );
    }

    private static JsonObject Load(string name)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Subquadratic", name);
        return (JsonObject)JsonNode.Parse(File.ReadAllText(path))!;
    }
}
