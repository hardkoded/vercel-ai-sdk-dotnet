// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Ui;

/// <summary>The request <see cref="CallCompletionApi"/> passes to its fetch function. Maps to the <c>RequestInit</c> it builds.</summary>
public sealed class CompletionRequestInit
{
    /// <summary>HTTP method. Always <c>POST</c>.</summary>
    public string Method { get; init; } = "POST";

    /// <summary>JSON request body.</summary>
    public string Body { get; init; } = string.Empty;

    /// <summary>The <c>credentials</c> mode given by the caller, or null.</summary>
    public string? Credentials { get; init; }

    /// <summary>Request headers, including <c>user-agent</c>.</summary>
    public IReadOnlyDictionary<string, string> Headers { get; init; } =
        new Dictionary<string, string>();

    /// <summary>Aborts when the request is cancelled.</summary>
    public AbortSignal Signal { get; init; } = new();
}

/// <summary>Sends the completion request. The default sends it with <see cref="HttpClient"/>.</summary>
public delegate Task<HttpResponseMessage> CompletionFetch(string url, CompletionRequestInit init);

/// <summary>Stream protocols of <see cref="CallCompletionApiOptions.StreamProtocol"/>.</summary>
public static class CompletionStreamProtocol
{
    /// <summary>UI message stream (server-sent events).</summary>
    public const string Data = "data";

    /// <summary>Plain text stream.</summary>
    public const string Text = "text";
}

/// <summary>Options of <see cref="CallCompletionApi.CallAsync"/>. Maps to the options of <c>callCompletionApi</c>.</summary>
public sealed class CallCompletionApiOptions
{
    /// <summary>Completion endpoint.</summary>
    public string Api { get; init; } = string.Empty;

    /// <summary>The prompt to send.</summary>
    public string Prompt { get; init; } = string.Empty;

    /// <summary>The <c>credentials</c> mode, or null.</summary>
    public string? Credentials { get; init; }

    /// <summary>Extra request headers.</summary>
    public IReadOnlyDictionary<string, string>? Headers { get; init; }

    /// <summary>Extra JSON body properties.</summary>
    public JsonObject Body { get; init; } = new();

    /// <summary><c>data</c> (default) or <c>text</c>.</summary>
    public string? StreamProtocol { get; init; } = CompletionStreamProtocol.Data;

    /// <summary>Receives the completion so far.</summary>
    public Action<string> SetCompletion { get; init; } = static _ => { };

    /// <summary>Receives the loading state.</summary>
    public Action<bool> SetLoading { get; init; } = static _ => { };

    /// <summary>Receives the error, or null when it clears.</summary>
    public Action<Exception?> SetError { get; init; } = static _ => { };

    /// <summary>Receives the controller of the current request, or null when it ends.</summary>
    public Action<AbortController?> SetAbortController { get; init; } = static _ => { };

    /// <summary>Returns the controller of the current request.</summary>
    public Func<AbortController?>? GetAbortController { get; init; }

    /// <summary>Called with the prompt and the completion when the request ends.</summary>
    public Action<string, string>? OnFinish { get; init; }

    /// <summary>Called with the error when the request fails.</summary>
    public Action<Exception>? OnError { get; init; }

    /// <summary>Sends the request. Defaults to a shared <see cref="HttpClient"/>.</summary>
    public CompletionFetch? Fetch { get; init; }
}

/// <summary>Calls a completion endpoint. Maps to <c>callCompletionApi</c>.</summary>
public static class CallCompletionApi
{
    private static readonly HttpClient s_httpClient = new();

    /// <summary>
    /// Sends the prompt and streams the completion into the callbacks.
    /// Returns the completion, or null when the request was aborted or failed.
    /// </summary>
    public static async Task<string?> CallAsync(CallCompletionApiOptions options)
    {
        var abortController = new AbortController();
        var cancellation = new CancellationTokenSource();
        abortController.Signal.AddAbortHandler(() => CancelQuietly(cancellation));
        bool IsCurrentRequest() =>
            options.GetAbortController is null || options.GetAbortController() == abortController;

        try
        {
            options.SetLoading(true);
            options.SetError(null);

            options.SetAbortController(abortController);

            // Empty the completion immediately.
            options.SetCompletion(string.Empty);

            var requestBody = new JsonObject { ["prompt"] = options.Prompt };
            foreach (var property in options.Body)
            {
                requestBody[property.Key] = property.Value?.DeepClone();
            }

            var headers = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase)
            {
                ["Content-Type"] = "application/json",
            };
            if (options.Headers is not null)
            {
                foreach (var header in options.Headers)
                {
                    headers[header.Key] = header.Value;
                }
            }

            var fetch = options.Fetch ?? DefaultFetch;
            using var response = await fetch(
                    options.Api,
                    new CompletionRequestInit
                    {
                        Body = requestBody.StringifyJson(),
                        Credentials = options.Credentials,
                        Headers = ProviderValues.WithUserAgentSuffix(
                            headers,
                            "ai-sdk/" + AiSdkVersion.Version,
                            ProviderValues.GetRuntimeEnvironmentUserAgent()
                        ),
                        Signal = abortController.Signal,
                    }
                )
                .ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                throw await CreateUIApiCallError
                    .CreateAsync(
                        response,
                        options.Api,
                        "Failed to fetch the chat response.",
                        cancellation.Token
                    )
                    .ConfigureAwait(false);
            }

