// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using ProviderGeneratedImage = Vercel.AI.Provider.GeneratedImage;

namespace Vercel.AI.ByteDance;

/// <summary>ByteDance Seedream image model. Input files turn a generation into an edit.</summary>
public sealed class ByteDanceImageModel : IImageModel
{
    private static readonly HashSet<string> HandledOptions = new(StringComparer.Ordinal)
    {
        "watermark",
        "outputFormat",
        "size",
        "sequentialImageGeneration",
        "maxImages",
        "optimizePromptMode",
    };

    // Upstream's byteDanceImageResponseSchema.
    private static readonly JsonNode ResponseSchema = JsonStrings.ParseLiteral(
        """
        {
          "type": "object",
          "required": ["data"],
          "properties": {
            "data": {
              "type": "array",
              "items": {
                "type": "object",
                "required": ["b64_json"],
                "properties": { "b64_json": { "type": "string" } }
              }
            },
            "usage": {
              "type": ["object", "null"],
              "properties": {
                "output_tokens": { "type": ["number", "null"] },
                "total_tokens": { "type": ["number", "null"] }
              }
            }
          }
        }
        """
    )!;

    // Upstream's byteDanceErrorSchema.
    private static readonly JsonNode ErrorSchema = JsonStrings.ParseLiteral(
        """
        {
          "type": "object",
          "properties": {
            "error": {
              "type": ["object", "null"],
              "required": ["message"],
              "properties": {
                "message": { "type": "string" },
                "code": { "type": ["string", "null"] }
              }
            },
            "message": { "type": ["string", "null"] }
          }
        }
        """
    )!;

    private static readonly ResponseHandler<Exception> ErrorResponseHandler =
        ResponseHandlers.CreateJsonErrorResponseHandler(ErrorSchema, ErrorToMessage);

    private readonly ByteDanceProvider _provider;
    private readonly Func<DateTimeOffset> _clock;

    /// <summary>Creates a model. <paramref name="clock"/> sets the response timestamp.</summary>
    public ByteDanceImageModel(
        ByteDanceProvider provider,
        string modelId,
        Func<DateTimeOffset>? clock = null
    )
    {
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
        ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
        _clock = clock ?? (() => DateTimeOffset.UtcNow);
    }

    /// <inheritdoc />
    public string Provider => "bytedance.image";

    /// <inheritdoc />
    public string ModelId { get; }

    /// <summary>The API has no output count, so each call returns one image.</summary>
    public int? MaxImagesPerCall => 1;

    /// <summary>True when the model takes input images, null when unknown. Maps to <c>supportsFileInputs</c>.</summary>
    public bool? SupportsFileInputs =>
        ModelId switch
        {
            "dola-seedream-5-0-pro-260628"
            or "seedream-5-0-260128"
            or "seedream-5-0-lite-260128"
            or "seedream-4-5-251128"
            or "seedream-4-0-250828" => true,
            _ => null,
        };

    /// <summary>False when the model takes input images but no mask, null when unknown. Maps to <c>supportsMaskInputs</c>.</summary>
    public bool? SupportsMaskInputs => SupportsFileInputs == true ? false : null;

