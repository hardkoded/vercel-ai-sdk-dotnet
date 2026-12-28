// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Vercel.AI.Compaction;
using Vercel.AI.Gateway;
using Vercel.AI.GenerateObject;
using Vercel.AI.GenerateText;
using Vercel.AI.Prompt;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;
using ImageModelFile = Vercel.AI.Operations.ImageModelFile;

namespace Vercel.AI;

/// <summary>Telemetry hook invoked around generate and stream calls.</summary>
public interface IAiTelemetry
{
    /// <summary>Starts a span. Dispose it when the call finishes.</summary>
    IDisposable Begin(string operation, string modelId);

    /// <summary>Records the final finish reason on the span opened by <see cref="Begin"/>.</summary>
    void OnFinish(IDisposable span, FinishReason finishReason);

    /// <summary>Records token usage on the span opened by <see cref="Begin"/>.</summary>
    void OnUsage(IDisposable span, LanguageModelUsage usage);

    /// <summary>Records speech or transcription usage on the span opened by <see cref="Begin"/>.</summary>
    void OnUsage(IDisposable span, AudioUsage? usage);
}

/// <summary>Core AI SDK client. Maps to the <c>ai</c> package functions.</summary>
public interface IAiClient
{
    /// <summary>
    /// Generates text and runs tools. Without <see cref="GenerateTextOptions.Output"/>, the output is the text, like the default
    /// <c>Output.text()</c>. Maps to <c>generateText</c>.
    /// </summary>
    Task<GenerateTextResult<string>> GenerateTextAsync(
        GenerateTextOptions options,
        CancellationToken cancellationToken = default
    );

    /// <summary>Generates a typed object. Maps to the deprecated <c>generateObject</c>.</summary>
    Task<GenerateObjectResult<T>> GenerateObjectAsync<T>(
        GenerateObjectOptions<T> options,
        CancellationToken cancellationToken = default
    );

    /// <summary>Streams a typed object. Maps to the deprecated <c>streamObject</c>.</summary>
    StreamObjectResult<T> StreamObjectAsync<T>(
        StreamObjectOptions<T> options,
        CancellationToken cancellationToken = default
    );

    /// <summary>Streams text and runs tools. Maps to <c>streamText</c>.</summary>
    StreamTextResult StreamTextAsync(
        StreamTextOptions options,
        CancellationToken cancellationToken = default
    );

    /// <summary>Embeds one value. Maps to <c>embed</c>.</summary>
    Task<float[]> EmbedAsync(EmbedOptions options, CancellationToken cancellationToken = default);

    /// <summary>Embeds many values. Maps to <c>embedMany</c>.</summary>
    Task<EmbeddingResult> EmbedManyAsync(
        EmbedOptions options,
        CancellationToken cancellationToken = default
    );

    /// <summary>Reranks documents. Maps to <c>rerank</c>.</summary>
    Task<RerankResult> RerankAsync(
        RerankOptions options,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Generates images. Maps to <c>generateImage</c>: <see cref="GenerateImageOptions.Count"/> is split by the model's
    /// <c>maxImagesPerCall</c>, and a call that returns no images is retried unless the model marks it not retryable.
    /// When several calls are made, the result combines their images, warnings and usage, and its <c>Response</c> is
    /// that of the first call with an image. Provider metadata is merged as <c>generateImage</c> does: except for
    /// Gateway, only the <c>images</c> entries of each provider are kept.
    /// </summary>
    /// <exception cref="Vercel.AI.Operations.NoImageGeneratedException">No call produced an image.</exception>
    Task<ImageGenerationResult> GenerateImageAsync(
        GenerateImageOptions options,
        CancellationToken cancellationToken = default
    );

    /// <summary>Generates speech. Maps to <c>generateSpeech</c>.</summary>
    Task<SpeechResult> GenerateSpeechAsync(
        GenerateSpeechOptions options,
        CancellationToken cancellationToken = default
    );

    /// <summary>Transcribes audio. Maps to <c>transcribe</c>.</summary>
    Task<TranscriptionResult> TranscribeAsync(
        TranscribeOptions options,
        CancellationToken cancellationToken = default
    );

    /// <summary>Translates speech to text. Maps to <c>translate</c>.</summary>
    Task<TranscriptionResult> TranslateAsync(
        TranslateOptions options,
        CancellationToken cancellationToken = default
    );

    /// <summary>Generates video. Maps to <c>generateVideo</c>.</summary>
    Task<VideoResult> GenerateVideoAsync(
        GenerateVideoOptions options,
        CancellationToken cancellationToken = default
    );

    /// <summary>Scores a candidate against a rubric. Uses <see cref="EvaluateOptions.RubricModel"/> or a language model.</summary>
    Task<RubricResult> EvaluateAsync(
        EvaluateOptions options,
        CancellationToken cancellationToken = default
    );

    /// <summary>Uploads a file through <paramref name="store"/>.</summary>
    Task<UploadedFile> UploadFileAsync(
        IFileStore store,
        string fileName,
        byte[] data,
        string mediaType,
        CancellationToken cancellationToken = default
    );

    /// <summary>Uploads a skill through <paramref name="store"/>.</summary>
    Task<UploadedSkill> UploadSkillAsync(
        ISkillStore store,
        string name,
        string instructions,
        CancellationToken cancellationToken = default
    );
}

/// <summary>Default <see cref="IAiClient"/>. String model ids are resolved by the AI Gateway.</summary>
public sealed class AiClient : IAiClient
{
    private readonly GatewayProvider _gateway;
    private readonly IAiTelemetry? _telemetry;

