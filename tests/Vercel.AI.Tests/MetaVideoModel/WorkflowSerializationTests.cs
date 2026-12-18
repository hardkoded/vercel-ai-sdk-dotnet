// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Meta;
using Vercel.AI.ProviderUtils;
using static Vercel.AI.Tests.MetaVideoModel.MetaVideoModelTestSupport;

namespace Vercel.AI.Tests.MetaVideoModel;

/// <summary>Port of <c>meta-video-model.test.ts</c> &gt; <c>MetaVideoModel</c> &gt; <c>workflow serialization</c>.</summary>
public sealed class WorkflowSerializationTests
{
    [Fact]
    [UpstreamTest(
        Prefix
            + " > workflow serialization::restores a model that preserves the operation across doStart and doStatus",
        Commit = Commit
    )]
    public async Task Restores_a_model_that_preserves_the_operation_across_doStart_and_doStatus()
    {
        var server = new Server();
        server.RespondWithQueuedJob();
        server.RespondWithCompletedJob(CompletedTextOnlyJob());
        var model = CreateModel(server.Handler);

        var started = await model.DoStartAsync(
            Call(meta: "{\"previousVideo\":{\"videoId\":\"video_prev_1\"}}"),
            CancellationToken.None
        );

        var serialized = model.Serialize();
        Assert.Equal("muse-video-2.0", serialized.ModelId);
        Assert.Equal(
            ["baseURL", "headers", "provider"],
            serialized.Config.Keys.OrderBy(key => key, StringComparer.Ordinal)
        );
        Assert.Equal("meta.video", serialized.Config["provider"]);
        Assert.Equal("https://api.meta.ai/v1", serialized.Config["baseURL"]);
        var headers = Assert.IsAssignableFrom<IDictionary<string, object?>>(
            serialized.Config["headers"]
        );
        Assert.Equal("Bearer test-api-key", headers["Authorization"]);
        Assert.StartsWith("ai-sdk/meta/", (string)headers["User-Agent"]!);

        var restored = Vercel.AI.Meta.MetaVideoModel.Deserialize(
            JsonSerializer.Deserialize<SerializedModelOptions>(
                JsonSerializer.Serialize(serialized)
            )!,
            handler: server.Handler
        );
        var operation = JsonSerializer.Serialize(started.Operation);
        var status = await restored.DoStatusAsync(StatusCall(operation), CancellationToken.None);

        Assert.Equal("completed", status.Status);
        var video = Assert.Single(status.Videos);
        Assert.Equal("binary", video.Type);
        Assert.Equal(Mp4Bytes, Assert.IsType<byte[]>(video.Data));
        Assert.Equal("video/mp4", video.MediaType);
        var meta = status.ProviderMetadata!.Value.GetProperty("meta");
        Assert.Equal("video_abc123", meta.GetProperty("id").GetString());
        Assert.Equal(0, meta.GetProperty("referenceVideoCount").GetInt32());
        Assert.True(meta.GetProperty("hasPreviousVideo").GetBoolean());
        var first = meta.GetProperty("videos")[0];
        Assert.Equal("video_abc123", first.GetProperty("id").GetString());
        Assert.True(first.GetProperty("hasPreviousVideo").GetBoolean());
    }
}
