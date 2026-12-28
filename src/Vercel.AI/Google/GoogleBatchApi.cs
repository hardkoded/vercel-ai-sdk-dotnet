// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Google;

/// <summary>Gemini Batch API. Starts, reads, cancels, and lists batches and downloads their results.</summary>
public sealed class GoogleBatchApi : BatchResultsApiBase
{
    private const long BatchInputFileMaxBytes = 2L * 1024 * 1024 * 1024;
    private const int BatchInlineCreationMaxBytes = 20_000_000;

    // Upstream's supportedGoogleBatchContentTypes.
    private static readonly HashSet<string> SupportedContentTypes = new(StringComparer.Ordinal)
    {
        "text",
        "reasoning",
        "source",
        "tool-call",
        "tool-result",
    };

    private readonly GoogleProvider _provider;

    internal GoogleBatchApi(GoogleProvider provider)
    {
        _provider = provider;
    }

    /// <inheritdoc />
    public override string Provider => _provider.ModelProvider + ".batch";

    /// <inheritdoc />
    /// <remarks>Batch prompt conversion happens before the model is known, so only URL support shared by every batch model is advertised.</remarks>
    public override IReadOnlyDictionary<string, string> SupportedUrls =>
        _provider.GetSupportedUrls(null, false);

    /// <inheritdoc />
    public override bool CanCancel => true;

    /// <inheritdoc />
    public override bool CanList => true;

    /// <inheritdoc />
    public override async Task<BatchStartResult> DoStartAsync(
        BatchOperationCall call,
        CancellationToken cancellationToken
    )
    {
        var requests = call.Requests ?? Array.Empty<NormalizedBatchRequest>();
        AssertSupportedBatchRequests(requests);
        var modelId = GetGoogleBatchModelId(requests);
        var warnings = new List<BatchRequestWarning>();
        var displayName = "ai-sdk-batch-" + (_provider.Options.GenerateId ?? DefaultId)();
        var inlinedRequests = new List<JsonObject>();
        JsonObject BatchBody(JsonObject inputConfig)
        {
            var batch = new JsonObject { ["displayName"] = displayName };
            if (call.WebhookUrl != null)
            {
                batch["webhookConfig"] = new JsonObject
                {
                    ["uris"] = new JsonArray(JsonValue.Create(call.WebhookUrl)),
                };
            }

            batch["inputConfig"] = inputConfig;
            return new JsonObject { ["batch"] = batch };
        }

        var inlineInputBytes = Utf8Length(
            BatchBody(
                new JsonObject { ["requests"] = new JsonObject { ["requests"] = new JsonArray() } }
            )
        );
        StringBuilder? fileParts = null;

        foreach (var request in requests)
        {
            var prepared =
                request.Type == "text" ? PrepareTextRequest(request) : PrepareImageRequest(request);
            var inlinedRequest = new JsonObject
            {
                ["request"] = prepared.Body.DeepClone(),
                ["metadata"] = new JsonObject { ["key"] = request.Id },
            };

            if (fileParts == null)
            {
                var requestBytes = Utf8Length(inlinedRequest);
                var next = inlineInputBytes + requestBytes + (inlinedRequests.Count > 0 ? 1 : 0);
                if (next < BatchInlineCreationMaxBytes)
                {
                    inlinedRequests.Add(inlinedRequest);
                    inlineInputBytes = next;
                }
                else
                {
                    fileParts = new StringBuilder();
                    foreach (var previous in inlinedRequests)
                    {
                        AppendFileLine(
                            fileParts,
                            previous["metadata"]!["key"]!.GetValue<string>(),
                            previous["request"]!
                        );
                    }

                    inlinedRequests.Clear();
                    AppendFileLine(fileParts, request.Id, prepared.Body);
                }
            }
            else
            {
                AppendFileLine(fileParts, request.Id, prepared.Body);
            }

            foreach (var warning in prepared.Warnings)
            {
                warnings.Add(
                    new BatchRequestWarning(
                        request.Id,
                        new OperationWarning(
                            warning.Type,
                            warning.Message,
                            warning.Feature,
                            warning.Details
                        )
                    )
                );
            }
        }

        var baseUrl = _provider.Options.BaseUrl.TrimEnd('/');
        var createUri = new Uri(
            baseUrl + "/" + GoogleModelPath.Get(modelId) + ":batchGenerateContent"
        );

        if (fileParts == null)
        {
            var body = BatchBody(
                new JsonObject
                {
                    ["requests"] = new JsonObject
                    {
                        ["requests"] = new JsonArray(inlinedRequests.Cast<JsonNode?>().ToArray()),
                    },
                }
            );
            var operation = await SendOperationAsync(
                    HttpMethod.Post,
                    createUri,
                    body.StringifyJson(),
                    await BatchHeadersAsync(call, cancellationToken).ConfigureAwait(false),
                    cancellationToken
                )
                .ConfigureAwait(false);
            return Fill(operation, warnings);
        }

        var inputBytes = Encoding.UTF8.GetBytes(fileParts.ToString());
        if (inputBytes.LongLength > BatchInputFileMaxBytes)
        {
            throw new InvalidArgumentException(
                "requests",
                null,
                "Google batch input files must not exceed 2 GB."
            );
        }

        var uploadHeaders = new Dictionary<string, string?>(
            await BatchHeadersAsync(call, cancellationToken).ConfigureAwait(false)
        )
        {
            ["X-Goog-Upload-Protocol"] = "resumable",
            ["X-Goog-Upload-Command"] = "start",
            ["X-Goog-Upload-Header-Content-Length"] = inputBytes.Length.ToString(
                CultureInfo.InvariantCulture
            ),
            ["X-Goog-Upload-Header-Content-Type"] = "application/jsonl",
        };
        var origin = GetBaseOrigin();
        var started = await _provider
            .Http.SendJsonStringAsync(
                HttpMethod.Post,
                new Uri(origin + "/upload/v1beta/files"),
                new JsonObject
                {
                    ["file"] = new JsonObject { ["display_name"] = displayName + "-input" },
                }.StringifyJson(),
                uploadHeaders,
                cancellationToken
            )
            .ConfigureAwait(false);
        var uploadUrl = started
            .Headers.FirstOrDefault(pair =>
                string.Equals(pair.Key, "x-goog-upload-url", StringComparison.OrdinalIgnoreCase)
            )
            .Value;
        if (uploadUrl == null)
        {
            throw new InvalidResponseDataException(
                started.Headers,
                "Google did not return a resumable upload URL."
            );
        }

        using var content = new ByteArrayContent(inputBytes);
        content.Headers.ContentType = new MediaTypeHeaderValue("application/jsonl");
        var uploaded = await _provider
            .Http.SendBinaryAsync(
                HttpMethod.Post,
                new Uri(uploadUrl),
                content,
                new Dictionary<string, string?>
                {
                    ["X-Goog-Upload-Offset"] = "0",
                    ["X-Goog-Upload-Command"] = "upload, finalize",
                },
                cancellationToken,
                requestBodyValues: new Dictionary<string, object?>
                {
                    ["byteLength"] = inputBytes.Length,
                    ["mediaType"] = "application/jsonl",
                }
            )
            .ConfigureAwait(false);
        // Maps to googleFileUploadResponseSchema.
        var fileInfo = ResponseHandlers.ParseJsonResponse(
            Encoding.UTF8.GetString(uploaded.Body),
            200,
            uploadUrl.ToString(),
            uploaded.Headers,
            value =>
            {
                ZodFields.Object(value, "response");
                var uploadedFile = value.TryGetProperty("file", out var found) ? found : default;
                ZodFields.Object(uploadedFile, "file");
                ZodFields.String(uploadedFile, "name");
                ZodFields.NullishString(uploadedFile, "expirationTime");
                return uploadedFile;
            },
            uploaded.RequestBodyValues?.Invoke()
        );
        var fileName = Str(fileInfo, "name")!;

        var fileOperation = await SendOperationAsync(
                HttpMethod.Post,
                createUri,
                BatchBody(new JsonObject { ["fileName"] = fileName }).StringifyJson(),
                await BatchHeadersAsync(call, cancellationToken).ConfigureAwait(false),
                cancellationToken
            )
            .ConfigureAwait(false);
        var result = Fill(fileOperation, warnings);
        var google = new JsonObject { ["inputFileId"] = fileName };
        if (Str(fileInfo, "expirationTime") is { } expiration)
        {
            google["inputFileExpiresAt"] = expiration;
        }

        result.ProviderMetadata = JsonStrings.SerializeToElement(
            new JsonObject { ["google"] = google }
        );
        return result;
    }