    /// <summary>Creates a client.</summary>
    public AiClient(GatewayProvider gateway, IAiTelemetry? telemetry = null)
    {
        _gateway = gateway ?? throw new ArgumentNullException(nameof(gateway));
        _telemetry = telemetry;
    }

    /// <inheritdoc />
    public async Task<GenerateTextResult<string>> GenerateTextAsync(
        GenerateTextOptions options,
        CancellationToken cancellationToken = default
    )
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        var call = options.ShallowCopy();
        call.ResultFactory = result => new GenerateTextResult<string>(result, ReadOutputAsText);
        var result = await Generation
            .GenerateAsync(
                ResolveLanguage(call.Model, call.ModelId),
                call,
                _telemetry,
                cancellationToken
            )
            .ConfigureAwait(false);
        return (GenerateTextResult<string>)result;
    }

    // Upstream defaults output to Output.text(), so the output is typed as a string. Options.Output can still ask
    // for JSON, which this overload cannot type: give it back as JSON text.
    private static string? ReadOutputAsText(JsonElement output)
    {
        return output.ValueKind switch
        {
            JsonValueKind.String => output.GetStringValue(),
            JsonValueKind.Null or JsonValueKind.Undefined => null,
            _ => output.GetRawText(),
        };
    }

    /// <inheritdoc />
    public async Task<GenerateObjectResult<T>> GenerateObjectAsync<T>(
        GenerateObjectOptions<T> options,
        CancellationToken cancellationToken = default
    )
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        LogWarnings.Log(
            new LogWarningsOptions(
                new ModelWarning[]
                {
                    new DeprecatedWarning(
                        "generateObject",
                        "Use generateText with an output setting instead."
                    ),
                }
            )
        );

        GenerateObject.StreamObject.ValidateObjectGenerationInput(
            options.Output,
            options.Schema,
            options.SchemaName,
            options.SchemaDescription,
            options.EnumValues
        );

