// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Prompt;

/// <summary>Prompt conversion before a model call. Maps to <c>convert-to-language-model-prompt.ts</c>.</summary>
public static class LanguageModelPrompts
{
    /// <summary>
    /// Downloads the files whose URLs the model cannot read itself and inlines their bytes. Maps to <c>convertToLanguageModelPrompt</c>.
    /// </summary>
    /// <param name="messages">The prompt messages.</param>
    /// <param name="supportedUrls">The model's <see cref="ILanguageModel.SupportedUrls"/>.</param>
    /// <param name="download">Custom download function. When it is null, URLs are downloaded with <see cref="DefaultDownloadFunction"/>.</param>
    /// <param name="abortSignal">Cancellation for the downloads.</param>
    /// <param name="provider">Provider of the model. It is only used to convert the deprecated <c>file-id</c> and <c>image-file-id</c> tool result parts with a string file id.</param>
    public static async Task<IReadOnlyList<ModelMessage>> ConvertToLanguageModelPromptAsync(
        IReadOnlyList<ModelMessage> messages,
        IReadOnlyDictionary<string, string> supportedUrls,
        Func<IReadOnlyList<DownloadRequestItem>, Task<IReadOnlyList<DownloadResult>>>? download,
        CancellationToken abortSignal = default,
        string? provider = null
    )
    {
        if (messages is null)
        {
            throw new ArgumentNullException(nameof(messages));
        }

        messages = ToolModelMessage.ExpandApprovalResponses(messages);
        var downloaded = await DownloadAssetsAsync(
                messages,
                download ?? DefaultDownloadFunction.Create(null, abortSignal),
                supportedUrls ?? UrlSupport.None,
                abortSignal
            )
            .ConfigureAwait(false);
        var converted = new List<ModelMessage>(messages.Count);
        foreach (var message in messages)
        {
            converted.Add(ConvertToLanguageModelMessage(message, downloaded, provider));
        }

        ThrowIfToolResultsAreMissing(converted);
        return CombineConsecutiveToolMessages(converted);
    }

