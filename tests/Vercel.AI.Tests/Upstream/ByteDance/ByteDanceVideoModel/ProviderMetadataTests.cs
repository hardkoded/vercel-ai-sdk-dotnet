// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.MoreProviders;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.ByteDance.ByteDanceFixture;
using static Vercel.AI.Tests.Upstream.ByteDance.ByteDanceVideoModel.ByteDanceVideoModelFixture;

namespace Vercel.AI.Tests.Upstream.ByteDance.ByteDanceVideoModel;

/// <summary>Port of <c>bytedance-video-model.test.ts</c> &gt; <c>ByteDanceVideoModel</c> &gt; <c>providerMetadata</c>.</summary>
public sealed class ProviderMetadataTests
{
    private const string Prefix =
        "packages/bytedance/src/bytedance-video-model.test.ts::ByteDanceVideoModel > providerMetadata::";

    [Fact]
    [UpstreamTest(
        Prefix + "should include task ID, usage, and last frame URL in completed status",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_task_ID__usage__and_last_frame_URL_in_completed_status()
    {
        var result = await VideoModel(VideoHandler())
            .DoStatusAsync(Status(), CancellationToken.None)
            .ConfigureAwait(false);
        Assert.Equal("completed", result.Status);
        JsonAssert.Equal(
            result.ProviderMetadata!.Value,
            "{\"bytedance\":{\"taskId\":\"test-task-id-123\",\"usage\":{\"completion_tokens\":100},\"lastFrameUrl\":\"https://bytedance.cdn/files/video-output-last-frame.png\"}}"
        );
    }
}
