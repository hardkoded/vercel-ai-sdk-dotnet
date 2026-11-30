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

/// <summary>Port of <c>bytedance-video-model.test.ts</c> &gt; <c>ByteDanceVideoModel</c> &gt; <c>webhooks</c>.</summary>
public sealed class WebhooksTests
{
    private const string Prefix =
        "packages/bytedance/src/bytedance-video-model.test.ts::ByteDanceVideoModel > webhooks::";

    [Fact]
    [UpstreamTest(
        Prefix + "should leave the generic webhook hook undefined",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_leave_the_generic_webhook_hook_undefined()
    {
        Assert.False(VideoModel(new ParityHandler()).CanWebhook);
    }

    [Theory]
    [InlineData("https://example.com/webhook", null, "https://example.com/webhook")]
    [InlineData(null, null, null)]
    [InlineData(null, "https://example.com/raw", "https://example.com/raw")]
    [InlineData(
        "https://example.com/webhook",
        "https://example.com/raw",
        "https://example.com/webhook"
    )]
    [UpstreamTest(Prefix + "should submit $name", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_submit_name(string? webhookUrl, string? rawUrl, string? expected)
    {
        var handler = VideoHandler();
        var options = rawUrl == null ? "{}" : "{\"callback_url\":\"" + rawUrl + "\"}";
        await VideoModel(handler)
            .DoStartAsync(Start(options: options, webhookUrl: webhookUrl), CancellationToken.None)
            .ConfigureAwait(false);
        Assert.Equal(expected, Body(handler)["callback_url"]?.GetValue<string>());
        Assert.Equal(expected != null, Body(handler).ContainsKey("callback_url"));
    }
}