    // Maps to "combine consecutive tool messages into a single tool message". A tool message that carries only a local approval
    // response is an empty tool message upstream: it is dropped, and its provider options are merged into the combined message.
    // A provider-executed approval response is a part of the combined message, and so is the result of a denied one.
    private static IReadOnlyList<ModelMessage> CombineConsecutiveToolMessages(
        IReadOnlyList<ModelMessage> messages
    )
    {
        var combined = new List<ModelMessage>(messages.Count);
        var results = new List<ToolModelMessage>();
        var approvals = new List<ToolApprovalResponseModelMessage>();

        // Upstream's loop adds these results after the approval responses, at the end of the tool messages.
        var denied = new List<ToolModelMessage>();
        IReadOnlyDictionary<string, JsonElement>? options = null;
        ModelMessage? only = null;
        var open = false;

        // The options of the combined message so far move onto its last part, before more parts follow it.
        void MoveOptionsToLastPart(bool lastPartIsResult)
        {
            if (options == null)
            {
                return;
            }

            if (lastPartIsResult)
            {
                var last = results.Count - 1;
                results[last] = WithProviderOptions(
                    results[last],
                    Generation.MergeProviderOptions(options, results[last].ProviderOptions)
                );
            }
            else if (approvals.Count > 0)
            {
                var last = approvals.Count - 1;
                var response = approvals[last];
                approvals[last] = new ToolApprovalResponseModelMessage(
                    response.ApprovalId,
                    response.Approved,
                    response.Reason,
                    response.ProviderExecuted
                )
                {
                    PrecedingResults = response.PrecedingResults,
                    ProviderOptions = Generation.MergeProviderOptions(
                        options,
                        response.ProviderOptions
                    ),
                };
            }
        }

        void Join(
            IReadOnlyList<ToolModelMessage> next,
            ToolApprovalResponseModelMessage? approval,
            IReadOnlyDictionary<string, JsonElement>? nextOptions,
            ModelMessage source
        )
        {
            var hasLastPart = results.Count > 0 || approvals.Count > 0;
            var lastPartIsResult =
                results.Count > 0
                && (
                    approvals.Count == 0
                    || approvals[approvals.Count - 1].PrecedingResults < results.Count
                );
            only = open ? null : source;
            if (open)
            {
                MoveOptionsToLastPart(lastPartIsResult);
            }

            results.AddRange(next);
            if (approval != null)
            {
                approvals.Add(
                    new ToolApprovalResponseModelMessage(
                        approval.ApprovalId,
                        approval.Approved,
                        approval.Reason,
                        providerExecuted: true
                    )
                    {
                        PrecedingResults = results.Count,
                    }
                );
                if (approval.DeniedToolResult is { } deniedResult)
                {
                    denied.Add(deniedResult);
                    only = null;
                }
            }

            options =
                !open ? nextOptions
                : hasLastPart ? nextOptions
                : Generation.MergeProviderOptions(options, nextOptions);
            open = true;
        }

        void Flush()
        {
            // Upstream combines the message that carries the denied results too, so the options move first.
            if (denied.Count > 0 && (results.Count > 0 || approvals.Count > 0))
            {
                MoveOptionsToLastPart(
                    results.Count > 0
                        && (
                            approvals.Count == 0
                            || approvals[approvals.Count - 1].PrecedingResults < results.Count
                        )
                );
                options = null;
            }

            results.AddRange(denied);
            if (open && (results.Count > 0 || approvals.Count > 0))
            {
                if (only != null)
                {
                    combined.Add(only);
                }
                else
                {
                    var message =
                        results.Count > 0
                            ? new ToolModelMessage(results.ToArray())
                            {
                                ApprovalResponses = approvals.ToArray(),
                                MessageProviderOptions = options,
                            }
                            : new ToolModelMessage(approvals.ToArray())
                            {
                                MessageProviderOptions = options,
                            };
                    combined.Add(message);
                }
            }

            open = false;
            results.Clear();
            approvals.Clear();
            denied.Clear();
            options = null;
            only = null;
        }

        foreach (var message in messages)
        {
            switch (message)
            {
                case ToolModelMessage tool:
                    Join(tool.Results, null, tool.MessageProviderOptions, tool);
                    break;
                case ToolApprovalResponseModelMessage approval:
                    Join(
                        [],
                        approval.ProviderExecuted ? approval : null,
                        approval.MessageProviderOptions,
                        approval
                    );
                    break;
                default:
                    Flush();
                    combined.Add(message);
                    break;
            }
        }

        Flush();
        return combined;
    }

    private static ToolModelMessage WithProviderOptions(
        ToolModelMessage result,
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    )
    {
        if (result.OutputContent is not null)
        {
            return new ToolModelMessage(
                result.ToolCallId,
                result.ToolName,
                result.OutputContent,
                result.ProviderMetadata
            )
            {
                ProviderOptions = providerOptions,
                OutputProviderOptions = result.OutputProviderOptions,
            };
        }

        return new ToolModelMessage(
            result.ToolCallId,
            result.ToolName,
            result.OutputType == "execution-denied"
                ? result.ExecutionDeniedReason
                : result.OutputJson,
            result.IsError,
            result.OutputType,
            result.ProviderMetadata
        )
        {
            ProviderOptions = providerOptions,
            OutputProviderOptions = result.OutputProviderOptions,
        };
    }

    // The tool-call bookkeeping at the end of convertToLanguageModelPrompt: every tool call needs a result before the next user or system message.
    private static void ThrowIfToolResultsAreMissing(IReadOnlyList<ModelMessage> messages)
    {
        var toolCallIds = new List<string>();
        foreach (var message in messages)
        {
            switch (message)
            {
                case AssistantModelMessage assistant:
                    foreach (var part in assistant.Parts)
                    {
                        if (
                            part is AssistantToolCallPart { ToolCall.ProviderExecuted: false } call
                            && !toolCallIds.Contains(call.ToolCall.ToolCallId)
                        )
                        {
                            toolCallIds.Add(call.ToolCall.ToolCallId);
                        }
                    }

                    break;
                case ToolModelMessage tool:
                    foreach (var result in tool.Results)
                    {
                        toolCallIds.Remove(result.ToolCallId);
                    }

                    break;
                case UserModelMessage or SystemModelMessage:
                    if (toolCallIds.Count > 0)
                    {
                        throw new MissingToolResultsError(toolCallIds.ToArray());
                    }

                    break;
            }
        }

        if (toolCallIds.Count > 0)
        {
            throw new MissingToolResultsError(toolCallIds.ToArray());
        }
    }