    /// <inheritdoc />
    public override async Task<BatchStatus> DoGetStatusAsync(
        BatchOperationCall call,
        CancellationToken cancellationToken
    )
    {
        var operation = await RetrieveBatchAsync(call, cancellationToken).ConfigureAwait(false);
        return ConvertStatus(operation, new BatchStatus());
    }

    /// <inheritdoc />
    public override async Task<BatchCancelResult> DoCancelAsync(
        BatchOperationCall call,
        CancellationToken cancellationToken
    )
    {
        var headers = await BatchHeadersAsync(call, cancellationToken).ConfigureAwait(false);
        using var document = await _provider
            .Http.SendJsonAsync(
                HttpMethod.Post,
                new Uri(_provider.Options.BaseUrl.TrimEnd('/') + "/" + call.BatchId + ":cancel"),
                "{}",
                headers,
                cancellationToken
            )
            .ConfigureAwait(false);
        return new BatchCancelResult();
    }

    /// <inheritdoc />
    public override async Task<BatchListResult> DoListAsync(
        BatchOperationCall call,
        CancellationToken cancellationToken
    )
    {
        var query = new List<string>();
        if (call.Limit is { } limit)
        {
            query.Add("pageSize=" + limit.ToString(CultureInfo.InvariantCulture));
        }

        if (call.Cursor != null)
        {
            query.Add("pageToken=" + Uri.EscapeDataString(call.Cursor));
        }

        var url = _provider.Options.BaseUrl.TrimEnd('/') + "/batches";
        if (query.Count > 0)
        {
            url += "?" + string.Join("&", query);
        }

        var headers = await BatchHeadersAsync(call, cancellationToken).ConfigureAwait(false);
        var response = await _provider
            .Http.SendJsonStringAsync(
                HttpMethod.Get,
                new Uri(url),
                null,
                headers,
                cancellationToken
            )
            .ConfigureAwait(false);
        var page = ResponseHandlers.ParseJsonResponse(response, ValidateList);

        var batches = new List<ListedBatch>();
        if (
            page.TryGetProperty("operations", out var operations)
            && operations.ValueKind == JsonValueKind.Array
        )
        {
            foreach (var operation in operations.EnumerateArray())
            {
                var listed = new ListedBatch { Id = Str(operation, "name")! };
                batches.Add(ConvertStatus(operation, listed));
            }
        }

        return new BatchListResult(batches, Str(page, "nextPageToken"));
    }

