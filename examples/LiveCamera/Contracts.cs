// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.ComponentModel;
using System.Text.Json.Serialization;

namespace LiveCamera;

/// <summary>One thing the model found.</summary>
internal sealed record Element(
    [property: Description("Short name of the element.")] string Label,
    [property: JsonPropertyName("box_2d")]
    [property: Description("[ymin, xmin, ymax, xmax] scaled 0-1000.")]
        int[] Box
);

/// <summary>The arguments of <c>report_elements</c>, which are also the response of a scan.</summary>
internal sealed record ScanResult(IReadOnlyList<Element> Elements);

/// <summary>A spoken answer. <c>Audio</c> is base64 PCM16, 24 kHz, mono.</summary>
internal sealed record Answer(string Text, IReadOnlyList<string> Audio);

/// <summary>A camera frame sent to the model. <c>Frame</c> is base64.</summary>
internal sealed record VideoFrame(string Frame, string MediaType = "image/jpeg")
{
    public string Type => "input-video-append";
}

internal sealed record ScanRequest(string Frame);

internal sealed record AskRequest(string Frame, string Question);
