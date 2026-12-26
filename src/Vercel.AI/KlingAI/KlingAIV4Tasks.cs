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

namespace Vercel.AI.KlingAI;

/// <summary>One output of a Kling 4.0+ task. Maps to an item of <c>outputs</c> in <c>klingaiV4TaskQuerySchema</c>.</summary>
internal sealed class KlingAIV4TaskOutput
{
    public string Type { get; init; } = string.Empty;

    public string? Id { get; init; }

    public string? Url { get; init; }

    public string? WatermarkUrl { get; init; }

    public string? Duration { get; init; }

    public string? GroupId { get; init; }

    public double? ExpiresAt { get; init; }
}

/// <summary>Usage of a Kling 4.0+ task. Maps to <c>usage</c> in <c>klingaiV4TaskQuerySchema</c>.</summary>
internal sealed class KlingAIV4TaskUsage
{
    public string? InputDuration { get; init; }

    public string? OutputDuration { get; init; }
}

/// <summary>One billing entry of a Kling 4.0+ task. Maps to an item of <c>billing</c> in <c>klingaiV4TaskQuerySchema</c>.</summary>
internal sealed class KlingAIV4TaskBilling
{
    public string? ChargeType { get; init; }

    public string? CashType { get; init; }

    public string? Amount { get; init; }

    public string? Currency { get; init; }

    public string? PackageType { get; init; }

    public string? ListPrice { get; init; }

    public string? ListPriceOriginal { get; init; }
}

/// <summary>A task of the <c>GET /tasks</c> response. Maps to <c>KlingAIV4TaskItem</c>.</summary>
internal sealed class KlingAIV4TaskItem
{
    public string Id { get; init; } = string.Empty;

    public string Status { get; init; } = string.Empty;

    public string? Message { get; init; }

    public IReadOnlyList<KlingAIV4TaskOutput>? Outputs { get; init; }

    public KlingAIV4TaskUsage? Usage { get; init; }

    public IReadOnlyList<KlingAIV4TaskBilling>? Billing { get; init; }

    /// <summary>The task as the API sent it. Upstream puts <c>JSON.stringify(task)</c> in an error message.</summary>
    public string Raw { get; init; } = string.Empty;
}

/// <summary>The <c>GET /tasks</c> response. Maps to <c>KlingAIV4TaskQueryResponse</c>.</summary>
internal sealed class KlingAIV4TaskQueryResponse
{
    public int Code { get; init; }

    public string Message { get; init; } = string.Empty;

    public IReadOnlyList<KlingAIV4TaskItem>? Data { get; init; }
}

/// <summary>The task creation response. Maps to <c>klingaiV4CreateTaskSchema</c>.</summary>
internal sealed class KlingAIV4CreateTaskResponse
{
    public int Code { get; init; }

    public string Message { get; init; } = string.Empty;

    /// <summary>The <c>data.id</c> of the response. Null when <c>data</c> is absent.</summary>
    public string? TaskId { get; init; }
}

/// <summary>Result of <see cref="KlingAIV4Tasks.QueryKlingV4TaskAsync"/>.</summary>
internal sealed class KlingAIV4TaskQueryResult
{
    public KlingAIV4TaskQueryResult(
        KlingAIV4TaskQueryResponse response,
        KlingAIV4TaskItem? task,
        IReadOnlyDictionary<string, string> responseHeaders
    )
    {
        Response = response;
        Task = task;
        ResponseHeaders = responseHeaders;
    }

    public KlingAIV4TaskQueryResponse Response { get; }

    public KlingAIV4TaskItem? Task { get; }

    public IReadOnlyDictionary<string, string> ResponseHeaders { get; }
}

/// <summary>
/// A timeout and a caller token as one token, without relying on an API that older runtimes lack.
/// Maps to <c>createTimeoutAbortSignal</c>.
/// </summary>
internal sealed class KlingAITimeoutAbortSignal : IDisposable
{
    private readonly CancellationTokenSource _source;
    private readonly CancellationTokenSource _timeout = new();
    private readonly CancellationTokenRegistration _registration;
    private int _timedOut;