    /// <summary>
    /// Converts a message to its language model form. Maps to <c>convertToLanguageModelMessage</c>.
    /// </summary>
    /// <param name="message">The message to convert.</param>
    /// <param name="downloadedAssets">Downloaded data by URL. Only available if the model does not support URLs.</param>
    /// <param name="provider">Provider of the model. It is only used to convert the deprecated <c>file-id</c> and <c>image-file-id</c> tool result parts with a string file id.</param>
    public static ModelMessage ConvertToLanguageModelMessage(
        ModelMessage message,
        IReadOnlyDictionary<string, DownloadResult> downloadedAssets,
        string? provider = null
    )
    {
        var warnings = new List<ModelWarning>();
        var converted = message switch
        {
            UserModelMessage user => ConvertUserMessage(user, downloadedAssets),
            ToolModelMessage tool => ConvertToolMessage(tool, downloadedAssets, provider, warnings),
            AssistantModelMessage assistant => ConvertAssistantMessage(
                assistant,
                downloadedAssets,
                provider,
                warnings
            ),
            ToolApprovalResponseModelMessage { ProviderOptions: not null } approval =>
                new ToolApprovalResponseModelMessage(
                    approval.ApprovalId,
                    approval.Approved,
                    approval.Reason,
                    approval.ProviderExecuted
                )
                {
                    DeniedToolResult = approval.DeniedToolResult,
                    MessageProviderOptions = approval.MessageProviderOptions,
                    PrecedingResults = approval.PrecedingResults,
                },
            _ => ConvertOtherMessage(message),
        };
        if (warnings.Count > 0)
        {
            LogWarnings.Log(new LogWarningsOptions(warnings));
        }

        // The summary flag is never forwarded to providers.
        return converted.Summary is null ? converted : converted.CopyWithSummary(null);
    }

    // System messages pass through unchanged, and so do approval responses without provider options. Upstream builds a new
    // approval response part without the options of the input. Upstream switches on the
    // role string and throws InvalidMessageRoleError for any other role.
    private static ModelMessage ConvertOtherMessage(ModelMessage message)
    {
        if (message.Role is not ("system" or "user" or "assistant" or "tool"))
        {
            throw new InvalidMessageRoleError(message.Role);
        }

        return message;
    }

    /// <summary>Downloads files from URLs in the user messages. Maps to <c>downloadAssets</c>.</summary>
    /// <returns>Downloaded data by URL. Only URLs the download function returned data for.</returns>
    public static async Task<IReadOnlyDictionary<string, DownloadResult>> DownloadAssetsAsync(
        IReadOnlyList<ModelMessage> messages,
        Func<IReadOnlyList<DownloadRequestItem>, Task<IReadOnlyList<DownloadResult>>> download,
        IReadOnlyDictionary<string, string> supportedUrls,
        CancellationToken abortSignal = default
    )
    {
        var planned = new List<DownloadRequestItem>();
        foreach (var message in messages)
        {
            if (message is UserModelMessage user)
            {
                foreach (var part in user.Content)
                {
                    PlanDownload(part, planned, supportedUrls, abortSignal);
                }
            }
            else if (message is ToolModelMessage tool)
            {
                foreach (var toolResult in tool.Results)
                {
                    PlanToolResultDownloads(toolResult, planned, supportedUrls, abortSignal);
                }
            }
            else if (message is AssistantModelMessage assistant)
            {
                foreach (var part in assistant.Parts)
                {
                    if (part is AssistantToolResultPart assistantResult)
                    {
                        PlanToolResultDownloads(
                            assistantResult.Output,
                            planned,
                            supportedUrls,
                            abortSignal
                        );
                    }
                }
            }
        }

        // Like upstream, the download function is called even when the batch is empty.
        var result = new Dictionary<string, DownloadResult>(StringComparer.Ordinal);
        var downloadedFiles = await download(planned).ConfigureAwait(false);
        if (downloadedFiles.Count != planned.Count)
        {
            throw new InvalidOperationException(
                "The download function returned "
                    + downloadedFiles.Count
                    + " results for "
                    + planned.Count
                    + " requested downloads."
            );
        }

        for (var i = 0; i < downloadedFiles.Count && i < planned.Count; i++)
        {
            if (downloadedFiles[i] is { } file)
            {
                result[planned[i].Url.ToString()] = file;
            }
        }

        return result;
    }

