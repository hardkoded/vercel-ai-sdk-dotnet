// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.CompilerServices;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;

namespace Vercel.AI.Meta;

/// <summary>
/// Meta's Responses API follows the OpenAI Responses API. This model adapts the call options to where Meta differs and
/// leaves the request and response handling to the OpenAI Responses model, which reads and writes the <c>meta</c>
/// provider options and metadata. Maps to <c>MetaResponsesLanguageModel</c>.
/// </summary>
public sealed class MetaResponsesLanguageModel : ILanguageModel
{
    private readonly OpenAIResponsesLanguageModel _model;

    internal MetaResponsesLanguageModel(MetaProvider provider, string modelId)
    {
        ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
        _model = new OpenAIResponsesLanguageModel(provider, modelId, MetaProvider.ProviderId)
        {
            // Meta rejects requests that ask for encrypted reasoning and continue from a previous response.
            SupportsEncryptedReasoningWithPreviousResponseId = false,
        };
    }

    /// <inheritdoc />
    public string SpecificationVersion => "v4";

    /// <inheritdoc />
    public string Provider => _model.Provider;

    /// <inheritdoc />
    public string ModelId { get; }

    /// <inheritdoc />
    public IReadOnlyDictionary<string, string> SupportedUrls => _model.SupportedUrls;

    /// <inheritdoc />
    public async Task<LanguageModelGenerateResult> DoGenerateAsync(
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    )
    {
        var prepared = PrepareMetaResponsesCallOptions.Prepare(ModelId, options);

        var result = await _model
            .DoGenerateAsync(prepared.Options, cancellationToken)
            .ConfigureAwait(false);

        return prepared.Warnings.Count == 0
            ? result
            : result.WithWarnings([.. prepared.Warnings, .. result.Warnings]);
    }

    /// <inheritdoc />
    public async Task<LanguageModelStreamResult> DoStreamAsync(
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    )
    {
        var prepared = PrepareMetaResponsesCallOptions.Prepare(ModelId, options);

        var result = await _model
            .DoStreamAsync(prepared.Options, cancellationToken)
            .ConfigureAwait(false);

        if (prepared.Warnings.Count == 0)
        {
            return result;
        }

        result.Stream = AddWarningsAsync(result.Stream, prepared.Warnings, cancellationToken);
        return result;
    }

    private static async IAsyncEnumerable<LanguageModelStreamPart> AddWarningsAsync(
        IAsyncEnumerable<LanguageModelStreamPart> stream,
        IReadOnlyList<CallWarning> warnings,
        [EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        await foreach (var part in stream.WithCancellation(cancellationToken).ConfigureAwait(false))
        {
            yield return part is StreamStartStreamPart start
                ? new StreamStartStreamPart([.. warnings, .. start.Warnings])
                : part;
        }
    }
}
