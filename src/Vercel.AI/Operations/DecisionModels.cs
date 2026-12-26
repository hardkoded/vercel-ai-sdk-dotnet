// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Gateway;
using Vercel.AI.Provider;
using Vercel.AI.Util;

namespace Vercel.AI.Operations;

/// <summary>Resolves decision models, including string model ids. Maps to <c>resolveDecisionModel</c>.</summary>
public static class DecisionModels
{
    /// <summary>Message thrown when the default provider has no decision models.</summary>
    public const string MissingProviderMessage =
        "The default provider does not support decision models.";

    private static readonly Lazy<GatewayProvider> SharedGateway = new(() =>
        GatewayProvider.Create()
    );

    /// <summary>
    /// The global default provider (<c>AI_SDK_DEFAULT_PROVIDER</c>). A string model id is resolved through it. It must
    /// implement <see cref="IDecisionProvider"/>. When null, string ids go through Gateway.
    /// </summary>
    public static ProviderBase? DefaultProvider { get; set; }

    /// <summary>Creates the provider used when <see cref="DefaultProvider"/> is null. Null uses a shared <see cref="GatewayProvider"/>.</summary>
    public static Func<GatewayProvider>? GatewayFactory { get; set; }

    /// <summary>
    /// Resolves a decision model. <paramref name="model"/> wins when set. Otherwise <paramref name="modelId"/> goes through
    /// <see cref="DefaultProvider"/>, or Gateway when none is set.
    /// </summary>
    public static IDecisionCaller Resolve(IDecisionCaller? model, string? modelId)
    {
        if (model != null)
        {
            return Validate(model);
        }

        if (string.IsNullOrWhiteSpace(modelId))
        {
            throw new AiSdkException("Model or ModelId is required.");
        }

        var provider = DefaultProvider
            ?? (GatewayFactory != null ? GatewayFactory() : SharedGateway.Value);
        if (provider is not IDecisionProvider)
        {
            throw new InvalidOperationException(MissingProviderMessage);
        }

        return Validate(
            FromProvider(provider, modelId!)
                ?? throw new NoSuchModelError(modelId!, "decisionModel")
        );
    }

    // Null when the provider has no decision factory or returns no model.
    internal static IDecisionCaller? FromProvider(ProviderBase provider, string modelId)
    {
        return (provider as IDecisionProvider)?.DecisionModel(modelId);
    }

    // Maps to resolveDecisionModel for a model instance.
    internal static IDecisionCaller Validate(IDecisionCaller model)
    {
        return model.SpecificationVersion == "v4"
            ? model
            : throw new UnsupportedModelVersionException(
                model.SpecificationVersion,
                model.Provider,
                model.ModelId
            );
    }

    /// <summary>Message thrown when the default provider has no extraction models.</summary>
    public const string MissingExtractionProviderMessage =
        "The default provider does not support extraction models.";

    /// <summary>
    /// Maps to <c>resolveExtractionModel</c>. <paramref name="model"/> wins when set. Otherwise <paramref name="modelId"/> goes through
    /// <see cref="DefaultProvider"/>, or Gateway when none is set. A model that is not <c>v4</c> throws.
    /// </summary>
    public static IExtractionCaller ResolveExtractionModel(
        IExtractionCaller? model,
        string? modelId = null
    )
    {
        if (model is null)
        {
            if (string.IsNullOrWhiteSpace(modelId))
            {
                throw new InvalidArgumentException("model", null, "must be an extraction model");
            }

            var provider = DefaultProvider
                ?? (GatewayFactory != null ? GatewayFactory() : SharedGateway.Value);
            if (provider is not IExtractionProvider extraction)
            {
                throw new InvalidOperationException(MissingExtractionProviderMessage);
            }

            model = extraction.ExtractionModel(modelId!)
                ?? throw new NoSuchModelError(modelId!, "extractionModel");
        }

        return model.SpecificationVersion == "v4"
            ? model
            : throw new UnsupportedModelVersionException(
                model.SpecificationVersion,
                model.Provider,
                model.ModelId
            );
    }
}
