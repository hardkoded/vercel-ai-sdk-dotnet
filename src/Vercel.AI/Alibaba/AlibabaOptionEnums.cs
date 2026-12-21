// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Alibaba;

/// <summary>Reasoning effort level. Maps to the <c>reasoningEffort</c> enum of <c>AlibabaLanguageModelChatOptions</c>.</summary>
public enum AlibabaReasoningEffort
{
    /// <summary><c>none</c>: disables thinking on models that can turn it off.</summary>
    None,

    /// <summary><c>minimal</c>.</summary>
    Minimal,

    /// <summary><c>low</c>.</summary>
    Low,

    /// <summary><c>medium</c>.</summary>
    Medium,

    /// <summary><c>high</c>.</summary>
    High,

    /// <summary><c>xhigh</c>.</summary>
    XHigh,

    /// <summary><c>max</c>.</summary>
    Max,
}

/// <summary>Prompt cache mode. Maps to the <c>promptCacheOptions.mode</c> enum of <c>AlibabaLanguageModelChatOptions</c>.</summary>
public enum AlibabaPromptCacheMode
{
    /// <summary><c>implicit</c>: places an automatic cache breakpoint at the end of the input.</summary>
    Implicit,

    /// <summary><c>explicit</c>: caches only at <c>cacheControl</c> breakpoints.</summary>
    Explicit,
}

/// <summary>Prompt cache lifetime. Maps to the <c>promptCacheOptions.ttl</c> enum of <c>AlibabaLanguageModelChatOptions</c>.</summary>
public enum AlibabaPromptCacheTtl
{
    /// <summary><c>5m</c>.</summary>
    FiveMinutes,

    /// <summary><c>1h</c>.</summary>
    OneHour,
}

/// <summary>Embedding text type. Maps to the <c>textType</c> enum of <c>AlibabaEmbeddingModelOptions</c>.</summary>
public enum AlibabaEmbeddingTextType
{
    /// <summary><c>query</c>.</summary>
    Query,

    /// <summary><c>document</c>.</summary>
    Document,
}

/// <summary>Embedding output vector type. Maps to the <c>outputType</c> enum of <c>AlibabaEmbeddingModelOptions</c>.</summary>
public enum AlibabaEmbeddingOutputType
{
    /// <summary><c>dense</c>.</summary>
    Dense,

    /// <summary><c>sparse</c>.</summary>
    Sparse,

    /// <summary><c>dense&amp;sparse</c>.</summary>
    DenseAndSparse,
}

/// <summary>Shot type of a video. Maps to the <c>shotType</c> enum of <c>AlibabaVideoModelOptions</c>.</summary>
public enum AlibabaVideoShotType
{
    /// <summary><c>single</c>.</summary>
    Single,

    /// <summary><c>multi</c>.</summary>
    Multi,
}

/// <summary>Type of an explicit media item. Maps to the <c>media[].type</c> enum of <c>AlibabaVideoModelOptions</c>.</summary>
public enum AlibabaVideoMediaType
{
    /// <summary><c>reference_image</c>.</summary>
    ReferenceImage,

    /// <summary><c>reference_video</c>.</summary>
    ReferenceVideo,

    /// <summary><c>reference_audio</c>.</summary>
    ReferenceAudio,

    /// <summary><c>first_frame</c>.</summary>
    FirstFrame,

    /// <summary><c>last_frame</c>.</summary>
    LastFrame,

    /// <summary><c>file</c>.</summary>
    File,

    /// <summary><c>link</c>.</summary>
    Link,
}

/// <summary>Aspect ratio of a video. Maps to the <c>ratio</c> enum of <c>AlibabaVideoModelOptions</c>.</summary>
public enum AlibabaVideoRatio
{
    /// <summary><c>adaptive</c>.</summary>
    Adaptive,

    /// <summary><c>21:9</c>.</summary>
    Ratio21x9,

    /// <summary><c>16:9</c>.</summary>
    Ratio16x9,

    /// <summary><c>9:16</c>.</summary>
    Ratio9x16,

    /// <summary><c>1:1</c>.</summary>
    Ratio1x1,

    /// <summary><c>4:3</c>.</summary>
    Ratio4x3,

    /// <summary><c>3:4</c>.</summary>
    Ratio3x4,
}

/// <summary>Task type of a wan3 video. Maps to the <c>referenceTaskType</c> enum of <c>AlibabaVideoModelOptions</c>.</summary>
public enum AlibabaVideoReferenceTaskType
{
    /// <summary><c>auto</c>.</summary>
    Auto,

    /// <summary><c>reference</c>.</summary>
    Reference,

    /// <summary><c>edit</c>.</summary>
    Edit,

    /// <summary><c>extend</c>.</summary>
    Extend,
}

/// <summary>Output container of a wan3 video. Maps to the <c>outputFormat</c> enum of <c>AlibabaVideoModelOptions</c>.</summary>
public enum AlibabaVideoOutputFormat
{
    /// <summary><c>mp4</c>.</summary>
    Mp4,

    /// <summary><c>mov</c>.</summary>
    Mov,
}

internal static class AlibabaOptionWire
{
    private static readonly string[] s_ratios =
    [
        "adaptive",
        "21:9",
        "16:9",
        "9:16",
        "1:1",
        "4:3",
        "3:4",
    ];

    internal static string ToWire(this AlibabaReasoningEffort value) =>
        value == AlibabaReasoningEffort.XHigh ? "xhigh" : value.ToString().ToLowerInvariant();

    internal static string ToWire(this AlibabaPromptCacheMode value) =>
        value.ToString().ToLowerInvariant();

    internal static string ToWire(this AlibabaPromptCacheTtl value) =>
        value == AlibabaPromptCacheTtl.FiveMinutes ? "5m" : "1h";

    internal static string ToWire(this AlibabaEmbeddingTextType value) =>
        value.ToString().ToLowerInvariant();

    internal static string ToWire(this AlibabaEmbeddingOutputType value) =>
        value == AlibabaEmbeddingOutputType.DenseAndSparse
            ? "dense&sparse"
            : value.ToString().ToLowerInvariant();

    internal static string ToWire(this AlibabaVideoShotType value) =>
        value.ToString().ToLowerInvariant();

    internal static string ToWire(this AlibabaVideoMediaType value) =>
        value switch
        {
            AlibabaVideoMediaType.ReferenceImage => "reference_image",
            AlibabaVideoMediaType.ReferenceVideo => "reference_video",
            AlibabaVideoMediaType.ReferenceAudio => "reference_audio",
            AlibabaVideoMediaType.FirstFrame => "first_frame",
            AlibabaVideoMediaType.LastFrame => "last_frame",
            AlibabaVideoMediaType.File => "file",
            _ => "link",
        };

    internal static string ToWire(this AlibabaVideoRatio value) => s_ratios[(int)value];

    internal static string ToWire(this AlibabaVideoReferenceTaskType value) =>
        value.ToString().ToLowerInvariant();

    internal static string ToWire(this AlibabaVideoOutputFormat value) =>
        value.ToString().ToLowerInvariant();

    /// <summary>Finds the enum member whose wire value is <paramref name="wire"/>, or null.</summary>
    internal static T? FromWire<T>(string? wire, Func<T, string> toWire)
        where T : struct, Enum
    {
        foreach (T value in Enum.GetValues(typeof(T)))
        {
            if (string.Equals(toWire(value), wire, StringComparison.Ordinal))
            {
                return value;
            }
        }

        return null;
    }
}