    private static void PlanDownload(
        UserContentPart part,
        List<DownloadRequestItem> planned,
        IReadOnlyDictionary<string, string> supportedUrls,
        CancellationToken abortSignal
    )
    {
        if (part is FileContentPart file && TryGetUrl(file, out var url))
        {
            planned.Add(
                new DownloadRequestItem(
                    url,
                    UrlSupport.IsUrlSupported(file.MediaType, url.ToString(), supportedUrls)
                )
                {
                    AbortSignal = abortSignal,
                }
            );
        }
    }

    // Tool results (and provider-executed tool results in assistant messages) with output type "content" carry files that are downloaded like user files.
    private static void PlanToolResultDownloads(
        ToolModelMessage result,
        List<DownloadRequestItem> planned,
        IReadOnlyDictionary<string, string> supportedUrls,
        CancellationToken abortSignal
    )
    {
        if (result.OutputContent is null)
        {
            return;
        }

        foreach (var part in result.OutputContent)
        {
            PlanDownload(
                GetDownloadableFilePart(part) ?? part,
                planned,
                supportedUrls,
                abortSignal
            );
        }
    }

    // Maps to getDownloadableFilePart: resolves the deprecated "file-url" and "image-url" tool result parts to the file shape.
    private static FileContentPart? GetDownloadableFilePart(UserContentPart part)
    {
        switch (part)
        {
            case FileContentPart file:
                return file;
            case FileUrlContentPart fileUrl:
                return new FileContentPart(
                    fileUrl.MediaType ?? GetMediaTypeFromUrl(fileUrl.Url),
                    fileUrl.Url,
                    null,
                    null
                )
                {
                    ProviderOptions = fileUrl.ProviderOptions,
                };
            case ImageUrlContentPart imageUrl:
                return new FileContentPart("image", imageUrl.Url, null, null)
                {
                    ProviderOptions = imageUrl.ProviderOptions,
                };
            default:
                return null;
        }
    }

    /// <summary>Maps the <c>content</c> output of a tool result to its language model form. Maps to <c>mapToolResultOutput</c>.</summary>
    /// <param name="output">The parts of the <c>content</c> output.</param>
    /// <param name="downloadedAssets">Downloaded data by URL.</param>
    /// <param name="provider">Provider of the model. It is only used to convert the deprecated <c>file-id</c> and <c>image-file-id</c> parts with a string file id.</param>
    /// <param name="warnings">Receives the deprecation warnings.</param>
    public static IReadOnlyList<UserContentPart> MapToolResultOutput(
        IReadOnlyList<UserContentPart> output,
        IReadOnlyDictionary<string, DownloadResult> downloadedAssets,
        string? provider = null,
        ICollection<ModelWarning>? warnings = null
    )
    {
        var sink = warnings ?? new List<ModelWarning>();
        var content = new List<UserContentPart>(output.Count);
        foreach (var part in output)
        {
            content.Add(ConvertToolResultPart(part, downloadedAssets, provider, sink));
        }

        return content;
    }

    private static ToolModelMessage ConvertToolResult(
        ToolModelMessage result,
        IReadOnlyDictionary<string, DownloadResult> downloaded,
        string? provider,
        List<ModelWarning> warnings
    )
    {
        if (result.OutputContent is null)
        {
            return result;
        }

        var content = MapToolResultOutput(result.OutputContent, downloaded, provider, warnings);
        var changed = false;
        for (var i = 0; i < content.Count; i++)
        {
            changed |= !ReferenceEquals(content[i], result.OutputContent[i]);
        }

        if (!changed)
        {
            return result;
        }

        return new ToolModelMessage(
            result.ToolCallId,
            result.ToolName,
            content,
            result.ProviderMetadata
        )
        {
            ProviderOptions = result.ProviderOptions,
            OutputProviderOptions = result.OutputProviderOptions,
            MessageProviderOptions = result.MessageProviderOptions,
        };
    }