        var model = ResolveLanguage(options.Model, options.ModelId);
        var callId = options.GenerateId?.Invoke() ?? ProviderUtils.JsonValues.GenerateId("aiobj-");
        var telemetryDispatcher = TelemetryDispatcher.Create(options);
        try
        {
            var (schema, serializerOptions) = ObjectOutputStrategy.AsSchema<T>(
                options.Output,
                options.Schema,
                options.SerializerOptions
            );
            // Read once: an OnStart callback must not change what the model receives after the event reported it.
            var enumValues = options.EnumValues?.ToArray();
            if (options.OnStart != null || telemetryDispatcher.OnStart != null)
            {
                var startEvent = new GenerateObjectStartEvent(
                    callId,
                    model.Provider,
                    model.ModelId,
                    options.Prompt,
                    options.Messages
                )
                {
                    OperationId = "ai.generateObject",
                    System = options.Instructions,
                    MaxOutputTokens = options.MaxOutputTokens,
                    Temperature = options.Temperature,
                    TopP = options.TopP,
                    TopK = options.TopK,
                    PresencePenalty = options.PresencePenalty,
                    FrequencyPenalty = options.FrequencyPenalty,
                    Seed = options.Seed,
                    MaxRetries = Vercel.AI.Operations.OperationRetry.ResolveMaxRetries(
                        options.MaxRetries
                    ),
                    Headers = Generation.WithUserAgentHeader(options.Headers),
                    ProviderOptions = options.ProviderOptions,
                    Output = options.Output switch
                    {
                        StreamObjectOutput.Array => "array",
                        StreamObjectOutput.Enum => "enum",
                        StreamObjectOutput.NoSchema => "no-schema",
                        _ => "object",
                    },
                    // The schema sent to the model: array and enum output wrap it in an object.
                    Schema = ObjectOutputStrategy
                        .Create(options.Output, schema, enumValues)
                        .JsonSchema,
                    SchemaName = options.SchemaName,
                    SchemaDescription = options.SchemaDescription,
                };
                if (options.OnStart != null)
                {
                    await NotifyCallbackAsync(
                            () => options.OnStart(startEvent, cancellationToken),
                            cancellationToken
                        )
                        .ConfigureAwait(false);
                }

                if (telemetryDispatcher.OnStart is { } telemetryOnStart)
                {
                    await telemetryOnStart(startEvent, cancellationToken).ConfigureAwait(false);
                }
            }

            var generateOptions = new GenerateTextOptions
            {
                Model = options.Model,
                ModelId = options.ModelId,
                Instructions = options.Instructions,
                Prompt = options.Prompt,
                Messages = options.Messages,
                Output = options.Output switch
                {
                    StreamObjectOutput.Array => OutputSpec.Array(
                        schema!.Value,
                        name: options.SchemaName,
                        description: options.SchemaDescription,
                        transform: options.Transform
                    ),
                    StreamObjectOutput.Enum => OutputSpec.Choice(enumValues!),
                    StreamObjectOutput.NoSchema => OutputSpec.Json(),
                    _ => OutputSpec.Object(
                        schema!.Value,
                        options.SchemaName,
                        options.SchemaDescription,
                        options.Transform
                    ),
                },
                MaxOutputTokens = options.MaxOutputTokens,
                Temperature = options.Temperature,
                TopP = options.TopP,
                TopK = options.TopK,
                PresencePenalty = options.PresencePenalty,
                FrequencyPenalty = options.FrequencyPenalty,
                Seed = options.Seed,
                Reasoning = options.Reasoning,
                MaxRetries = options.MaxRetries,
                Timeout = options.Timeout,
                Headers = options.Headers,
                ProviderOptions = options.ProviderOptions,
                // generateObject always returns the response body.
                Include = new GenerateTextInclude { RequestBody = true, ResponseBody = true },
                RepairOutput = options.RepairText is { } repairText
                    ? (text, error, token) =>
                        repairText(new GenerateObjectRepairContext(text, error), token)
                    : null,
                GenerateObjectMode = true,
            };
            if (options.OnStepEnd != null || telemetryDispatcher.OnObjectStepEnd != null)
            {
                generateOptions.OnStepEnd = async (step, token) =>
                {
                    var stepEndEvent = new GenerateObjectStepEndEvent(
                        callId,
                        model.Provider,
                        model.ModelId,
                        step
                    );
                    if (options.OnStepEnd != null)
                    {
                        await NotifyCallbackAsync(
                                () => options.OnStepEnd(stepEndEvent, token),
                                token
                            )
                            .ConfigureAwait(false);
                    }

                    if (telemetryDispatcher.OnObjectStepEnd is { } telemetryOnStepEnd)
                    {
                        await telemetryOnStepEnd(stepEndEvent, token).ConfigureAwait(false);
                    }
                };
            }

            if (options.OnStepStart != null || telemetryDispatcher.OnObjectStepStart != null)
            {
                var promptMessages = await Vercel
                    .AI.Prompt.LanguageModelPrompts.ConvertToLanguageModelPromptAsync(
                        Generation.BuildPrompt(generateOptions),
                        model.SupportedUrls,
                        null,
                        cancellationToken,
                        model.Provider.Split('.')[0]
                    )
                    .ConfigureAwait(false);
                var stepStartEvent = new GenerateObjectStepStartEvent(
                    callId,
                    model.Provider,
                    model.ModelId
                )
                {
                    ProviderOptions = options.ProviderOptions,
                    Headers = Generation.WithUserAgentHeader(options.Headers),
                    PromptMessages = promptMessages,
                };
                if (options.OnStepStart != null)
                {
                    await NotifyCallbackAsync(
                            () => options.OnStepStart(stepStartEvent, cancellationToken),
                            cancellationToken
                        )
                        .ConfigureAwait(false);
                }

                if (telemetryDispatcher.OnObjectStepStart is { } telemetryOnStepStart)
                {
                    await telemetryOnStepStart(stepStartEvent, cancellationToken)
                        .ConfigureAwait(false);
                }
            }

            var generated = await Generation
                .GenerateAsync(model, generateOptions, _telemetry, cancellationToken)
                .ConfigureAwait(false);
            T? value;
            try
            {
#pragma warning disable RS0030 // JSON the SDK wrote.
                value = JsonSerializer.Deserialize<T>(
                    generated.Output!.Value.GetRawText(),
                    serializerOptions
                );
#pragma warning restore RS0030
            }
            catch (Exception error) when (error is JsonException or NotSupportedException)
            {
                throw new NoObjectGeneratedException(
                    "No object generated: response did not match schema.",
                    error,
                    generated.FinalStep.StructuredOutputText ?? generated.Text,
                    generated.Response,
                    generated.Usage,
                    generated.FinishReason
                );
            }

            if (value is null)
            {
                throw new NoObjectGeneratedException(
                    "No object generated: response did not match schema.",
                    null,
                    generated.FinalStep.StructuredOutputText ?? generated.Text,
                    generated.Response,
                    generated.Usage,
                    generated.FinishReason
                );
            }

            var result = new GenerateObjectResult<T>(value, generated, generated.Output!.Value);
            var endEvent = new GenerateObjectEndEvent<T>(
                callId,
                model.Provider,
                model.ModelId,
                result
            );
            if (options.OnFinish != null)
            {
                await NotifyCallbackAsync(
                        () => options.OnFinish(endEvent, cancellationToken),
                        cancellationToken
                    )
                    .ConfigureAwait(false);
            }

            if (telemetryDispatcher.OnEnd is { } telemetryOnEnd)
            {
                await telemetryOnEnd(endEvent, cancellationToken).ConfigureAwait(false);
            }

            return result;
        }
        catch (Exception error) when (!cancellationToken.IsCancellationRequested)
        {
            if (telemetryDispatcher.OnError is { } telemetryOnError)
            {
                await telemetryOnError(new TelemetryErrorEvent(callId, error), cancellationToken)
                    .ConfigureAwait(false);
            }

            var wrappedError = GatewayErrorWrappers.WrapGatewayError(error);
            if (!ReferenceEquals(wrappedError, error))
            {
                throw wrappedError;
            }

            throw;
        }
    }

    /// <inheritdoc />
    public StreamObjectResult<T> StreamObjectAsync<T>(
        StreamObjectOptions<T> options,
        CancellationToken cancellationToken = default
    )
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        return StreamObject.Start(
            ResolveLanguage(options.Model, options.ModelId),
            options,
            _telemetry,
            cancellationToken
        );
    }

    // The facade's calls retry as the upstream functions they map to do: prepareRetries with maxRetries.
    private static Task<T> WithRetriesAsync<T>(
        int? maxRetries,
        Func<CancellationToken, Task<T>> call,
        CancellationToken cancellationToken
    ) =>
        Vercel.AI.Operations.OperationRetry.ExecuteAsync(
            maxRetries,
            cancellationToken,
            null,
            call,
            null
        );

    private static async Task NotifyCallbackAsync(
        Func<Task> callback,
        CancellationToken cancellationToken
    )
    {
        try
        {
            await callback().ConfigureAwait(false);
        }
        catch (Exception) when (!cancellationToken.IsCancellationRequested) { }
    }

    /// <inheritdoc />
    public StreamTextResult StreamTextAsync(
        StreamTextOptions options,
        CancellationToken cancellationToken = default
    )
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        return Generation.Stream(
            ResolveLanguage(options.Model, options.ModelId),
            options,
            _telemetry,
            cancellationToken
        );
    }

    /// <summary>
    /// Generates text whose output is typed by <paramref name="output"/>. It replaces <see cref="GenerateTextOptions.Output"/>.
    /// Maps to <c>generateText</c> with <c>output</c>.
    /// </summary>
    public async Task<GenerateTextResult<TOutput>> GenerateTextAsync<TOutput>(
        GenerateTextOptions options,
        OutputSpec<TOutput> output,
        CancellationToken cancellationToken = default
    )
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        if (output is null)
        {
            throw new ArgumentNullException(nameof(output));
        }

        var call = options.ShallowCopy();
        call.Output = output;
        call.ResultFactory = result => new GenerateTextResult<TOutput>(result, output);
        var result = await Generation
            .GenerateAsync(
                ResolveLanguage(call.Model, call.ModelId),
                call,
                _telemetry,
                cancellationToken
            )
            .ConfigureAwait(false);
        return (GenerateTextResult<TOutput>)result;
    }

    /// <summary>
    /// Streams text whose output is typed by <paramref name="output"/>. It replaces <see cref="GenerateTextOptions.Output"/>.
    /// Maps to <c>streamText</c> with <c>output</c>.
    /// </summary>
    public StreamTextResult<TOutput> StreamTextAsync<TOutput>(
        StreamTextOptions options,
        OutputSpec<TOutput> output,
        CancellationToken cancellationToken = default
    )
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        if (output is null)
        {
            throw new ArgumentNullException(nameof(output));
        }

        var call = (StreamTextOptions)options.ShallowCopy();
        call.Output = output;
        return new StreamTextResult<TOutput>(StreamTextAsync(call, cancellationToken), output);
    }

    /// <summary>
    /// Streams text with a single consumer, without replay or final content members. It accepts the same options as
    /// <see cref="StreamTextAsync"/>. Maps to <c>streamTextLowMemory</c>.
    /// </summary>
    public StreamTextSingleConsumerResult StreamTextLowMemoryAsync(
        StreamTextOptions options,
        CancellationToken cancellationToken = default
    )
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        return new StreamTextSingleConsumerResult(
            Generation.Stream(
                ResolveLanguage(options.Model, options.ModelId),
                options,
                _telemetry,
                cancellationToken,
                singleConsumer: true
            )
        );
    }

    /// <inheritdoc />
    public async Task<float[]> EmbedAsync(
        EmbedOptions options,
        CancellationToken cancellationToken = default
    )
    {
        var result = await EmbedManyAsync(options, cancellationToken).ConfigureAwait(false);
        if (result.Embeddings.Count == 0)
        {
            throw new AiSdkException("The embedding model returned no vectors.");
        }

        return result.Embeddings[0];
    }

    /// <inheritdoc />
    public Task<EmbeddingResult> EmbedManyAsync(
        EmbedOptions options,
        CancellationToken cancellationToken = default
    )
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        Operations.Embed.ValidateEmbeddingDimensions(options.Dimensions);
        var model = ResolveModel.ResolveEmbeddingModel(options.Model, options.ModelId, _gateway);
        return WithRetriesAsync(
            options.MaxRetries,
            token =>
                model.DoEmbedAsync(
                    options.Values,
                    options.ProviderOptions,
                    token,
                    options.Dimensions,
                    options.Headers
                ),
            cancellationToken
        );
    }

    /// <inheritdoc />
    public Task<RerankResult> RerankAsync(
        RerankOptions options,
        CancellationToken cancellationToken = default
    )
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        var model = ResolveModel.ResolveRerankingModel(options.Model, options.ModelId, _gateway);
        return WithRetriesAsync(
            options.MaxRetries,
            token =>
                model.DoRerankAsync(
                    options.Query,
                    options.Documents,
                    options.TopN,
                    token,
                    options.Headers,
                    options.ProviderOptions
                ),
            cancellationToken
        );
    }

    /// <inheritdoc />
    public async Task<ImageGenerationResult> GenerateImageAsync(
        GenerateImageOptions options,
        CancellationToken cancellationToken = default
    )
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        var model = ResolveModel.ResolveImageModel(options.Model, options.ModelId, _gateway);
        // Read once, so a caller that reuses the options does not change a retry of this request.
        var request = new ImageCallOptions(options.Prompt)
        {
            Size = options.Size,
            AspectRatio = options.AspectRatio,
            Seed = options.Seed,
            Files = options.Files,
            Mask = options.Mask,
            ProviderOptions = options.ProviderOptions,
            Headers = Generation.WithUserAgentHeader(options.Headers),
        };
        var results = await Vercel
            .AI.Operations.GenerateImage.GenerateCallsAsync(
                model,
                options.Count,
                options.MaxImagesPerCall,
                options.MaxRetries,
                null,
                (count, token) =>
                    model.DoGenerateAsync(
                        new ImageCallOptions(request.Prompt)
                        {
                            Count = count,
                            Size = request.Size,
                            AspectRatio = request.AspectRatio,
                            Seed = request.Seed,
                            Files = request.Files,
                            Mask = request.Mask,
                            ProviderOptions = request.ProviderOptions,
                            Headers = request.Headers,
                        },
                        token
                    ),
                result => result.Images.Count == 0 && result.IsRetryable != false,
                cancellationToken
            )
            .ConfigureAwait(false);
        return Vercel.AI.Operations.GenerateImage.CombineResults(model, results);
    }

    /// <inheritdoc />
    public async Task<SpeechResult> GenerateSpeechAsync(
        GenerateSpeechOptions options,
        CancellationToken cancellationToken = default
    )
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        var model = ResolveModel.ResolveSpeechModel(options.Model, options.ModelId, _gateway);
        using var scope = _telemetry?.Begin("generateSpeech", model.ModelId);
        var call = new SpeechCallOptions(options.Text)
        {
            Voice = options.Voice,
            OutputFormat = options.OutputFormat,
            Instructions = options.Instructions,
            Speed = options.Speed,
            Language = options.Language,
            ProviderOptions = options.ProviderOptions,
            Headers = options.Headers,
        };
        var result = await WithRetriesAsync(
                options.MaxRetries,
                token => model.DoGenerateAsync(call, token),
                cancellationToken
            )
            .ConfigureAwait(false);
        if (_telemetry != null && scope != null)
        {
            _telemetry.OnUsage(scope, result.Usage);
        }

        return result;
    }

    /// <inheritdoc />
    public async Task<TranscriptionResult> TranscribeAsync(
        TranscribeOptions options,
        CancellationToken cancellationToken = default
    )
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        var model = ResolveModel.ResolveTranscriptionModel(
            options.Model,
            options.ModelId,
            _gateway
        );
        using var scope = _telemetry?.Begin("transcribe", model.ModelId);
        var result = await WithRetriesAsync(
                options.MaxRetries,
                token => model.DoTranscribeAsync(options.Audio, token),
                cancellationToken
            )
            .ConfigureAwait(false);
        if (_telemetry != null && scope != null)
        {
            _telemetry.OnUsage(scope, result.Usage);
        }

        return result;
    }

    /// <inheritdoc />
    public Task<TranscriptionResult> TranslateAsync(
        TranslateOptions options,
        CancellationToken cancellationToken = default
    )
    {
        if (options?.Model is null)
        {
            throw new AiSdkException("Translate requires a speech translation model.");
        }

        return WithRetriesAsync(
            options.MaxRetries,
            token => options.Model.DoTranslateAsync(options.Audio, token),
            cancellationToken
        );
    }

    /// <inheritdoc />
    public Task<VideoResult> GenerateVideoAsync(
        GenerateVideoOptions options,
        CancellationToken cancellationToken = default
    )
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        var model = ResolveModel.ResolveVideoModel(options.Model, options.ModelId, _gateway);
        var call = new VideoCallOptions(options.Prompt)
        {
            DurationSeconds = options.DurationSeconds,
        };
        return WithRetriesAsync(
            options.MaxRetries,
            token => model.DoGenerateAsync(call, token),
            cancellationToken
        );
    }

    /// <inheritdoc />
    public async Task<RubricResult> EvaluateAsync(
        EvaluateOptions options,
        CancellationToken cancellationToken = default
    )
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        if (options.RubricModel != null)
        {
            return await WithRetriesAsync(
                    options.MaxRetries,
                    token =>
                        options.RubricModel.DoEvaluateAsync(
                            options.Rubric,
                            options.Candidate,
                            token
                        ),
                    cancellationToken
                )
                .ConfigureAwait(false);
        }

        var generated = await GenerateTextAsync(
                new GenerateTextOptions
                {
                    Model = options.Model,
                    ModelId = options.ModelId,
                    MaxRetries = options.MaxRetries,
                    Instructions =
                        "Score the candidate against the rubric. Reply with JSON {\"score\": number, \"reason\": string}.",
                    Prompt = "Rubric:\n" + options.Rubric + "\n\nCandidate:\n" + options.Candidate,
                    Output = OutputSpec.Object(
                        "{\"type\":\"object\",\"properties\":{\"score\":{\"type\":\"number\"},\"reason\":{\"type\":\"string\"}},\"required\":[\"score\"]}"
                    ),
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        var score = 0d;
        string? reason = null;
        JsonElement? generatedOutput = ((GenerateTextResult)generated).Output;
        if (
            generatedOutput is { } output
            && output.TryGetProperty("score", out var scoreElement)
            && scoreElement.TryGetDouble(out var parsed)
        )
        {
            score = parsed;
        }

        if (
            generatedOutput is { } outputWithReason
            && outputWithReason.TryGetProperty("reason", out var reasonElement)
        )
        {
            reason = reasonElement.GetStringValue();
        }

        return new RubricResult(score, reason);
    }

    /// <inheritdoc />
    public Task<UploadedFile> UploadFileAsync(
        IFileStore store,
        string fileName,
        byte[] data,
        string mediaType,
        CancellationToken cancellationToken = default
    )
    {
        if (store is null)
        {
            throw new ArgumentNullException(nameof(store));
        }

        return store.UploadFileAsync(fileName, data, mediaType, cancellationToken);
    }

    /// <inheritdoc />
    public Task<UploadedSkill> UploadSkillAsync(
        ISkillStore store,
        string name,
        string instructions,
        CancellationToken cancellationToken = default
    )
    {
        if (store is null)
        {
            throw new ArgumentNullException(nameof(store));
        }

        return store.UploadSkillAsync(name, instructions, cancellationToken);
    }

    private ILanguageModel ResolveLanguage(ILanguageModel? model, string? modelId)
    {
        return ResolveModel.ResolveLanguageModel(model, modelId, _gateway);
    }
}

