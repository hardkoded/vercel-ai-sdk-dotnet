// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;
using ProviderGeneratedImage = Vercel.AI.Provider.GeneratedImage;

namespace Vercel.AI.KlingAI;

/// <summary>
/// KlingAI image model (Kling Image 4.0). It submits a task, polls <c>GET /tasks</c> and downloads the images.
/// Maps to <c>KlingAIImageModel</c>.
/// </summary>
public sealed class KlingAIImageModel : IImageModel, IImageCaller
{
    private const int DefaultPollIntervalMs = 2000;
    private const int DefaultPollTimeoutMs = 300_000;

    private static readonly HashSet<string> s_supportedAspectRatios = new(StringComparer.Ordinal)
    {
        "16:9",
        "9:16",
        "1:1",
        "4:3",
        "3:4",
        "3:2",
        "2:3",
        "21:9",
        "auto",
    };

    private readonly KlingAIProvider _provider;
    private readonly Func<DateTimeOffset> _clock;

    /// <summary>Creates a model. <paramref name="clock"/> sets the response timestamp.</summary>
    public KlingAIImageModel(
        KlingAIProvider provider,
        string modelId,
        Func<DateTimeOffset>? clock = null
    )
    {
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
        ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
        _clock = clock ?? (() => DateTimeOffset.UtcNow);
    }

    /// <summary>Specification version. Maps to <c>specificationVersion</c>.</summary>
    public string SpecificationVersion => "v4";

    /// <inheritdoc />
    public string Provider => "klingai.image";

    /// <inheritdoc />
    public string ModelId { get; }

    /// <summary>Images per call. Maps to <c>maxImagesPerCall</c>.</summary>
    public int? MaxImagesPerCall =>
        KlingAIModelCatalog.GetKlingAIImageModelEntry().Capabilities.Image!.MaxImagesPerCall;

    /// <summary>True: the model takes reference images. Maps to <c>supportsFileInputs</c>.</summary>
    public bool? SupportsFileInputs => true;

    /// <summary>False: the model takes no mask. Maps to <c>supportsMaskInputs</c>.</summary>
    public bool? SupportsMaskInputs => false;

    /// <inheritdoc />
    public Task<bool?> ResolveSupportsFileInputsAsync(CancellationToken cancellationToken) =>
        Task.FromResult(SupportsFileInputs);

    /// <inheritdoc />
    public Task<bool?> ResolveSupportsMaskInputsAsync(CancellationToken cancellationToken) =>
        Task.FromResult(SupportsMaskInputs);

    /// <inheritdoc />
    public Task<int?> ResolveMaxImagesPerCallAsync(CancellationToken cancellationToken) =>
        Task.FromResult(MaxImagesPerCall);

    /// <inheritdoc />
    public async Task<ImageGenerationResult> DoGenerateAsync(
        ImageCallOptions options,
        CancellationToken cancellationToken
    )
    {
        options = options ?? throw new ArgumentNullException(nameof(options));
        var result = await DoGenerateAsync(
                options.ToModelCall(cancellationToken),
                cancellationToken
            )
            .ConfigureAwait(false);
        var images = result
            .Images.Select(image =>
            {
                var data = (byte[])image!;
                return new ProviderGeneratedImage(
                    MediaTypes.DetectMediaType(data, "image") ?? "image/png",
                    data,
                    null
                );
            })
            .ToList();
        return new ImageGenerationResult(
            images,
            result.Warnings.Select(warning => warning.ToCallWarning()).ToList(),
            new ImageResponseInfo(
                new DateTimeOffset(result.Response.Timestamp ?? DateTime.UtcNow),
                result.Response.ModelId,
                result.Response.Headers
            ),
            providerMetadata: result.ProviderMetadata
        );
    }