    // Maps to mapToolResultOutput for the deprecated tool result content parts.
    private static UserContentPart ConvertToolResultPart(
        UserContentPart part,
        IReadOnlyDictionary<string, DownloadResult> downloaded,
        string? provider,
        ICollection<ModelWarning> warnings
    )
    {
        switch (part)
        {
            case FileContentPart file:
                return ConvertFilePart(file, downloaded);
            case FileUrlContentPart fileUrl:
            {
                var mediaType = fileUrl.MediaType ?? GetMediaTypeFromUrl(fileUrl.Url);
                var message =
                    "The \"file-url\" type for tool result content is deprecated. Use the \"file\" type with mediaType and { type: 'url', url } instead.";
                if (fileUrl.MediaType is null)
                {
                    var inferenceSuffix =
                        mediaType == "application/octet-stream"
                            ? "Unable to infer media type from URL. Defaulting to 'application/octet-stream'."
                            : $"Inferred media type '{mediaType}' from URL.";
                    message =
                        $"The \"file-url\" tool result content part with URL \"{fileUrl.Url}\" is missing a \"mediaType\". {inferenceSuffix} {message}";
                }

                warnings.Add(
                    new DeprecatedWarning("\"tool-result\" content of type \"file-url\"", message)
                );
                return GetDownloadableFilePart(fileUrl) is { } converted
                    ? ConvertFilePart(converted, downloaded)
                    : part;
            }

            case ImageUrlContentPart imageUrl:
                warnings.Add(
                    new DeprecatedWarning(
                        "\"tool-result\" content of type \"image-url\"",
                        "The \"image-url\" type for tool result content is deprecated. Use the \"file\" type with mediaType 'image' (or a specific image/* subtype) and { type: 'url', url } instead."
                    )
                );
                return GetDownloadableFilePart(imageUrl) is { } image
                    ? ConvertFilePart(image, downloaded)
                    : part;
            case FileDataContentPart fileData:
                warnings.Add(DeprecatedData("file-data"));
                return new FileContentPart(
                    fileData.MediaType,
                    null,
                    DecodeBase64(fileData.Data),
                    fileData.FileName
                )
                {
                    ProviderOptions = fileData.ProviderOptions,
                };
            case FileIdContentPart fileId:
                warnings.Add(DeprecatedReference("file-id"));
                return FileContentPart.FromProviderReference(
                    "application",
                    ConvertFileIdToProviderReference(fileId.FileId, fileId.FileIds, provider),
                    null,
                    fileId.ProviderOptions
                );
            case FileReferenceContentPart fileReference:
                warnings.Add(DeprecatedReference("file-reference"));
                return FileContentPart.FromProviderReference(
                    "application",
                    fileReference.ProviderReference,
                    null,
                    fileReference.ProviderOptions
                );
            case ImageDataContentPart imageData:
                warnings.Add(DeprecatedData("image-data"));
                return new FileContentPart(
                    imageData.MediaType,
                    null,
                    DecodeBase64(imageData.Data),
                    null
                )
                {
                    ProviderOptions = imageData.ProviderOptions,
                };
            case ImageFileIdContentPart imageFileId:
                warnings.Add(DeprecatedReference("image-file-id"));
                return FileContentPart.FromProviderReference(
                    "image",
                    ConvertFileIdToProviderReference(
                        imageFileId.FileId,
                        imageFileId.FileIds,
                        provider
                    ),
                    null,
                    imageFileId.ProviderOptions
                );
            case ImageFileReferenceContentPart imageFileReference:
                warnings.Add(DeprecatedReference("image-file-reference"));
                return FileContentPart.FromProviderReference(
                    "image",
                    imageFileReference.ProviderReference,
                    null,
                    imageFileReference.ProviderOptions
                );
            default:
                return part;
        }
    }

    // Accepts standard and URL-safe base64, with or without padding.
    private static byte[] DecodeBase64(string data)
    {
        var builder = new System.Text.StringBuilder(data.Length + 3);
        foreach (var c in data)
        {
            if (!char.IsWhiteSpace(c))
            {
                builder.Append(
                    c == '-' ? '+'
                    : c == '_' ? '/'
                    : c
                );
            }
        }

        var normalized = builder.ToString().TrimEnd('=');
        var remainder = normalized.Length % 4;
        if (remainder > 0)
        {
            normalized += new string('=', 4 - remainder);
        }

        return Convert.FromBase64String(normalized);
    }

    private static DeprecatedWarning DeprecatedData(string type)
    {
        return new DeprecatedWarning(
            "\"tool-result\" content of type \"" + type + "\"",
            "The \""
                + type
                + "\" type for tool result content is deprecated. Use the \"file\" type with mediaType and { type: 'data', data } instead."
        );
    }