/// <summary>Embedding options.</summary>
public sealed class EmbedOptions
{
    /// <summary>Explicit embedding model.</summary>
    public IEmbeddingModel? Model { get; set; }

    /// <summary>Gateway embedding model id.</summary>
    public string? ModelId { get; set; }

    /// <summary>Values to embed.</summary>
    public IReadOnlyList<string> Values { get; set; } = Array.Empty<string>();

    /// <summary>Requested output dimensions. Must be a positive integer. Support depends on the model.</summary>
    public int? Dimensions { get; set; }

    /// <summary>Provider options keyed by provider id.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; set; }

    /// <summary>Headers for this call. They override the provider headers.</summary>
    public IReadOnlyDictionary<string, string?>? Headers { get; set; }

    /// <summary>
    /// Maximum number of retries. Set to 0 to disable retries. The default is 2. Maps to <c>maxRetries</c>.
    /// </summary>
    public int? MaxRetries { get; set; }
}

/// <summary>Rerank options.</summary>
public sealed class RerankOptions
{
    /// <summary>Reranking model.</summary>
    public IRerankingModel? Model { get; set; }

    /// <summary>Gateway reranking model id. Used when <see cref="Model"/> is not set.</summary>
    public string? ModelId { get; set; }

    /// <summary>Query.</summary>
    public string Query { get; set; } = string.Empty;