    public KlingAITimeoutAbortSignal(CancellationToken abortSignal, int timeoutMs)
    {
        _source = CancellationTokenSource.CreateLinkedTokenSource(abortSignal, _timeout.Token);
        _registration = _timeout.Token.Register(() => Interlocked.Exchange(ref _timedOut, 1));
        _timeout.CancelAfter(timeoutMs);
        Token = _source.Token;
    }

    /// <summary>Maps to <c>signal</c>.</summary>
    public CancellationToken Token { get; }

    /// <summary>Maps to <c>didTimeout</c>.</summary>
    public bool DidTimeout => Volatile.Read(ref _timedOut) == 1;

    /// <summary>Maps to <c>cleanup</c>.</summary>
    public void Dispose()
    {
        _registration.Dispose();
        _timeout.Dispose();
        _source.Dispose();
    }
}

/// <summary>Shared helpers of the Kling 4.0+ video and image models. Maps to <c>klingai-v4-tasks.ts</c>.</summary>
internal static class KlingAIV4Tasks
{
    /// <summary>Maps to <c>KLING_V4_PENDING_STATUSES</c>.</summary>
    internal static readonly IReadOnlyCollection<string> KlingV4PendingStatuses =
    [
        "submitted",
        "processing",
    ];

    /// <summary>
    /// Consecutive missing-task responses tolerated on <c>GET /tasks</c> before failing, protecting against brief
    /// read-after-write lag immediately after task creation. Maps to <c>MAX_KLING_MISSING_TASK_POLLS</c>.
    /// </summary>
    internal const int MaxKlingMissingTaskPolls = 3;

    /// <summary>
    /// Maximum allowed download size per generated image (100 MiB). Accommodates large 8K PNG outputs while
    /// preventing unbounded memory growth. Maps to <c>MAX_KLING_IMAGE_DOWNLOAD_BYTES</c>.
    /// </summary>
    internal const long MaxKlingImageDownloadBytes = 100L * 1024 * 1024;

    /// <summary>A URL or raw base64 (no <c>data:</c> prefix). Maps to <c>fileToKlingBase64OrUrl</c>.</summary>
    internal static string FileToKlingBase64OrUrl(
        string type,
        string? url,
        string? base64,
        byte[]? data
    )
    {
        if (type == "url")
        {
            return url!;
        }

        return base64 ?? Convert.ToBase64String(data ?? Array.Empty<byte>());
    }

    /// <summary>Maps to <c>fileToKlingBase64OrUrl</c> for a video file.</summary>
    internal static string FileToKlingBase64OrUrl(VideoModelFile file) =>
        FileToKlingBase64OrUrl(file.Type, file.Url, file.Base64, file.Data);

    /// <summary>Maps to <c>fileToKlingBase64OrUrl</c> for an image file.</summary>
    internal static string FileToKlingBase64OrUrl(ImageModelFile file) =>
        FileToKlingBase64OrUrl(file.Type, file.Url, file.Base64, file.Data);

    /// <summary>Maps to <c>formatKlingV4UsageMetadata</c>.</summary>
    internal static JsonObject? FormatKlingV4UsageMetadata(KlingAIV4TaskUsage? usage)
    {
        if (usage == null)
        {
            return null;
        }

        var inputDuration = ParseFiniteNonNegativeNumber(usage.InputDuration);
        var outputDuration = ParseFiniteNonNegativeNumber(usage.OutputDuration);
        if (inputDuration == null && outputDuration == null)
        {
            return null;
        }

        var result = new JsonObject();
        if (inputDuration is { } input)
        {
            result["inputDuration"] = input;
        }

        if (outputDuration is { } output)
        {
            result["outputDuration"] = output;
        }

        return result;
    }

    /// <summary>Maps to <c>formatKlingV4BillingMetadata</c>.</summary>
    internal static JsonArray? FormatKlingV4BillingMetadata(
        IReadOnlyList<KlingAIV4TaskBilling>? billing
    )
    {
        if (billing == null || billing.Count == 0)
        {
            return null;
        }

        var result = new JsonArray();
        foreach (var item in billing)
        {
            var entry = new JsonObject();
            Set(entry, "chargeType", item.ChargeType);
            Set(entry, "cashType", item.CashType);
            Set(entry, "amount", item.Amount);
            Set(entry, "currency", item.Currency);
            Set(entry, "packageType", item.PackageType);
            Set(entry, "listPrice", item.ListPrice);
            Set(entry, "listPriceOriginal", item.ListPriceOriginal);
            result.Add(entry);
        }

        return result;
    }

