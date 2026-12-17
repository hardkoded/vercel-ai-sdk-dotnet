// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.Meta;

/// <summary>A reason Meta blocked a video. Maps to <c>MetaVideoBlockReason</c>.</summary>
public sealed class MetaVideoBlockReason
{
    /// <summary>The rule that blocked the video.</summary>
    public string? Rule { get; init; }

    /// <summary>The type of content that matched the rule.</summary>
    public string? ContentType { get; init; }
}

/// <summary>The error of a failed Meta video job. Maps to <c>MetaVideoErrorMetadata</c>.</summary>
public sealed class MetaVideoErrorMetadata
{
    /// <summary>Meta's error code.</summary>
    public string? Code { get; init; }

    /// <summary>Meta's error message.</summary>
    public string? Message { get; init; }

    /// <summary>Whether Meta says the job can be retried.</summary>
    public bool? Retryable { get; init; }

    /// <summary>Why the video was blocked, when it was.</summary>
    public IReadOnlyList<MetaVideoBlockReason>? BlockReasons { get; init; }
}

/// <summary>Usage reported for a completed job. Maps to <c>MetaVideoUsageMetadata</c>.</summary>
public sealed class MetaVideoUsageMetadata
{
    /// <summary>Seconds of video generated.</summary>
    public double? OutputVideoSeconds { get; init; }

    /// <summary>Seconds of input video.</summary>
    public double? InputVideoSeconds { get; init; }

    /// <summary>Number of input images.</summary>
    public double? InputImages { get; init; }
}

/// <summary>Metadata of one Meta video job. Maps to <c>MetaVideoJobMetadata</c>.</summary>
public class MetaVideoJobMetadata
{
    /// <summary>Video id.</summary>
    public string Id { get; init; } = string.Empty;

    /// <summary>Job status.</summary>
    public string? Status { get; init; }

    /// <summary>Length of the video in seconds.</summary>
    public long? Seconds { get; init; }

    /// <summary>Frame size, such as <c>1280x720</c>.</summary>
    public string? Size { get; init; }

    /// <summary>Creation time, in Unix seconds.</summary>
    public double? CreatedAt { get; init; }

    /// <summary>Completion time, in Unix seconds.</summary>
    public double? CompletedAt { get; init; }

    /// <summary>How many reference videos the request carried.</summary>
    public int ReferenceVideoCount { get; init; }

    /// <summary>Whether the request continued a previous video.</summary>
    public bool HasPreviousVideo { get; init; }

    /// <summary>Usage, when Meta reported a valid one.</summary>
    public MetaVideoUsageMetadata? Usage { get; init; }

    /// <summary>The job error, for a failed job.</summary>
    public MetaVideoErrorMetadata? Error { get; init; }

    internal virtual JsonObject ToJsonObject()
    {
        var result = new JsonObject { ["id"] = Id };
        Set(result, "status", Status);
        Set(result, "seconds", Seconds);
        Set(result, "size", Size);
        Set(result, "createdAt", CreatedAt);
        Set(result, "completedAt", CompletedAt);
        result["referenceVideoCount"] = ReferenceVideoCount;
        result["hasPreviousVideo"] = HasPreviousVideo;
        if (Usage is { } usage)
        {
            var node = new JsonObject();
            Set(node, "outputVideoSeconds", usage.OutputVideoSeconds);
            Set(node, "inputVideoSeconds", usage.InputVideoSeconds);
            Set(node, "inputImages", usage.InputImages);
            result["usage"] = node;
        }

        if (Error is { } error)
        {
            var node = new JsonObject();
            Set(node, "code", error.Code);
            Set(node, "message", error.Message);
            if (error.Retryable is { } retryable)
            {
                node["retryable"] = retryable;
            }

            if (error.BlockReasons is { } reasons)
            {
                var array = new JsonArray();
                foreach (var reason in reasons)
                {
                    var item = new JsonObject();
                    Set(item, "rule", reason.Rule);
                    Set(item, "contentType", reason.ContentType);
                    array.Add(item);
                }

                node["blockReasons"] = array;
            }

            result["error"] = node;
        }

        return result;
    }