    /// <summary>Documents.</summary>
    public IReadOnlyList<string> Documents { get; set; } = Array.Empty<string>();

    /// <summary>Maximum results.</summary>
    public int? TopN { get; set; }

    /// <summary>Provider options, keyed by provider id (upstream <c>providerOptions</c>).</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; set; }

    /// <summary>Headers for this call. They override the provider headers.</summary>
    public IReadOnlyDictionary<string, string?>? Headers { get; set; }

    /// <summary>
    /// Maximum number of retries. Set to 0 to disable retries. The default is 2. Maps to <c>maxRetries</c>.
    /// </summary>
    public int? MaxRetries { get; set; }
}

/// <summary>Image generation options.</summary>
public sealed class GenerateImageOptions
{
    /// <summary>Explicit image model.</summary>
    public IImageModel? Model { get; set; }

    /// <summary>Gateway image model id.</summary>
    public string? ModelId { get; set; }

    /// <summary>Prompt.</summary>
    public string Prompt { get; set; } = string.Empty;

    /// <summary>Image count.</summary>
    public int Count { get; set; } = 1;

    /// <summary>
    /// Maximum number of images to generate in a single call. Null uses the model's limit. Maps to <c>maxImagesPerCall</c>.
    /// </summary>
    public int? MaxImagesPerCall { get; set; }