    /// <inheritdoc />
    public override async Task<IAsyncEnumerable<BatchItem>> DoGetResultsAsync(
        BatchOperationCall call,
        CancellationToken cancellationToken
    )
    {
        var batchId = call.BatchId ?? string.Empty;
        var operation = await RetrieveBatchAsync(call, cancellationToken).ConfigureAwait(false);
        var done =
            operation.TryGetProperty("done", out var doneValue)
            && doneValue.ValueKind == JsonValueKind.True;
        var hasError =
            operation.TryGetProperty("error", out var errorValue)
            && errorValue.ValueKind == JsonValueKind.Object;
        var status = MapStatus(
            Str(operation.TryGetProperty("metadata", out var m) ? m : default, "state"),
            done,
            hasError
        );
        if (status == "pending")
        {
            throw new InvalidArgumentException(
                "batchId",
                batchId,
                "Google batch \"" + batchId + "\" is not complete."
            );
        }

        var inlined = Find(operation, "metadata", "output", "inlinedResponses", "inlinedResponses")
            ?? Find(operation, "response", "inlinedResponses", "inlinedResponses");
        if (inlined is { ValueKind: JsonValueKind.Array } inlinedResponses)
        {
            var rows = new List<JsonElement>();
            foreach (var result in inlinedResponses.EnumerateArray())
            {
                var row = new JsonObject
                {
                    ["key"] = Str(Find(result, "metadata") ?? default, "key"),
                };
                if (result.TryGetProperty("response", out var response))
                {
                    row["response"] = response.ToNode();
                }

                if (result.TryGetProperty("error", out var error))
                {
                    row["error"] = error.ToNode();
                }

                rows.Add(JsonStrings.SerializeToElement(row));
            }

            return ConvertInlineRows(rows, cancellationToken);
        }

        var file = Find(operation, "metadata", "output", "responsesFile");
        var responsesFile = (
            file is { ValueKind: JsonValueKind.String } ? file.Value.GetStringValue() : null
        ) ?? Str(Find(operation, "response") ?? default, "responsesFile");
        if (responsesFile == null)
        {
            if (status == "completed")
            {
                throw new InvalidResponseDataException(
                    operation.GetRawText(),
                    "Google batch \"" + batchId + "\" completed without batch output."
                );
            }

            return ConvertInlineRows([], cancellationToken);
        }

        var encoded = string.Join("/", responsesFile.Split('/').Select(Uri.EscapeDataString));
        var uri = new Uri(GetBaseOrigin() + "/download/v1beta/" + encoded + ":download?alt=media");
        var headers = await BatchHeadersAsync(call, cancellationToken).ConfigureAwait(false);
        var lines = await _provider
            .Http.OpenJsonLinesAsync(
                HttpMethod.Get,
                uri,
                null,
                headers,
                _provider.Options.BatchResultDownloads?.MaxLineBytes,
                cancellationToken
            )
            .ConfigureAwait(false);
        return ConvertRows(lines, Convert, cancellationToken);
    }

