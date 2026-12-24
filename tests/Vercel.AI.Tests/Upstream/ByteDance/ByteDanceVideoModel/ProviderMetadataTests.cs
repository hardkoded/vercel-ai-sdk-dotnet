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

    // The operation lacks `resolvedInputs`, as one started by an earlier version does.
    [Fact]
    [UpstreamTest(
        Prefix
            + "should include task ID, usage, last frame URL and rendered output in completed status",
        Coverage = UpstreamCoverage.Covered,
        Commit = "5dbc429291dd537321cdbc562dbae7b6126890f4"
    )]
    public async Task Should_include_task_ID__usage__last_frame_URL_and_rendered_output_in_completed_status()
    {
        var result = await VideoModel(VideoHandler())
            .DoStatusAsync(Status(), CancellationToken.None)
            .ConfigureAwait(false);
        Assert.Equal("completed", result.Status);
        JsonAssert.Equal(
            result.ProviderMetadata!.Value,
            "{\"bytedance\":{\"taskId\":\"test-task-id-123\",\"usage\":{\"completion_tokens\":100},\"lastFrameUrl\":\"https://bytedance.cdn/files/video-output-last-frame.png\",\"resolution\":\"720p\",\"ratio\":\"16:9\",\"duration\":5}}"
        );
    }
}
