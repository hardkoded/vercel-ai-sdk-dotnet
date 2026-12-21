// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.ResolveModel;

internal sealed class FakeEmbeddingModel(string provider, string modelId, string version = "v4")
    : IEmbeddingModel
{
    public string SpecificationVersion => version;

    public string Provider => provider;

    public string ModelId => modelId;

    public Task<EmbeddingResult> DoEmbedAsync(
        IReadOnlyList<string> values,
        IReadOnlyDictionary<string, System.Text.Json.JsonElement>? providerOptions,
        CancellationToken cancellationToken,
        int? dimensions = null,
        IReadOnlyDictionary<string, string?>? headers = null
    ) => throw new NotSupportedException();
}

internal sealed class FakeImageModel(string provider, string modelId) : IImageModel
{
    public string Provider => provider;

    public string ModelId => modelId;

    public int? MaxImagesPerCall => null;

    public bool? SupportsFileInputs => null;

    public bool? SupportsMaskInputs => null;

    public Task<bool?> ResolveSupportsFileInputsAsync(CancellationToken cancellationToken) =>
        Task.FromResult<bool?>(null);

    public Task<bool?> ResolveSupportsMaskInputsAsync(CancellationToken cancellationToken) =>
        Task.FromResult<bool?>(null);

    public Task<int?> ResolveMaxImagesPerCallAsync(CancellationToken cancellationToken) =>
        Task.FromResult<int?>(null);

    public Task<Vercel.AI.Operations.ImageModelResult> DoGenerateAsync(
        Vercel.AI.Operations.ImageModelCall call,
        CancellationToken cancellationToken
    ) => throw new NotSupportedException();
}

internal sealed class FakeSpeechModel(string provider, string modelId) : ISpeechModel
{
    public string Provider => provider;

    public string ModelId => modelId;

    public Task<Vercel.AI.Operations.SpeechModelResult> DoGenerateAsync(
        Vercel.AI.Operations.SpeechModelCall call,
        CancellationToken cancellationToken
    ) => throw new NotSupportedException();

    public Task<SpeechResult> DoGenerateAsync(
        SpeechCallOptions options,
        CancellationToken cancellationToken
    ) => throw new NotSupportedException();
}

internal sealed class FakeTranscriptionModel(string provider, string modelId) : ITranscriptionModel
{
    public string Provider => provider;

    public string ModelId => modelId;

    public Task<TranscriptionResult> DoTranscribeAsync(
        AudioInput audio,
        CancellationToken cancellationToken
    ) => throw new NotSupportedException();
}

internal sealed class FakeVideoModel(string provider, string modelId, string version = "v4")
    : IVideoModel
{
    public string SpecificationVersion => version;

    public string Provider => provider;

    public string ModelId => modelId;

    public Task<VideoResult> DoGenerateAsync(
        VideoCallOptions options,
        CancellationToken cancellationToken
    ) => throw new NotSupportedException();

    public int? MaxVideosPerCall => null;

    public Task<int?> ResolveMaxVideosPerCallAsync(CancellationToken cancellationToken) =>
        Task.FromResult(MaxVideosPerCall);

    public bool CanGenerate => false;

    public bool CanStart => false;

    public bool CanStatus => false;

    public bool CanWebhook => false;

    public Task<VideoModelResult> DoGenerateAsync(
        VideoModelCall call,
        CancellationToken cancellationToken
    ) => throw new NotSupportedException();

    public Task<VideoStartResult> DoStartAsync(
        VideoModelCall call,
        CancellationToken cancellationToken
    ) => throw new NotSupportedException();

    public Task<VideoStatusResult> DoStatusAsync(
        VideoModelCall call,
        CancellationToken cancellationToken
    ) => throw new NotSupportedException();

    public Task<VideoWebhook> HandleWebhookAsync(
        Func<Task<VideoWebhook>> webhook,
        CancellationToken cancellationToken
    ) => throw new NotSupportedException();
}

internal sealed class FakeRerankingModel(string provider, string modelId) : IRerankingModel
{
    public string Provider => provider;

    public string ModelId => modelId;

    public Task<Vercel.AI.Provider.RerankResult> DoRerankAsync(
        string query,
        IReadOnlyList<string> documents,
        int? topN,
        CancellationToken cancellationToken,
        IReadOnlyDictionary<string, string?>? headers = null,
        IReadOnlyDictionary<string, System.Text.Json.JsonElement>? providerOptions = null
    ) => throw new NotSupportedException();
}

/// <summary>A provider that only implements language models, like upstream's provider without <c>rerankingModel</c> or <c>videoModel</c>.</summary>
internal sealed class ProviderWithoutOptionalModels() : ProviderBase("no-optional-models")
{
    public override ILanguageModel LanguageModel(string modelId) =>
        throw new NotSupportedException();
}

/// <summary>Sets <see cref="DecisionModels.DefaultProvider"/> (<c>AI_SDK_DEFAULT_PROVIDER</c>) and restores it.</summary>
internal sealed class GlobalProviderScope : IDisposable
{
    private readonly ProviderBase? _previous = DecisionModels.DefaultProvider;
    private readonly Func<Vercel.AI.Gateway.GatewayProvider>? _previousFactory =
        DecisionModels.GatewayFactory;

    public GlobalProviderScope(ProviderBase? provider)
    {
        DecisionModels.DefaultProvider = provider;
        DecisionModels.GatewayFactory = null;
    }

    public void Dispose()
    {
        DecisionModels.DefaultProvider = _previous;
        DecisionModels.GatewayFactory = _previousFactory;
    }
}

/// <summary>Tests that touch the global default provider cannot run in parallel.</summary>
[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class GlobalProviderCollection
{
    public const string Name = "GlobalDefaultProvider";
}