    // Upstream's iterateBatchResults over an in-memory list of result lines.
    private async IAsyncEnumerable<BatchItem> ConvertInlineRows(
        List<JsonElement> rows,
        [EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        await Task.CompletedTask.ConfigureAwait(false);
        foreach (var row in rows)
        {
            cancellationToken.ThrowIfCancellationRequested();
            yield return Convert(row);
        }
    }

    // Upstream's assertSupportedBatchRequests accepts only text and image requests.
    private static void AssertSupportedBatchRequests(IReadOnlyList<NormalizedBatchRequest> requests)
    {
        foreach (var request in requests)
        {
            if (request.Type != "text" && request.Type != "image")
            {
                throw new UnsupportedFunctionalityException(
                    "batch request type: " + request.Type,
                    "The Google Batch API does not support batch requests with type \""
                        + request.Type
                        + "\"."
                );
            }
        }
    }

    private static string GetGoogleBatchModelId(IReadOnlyList<NormalizedBatchRequest> requests)
    {
        if (requests.Count == 0)
        {
            throw new InvalidArgumentException(
                "requests",
                null,
                "Google batches require at least one request."
            );
        }

        var modelId = requests[0].ModelId;
        foreach (var request in requests)
        {
            if (request.ModelId != modelId)
            {
                throw new InvalidArgumentException(
                    "requests",
                    null,
                    "Google batches require every request to use the same model because the model is part of the batch endpoint."
                );
            }
        }

        return modelId;
    }

    private static string DefaultId()
    {
        return Guid.NewGuid().ToString("N").Substring(0, 16);
    }

    private static int Utf8Length(JsonNode node)
    {
        return Encoding.UTF8.GetByteCount(node.StringifyJson());
    }

    private static void AppendFileLine(StringBuilder file, string key, JsonNode request)
    {
        file.Append(
                new JsonObject { ["key"] = key, ["request"] = request.DeepClone() }.StringifyJson()
            )
            .Append('\n');
    }

    private GooglePreparedRequest PrepareTextRequest(NormalizedBatchRequest request)
    {
        var prepared = GoogleRequest.Prepare(
            request.ModelId,
            _provider.ModelProvider,
            OpenAIBatchApi.ToCallOptions(request.Options, "Google"),
            false,
            _provider.ToolResultDownloadSettings?.SupportsGoogleCloudStorageUrls ?? false
        );
        if (
            prepared.Body["generationConfig"] is JsonObject generationConfig
            && generationConfig["responseJsonSchema"] != null
        )
        {
            throw new UnsupportedFunctionalityException(
                "structured output schemas in Google batches",
                "The Google Batch API does not reliably enforce JSON schemas (request \""
                    + request.Id
                    + "\"). Remove the output schema, use `Output.Json()` without a schema, or set "
                    + "`providerOptions.google.structuredOutputs` to `false` to not send the schema "
                    + "and validate the results with `GetBatchResults` and an output specification instead."
            );
        }

        return prepared;
    }

    // Upstream's prepareImageRequest: the image options become a one-message language model call with the IMAGE modality.
    private GooglePreparedRequest PrepareImageRequest(NormalizedBatchRequest request)
    {
        var options = request.Options;
        var warnings = new List<GoogleWarning>();
        if (IsSet(options, "mask"))
        {
            throw new UnsupportedFunctionalityException(
                "mask-based image editing in Google batches",
                "'mask-based image editing in Google batches' functionality not supported."
            );
        }

        if (
            options.TryGetProperty("n", out var n)
            && n.ValueKind == JsonValueKind.Number
            && n.GetDouble() > 1
        )
        {
            throw new UnsupportedFunctionalityException(
                "multiple images per Google batch request",
                "'multiple images per Google batch request' functionality not supported."
            );
        }

        if (IsSet(options, "size"))
        {
            warnings.Add(
                new GoogleWarning(
                    "unsupported",
                    string.Empty,
                    "size",
                    "This model does not support the `size` option. Use `aspectRatio` instead."
                )
            );
        }

        var content = new List<UserContentPart>();
        if (Str(options, "prompt") is { } prompt)
        {
            content.Add(new TextContentPart(prompt));
        }

        if (
            options.TryGetProperty("files", out var files)
            && files.ValueKind == JsonValueKind.Array
        )
        {
            foreach (var file in files.EnumerateArray())
            {
                content.Add(
                    Str(file, "type") == "url"
                        ? new FileContentPart(
                            "image/*",
                            new Uri(Str(file, "url")!).ToString(),
                            null,
                            null
                        )
                        : new FileContentPart(
                            Str(file, "mediaType") ?? "application/octet-stream",
                            null,
                            System.Convert.FromBase64String(Str(file, "data") ?? string.Empty),
                            null
                        )
                );
            }
        }

        var languageModelOptions = new JsonObject();
        JsonElement? googleSearch = null;
        JsonNode? userImageConfig = null;
        if (
            options.TryGetProperty("providerOptions", out var providerOptions)
            && providerOptions.ValueKind == JsonValueKind.Object
            && providerOptions.TryGetProperty("google", out var google)
            // Upstream validates the user options before it overrides responseModalities and imageConfig.
            && GoogleLanguageModelOptions.Parse("google", google).ValueKind == JsonValueKind.Object
        )
        {
            foreach (var property in google.EnumerateObject())
            {
                switch (property.Name)
                {
                    case "googleSearch":
                        googleSearch = property.Value.Clone();
                        break;
                    case "responseModalities":
                        break;
                    case "imageConfig":
                        userImageConfig = property.Value.ToNode();
                        break;
                    default:
                        languageModelOptions[property.Name] = property.Value.ToNode();
                        break;
                }
            }
        }

        languageModelOptions["responseModalities"] = new JsonArray(JsonValue.Create("IMAGE"));
        var aspectRatio = Str(options, "aspectRatio");
        if (aspectRatio != null || userImageConfig != null)
        {
            var imageConfig = userImageConfig as JsonObject ?? new JsonObject();
            if (aspectRatio != null)
            {
                imageConfig["aspectRatio"] = aspectRatio;
            }

            languageModelOptions["imageConfig"] = imageConfig;
        }

        if (googleSearch is { } search)
        {
            if (search.ValueKind != JsonValueKind.Object)
            {
                throw new InvalidArgumentException(
                    "providerOptions",
                    null,
                    "Invalid Google image provider option googleSearch."
                );
            }

            languageModelOptions["providerTools"] = new JsonArray(
                new JsonObject
                {
                    ["id"] = "google.google_search",
                    ["name"] = "google_search",
                    ["args"] = search.ToNode(),
                }
            );
        }

        var callOptions = new LanguageModelCallOptions
        {
            Prompt = new ModelMessage[] { new UserModelMessage(content) },
            Seed = OpenAIJson.Int(options, "seed"),
            ProviderOptions = new Dictionary<string, JsonElement>
            {
                ["google"] = JsonStrings.SerializeToElement(languageModelOptions),
            },
        };
        var prepared = GoogleRequest.Prepare(
            request.ModelId,
            _provider.ModelProvider,
            callOptions,
            false,
            _provider.ToolResultDownloadSettings?.SupportsGoogleCloudStorageUrls ?? false
        );
        return new GooglePreparedRequest(
            prepared.Body,
            warnings.Concat(prepared.Warnings).ToList(),
            prepared.ExtraHeaders,
            prepared.Tools,
            prepared.JsonResponseToolName
        );
    }

    private static bool IsSet(JsonElement options, string name)
    {
        return options.TryGetProperty(name, out var value)
            && value.ValueKind != JsonValueKind.Null
            && value.ValueKind != JsonValueKind.Undefined;
    }

    private async Task<Dictionary<string, string?>> BatchHeadersAsync(
        BatchOperationCall call,
        CancellationToken cancellationToken
    )
    {
        var headers = await _provider.HeadersAsync(cancellationToken).ConfigureAwait(false);
        foreach (var pair in call.Headers)
        {
            headers[pair.Key] = pair.Value;
        }

        return headers;
    }

    private string GetBaseOrigin()
    {
        var baseUrl = _provider.Options.BaseUrl.TrimEnd('/');
        return baseUrl.EndsWith("/v1beta", StringComparison.Ordinal)
            ? baseUrl.Substring(0, baseUrl.Length - "/v1beta".Length)
            : baseUrl;
    }

    private async Task<JsonElement> RetrieveBatchAsync(
        BatchOperationCall call,
        CancellationToken cancellationToken
    )
    {
        var headers = await BatchHeadersAsync(call, cancellationToken).ConfigureAwait(false);
        return await SendOperationAsync(
                HttpMethod.Get,
                new Uri(_provider.Options.BaseUrl.TrimEnd('/') + "/" + call.BatchId),
                null,
                headers,
                cancellationToken
            )
            .ConfigureAwait(false);
    }

    private async Task<JsonElement> SendOperationAsync(
        HttpMethod method,
        Uri uri,
        string? body,
        Dictionary<string, string?> headers,
        CancellationToken cancellationToken
    )
    {
        var response = await _provider
            .Http.SendJsonStringAsync(method, uri, body, headers, cancellationToken)
            .ConfigureAwait(false);
        return ResponseHandlers.ParseJsonResponse(response, ValidateOperation);
    }

    // Maps to googleBatchOperationSchema.
    private static JsonElement ValidateOperation(JsonElement operation)
    {
        ZodFields.Object(operation, "operation");
        ZodFields.String(operation, "name");
        if (ZodFields.NullishObject(operation, "metadata") is { } metadata)
        {
            ZodFields.NullishString(metadata, "state");
            ZodFields.NullishString(metadata, "createTime");
            if (ZodFields.NullishObject(metadata, "batchStats") is { } stats)
            {
                NullishCount(stats, "requestCount");
                NullishCount(stats, "successfulRequestCount");
                NullishCount(stats, "failedRequestCount");
                NullishCount(stats, "pendingRequestCount");
            }

            if (ZodFields.NullishObject(metadata, "output") is { } output)
            {
                ValidateOutput(output);
            }
        }

        ZodFields.NullishBoolean(operation, "done");
        ValidateStatus(operation);
        if (ZodFields.NullishObject(operation, "response") is { } response)
        {
            ValidateOutput(response);
        }

        return operation;
    }

    // Maps to googleBatchOutputSchema.
    private static void ValidateOutput(JsonElement output)
    {
        ZodFields.NullishString(output, "responsesFile");
        if (ZodFields.NullishObject(output, "inlinedResponses") is { } inlined)
        {
            ZodFields.Array(inlined, "inlinedResponses", (item, name) =>
            {
                ZodFields.Object(item, name);
                ZodFields.String(ZodFields.RequiredObject(item, "metadata"), "key");
                ValidateStatus(item);
            });
        }
    }

    // Maps to the nullish googleRpcStatusSchema of an `error` field.
    private static void ValidateStatus(JsonElement parent)
    {
        if (ZodFields.NullishObject(parent, "error") is { } error)
        {
            NullishCount(error, "code");
            ZodFields.NullishString(error, "message");
            ZodFields.NullishString(error, "status");
        }
    }

    // z.union([z.string(), z.number()]).nullish()
    private static void NullishCount(JsonElement value, string name)
    {
        if (
            value.TryGetProperty(name, out var property)
            && property.ValueKind
                is not (JsonValueKind.Null or JsonValueKind.String or JsonValueKind.Number)
        )
        {
            throw ZodFields.Expected(name, "string or number");
        }
    }

    private static JsonElement ValidateList(JsonElement page)
    {
        ZodFields.Object(page, "response");
        ZodFields.NullishArray(page, "operations", (operation, _) => ValidateOperation(operation));
        ZodFields.NullishString(page, "nextPageToken");

        return page;
    }

    private static BatchStartResult Fill(JsonElement operation, List<BatchRequestWarning> warnings)
    {
        var result = new BatchStartResult { Id = Str(operation, "name")!, Warnings = warnings };
        return ConvertStatus(operation, result);
    }

    private static T ConvertStatus<T>(JsonElement operation, T target)
        where T : BatchStatus
    {
        var metadata = operation.TryGetProperty("metadata", out var m) ? m : default;
        var rawStatus = Str(metadata, "state");
        var stats =
            metadata.ValueKind == JsonValueKind.Object
            && metadata.TryGetProperty("batchStats", out var s)
                ? s
                : default;
        var counts = ProviderValues.NormalizeBatchRequestCounts(
            ParseCount(stats, "requestCount", false),
            ParseCount(stats, "pendingRequestCount", true),
            ParseCount(stats, "successfulRequestCount", true),
            ParseCount(stats, "failedRequestCount", true)
        );
        var error =
            operation.TryGetProperty("error", out var e) && e.ValueKind == JsonValueKind.Object
                ? e
                : (JsonElement?)null;
        var done = operation.TryGetProperty("done", out var d) && d.ValueKind == JsonValueKind.True;
        target.Status = MapStatus(rawStatus, done, error != null);
        target.RawStatus = rawStatus;
        target.RequestCounts =
            counts == null || counts.Total > int.MaxValue
                ? null
                : new BatchRequestCounts(
                    (int)counts.Total,
                    (int)counts.Pending,
                    (int)counts.Completed,
                    (int)counts.Failed
                );
        target.CreatedAt = Str(metadata, "createTime");
        if (error != null)
        {
            target.ErrorMessage = Str(error.Value, "message") ?? "Google batch failed.";
            target.ErrorCode = RpcCode(error.Value);
        }

        return target;
    }

    private static string? RpcCode(JsonElement error)
    {
        if (!error.TryGetProperty("code", out var code))
        {
            return null;
        }

        return code.ValueKind switch
        {
            JsonValueKind.String => code.GetStringValue(),
            JsonValueKind.Number => code.GetRawText(),
            _ => null,
        };
    }

    private static string MapStatus(string? rawStatus, bool done, bool hasError)
    {
        if (hasError)
        {
            return "failed";
        }

        if (rawStatus == null)
        {
            return done ? "completed" : "pending";
        }

        var normalized =
            rawStatus.StartsWith("BATCH_STATE_", StringComparison.Ordinal)
                ? rawStatus.Substring("BATCH_STATE_".Length)
            : rawStatus.StartsWith("JOB_STATE_", StringComparison.Ordinal)
                ? rawStatus.Substring("JOB_STATE_".Length)
            : rawStatus;
        return normalized switch
        {
            "SUCCEEDED" => "completed",
            "FAILED" or "CANCELLED" or "EXPIRED" => "failed",
            _ => "pending",
        };
    }

    // Upstream's parseCount: a decimal string or a safe non-negative integer. Missing optional counts are 0.
    private static double? ParseCount(JsonElement stats, string name, bool defaultsToZero)
    {
        if (
            stats.ValueKind != JsonValueKind.Object
            || !stats.TryGetProperty(name, out var value)
            || value.ValueKind == JsonValueKind.Null
        )
        {
            return defaultsToZero ? 0 : null;
        }

        if (value.ValueKind == JsonValueKind.String)
        {
            var text = value.GetStringValue()!;
            return text.Length > 0 && text.All(c => c >= '0' && c <= '9')
                ? double.Parse(text, CultureInfo.InvariantCulture)
                : null;
        }

        return value.ValueKind == JsonValueKind.Number && value.TryGetDouble(out var number)
            ? number
            : null;
    }

    private static JsonElement? Find(JsonElement root, params string[] path)
    {
        var current = root;
        foreach (var name in path)
        {
            if (
                current.ValueKind != JsonValueKind.Object
                || !current.TryGetProperty(name, out current)
            )
            {
                return null;
            }
        }

        return current;
    }

    // Upstream's iterateBatchResults for one result line.
    private BatchItem Convert(JsonElement line)
    {
        var id = Str(line, "key") ?? string.Empty;
        if (line.TryGetProperty("error", out var error) && error.ValueKind == JsonValueKind.Object)
        {
            var type = Str(error, "status");
            var code = RpcCode(error);
            return new BatchItem(
                "text",
                id,
                type == "CANCELLED" || code == "1" ? "cancelled" : "failed"
            )
            {
                ErrorMessage = Str(error, "message") ?? "Google batch request failed.",
                ErrorType = type,
                ErrorCode = code,
            };
        }

        if (
            !line.TryGetProperty("response", out var response)
            || response.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined
        )
        {
            return new BatchItem("text", id, "failed")
            {
                ErrorMessage = "Google returned a batch result without a response or error.",
                ErrorCode = "invalid_batch_result",
            };
        }

        if (response.ValueKind == JsonValueKind.Object)
        {
            var noCandidates =
                !response.TryGetProperty("candidates", out var candidates)
                || candidates.ValueKind == JsonValueKind.Null
                || (
                    candidates.ValueKind == JsonValueKind.Array && candidates.GetArrayLength() == 0
                );
            var feedback = response.TryGetProperty("promptFeedback", out var feedbackValue)
                ? feedbackValue
                : default;
            if (
                noCandidates
                && feedback.ValueKind
                    is JsonValueKind.Object
                        or JsonValueKind.Undefined
                        or JsonValueKind.Null
            )
            {
                var blockReason = Str(feedback, "blockReason");
                var item = new BatchItem("text", id, "failed")
                {
                    ErrorMessage =
                        blockReason == null
                            ? "Google returned a batch response without any candidates."
                            : "Google blocked the batch request (" + blockReason + ").",
                    ErrorCode = blockReason == null ? "invalid_response" : "prompt_blocked",
                    ErrorType = blockReason,
                };
                if (feedback.ValueKind == JsonValueKind.Object)
                {
                    item.ProviderMetadata = JsonStrings.SerializeToElement(
                        new JsonObject
                        {
                            ["google"] = new JsonObject
                            {
                                ["promptFeedback"] = new JsonObject
                                {
                                    ["blockReason"] = blockReason,
                                },
                            },
                        }
                    );
                }

                return item;
            }
        }

        if (!IsValidGenerateContentResponse(response))
        {
            return new BatchItem("text", id, "failed")
            {
                ErrorMessage = "Google returned an invalid GenerateContent batch result.",
                ErrorCode = "invalid_response",
            };
        }

        var result = GoogleResponse.Parse(
            response,
            new GoogleParseContext(null, _provider.Options.GenerateId)
        );
        var image = ConvertImageResult(result);
        if (image != null)
        {
            return new BatchItem("image", id, "succeeded") { Image = image };
        }

        foreach (var part in result.Content)
        {
            if (!SupportedContentTypes.Contains(part.Type))
            {
                return new BatchItem("text", id, "failed")
                {
                    ErrorMessage =
                        "Google returned a \""
                        + part.Type
                        + "\" content block, but that content is not supported in AI SDK text batches.",
                    ErrorCode = "unsupported_content",
                };
            }
        }

        var usage = GoogleUsage.Convert(
            response.TryGetProperty("usageMetadata", out var usageValue) ? usageValue : null
        );
        return new BatchItem("text", id, "succeeded")
        {
            Text = new BatchTextGeneration
            {
                Content = result.Content.Select(ConvertContentPart).ToList(),
                FinishReason = result.FinishReason switch
                {
                    FinishReason.Stop => "stop",
                    FinishReason.Length => "length",
                    FinishReason.ContentFilter => "content-filter",
                    FinishReason.ToolCalls => "tool-calls",
                    FinishReason.Error => "error",
                    _ => "other",
                },
                RawFinishReason = result.RawFinishReason,
                Usage =
                    usage == null
                        ? new BatchModelUsage()
                        : new BatchModelUsage(
                            usage.InputTotal,
                            usage.NoCache,
                            usage.CacheRead,
                            usage.CacheWrite,
                            usage.OutputTotal,
                            usage.Text,
                            usage.Reasoning,
                            usage.Raw
                        ),
                ResponseId = result.ResponseId,
                ModelId = Str(response, "modelVersion"),
                ProviderMetadata = result.ProviderMetadata,
            },
        };
    }

    // Upstream's convertGoogleImageBatchResult.
    private static BatchImageGeneration? ConvertImageResult(LanguageModelGenerateResult result)
    {
        var images = new List<object?>();
        foreach (var part in result.Content)
        {
            if (
                part is GeneratedFile file
                && part.GetType() != typeof(GeneratedReasoningFile)
                && file.MediaType.StartsWith("image/", StringComparison.Ordinal)
            )
            {
                images.Add(System.Convert.ToBase64String(file.Data));
            }
        }

        if (images.Count == 0)
        {
            return null;
        }

        var google =
            result.ProviderMetadata is { ValueKind: JsonValueKind.Object } metadata
            && metadata.TryGetProperty("google", out var googleValue)
            && googleValue.ValueKind == JsonValueKind.Object
                ? (JsonObject)googleValue.ToNode()!
                : [];
        var placeholders = new JsonArray();
        foreach (var unused in images)
        {
            placeholders.Add(new JsonObject());
        }

        google["images"] = placeholders;
        var input = result.Usage.InputTokens;
        var output = result.Usage.OutputTokens;
        return new BatchImageGeneration
        {
            Images = images,
            Warnings = result
                .Warnings.Select(warning => new OperationWarning(warning.Type, warning.Message))
                .ToList(),
            ProviderMetadata = JsonStrings.SerializeToElement(
                new JsonObject { ["google"] = google }
            ),
            Response = new ProviderResponse(
                result.ResponseHeaders,
                timestamp: DateTime.UtcNow,
                modelId: result.ResponseModelId ?? string.Empty
            ),
            Usage = new ImageModelUsage(input, output, (input ?? 0) + (output ?? 0)),
        };
    }

    // Maps a generate-text content part to a batch content part.
    private static BatchContentPart ConvertContentPart(GeneratedContent part)
    {
        switch (part)
        {
            case GeneratedText text:
                return new BatchContentPart("text")
                {
                    Text = text.Text,
                    Citations = text.Citations,
                    ProviderMetadata = text.ProviderMetadata,
                };
            case GeneratedReasoning reasoning:
                return new BatchContentPart("reasoning")
                {
                    Text = reasoning.Text,
                    ProviderMetadata = reasoning.ProviderMetadata,
                };
            case GeneratedToolCall call:
                return new BatchContentPart("tool-call")
                {
                    ToolCallId = call.ToolCallId,
                    ToolName = call.ToolName,
                    Text = call.ArgumentsJson,
                    ProviderExecuted = call.ProviderExecuted,
                    Dynamic = call.Dynamic,
                    ProviderMetadata = call.ProviderMetadata,
                };
            case GeneratedToolResult toolResult:
#pragma warning disable RS0030 // Tool JSON held as a string. Upstream passes it as a value.
                using (var output = JsonStrings.ParseDocument(toolResult.ResultJson))
#pragma warning restore RS0030
                    return new BatchContentPart("tool-result")
                    {
                        ToolCallId = toolResult.ToolCallId,
                        ToolName = toolResult.ToolName,
                        Output = output.RootElement.Clone(),
                        ProviderExecuted = toolResult.ProviderExecuted,
                        ProviderMetadata = toolResult.ProviderMetadata,
                    };
            case GeneratedDocumentSource document:
                return new BatchContentPart("source")
                {
                    SourceType = "document",
                    SourceId = document.Id,
                    MediaType = document.MediaType,
                    Title = document.Title,
                    Filename = document.Filename,
                    ProviderMetadata = document.ProviderMetadata,
                };
            case GeneratedSource source:
                return new BatchContentPart("source")
                {
                    SourceType = "url",
                    SourceId = source.Id,
                    Url = source.Url,
                    Title = source.Title,
                    ProviderMetadata = source.ProviderMetadata,
                };
            default:
                return new BatchContentPart(part.Type);
        }
    }

    // Upstream validates the result with its response schema. This checks the same fields.
    private static bool IsValidGenerateContentResponse(JsonElement response)
    {
        if (response.ValueKind != JsonValueKind.Object)
        {
            return false;
        }

        if (response.TryGetProperty("candidates", out var candidates))
        {
            if (candidates.ValueKind == JsonValueKind.Null)
            {
                return true;
            }

            if (candidates.ValueKind != JsonValueKind.Array)
            {
                return false;
            }

            foreach (var candidate in candidates.EnumerateArray())
            {
                if (
                    candidate.ValueKind != JsonValueKind.Object
                    || !IsNullOrKind(candidate, "finishReason", JsonValueKind.String)
                )
                {
                    return false;
                }

                if (
                    !candidate.TryGetProperty("content", out var content)
                    || content.ValueKind == JsonValueKind.Null
                )
                {
                    continue;
                }

                if (content.ValueKind != JsonValueKind.Object)
                {
                    return false;
                }

                if (
                    !content.TryGetProperty("parts", out var parts)
                    || parts.ValueKind == JsonValueKind.Null
                )
                {
                    continue;
                }

                if (parts.ValueKind != JsonValueKind.Array)
                {
                    return false;
                }

                foreach (var part in parts.EnumerateArray())
                {
                    if (
                        part.ValueKind != JsonValueKind.Object
                        || !IsNullOrKind(part, "text", JsonValueKind.String)
                        || !IsNullOrKind(part, "functionCall", JsonValueKind.Object)
                        || !IsNullOrKind(part, "inlineData", JsonValueKind.Object)
                    )
                    {
                        return false;
                    }
                }
            }
        }

        if (!IsNullOrKind(response, "promptFeedback", JsonValueKind.Object))
        {
            return false;
        }

        try
        {
            GoogleResponse.ValidateResponseSchema(response);
        }
        catch (InvalidResponseDataException)
        {
            return false;
        }

        return true;
    }

    private static bool IsNullOrKind(JsonElement element, string name, JsonValueKind kind)
    {
        return !element.TryGetProperty(name, out var value)
            || value.ValueKind == JsonValueKind.Null
            || value.ValueKind == kind;
    }
}