    /// <summary>Size.</summary>
    public string? Size { get; set; }

    /// <summary>Aspect ratio.</summary>
    public string? AspectRatio { get; set; }

    /// <summary>Seed. Models that do not support it add a warning.</summary>
    public int? Seed { get; set; }

    /// <summary>Input images for an edit.</summary>
    public IReadOnlyList<ImageModelFile>? Files { get; set; }

    /// <summary>Edit mask.</summary>
    public ImageModelFile? Mask { get; set; }

    /// <summary>Provider options, keyed by provider id.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; set; }

    /// <summary>Headers for this call. They override the provider headers.</summary>
    public IReadOnlyDictionary<string, string?>? Headers { get; set; }

    /// <summary>
    /// Maximum number of retries. Set to 0 to disable retries. The default is 2. Maps to <c>maxRetries</c>.
    /// </summary>
    public int? MaxRetries { get; set; }
}

/// <summary>Speech options.</summary>
public sealed class GenerateSpeechOptions
{
    /// <summary>Speech model.</summary>
    public ISpeechModel? Model { get; set; }

    /// <summary>Gateway speech model id. Used when <see cref="Model"/> is not set.</summary>
    public string? ModelId { get; set; }

    /// <summary>Text to speak.</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>Voice id.</summary>
    public string? Voice { get; set; }

    /// <summary>Desired output format such as <c>mp3</c> or <c>wav</c>.</summary>
    public string? OutputFormat { get; set; }

    /// <summary>Instructions for the speech generation.</summary>
    public string? Instructions { get; set; }

    /// <summary>Speed of the speech generation.</summary>
    public double? Speed { get; set; }

    /// <summary>ISO 639-1 language code, or <c>auto</c>. Provider support varies.</summary>
    public string? Language { get; set; }

    /// <summary>Additional provider-specific options, keyed by provider name.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; set; }

    /// <summary>Headers for this call. They override the provider headers.</summary>
    public IReadOnlyDictionary<string, string?>? Headers { get; set; }

    /// <summary>
    /// Maximum number of retries. Set to 0 to disable retries. The default is 2. Maps to <c>maxRetries</c>.
    /// </summary>
    public int? MaxRetries { get; set; }
}

/// <summary>Transcription options.</summary>
public sealed class TranscribeOptions
{
    /// <summary>Transcription model.</summary>
    public ITranscriptionModel? Model { get; set; }

    /// <summary>Gateway transcription model id. Used when <see cref="Model"/> is not set.</summary>
    public string? ModelId { get; set; }

    /// <summary>Audio.</summary>
    public AudioInput Audio { get; set; } = new(Array.Empty<byte>(), "audio/mpeg", null);

    /// <summary>
    /// Maximum number of retries. Set to 0 to disable retries. The default is 2. Maps to <c>maxRetries</c>.
    /// </summary>
    public int? MaxRetries { get; set; }
}

/// <summary>Speech translation options.</summary>
public sealed class TranslateOptions
{
    /// <summary>Speech translation model.</summary>
    public ISpeechTranslationModel? Model { get; set; }

    /// <summary>Audio.</summary>
    public AudioInput Audio { get; set; } = new(Array.Empty<byte>(), "audio/mpeg", null);

    /// <summary>
    /// Maximum number of retries. Set to 0 to disable retries. The default is 2. Maps to <c>maxRetries</c>.
    /// </summary>
    public int? MaxRetries { get; set; }
}

/// <summary>Video options.</summary>
public sealed class GenerateVideoOptions
{
    /// <summary>Video model.</summary>
    public IVideoModel? Model { get; set; }

    /// <summary>Gateway video model id. Used when <see cref="Model"/> is not set.</summary>
    public string? ModelId { get; set; }

    /// <summary>Prompt.</summary>
    public string Prompt { get; set; } = string.Empty;

