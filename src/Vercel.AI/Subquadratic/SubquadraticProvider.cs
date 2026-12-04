// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Microsoft.Extensions.DependencyInjection;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Subquadratic;

/// <summary>SubQ provider. It supports chat language models and experimental decision models. Maps to <c>createSubquadratic</c>.</summary>
public sealed class SubquadraticProvider : OpenAICompatibleProvider, Operations.IDecisionProvider
{
    /// <summary>Provider id.</summary>
    public const string ProviderId = "subquadratic";

    /// <summary>Default API origin. Upstream <c>defaultBaseURL</c>.</summary>
    public const string DefaultBaseUrl = "https://api.subq.ai/v1";

    /// <summary>Creates a provider. The API key is read when a model is used, not here.</summary>
    public SubquadraticProvider(HttpClient httpClient, OpenAICompatibleOptions? options = null)
        : base(Prepare(options), httpClient) { }

    /// <summary>Creates a provider.</summary>
    public static new SubquadraticProvider Create(
        OpenAICompatibleOptions? options = null,
        HttpMessageHandler? handler = null
    )
    {
        var client = handler is null
            ? new HttpClient()
            : new HttpClient(handler, disposeHandler: false);
        return new SubquadraticProvider(client, options);
    }

    /// <summary>Creates a chat model for text generation. The provider id is <c>subquadratic.chat</c>. Maps to <c>chatModel</c> and <c>languageModel</c>.</summary>
    public override ILanguageModel LanguageModel(string modelId) =>
        new SubquadraticChatLanguageModel(this, modelId);

    /// <summary>Creates an experimental decision model using the SubQ Decisions API. The provider id is <c>subquadratic.decision</c>. Maps to <c>decisionModel</c>.</summary>
    public DecisionSubquadraticModel DecisionModel(string modelId) =>
        new DecisionSubquadraticModel(this, modelId);

    Operations.IDecisionCaller? Operations.IDecisionProvider.DecisionModel(string modelId) =>
        DecisionModel(modelId);

    private static OpenAICompatibleOptions Prepare(OpenAICompatibleOptions? options)
    {
        options = options?.Copy() ?? new OpenAICompatibleOptions();
        options.ProviderName = ProviderId;
        options.BaseUrl =
            string.IsNullOrEmpty(options.BaseUrl) || options.BaseUrl == "https://api.openai.com/v1"
                ? DefaultBaseUrl
                : options.BaseUrl.TrimEnd('/');
        options.ApiKeyEnvironmentVariable = "SUBQUADRATIC_API_KEY";
        options.RequireApiKey = true;
        options.SupportsEmbeddings = false;
        options.SupportsImages = false;
        options.UserAgent = ProviderExchange.UserAgent("subquadratic");
        // Or stream_options.include_usage is omitted and streams report no usage.
        options.IncludeUsage = true;
        options.SupportsStructuredOutputs = SubquadraticModelCatalog.SupportsStructuredOutputs;
        options.MapReasoning = MapReasoning;
        options.TransformRequestBody =
            SubquadraticChatLanguageModel.TransformSubquadraticRequestBody;
        return options;
    }

    private static string? MapReasoning(
        string modelId,
        string reasoning,
        IList<CallWarning> warnings
    )
    {
        var mappingWarnings = new List<ModelWarning>();
        var effort = ReasoningMap.MapReasoningToProviderEffort(
            reasoning,
            SubquadraticModelCatalog.ReasoningEffortMap,
            mappingWarnings
        );
        foreach (var warning in mappingWarnings)
        {
            if (ReasoningMap.ToCallWarning(warning) is { } callWarning)
            {
                warnings.Add(callWarning);
            }
        }

        return effort;
    }
}

/// <summary>Registers SubQ.</summary>
public static class SubquadraticServiceCollectionExtensions
{
    /// <summary>Adds the provider.</summary>
    public static IServiceCollection AddSubquadratic(
        this IServiceCollection services,
        Action<OpenAICompatibleOptions>? configure = null
    )
    {
        services.AddHttpClient(SubquadraticProvider.ProviderId);
        services.AddSingleton(sp =>
        {
            var options = new OpenAICompatibleOptions();
            configure?.Invoke(options);
            return new SubquadraticProvider(
                sp.GetRequiredService<IHttpClientFactory>()
                    .CreateClient(SubquadraticProvider.ProviderId),
                options
            );
        });
        return services;
    }
}