    /// <inheritdoc />
    public async Task<ImageModelResult> DoGenerateAsync(
        ImageModelCall options,
        CancellationToken cancellationToken
    )
    {
        options = options ?? throw new ArgumentNullException(nameof(options));
        var timestamp = _clock();
        var warnings = new List<OperationWarning>();

        if (options.Mask != null)
        {
            throw new UnsupportedFunctionalityException(
                "KlingAI image masks",
                "'KlingAI image masks' functionality not supported."
            );
        }

        if (options.Size != null)
        {
            warnings.Add(
                OperationWarning.Unsupported(
                    "size",
                    "KlingAI image models do not support the size option. Use aspectRatio and providerOptions.klingai.resolution instead."
                )
            );
        }

        if (options.Seed != null)
        {
            warnings.Add(
                OperationWarning.Unsupported(
                    "seed",
                    "KlingAI image models do not support seed for deterministic generation."
                )
            );
        }

        var klingaiOptions = KlingAIImageModelOptions.Read(options.ProviderOptions);

        if (string.IsNullOrWhiteSpace(options.Prompt))
        {
            throw new AiSdkException("KlingAI image generation requires a non-empty prompt.");
        }

        var contents = new JsonArray
        {
            new JsonObject { ["type"] = "prompt", ["text"] = options.Prompt },
        };

        var inputFiles = options.Files ?? [];
        for (var index = 0; index < inputFiles.Count; index++)
        {
            var file = inputFiles[index];
            var fileProviderId =
                file.ProviderOptions != null
                && file.ProviderOptions.TryGetValue(KlingAIProvider.ProviderId, out var fileOptions)
                && fileOptions.ValueKind == JsonValueKind.Object
                && fileOptions.TryGetProperty("id", out var fileId)
                && fileId.ValueKind == JsonValueKind.String
                    ? fileId.GetString()
                    : null;
            var id = (
                klingaiOptions?.FileIds is { } fileIds && index < fileIds.Count
                    ? fileIds[index]
                    : null
            )
                ?? fileProviderId
                ?? "image_" + (index + 1).ToString(CultureInfo.InvariantCulture);
            contents.Add(
                new JsonObject
                {
                    ["type"] = "refer_image",
                    ["url"] = KlingAIV4Tasks.FileToKlingBase64OrUrl(file),
                    ["id"] = id,
                }
            );
        }

        var elements = klingaiOptions?.Elements ?? [];
        foreach (var element in elements)
        {
            contents.Add(
                new JsonObject
                {
                    ["type"] = "element",
                    ["element_id"] = element.ElementId,
                    ["id"] = element.Id,
                }
            );
        }

        var resolvedAspectRatio = klingaiOptions?.AspectRatio;
        if (resolvedAspectRatio == null && options.AspectRatio != null)
        {
            var normalized = options.AspectRatio == "7:3" ? "21:9" : options.AspectRatio;
            if (s_supportedAspectRatios.Contains(normalized))
            {
                resolvedAspectRatio = normalized;
            }
            else
            {
                warnings.Add(
                    OperationWarning.Unsupported(
                        "aspectRatio",
                        "KlingAI image generation does not support aspect ratio "
                            + options.AspectRatio
                            + ". Using the default auto aspect ratio."
                    )
                );
            }
        }

        var settings = new JsonObject();
        var resultType = klingaiOptions?.ResultType;
        if (resultType != null)
        {
            settings["result_type"] = resultType;
        }

        if (resultType == "series")
        {
            if (klingaiOptions?.SeriesAmount is { } seriesAmount)
            {
                settings["series_amount"] = JsonNode.Parse(seriesAmount.GetRawText());
            }

            if (options.N > 1)
            {
                warnings.Add(
                    OperationWarning.Unsupported(
                        "n",
                        "n is ignored when providerOptions.klingai.resultType is \"series\". Use seriesAmount instead."
                    )
                );
            }
        }
        else
        {
            settings["n"] = options.N;
        }

        if (klingaiOptions?.Resolution != null)
        {
            settings["resolution"] = klingaiOptions.Resolution;
        }

        if (resolvedAspectRatio != null)
        {
            settings["aspect_ratio"] = resolvedAspectRatio;
        }

        var requestOptions = new JsonObject();
        if (klingaiOptions?.CallbackUrl != null)
        {
            requestOptions["callback_url"] = klingaiOptions.CallbackUrl;
        }

        if (klingaiOptions?.ExternalTaskId != null)
        {
            requestOptions["external_task_id"] = klingaiOptions.ExternalTaskId;
        }

        if (klingaiOptions?.WatermarkEnabled is { } watermarkEnabled)
        {
            requestOptions["watermark_info"] = new JsonObject { ["enabled"] = watermarkEnabled };
        }

        var body = new JsonObject { ["contents"] = contents };
        if (settings.Count > 0)
        {
            body["settings"] = settings;
        }

        if (requestOptions.Count > 0)
        {
            body["options"] = requestOptions;
        }

        var apiModelName = KlingAIModelCatalog.GetKlingAIImageApiModelName(ModelId);
        var callHeaders = options.Headers;
        var requestHeaders = ProviderExchange.Merge(
            await _provider
                .CreateHeadersAsync(apiKeyOnly: true, cancellationToken)
                .ConfigureAwait(false),
            callHeaders
        );

        ProviderExchangeResult created;
        try
        {
            created = await ProviderExchange
                .SendAsync(
                    _provider._httpClient,
                    HttpMethod.Post,
                    ApiKeys.Combine(
                        _provider.Options.BaseUrl,
                        "/image-generation/" + PathSegments.Encode(apiModelName)
                    ),
                    ProviderExchange.Json(body.ToJsonString()),
                    requestHeaders,
                    cancellationToken
                )
                .ConfigureAwait(false);
        }
        catch (ApiException exception)
            when (KlingAIError.ErrorMessage(exception.ResponseBody) is { } message)
        {
            throw ProviderHttp.MapStatus(exception.StatusCode, message, exception.ResponseBody);
        }

        var createResponse = KlingAIV4Tasks.ParseCreateTaskResponse(created.Body);
        if (createResponse.Code != 0)
        {
            throw new AiSdkException(
                "KlingAI image generation failed (code "
                    + createResponse.Code.ToString(CultureInfo.InvariantCulture)
                    + "): "
                    + createResponse.Message
            );
        }

        var taskId = createResponse.TaskId;
        if (string.IsNullOrEmpty(taskId))
        {
            throw new AiSdkException(
                "No task id returned from KlingAI API. Response: " + created.Body
            );
        }

        var pollIntervalMs = ClampMilliseconds(
            klingaiOptions?.PollIntervalMs ?? DefaultPollIntervalMs
        );
        var pollTimeoutMs = ClampMilliseconds(
            klingaiOptions?.PollTimeoutMs ?? DefaultPollTimeoutMs
        );

        KlingAIV4TaskItem? completedTask = null;
        IReadOnlyDictionary<string, string>? finalResponseHeaders = null;
        var missingTaskPolls = 0;

        using (var polling = new KlingAITimeoutAbortSignal(cancellationToken, pollTimeoutMs))
        {
            try
            {
                while (true)
                {
                    var query = await KlingAIV4Tasks
                        .QueryKlingV4TaskAsync(
                            _provider,
                            taskId!,
                            callHeaders,
                            polling.Token,
                            cancellationToken
                        )
                        .ConfigureAwait(false);

                    if (query.Response.Code != 0)
                    {
                        throw new AiSdkException(
                            "KlingAI image status query failed for task "
                                + taskId
                                + " (code "
                                + query.Response.Code.ToString(CultureInfo.InvariantCulture)
                                + "): "
                                + query.Response.Message
                        );
                    }

                    var task = query.Task;
                    if (task == null)
                    {
                        missingTaskPolls++;
                        if (missingTaskPolls >= KlingAIV4Tasks.MaxKlingMissingTaskPolls)
                        {
                            throw new AiSdkException(
                                "Task " + taskId + " not found in KlingAI image status response."
                            );
                        }

                        await Task.Delay(pollIntervalMs, polling.Token).ConfigureAwait(false);
                        continue;
                    }

                    missingTaskPolls = 0;

                    if (task.Status == "succeeded")
                    {
                        completedTask = task;
                        finalResponseHeaders = query.ResponseHeaders;
                        break;
                    }

                    if (task.Status == "failed")
                    {
                        throw new AiSdkException(
                            "Image generation failed for task "
                                + taskId
                                + ": "
                                + (
                                    string.IsNullOrEmpty(task.Message)
                                        ? "Unknown error"
                                        : task.Message
                                )
                        );
                    }

                    if (!KlingAIV4Tasks.KlingV4PendingStatuses.Contains(task.Status))
                    {
                        throw new AiSdkException(
                            "Unexpected status \""
                                + task.Status
                                + "\" for KlingAI image task "
                                + taskId
                                + "."
                        );
                    }

                    await Task.Delay(pollIntervalMs, polling.Token).ConfigureAwait(false);
                }
            }
            catch (Exception error)
                when (polling.DidTimeout
                    && !cancellationToken.IsCancellationRequested
                    && KlingAIV4Tasks.IsKlingAbortError(error)
                )
            {
                throw new AiSdkException(
                    "KlingAI image generation task "
                        + taskId
                        + " timed out after "
                        + pollTimeoutMs.ToString(CultureInfo.InvariantCulture)
                        + "ms.",
                    error
                );
            }
        }

        var imageOutputs = (completedTask?.Outputs ?? [])
            .Where(output => output.Type == "image" && !string.IsNullOrEmpty(output.Url))
            .ToList();
        if (imageOutputs.Count == 0)
        {
            throw new AiSdkException("No images in KlingAI task response for task " + taskId + ".");
        }

        var downloaded = await Task.WhenAll(
                imageOutputs.Select(output =>
                    DownloadAsync(output.Url!, requestHeaders, cancellationToken)
                )
            )
            .ConfigureAwait(false);

        var inputReferenceCount = inputFiles.Count + elements.Count;
        var billing = KlingAIV4Tasks.FormatKlingV4BillingMetadata(completedTask?.Billing);
        var metadata = new JsonObject { ["taskId"] = taskId };
        if (inputReferenceCount > 0)
        {
            metadata["inputReferenceCount"] = inputReferenceCount;
        }

        if (billing != null)
        {
            metadata["billing"] = billing.DeepClone();
        }

        var imageMetadata = new JsonArray();
        for (var index = 0; index < imageOutputs.Count; index++)
        {
            var output = imageOutputs[index];
            var entry = new JsonObject { ["url"] = output.Url };
            if (!string.IsNullOrEmpty(output.WatermarkUrl))
            {
                entry["watermarkUrl"] = output.WatermarkUrl;
            }

            if (!string.IsNullOrEmpty(output.GroupId))
            {
                entry["groupId"] = output.GroupId;
            }

            if (index == 0)
            {
                entry["taskId"] = taskId;
                if (inputReferenceCount > 0)
                {
                    entry["inputReferenceCount"] = inputReferenceCount;
                }

                if (billing != null)
                {
                    entry["billing"] = billing.DeepClone();
                }
            }

            imageMetadata.Add(entry);
        }

        metadata["images"] = imageMetadata;
        return new ImageModelResult(
            downloaded.Select(bytes => (object?)bytes).ToList(),
            warnings,
            providerMetadata: OperationJson.Parse(
                new JsonObject { ["klingai"] = metadata }.ToJsonString()
            ),
            response: new ProviderResponse(
                finalResponseHeaders,
                timestamp: timestamp.UtcDateTime,
                modelId: ModelId
            )
        );
    }

    // A positive option can be fractional or larger than an int. Task.Delay and CancelAfter take an int of at least 1.
    private static int ClampMilliseconds(double value) =>
        (int)Math.Min(Math.Max(Math.Ceiling(value), 1), int.MaxValue - 1);

    // The output URL comes from response text: it is validated, and a hop off the API origin gets no credentials.
    private async Task<byte[]> DownloadAsync(
        string url,
        IReadOnlyDictionary<string, string?> headers,
        CancellationToken cancellationToken
    )
    {
        var image = await ProviderExchange
            .GetResponseUrlAsync(
                _provider._httpClient,
                url,
                _provider.Options.BaseUrl,
                Download.ValidateDownloadUrl,
                null,
                cancellationToken,
                ProviderExchange.DownloadClient(_provider.Options),
                ProviderExchange.UserAgentOnly(headers),
                maxBytes: KlingAIV4Tasks.MaxKlingImageDownloadBytes
            )
            .ConfigureAwait(false);
        return image.Bytes;
    }
}
