// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Google;
using Vercel.AI.Operations;
using static Vercel.AI.Tests.DecisionFixtures;

namespace Vercel.AI.Tests.Upstream.Google.GoogleDecision;

/// <summary>Fixtures and helpers shared by the <c>google-decision.test.ts</c> port.</summary>
internal static class GoogleDecisionSupport
{
    internal static JsonObject Fixture()
    {
        return (JsonObject)
            JsonNode.Parse(
                File.ReadAllText(
                    Path.Combine(AppContext.BaseDirectory, "Fixtures", "google-decision.json")
                )
            )!;
    }

    internal static Dictionary<string, DecisionQuestion> Questions()
    {
        return new Dictionary<string, DecisionQuestion>
        {
            ["department"] = Q(
                "choice",
                "Pick the team.",
                new Dictionary<string, object?> { ["technical"] = "Bugs", ["billing"] = "Charges" }
            ),
            ["severity"] = Q(
                "score",
                new[] { "Rate severity." },
                new List<object?> { "Low", "Medium", "High" }
            ),
            ["requestsRefund"] = Q("boolean", "Is a refund requested?"),
        };
    }

    internal static DecisionModelCall Call(
        IReadOnlyDictionary<string, DecisionQuestion>? questions = null,
        string providerOptions = "{}",
        IReadOnlyDictionary<string, string>? headers = null,
        CancellationToken cancellationToken = default,
        IReadOnlyList<object?>? state = null,
        double? maxOutputTokens = null,
        string? reasoning = null
    )
    {
        using var document = JsonDocument.Parse(providerOptions);
        state ??= new List<object?>
        {
            new Dictionary<string, object?>
            {
                ["type"] = "json",
                ["value"] = new Dictionary<string, object?>
                {
                    ["message"] = "A billing issue with a workaround.",
                },
            },
        };
        return new DecisionModelCall(
            P(state),
            questions ?? Questions(),
            OperationJson.ToDictionary(document.RootElement.Clone()),
            headers ?? new Dictionary<string, string>(),
            cancellationToken,
            maxOutputTokens,
            reasoning
        );
    }

    internal static (GoogleProvider Provider, GoogleDecisionCapture Capture) SetupProvider(
        JsonNode? body = null,
        int status = 200
    )
    {
        var capture = new GoogleDecisionCapture
        {
            ResponseJson = (body ?? Fixture()).ToJsonString(),
            Status = (HttpStatusCode)status,
        };
        capture.ResponseHeaders["x-request-id"] = "req-test";
        var options = new GoogleOptions
        {
            ApiKey = "test-key",
            BaseUrl = "https://example.com/v1beta/",
        };

        options.Headers["x-provider"] = "configured";
        var provider = GoogleProvider.Create(options, capture);
        return (provider, capture);
    }

    internal static (GoogleDecisionModel Model, GoogleDecisionCapture Capture) Setup(
        JsonNode? body = null,
        int status = 200
    )
    {
        var (provider, capture) = SetupProvider(body, status);
        return (provider.DecisionModel("gemini-decision-1"), capture);
    }

    internal static JsonObject RequestBody(GoogleDecisionCapture capture)
    {
        return (JsonObject)JsonNode.Parse(capture.Body)!;
    }
}

/// <summary>Records one Google HTTP call and returns a scripted body.</summary>
internal sealed class GoogleDecisionCapture : HttpMessageHandler
{
    public int Calls { get; private set; }

    public string Uri { get; private set; } = string.Empty;

    public string Body { get; private set; } = string.Empty;

    public Dictionary<string, string> Headers { get; } = new(StringComparer.OrdinalIgnoreCase);

    public HttpStatusCode Status { get; set; } = HttpStatusCode.OK;

    public string ResponseJson { get; set; } = "{}";

    public Dictionary<string, string> ResponseHeaders { get; } =
        new(StringComparer.OrdinalIgnoreCase);

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        Calls++;
        Uri = request.RequestUri?.AbsoluteUri ?? string.Empty;
        Body = request.Content is null
            ? string.Empty
            : await request.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        Headers.Clear();
        foreach (var header in request.Headers)
        {
            Headers[header.Key] = string.Join(",", header.Value);
        }

        var response = new HttpResponseMessage(Status)
        {
            Content = new StringContent(ResponseJson, Encoding.UTF8, "application/json"),
        };
        foreach (var header in ResponseHeaders)
        {
            response.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }

        return response;
    }
}