    /// <summary>Duration hint.</summary>
    public int? DurationSeconds { get; set; }

    /// <summary>
    /// Maximum number of retries. Set to 0 to disable retries. The default is 2. Maps to <c>maxRetries</c>.
    /// </summary>
    public int? MaxRetries { get; set; }
}

/// <summary>Evaluation options.</summary>
public sealed class EvaluateOptions
{
    /// <summary>Dedicated rubric model.</summary>
    public IRubricModel? RubricModel { get; set; }

    /// <summary>Language model used when <see cref="RubricModel"/> is null.</summary>
    public ILanguageModel? Model { get; set; }

    /// <summary>Gateway model id used when no model instance is set.</summary>
    public string? ModelId { get; set; }

    /// <summary>Rubric.</summary>
    public string Rubric { get; set; } = string.Empty;

    /// <summary>Candidate text.</summary>
    public string Candidate { get; set; } = string.Empty;

    /// <summary>
    /// Maximum number of retries. Set to 0 to disable retries. The default is 2. Maps to <c>maxRetries</c>.
    /// </summary>
    public int? MaxRetries { get; set; }
}

/// <summary>Static entry points. String model ids use the AI Gateway and <c>AI_GATEWAY_API_KEY</c>.</summary>
public static class Ai
{
    private static readonly Lazy<AiClient> DefaultClient = new(() =>
        new AiClient(GatewayProvider.Create())
    );

    /// <summary>Generates text.</summary>
    public static Task<GenerateTextResult<string>> GenerateTextAsync(
        GenerateTextOptions options,
        CancellationToken cancellationToken = default
    )
    {
        return DefaultClient.Value.GenerateTextAsync(options, cancellationToken);
    }

    /// <summary>Generates text whose output is typed by <paramref name="output"/>.</summary>
    public static Task<GenerateTextResult<TOutput>> GenerateTextAsync<TOutput>(
        GenerateTextOptions options,
        OutputSpec<TOutput> output,
        CancellationToken cancellationToken = default
    )
    {
        return DefaultClient.Value.GenerateTextAsync(options, output, cancellationToken);
    }

    /// <summary>Streams text whose output is typed by <paramref name="output"/>.</summary>
    public static StreamTextResult<TOutput> StreamTextAsync<TOutput>(
        StreamTextOptions options,
        OutputSpec<TOutput> output,
        CancellationToken cancellationToken = default
    )
    {
        return DefaultClient.Value.StreamTextAsync(options, output, cancellationToken);
    }

    /// <summary>Streams text.</summary>
    public static StreamTextResult StreamTextAsync(
        StreamTextOptions options,
        CancellationToken cancellationToken = default
    )
    {
        return DefaultClient.Value.StreamTextAsync(options, cancellationToken);
    }

    /// <summary>Streams text with a single consumer, without replay. Maps to <c>streamTextLowMemory</c>.</summary>
    public static StreamTextSingleConsumerResult StreamTextLowMemoryAsync(
        StreamTextOptions options,
        CancellationToken cancellationToken = default
    )
    {
        return DefaultClient.Value.StreamTextLowMemoryAsync(options, cancellationToken);
    }

    /// <summary>Embeds one value.</summary>
    public static Task<float[]> EmbedAsync(
        EmbedOptions options,
        CancellationToken cancellationToken = default
    )
    {
        return DefaultClient.Value.EmbedAsync(options, cancellationToken);
    }

    /// <summary>Embeds many values.</summary>
    public static Task<EmbeddingResult> EmbedManyAsync(
        EmbedOptions options,
        CancellationToken cancellationToken = default
    )
    {
        return DefaultClient.Value.EmbedManyAsync(options, cancellationToken);
    }

    /// <summary>Prunes reasoning, tool calls, results, errors, and approvals from messages. Maps to <c>pruneMessages</c>.</summary>
    public static IReadOnlyList<ModelMessage> PruneMessages(PruneMessagesOptions options)
    {
        return MessagePruning.PruneMessages(options);
    }

    /// <summary>Validates that a message history is structurally sound and obeys tool-call, result, and approval pairing. Maps to <c>validateModelMessages</c>.</summary>
    public static ValidateModelMessagesResult ValidateModelMessages(
        ValidateModelMessagesOptions options
    )
    {
        return ModelMessageValidation.ValidateModelMessages(options);
    }

    /// <summary>Transforms <c>tool-result</c> outputs in messages without deleting tool exchanges. Maps to <c>mapToolResults</c>.</summary>
    public static IReadOnlyList<ModelMessage> MapToolResults(
        IReadOnlyList<ModelMessage> messages,
        Func<MapToolResultContext, ToolModelMessage?> transform
    )
    {
        return ToolResultMapping.MapToolResults(messages, transform);
    }

    /// <summary>Groups messages into atomic exchanges that must not be split apart. Maps to <c>groupMessageExchanges</c>.</summary>
    public static IReadOnlyList<MessageExchange> GroupMessageExchanges(
        IReadOnlyList<ModelMessage> messages
    )
    {
        return MessageExchanges.GroupMessageExchanges(messages);
    }

    /// <summary>Splits messages into system, custom, older, and recent messages along atomic exchange boundaries. Maps to <c>splitMessages</c>.</summary>
    public static SplitMessagesResult SplitMessages(SplitMessagesOptions options)
    {
        return MessageExchanges.SplitMessages(options);
    }

    /// <summary>Marks a message as a compaction summary. Maps to <c>markSummaryMessage</c>.</summary>
    public static TMessage MarkSummaryMessage<TMessage>(TMessage message)
        where TMessage : ModelMessage
    {
        return SummaryMessages.MarkSummaryMessage(message);
    }