    private static DeprecatedWarning DeprecatedReference(string type)
    {
        return new DeprecatedWarning(
            "\"tool-result\" content of type \"" + type + "\"",
            "The \""
                + type
                + "\" type for tool result content is deprecated. Use the \"file\" type with mediaType and { type: 'reference', reference } instead."
        );
    }

    // Maps to convertFileIdToProviderReference.
    private static IReadOnlyDictionary<string, string> ConvertFileIdToProviderReference(
        string? fileId,
        IReadOnlyDictionary<string, string>? fileIds,
        string? provider
    )
    {
        if (fileIds is not null)
        {
            return fileIds;
        }

        if (provider is null)
        {
            throw new InvalidOperationException(
                "Cannot convert string fileId to provider reference without a provider ID. "
                    + "Use a Record<string, string> fileId or switch to the file-reference type."
            );
        }

        return new Dictionary<string, string> { [provider] = fileId! };
    }

    private static readonly Dictionary<string, string> UrlExtensionToMediaType = new(
        StringComparer.Ordinal
    )
    {
        ["jpg"] = "image/jpeg",
        ["jpeg"] = "image/jpeg",
        ["png"] = "image/png",
        ["gif"] = "image/gif",
        ["webp"] = "image/webp",
        ["svg"] = "image/svg+xml",
        ["avif"] = "image/avif",
        ["heic"] = "image/heic",
        ["bmp"] = "image/bmp",
        ["tiff"] = "image/tiff",
        ["tif"] = "image/tiff",
        ["pdf"] = "application/pdf",
        ["mp4"] = "video/mp4",
        ["webm"] = "video/webm",
        ["mp3"] = "audio/mpeg",
        ["wav"] = "audio/wav",
        ["ogg"] = "audio/ogg",
    };

    // Maps to getMediaTypeFromUrl: infers an IANA media type from the file extension in the URL path.
    private static string GetMediaTypeFromUrl(
        string url,
        string fallbackMediaType = "application/octet-stream"
    )
    {
        if (Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            var path = uri.AbsolutePath;
            var extension = path.Substring(path.LastIndexOf('.') + 1).ToLowerInvariant();
            if (UrlExtensionToMediaType.TryGetValue(extension, out var mediaType))
            {
                return mediaType;
            }
        }

        return fallbackMediaType;
    }

    private static ToolModelMessage ConvertToolMessage(
        ToolModelMessage tool,
        IReadOnlyDictionary<string, DownloadResult> downloaded,
        string? provider,
        List<ModelWarning> warnings
    )
    {
        if (tool.Results.Count == 1 && ReferenceEquals(tool.Results[0], tool))
        {
            return ConvertToolResult(tool, downloaded, provider, warnings);
        }

        var results = new List<ToolModelMessage>(tool.Results.Count);
        var changed = false;
        foreach (var result in tool.Results)
        {
            var converted = ConvertToolResult(result, downloaded, provider, warnings);
            changed |= !ReferenceEquals(converted, result);
            results.Add(converted);
        }

        return changed
            ? new ToolModelMessage(results)
            {
                ApprovalResponses = tool.ApprovalResponses,
                MessageProviderOptions = tool.MessageProviderOptions,
            }
            : tool;
    }

    private static AssistantModelMessage ConvertAssistantMessage(
        AssistantModelMessage assistant,
        IReadOnlyDictionary<string, DownloadResult> downloaded,
        string? provider,
        List<ModelWarning> warnings
    )
    {
        var changed = false;
        var parts = new List<AssistantContentPart>(assistant.Parts.Count);
        foreach (var part in assistant.Parts)
        {
            // The approval requests are not part of the prompt. Empty text parts are removed unless they carry provider options.
            if (
                part is AssistantToolApprovalRequestPart
                || part is AssistantTextPart { Text.Length: 0, ProviderOptions: null }
            )
            {
                changed = true;
                continue;
            }

            if (part is AssistantToolResultPart toolResult)
            {
                var output = ConvertToolResult(toolResult.Output, downloaded, provider, warnings);
                if (!ReferenceEquals(output, toolResult.Output))
                {
                    changed = true;
                    parts.Add(
                        new AssistantToolResultPart(
                            toolResult.ToolCallId,
                            toolResult.ToolName,
                            output,
                            toolResult.ProviderOptions
                        )
                    );
                    continue;
                }
            }

            if (part is AssistantFilePart file)
            {
                var converted = ConvertAssistantFilePart(file);
                changed |= !ReferenceEquals(converted, file);
                parts.Add(converted);
                continue;
            }

            parts.Add(part);
        }

        return changed
            ? new AssistantModelMessage(
                assistant.Text,
                assistant.ToolCalls,
                assistant.Reasoning,
                assistant.ReasoningProviderOptions,
                parts
            )
            {
                ProviderOptions = assistant.ProviderOptions,
            }
            : assistant;
    }