    /// <summary>True for a cancellation or a timeout. Maps to <c>isKlingAbortError</c>.</summary>
    internal static bool IsKlingAbortError(Exception error) => error is OperationCanceledException;

    /// <summary>Parses the task creation response. Maps to <c>klingaiV4CreateTaskSchema</c>.</summary>
    internal static KlingAIV4CreateTaskResponse ParseCreateTaskResponse(string body)
    {
        try
        {
            using var document = JsonStrings.ParseDocument(body);
            var root = document.RootElement;
            var code = RequiredCode(root, body);
            var message = RequiredString(root, "message", body);
            string? taskId = null;
            if (root.TryGetProperty("data", out var data) && data.ValueKind != JsonValueKind.Null)
            {
                if (data.ValueKind != JsonValueKind.Object)
                {
                    throw Invalid(body);
                }

                taskId = RequiredString(data, "id", body);
                OptionalString(data, "status", body);
                OptionalString(data, "external_id", body);
            }

            OptionalString(root, "request_id", body);
            return new KlingAIV4CreateTaskResponse
            {
                Code = code,
                Message = message,
                TaskId = taskId,
            };
        }
        catch (JsonException)
        {
            throw Invalid(body);
        }
    }

    /// <summary>Parses the <c>GET /tasks</c> response. Maps to <c>klingaiV4TaskQuerySchema</c>.</summary>
    internal static KlingAIV4TaskQueryResponse ParseTaskQueryResponse(string body)
    {
        try
        {
            using var document = JsonStrings.ParseDocument(body);
            var root = document.RootElement;
            var code = RequiredCode(root, body);
            var message = RequiredString(root, "message", body);
            List<KlingAIV4TaskItem>? tasks = null;
            if (root.TryGetProperty("data", out var data) && data.ValueKind != JsonValueKind.Null)
            {
                if (data.ValueKind != JsonValueKind.Array)
                {
                    throw Invalid(body);
                }

                tasks = [];
                foreach (var item in data.EnumerateArray())
                {
                    tasks.Add(ParseTask(item, body));
                }
            }

            return new KlingAIV4TaskQueryResponse
            {
                Code = code,
                Message = message,
                Data = tasks,
            };
        }
        catch (JsonException)
        {
            throw Invalid(body);
        }
    }

    /// <summary>
    /// Reads <c>GET /tasks?task_ids=...</c>. Redirects are validated like any download. Maps to <c>queryKlingV4Task</c>.
    /// </summary>
    internal static async Task<KlingAIV4TaskQueryResult> QueryKlingV4TaskAsync(
        KlingAIProvider provider,
        string taskId,
        IEnumerable<KeyValuePair<string, string>>? callHeaders,
        CancellationToken cancellationToken,
        CancellationToken? bodyCancellationToken = null
    )
    {
        var baseUrl = provider.Options.BaseUrl;
        var headers = ProviderExchange.Merge(
            await provider
                .CreateHeadersAsync(apiKeyOnly: true, cancellationToken)
                .ConfigureAwait(false),
            callHeaders
        );
        var uri = new UriBuilder(ApiKeys.Combine(baseUrl, "/tasks"))
        {
            Query = "task_ids=" + Uri.EscapeDataString(taskId),
        }.Uri;
        ProviderExchangeResult response;
        try
        {
            response = await ProviderExchange
                .GetResponseUrlAsync(
                    provider._httpClient,
                    uri.AbsoluteUri,
                    baseUrl,
                    Download.ValidateDownloadUrl,
                    headers,
                    cancellationToken,
                    ProviderExchange.DownloadClient(provider.Options),
                    ProviderExchange.UserAgentOnly(headers),
                    bodyCancellationToken: bodyCancellationToken
                )
                .ConfigureAwait(false);
        }
        catch (ApiException exception)
            when (KlingAIError.ErrorMessage(exception.ResponseBody) is { } message)
        {
            throw ProviderHttp.MapStatus(exception.StatusCode, message, exception.ResponseBody);
        }

        var value = ParseTaskQueryResponse(response.Body);
        var task = value.Data?.FirstOrDefault(item => item.Id == taskId);
        return new KlingAIV4TaskQueryResult(value, task, response.Headers);
    }