    /// <summary>Creates a <c>user</c> message marked as a compaction summary. Maps to <c>createSummaryMessage</c>.</summary>
    public static UserModelMessage CreateSummaryMessage(string content)
    {
        return SummaryMessages.CreateSummaryMessage(content);
    }

    /// <summary>Returns true when a message is marked as a compaction summary. Maps to <c>isSummaryMessage</c>.</summary>
    public static bool IsSummaryMessage(ModelMessage message)
    {
        return SummaryMessages.IsSummaryMessage(message);
    }

    /// <summary>Extracts the latest marked summary message from a message list. Maps to <c>extractSummary</c>.</summary>
    public static ExtractSummaryResult<TMessage> ExtractSummary<TMessage>(
        IReadOnlyList<TMessage> messages
    )
        where TMessage : ModelMessage
    {
        return SummaryMessages.ExtractSummary(messages);
    }

    /// <summary>Creates an aggregator for provider-reported token usage across requests and steps. Maps to <c>tokenUsage</c>.</summary>
    public static TokenUsage TokenUsage(TokenUsageOptions? options = null)
    {
        return new TokenUsage(options);
    }

    /// <summary>Converts UI messages from a chat UI into model messages. Maps to <c>convertToModelMessages</c>.</summary>
    public static IReadOnlyList<ModelMessage> ConvertToModelMessages(
        IReadOnlyList<Ui.UIMessage> messages,
        Ui.ConvertToModelMessagesOptions? options = null
    )
    {
        return Ui.UIMessageConversion.ConvertToModelMessages(messages, options);
    }

    /// <summary>
    /// Validates a list of UI messages. Metadata, data parts, and tool parts are only validated if the corresponding schemas are
    /// provided. Maps to <c>validateUIMessages</c>.
    /// </summary>
    public static Task<IReadOnlyList<Ui.UIMessage>> ValidateUIMessagesAsync(
        Ui.ValidateUIMessagesOptions options
    )
    {
        return Ui.UIMessageValidation.ValidateUIMessagesAsync(options);
    }

    /// <summary>Validates UI messages like <see cref="ValidateUIMessagesAsync"/>, but returns the error instead of throwing. Maps to <c>safeValidateUIMessages</c>.</summary>
    public static Task<Ui.SafeValidateUIMessagesResult> SafeValidateUIMessagesAsync(
        Ui.ValidateUIMessagesOptions options
    )
    {
        return Ui.UIMessageValidation.SafeValidateUIMessagesAsync(options);
    }

    /// <summary>Validates an untrusted client-to-server WebSocket chat frame. Maps to <c>safeValidateWebSocketChatTransportRequest</c>.</summary>
    public static Task<Ui.SafeValidateWebSocketChatTransportRequestResult> SafeValidateWebSocketChatTransportRequestAsync(
        System.Text.Json.JsonElement value
    )
    {
        return Ui.WebSocketChatTransportJson.SafeValidateAsync(value);
    }

    /// <summary>Cosine similarity of two vectors.</summary>
    public static double CosineSimilarity(IReadOnlyList<float> left, IReadOnlyList<float> right)
    {
        if (left is null)
        {
            throw new ArgumentNullException(nameof(left));
        }

        if (right is null)
        {
            throw new ArgumentNullException(nameof(right));
        }

        if (left.Count != right.Count || left.Count == 0)
        {
            throw new ArgumentException("Vectors must be non-empty and the same length.");
        }

        double dot = 0;
        double leftNorm = 0;
        double rightNorm = 0;
        for (var i = 0; i < left.Count; i++)
        {
            dot += left[i] * right[i];
            leftNorm += left[i] * left[i];
            rightNorm += right[i] * right[i];
        }

        if (leftNorm == 0 || rightNorm == 0)
        {
            return 0;
        }

        return dot / (Math.Sqrt(leftNorm) * Math.Sqrt(rightNorm));
    }
}

/// <summary>Options for <see cref="AiSdkServiceCollectionExtensions.AddAiSdk"/>.</summary>
public sealed class AiSdkOptions
{
    /// <summary>Gateway API key. Falls back to <c>AI_GATEWAY_API_KEY</c>.</summary>
    public string? GatewayApiKey { get; set; }

    /// <summary>Gateway base URL.</summary>
    public string? GatewayBaseUrl { get; set; }
}

/// <summary>Dependency injection for <see cref="IAiClient"/>.</summary>
public static class AiSdkServiceCollectionExtensions
{
    /// <summary>Named HTTP client used by <see cref="AddAiSdk"/>.</summary>
    public const string HttpClientName = "Vercel.AI";

    /// <summary>Registers <see cref="IAiClient"/> and the Gateway HTTP client.</summary>
    public static IServiceCollection AddAiSdk(
        this IServiceCollection services,
        Action<AiSdkOptions>? configure = null
    )
    {
        if (services is null)
        {
            throw new ArgumentNullException(nameof(services));
        }

        services.AddHttpClient(HttpClientName);
        services.AddSingleton<IAiClient>(sp =>
        {
            var options = new AiSdkOptions();
            configure?.Invoke(options);
            var http = sp.GetRequiredService<IHttpClientFactory>().CreateClient(HttpClientName);
            var gatewayOptions = new GatewayOptions();
            if (!string.IsNullOrEmpty(options.GatewayApiKey))
            {
                gatewayOptions.ApiKey = options.GatewayApiKey;
            }

            if (!string.IsNullOrEmpty(options.GatewayBaseUrl))
            {
                gatewayOptions.BaseUrl = options.GatewayBaseUrl!;
            }

            return new AiClient(
                new GatewayProvider(gatewayOptions, http),
                sp.GetService<IAiTelemetry>()
            );
        });
        return services;
    }
}