            // HttpResponseMessage has no null body: an absent body reads as a zero-length content.
            if (response.Content is null || response.Content.Headers.ContentLength == 0)
            {
                throw new EmptyResponseBodyError("The response body is empty.");
            }

            var result = new StringBuilder();
            var protocol = options.StreamProtocol ?? CompletionStreamProtocol.Data;
            switch (protocol)
            {
                case CompletionStreamProtocol.Text:
                {
                    using var body = await ReadBodyAsync(response, cancellation.Token)
                        .ConfigureAwait(false);
                    await ProcessTextStream
                        .ProcessAsync(
                            body,
                            chunk =>
                            {
                                result.Append(chunk);
                                if (IsCurrentRequest())
                                {
                                    options.SetCompletion(result.ToString());
                                }

                                return Task.CompletedTask;
                            },
                            cancellation.Token
                        )
                        .ConfigureAwait(false);
                    break;
                }

                case CompletionStreamProtocol.Data:
                {
                    using var body = await ReadBodyAsync(response, cancellation.Token)
                        .ConfigureAwait(false);
                    await foreach (
                        var part in JsonStreams
                            .ReadJsonEventsAsync(body, null, cancellation.Token)
                            .ConfigureAwait(false)
                    )
                    {
                        if (!part.Success)
                        {
                            throw part.Error!;
                        }

                        var streamPart = part.Value!.Value;
                        var type = ChunkString(streamPart, "type");
                        if (type == "text-delta")
                        {
                            result.Append(ChunkString(streamPart, "delta"));
                            if (IsCurrentRequest())
                            {
                                options.SetCompletion(result.ToString());
                            }
                        }
                        else if (type == "error")
                        {
                            throw new UIMessageStreamError(
                                "error",
                                string.Empty,
                                ChunkString(streamPart, "errorText") ?? string.Empty
                            );
                        }
                    }

                    break;
                }

                default:
                    throw new InvalidArgumentError(
                        "streamProtocol",
                        protocol,
                        "Unknown stream protocol: " + protocol
                    );
            }

            options.OnFinish?.Invoke(options.Prompt, result.ToString());

            return result.ToString();
        }
        catch (Exception error) when (IsAbort(error) && abortController.Signal.Aborted)
        {
            // Ignore abort errors as they are expected.
            return null;
        }
        catch (Exception error)
        {
            options.OnError?.Invoke(error);

            if (IsCurrentRequest())
            {
                options.SetError(error);
            }

            return null;
        }
        finally
        {
            // A newer request may have started while this one was settling.
            if (IsCurrentRequest())
            {
                options.SetAbortController(null);
                options.SetLoading(false);
            }

            cancellation.Dispose();
        }
    }

    private static string? ChunkString(JsonElement chunk, string name) =>
        chunk.ValueKind == JsonValueKind.Object
        && chunk.TryGetProperty(name, out var value)
        && value.ValueKind == JsonValueKind.String
            ? value.GetStringValue()
            : null;

    private static void CancelQuietly(CancellationTokenSource source)
    {
        try
        {
            source.Cancel();
        }
        catch (ObjectDisposedException)
        {
            // The request already ended.
        }
    }

    private static bool IsAbort(Exception error) =>
        error is OperationCanceledException || (error is NamedException { Name: "AbortError" });

    private static async Task<Stream> ReadBodyAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken
    )
    {
#if NET
        return await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
#else
        cancellationToken.ThrowIfCancellationRequested();
        return await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
#endif
    }

    private static async Task<HttpResponseMessage> DefaultFetch(
        string url,
        CompletionRequestInit init
    )
    {
        using var cancellation = new CancellationTokenSource();
        init.Signal.AddAbortHandler(() => CancelQuietly(cancellation));
        using var request = new HttpRequestMessage(new HttpMethod(init.Method), url)
        {
            Content = new StringContent(init.Body, Encoding.UTF8, "application/json"),
        };
        foreach (var header in init.Headers)
        {
            if (
                !request.Headers.TryAddWithoutValidation(header.Key, header.Value)
                && !header.Key.Equals("Content-Type", StringComparison.OrdinalIgnoreCase)
            )
            {
                request.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }
        }

        return await s_httpClient
            .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellation.Token)
            .ConfigureAwait(false);
    }
}