    private static KlingAIV4TaskItem ParseTask(JsonElement item, string body)
    {
        if (item.ValueKind != JsonValueKind.Object)
        {
            throw Invalid(body);
        }

        List<KlingAIV4TaskOutput>? outputs = null;
        if (NullableArray(item, "outputs", body) is { } outputArray)
        {
            outputs = [];
            foreach (var output in outputArray.EnumerateArray())
            {
                RequireObject(output, body);
                outputs.Add(
                    new KlingAIV4TaskOutput
                    {
                        Type = RequiredString(output, "type", body),
                        Id = OptionalString(output, "id", body),
                        Url = OptionalString(output, "url", body),
                        WatermarkUrl = OptionalString(output, "watermark_url", body),
                        Duration = OptionalString(output, "duration", body),
                        GroupId = OptionalString(output, "group_id", body),
                        ExpiresAt = OptionalNumber(output, "expires_at", body),
                    }
                );
            }
        }

        KlingAIV4TaskUsage? usage = null;
        if (
            item.TryGetProperty("usage", out var usageElement)
            && usageElement.ValueKind != JsonValueKind.Null
        )
        {
            RequireObject(usageElement, body);
            usage = new KlingAIV4TaskUsage
            {
                InputDuration = OptionalString(usageElement, "input_duration", body),
                OutputDuration = OptionalString(usageElement, "output_duration", body),
            };
        }

        List<KlingAIV4TaskBilling>? billing = null;
        if (NullableArray(item, "billing", body) is { } billingArray)
        {
            billing = [];
            foreach (var entry in billingArray.EnumerateArray())
            {
                RequireObject(entry, body);
                billing.Add(
                    new KlingAIV4TaskBilling
                    {
                        ChargeType = OptionalString(entry, "charge_type", body),
                        CashType = OptionalString(entry, "cash_type", body),
                        Amount = OptionalString(entry, "amount", body),
                        Currency = OptionalString(entry, "currency", body),
                        PackageType = OptionalString(entry, "package_type", body),
                        ListPrice = OptionalString(entry, "list_price", body),
                        ListPriceOriginal = OptionalString(entry, "list_price_original", body),
                    }
                );
            }
        }

        return new KlingAIV4TaskItem
        {
            Id = RequiredString(item, "id", body),
            Status = RequiredString(item, "status", body),
            Message = OptionalString(item, "message", body),
            Outputs = outputs,
            Usage = usage,
            Billing = billing,
            Raw = item.GetRawText(),
        };
    }

    private static double? ParseFiniteNonNegativeNumber(string? value)
    {
        if (value == null || value.Trim().Length == 0)
        {
            return null;
        }

        return
            double.TryParse(
                value.Trim(),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out var parsed
            )
            && !double.IsNaN(parsed)
            && !double.IsInfinity(parsed)
            && parsed >= 0
            ? parsed
            : null;
    }

    private static void Set(JsonObject target, string name, string? value)
    {
        if (value != null)
        {
            target[name] = value;
        }
    }

    private static ApiException Invalid(string body) => new("Invalid JSON response", 200, body);

    private static void RequireObject(JsonElement element, string body)
    {
        if (element.ValueKind != JsonValueKind.Object)
        {
            throw Invalid(body);
        }
    }

    private static int RequiredCode(JsonElement root, string body)
    {
        RequireObject(root, body);
        return
            root.TryGetProperty("code", out var code)
            && code.ValueKind == JsonValueKind.Number
            && code.TryGetInt32(out var value)
            ? value
            : throw Invalid(body);
    }

    private static string RequiredString(JsonElement element, string name, string body)
    {
        return
            element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetStringValue()!
            : throw Invalid(body);
    }

    private static string? OptionalString(JsonElement element, string name, string body)
    {
        if (!element.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        return value.ValueKind == JsonValueKind.String
            ? value.GetStringValue()
            : throw Invalid(body);
    }

    private static double? OptionalNumber(JsonElement element, string name, string body)
    {
        if (!element.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        return value.ValueKind == JsonValueKind.Number ? value.GetDouble() : throw Invalid(body);
    }

    private static JsonElement? NullableArray(JsonElement element, string name, string body)
    {
        if (!element.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        return value.ValueKind == JsonValueKind.Array ? value : throw Invalid(body);
    }
}