    private static void Set(JsonObject target, string name, string? value)
    {
        if (value != null)
        {
            target[name] = value;
        }
    }

    private static void Set(JsonObject target, string name, double? value)
    {
        if (value is { } number)
        {
            target[name] = number % 1 == 0 && Math.Abs(number) < 1e15 ? (long)number : number;
        }
    }

    private static void Set(JsonObject target, string name, long? value)
    {
        if (value is { } number)
        {
            target[name] = number;
        }
    }
}

/// <summary>
/// The <c>providerMetadata.meta</c> of a Meta video result: the job metadata and the metadata of every job of the call.
/// Maps to <c>MetaVideoProviderMetadata</c>.
/// </summary>
public sealed class MetaVideoProviderMetadata : MetaVideoJobMetadata
{
    /// <summary>The metadata of each video. Core concatenates it across <c>n &gt; 1</c> calls.</summary>
    public IReadOnlyList<MetaVideoJobMetadata>? Videos { get; init; }

    internal override JsonObject ToJsonObject()
    {
        var result = base.ToJsonObject();
        if (Videos is { } videos)
        {
            var array = new JsonArray();
            foreach (var video in videos)
            {
                array.Add(video.ToJsonObject());
            }

            result["videos"] = array;
        }

        return result;
    }
}

/// <summary>
/// Thrown when a Meta video job finished (<c>status: completed</c>) but downloading the MP4 from
/// <c>/v1/videos/{video_id}/content</c> failed. A retryable failure (<c>429</c>/<c>5xx</c>) is still retried as a status check
/// without creating the job again, and the completed job's metadata stays available if delivery fails for good.
/// Maps to <c>MetaVideoContentDeliveryError</c>.
/// </summary>
public sealed class MetaVideoContentDeliveryError : ApiException
{
    /// <summary>Creates the error.</summary>
    public MetaVideoContentDeliveryError(
        string videoId,
        MetaVideoJobMetadata videoMetadata,
        string message,
        string url,
        int? statusCode = null,
        IReadOnlyDictionary<string, string>? responseHeaders = null,
        string? responseBody = null,
        bool isRetryable = false,
        object? data = null,
        Exception? cause = null
    )
        : base(
            message,
            url,
            null,
            statusCode,
            responseHeaders,
            responseBody,
            cause,
            isRetryable,
            data
        )
    {
        VideoId = videoId;
        VideoMetadata = videoMetadata;
        ProviderMetadata = new MetaVideoProviderMetadata
        {
            Id = videoMetadata.Id,
            Status = videoMetadata.Status,
            Seconds = videoMetadata.Seconds,
            Size = videoMetadata.Size,
            CreatedAt = videoMetadata.CreatedAt,
            CompletedAt = videoMetadata.CompletedAt,
            ReferenceVideoCount = videoMetadata.ReferenceVideoCount,
            HasPreviousVideo = videoMetadata.HasPreviousVideo,
            Usage = videoMetadata.Usage,
            Error = videoMetadata.Error,
            Videos = [videoMetadata],
        };
    }

    /// <summary>Upstream error name. Maps to <c>MetaVideoContentDeliveryError.name</c>.</summary>
    public new string ErrorName => "AI_MetaVideoContentDeliveryError";

    /// <summary>Always <c>content_unavailable</c>.</summary>
    public string Code => "content_unavailable";

    /// <summary>Id of the completed video.</summary>
    public string VideoId { get; }

    /// <summary>Metadata of the completed job.</summary>
    public MetaVideoJobMetadata VideoMetadata { get; }

    /// <summary>The <c>providerMetadata.meta</c> the job would have returned.</summary>
    public MetaVideoProviderMetadata ProviderMetadata { get; }
}