    // Maps to the assistant "file" and "reasoning-file" cases: convertToLanguageModelV4FilePart turns a data URL, or a string
    // that is not a URL, into inline data and rejects a data URL that is already tagged as inline data. Nothing is downloaded.
    private static AssistantFilePart ConvertAssistantFilePart(AssistantFilePart file)
    {
        var input =
            file.Url is not null ? FilePartInput.FromString(file.Url)
            : file.Base64 is not null ? FilePartInput.TaggedData(file.Base64)
            : null;
        if (input is null)
        {
            return file;
        }

        var converted = FileParts.ConvertToLanguageModelV4FilePart(input);
        if (file.Url is null || converted is not { DataType: "data", Base64: { } base64 })
        {
            return file;
        }

        var mediaType = converted.MediaType ?? file.MediaType;
        return file is AssistantReasoningFilePart
            ? AssistantReasoningFilePart.FromBase64(mediaType, base64, file.ProviderOptions)
            : AssistantFilePart.FromBase64(mediaType, base64, file.FileName, file.ProviderOptions);
    }

    private static bool TryGetUrl(FileContentPart file, out Uri url)
    {
        url = null!;
        if (file.Url is null)
        {
            return false;
        }

        var converted = FileParts.ConvertToLanguageModelV4FilePart(
            FilePartInput.FromString(file.Url)
        );
        if (converted.DataType != "url" || converted.Url is null)
        {
            return false;
        }

        url = converted.Url;
        return true;
    }

    private static UserModelMessage ConvertUserMessage(
        UserModelMessage user,
        IReadOnlyDictionary<string, DownloadResult> downloaded
    )
    {
        var content = new List<UserContentPart>(user.Content.Count);
        foreach (var part in user.Content)
        {
            // Empty text parts are removed.
            if (part is TextContentPart { Text.Length: 0 })
            {
                continue;
            }

            content.Add(part is FileContentPart file ? ConvertFilePart(file, downloaded) : part);
        }

        return new UserModelMessage(content) { ProviderOptions = user.ProviderOptions };
    }

    // Maps to convertPartToLanguageModelPart for a URL that was downloaded.
    private static UserContentPart ConvertFilePart(
        FileContentPart file,
        IReadOnlyDictionary<string, DownloadResult> downloaded
    )
    {
        if (
            file.Url is not null
            && FileParts.ConvertToLanguageModelV4FilePart(FilePartInput.FromString(file.Url))
                is { DataType: "data", Base64: not null } dataUrl
        )
        {
            var dataUrlBytes = DecodeBase64(dataUrl.Base64);
            return new FileContentPart(
                MediaTypes.DetectMediaType(dataUrlBytes, "image")
                    ?? dataUrl.MediaType
                    ?? file.MediaType,
                null,
                dataUrlBytes,
                file.FileName
            )
            {
                ProviderOptions = file.ProviderOptions,
            };
        }

        if (
            !TryGetUrl(file, out var url)
            || !downloaded.TryGetValue(url.ToString(), out var result)
            || result.Data is null
        )
        {
            return file;
        }

        var mediaType = file.MediaType;
        if (
            result.MediaType != null
            && (string.IsNullOrEmpty(mediaType) || !MediaTypes.IsFullMediaType(mediaType))
        )
        {
            mediaType = result.MediaType;
        }

        var imageMediaType = MediaTypes.DetectMediaType(result.Data, "image");
        if (imageMediaType != null)
        {
            mediaType = imageMediaType;
        }

        return new FileContentPart(mediaType, null, result.Data, file.FileName)
        {
            ProviderOptions = file.ProviderOptions,
        };
    }
}
