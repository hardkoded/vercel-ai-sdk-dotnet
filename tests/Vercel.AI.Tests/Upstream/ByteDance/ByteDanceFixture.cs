// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using Vercel.AI.Tests.MoreProviders;

namespace Vercel.AI.Tests.Upstream.ByteDance;

/// <summary>Helpers shared by the ByteDance image and video upstream tests.</summary>
internal static class ByteDanceFixture
{
    internal const string PngDataUri = "data:image/png;base64,iVBORw==";
    internal static readonly DateTimeOffset TestDate = new(2024, 1, 1, 0, 0, 0, TimeSpan.Zero);
    internal static readonly byte[] PngBytes = { 137, 80, 78, 71 };

    internal static JsonObject Body(ParityHandler handler)
    {
        return JsonNode.Parse(handler.Calls[0].Text)!.AsObject();
    }

    internal static HttpResponseMessage Error(HttpStatusCode status, string body)
    {
        return new HttpResponseMessage(status)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        };
    }
}