    /// <inheritdoc />
    public Task<bool?> ResolveSupportsFileInputsAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult(SupportsFileInputs);
    }

    /// <inheritdoc />
    public Task<bool?> ResolveSupportsMaskInputsAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult(SupportsMaskInputs);
    }

    /// <inheritdoc />
    public Task<int?> ResolveMaxImagesPerCallAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult(MaxImagesPerCall);
    }

    /// <inheritdoc />
    public async Task<ImageModelResult> DoGenerateAsync(
        ImageModelCall call,
        CancellationToken cancellationToken
    )
    {
        call = call ?? throw new ArgumentNullException(nameof(call));
        var warnings = new List<OperationWarning>();
        if (call.AspectRatio != null)
        {
            warnings.Add(
                OperationWarning.Unsupported(
                    "aspectRatio",
                    "ByteDance does not support aspectRatio. Use `size` (e.g. \"2048x2048\" or a resolution level like \"2K\" via providerOptions) instead."
                )
            );
        }

        if (call.Seed != null)
        {
            warnings.Add(OperationWarning.Unsupported("seed"));
        }

        if (call.Mask != null)
        {
            warnings.Add(
                OperationWarning.Unsupported(
                    "mask",
                    "ByteDance Seedream does not support a separate mask. Provide edit instructions in the prompt, optionally with markings on the input image."
                )
            );
        }

        var timestamp = _clock();
        var byteDanceOptions = ByteDanceImageModelOptions.Parse(call.ProviderOptionsElement);
        var body = new JsonObject { ["model"] = ModelId, ["prompt"] = call.Prompt };
        if (call.Files is { Count: > 0 } files)
        {
            body["image"] =
                files.Count == 1
                    ? FileDataConversions.ConvertImageModelFileToDataUri(files[0])
                    : new JsonArray(
                        files
                            .Select(file =>
                                (JsonNode?)FileDataConversions.ConvertImageModelFileToDataUri(file)
                            )
                            .ToArray()
                    );
        }

        if (call.Size != null)
        {
            body["size"] = call.Size;
        }

        if (byteDanceOptions is { } options)
        {
            Copy(options, "watermark", body, "watermark");
            Copy(options, "outputFormat", body, "output_format");

            // A resolution level such as "2K" overrides the top-level pixel size.
            Copy(options, "size", body, "size");
            Copy(options, "sequentialImageGeneration", body, "sequential_image_generation");
            if (Value(options, "maxImages") is { } maxImages)
            {
                body["sequential_image_generation_options"] = new JsonObject
                {
                    ["max_images"] = maxImages,
                };
            }

            if (Value(options, "optimizePromptMode") is { } mode)
            {
                body["optimize_prompt_options"] = new JsonObject { ["mode"] = mode };
            }

            foreach (
                var option in options
                    .EnumerateObject()
                    .Where(option => !HandledOptions.Contains(option.Name))
            )
            {
                body[option.Name] = option.Value.ToNode();
            }
        }

        // Always ask for base64 so the SDK receives the image bytes.
        body["response_format"] = "b64_json";
        var url = ApiKeys.Combine(_provider.Options.BaseUrl, "/images/generations");
        var response = await ProviderExchange
            .SendAsync(
                _provider._httpClient,
                HttpMethod.Post,
                url,
                ProviderExchange.Json(body.StringifyJson()),
                ProviderExchange.Merge(
                    await _provider.CreateHeadersAsync(cancellationToken).ConfigureAwait(false),
                    call.Headers
                ),
                cancellationToken,
                errorResponseHandler: FailedResponseHandler,
                requestBodyValues: body
            )
            .ConfigureAwait(false);
        var root = ResponseHandlers.ParseJsonResponse(
            response.Body,
            response.StatusCode,
            url.AbsoluteUri,
            response.Headers,
            value =>
                JsonSchemaValidator.TryApply(
                    value,
                    ResponseSchema,
                    out var projected,
                    out var error
                )
                    ? projected
                    : throw new InvalidDataException(error),
            body
        );
        var images = root.GetProperty("data")
            .EnumerateArray()
            .Select(item => (object?)item.GetProperty("b64_json").GetStringValue())
            .ToList();
        OperationUsage? usage = null;
        if (
            root.TryGetProperty("usage", out var usageElement)
            && usageElement.ValueKind == JsonValueKind.Object
        )
        {
            // Ark reports no input tokens, and generated_images counts images, not tokens.
            usage = new OperationUsage(
                null,
                JsonValues.GetInt(usageElement, "output_tokens"),
                JsonValues.GetInt(usageElement, "total_tokens")
            );
        }

        return new ImageModelResult(
            images,
            warnings,
            usage,
            response: new ProviderResponse(
                response.Headers,
                timestamp: timestamp.UtcDateTime,
                modelId: ModelId
            )
        );
    }

    // Upstream's byteDanceFailedResponseHandler. The status still picks the exception type of the port.
    private static async Task<Exception> FailedResponseHandler(
        HttpResponseMessage response,
        string url,
        object? requestBodyValues,
        CancellationToken cancellationToken
    )
    {
        var error = (ApiException)
            await ErrorResponseHandler(response, url, requestBodyValues, cancellationToken)
                .ConfigureAwait(false);
        var typed = ProviderHttp.MapStatusWithHeaders(
            (int)response.StatusCode,
            error.Message,
            error.ResponseBody,
            error.ResponseHeaders,
            url,
            requestBodyValues
        );
        typed.SetErrorData(error.ErrorData);
        return typed;
    }

    // `data.error?.message ?? data.message ?? 'Unknown error'`
    private static string ErrorToMessage(JsonElement data)
    {
        if (data.TryGetProperty("error", out var error) && error.ValueKind == JsonValueKind.Object)
        {
            return error.GetProperty("message").GetStringValue()!;
        }

        return
            data.TryGetProperty("message", out var message)
            && message.ValueKind == JsonValueKind.String
            ? message.GetStringValue()!
            : "Unknown error";
    }

    private static Dictionary<string, string> MergedHeaders(
        ImageCallOptions options,
        IDictionary<string, string>? headers
    )
    {
        var merged = options.NonNullHeaders;
        foreach (var pair in headers ?? new Dictionary<string, string>())
        {
            merged[pair.Key] = pair.Value;
        }

        return merged;
    }

    internal async Task<ImageGenerationResult> GenerateAsync(
        ImageCallOptions options,
        IDictionary<string, string>? headers,
        CancellationToken cancellationToken
    )
    {
        options = options ?? throw new ArgumentNullException(nameof(options));
        var call = new ImageModelCall(
            options.Prompt,
            options.Files,
            options.Mask,
            options.Count,
            options.Size,
            options.AspectRatio,
            options.Seed,
            OperationJson.ToDictionary(options.ProviderOptionsElement),
            MergedHeaders(options, headers),
            cancellationToken
        );
        var result = await DoGenerateAsync(call, cancellationToken).ConfigureAwait(false);
        return new ImageGenerationResult(
            result
                .Images.Select(image =>
                {
                    var data = Convert.FromBase64String((string)image!);
                    return new ProviderGeneratedImage(
                        MediaTypes.DetectMediaType(data, "image") ?? "image/jpeg",
                        data,
                        null
                    );
                })
                .ToList(),
            result.Warnings.Select(warning => warning.ToCallWarning()).ToList()
        );
    }

    private static void Copy(JsonElement options, string name, JsonObject body, string field)
    {
        if (Value(options, name) is { } value)
        {
            body[field] = value;
        }
    }

    private static JsonNode? Value(JsonElement options, string name)
    {
        return options.TryGetProperty(name, out var value) && value.ValueKind != JsonValueKind.Null
            ? value.ToNode()
            : null;
    }
}
