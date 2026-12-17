// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.KlingAI;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.KlingAI.KlingAIImageModel;
using Vercel.AI.Tests.Upstream.KlingAI.KlingAIV4Video;
using Vercel.AI.Tests.Upstream.KlingAI.KlingAIVideoModel;
using static Vercel.AI.Tests.Upstream.KlingAI.KlingAIProvider.KlingAIProviderSupport;
using KlingAIProviderType = Vercel.AI.KlingAI.KlingAIProvider;

namespace Vercel.AI.Tests.Upstream.KlingAI.KlingAIProvider;

/// <summary>Port of <c>klingai-provider.test.ts</c> &gt; <c>createKlingAI &gt; videoModel</c>.</summary>
[Collection(KlingAIEnvironmentCollection.Name)]
public sealed class CreateKlingAIVideoModelTests : IDisposable
{
    private const string Prefix =
        "packages/klingai/src/klingai-provider.test.ts::createKlingAI > videoModel::";

    private readonly KlingAIEnvironment _env = new();

    public void Dispose()
    {
        _env.Dispose();
    }

    [Fact]
    [UpstreamTest(Prefix + "should be an alias for video", Coverage = UpstreamCoverage.Covered)]
    public void Should_be_an_alias_for_video()
    {
        var provider = KlingAIProviderType.Create(new KlingAIOptions { ApiKey = "test-api-key" });

        var model = provider.VideoModel(ModelId);

        Assert.IsType<Vercel.AI.KlingAI.KlingAIVideoModel>(model);
        Assert.Equal(ModelId, model.ModelId);
        Assert.Equal("klingai.video", model.Provider);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should require API key authentication for Kling 4.0 video and image models",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task Should_require_API_key_authentication_for_Kling_4_0_video_and_image_models()
    {
        // Upstream asserts the options passed to the resolver. Here the real resolver runs and the requests show the outcome.
        var options = new KlingAIOptions { AccessKey = "legacy-ak", SecretKey = "legacy-sk" };
        var server = new KlingAIV4VideoSupport.Server();
        var provider = KlingAIProviderType.Create(options, server.Handler);

        var v4Video = (Vercel.AI.KlingAI.KlingAIVideoModel)provider.Video("kling-4.0");
        var videoError = await Assert
            .ThrowsAsync<AiSdkException>(() =>
                v4Video.DoStartAsync(KlingAIV4VideoSupport.Start(), CancellationToken.None)
            )
            .ConfigureAwait(false);
        Assert.Contains("require an API key", videoError.Message);

        var v45PreviewVideo = (Vercel.AI.KlingAI.KlingAIVideoModel)
            provider.Video("kling-4.5-preview");
        var v45PreviewError = await Assert
            .ThrowsAsync<AiSdkException>(() =>
                v45PreviewVideo.DoStartAsync(KlingAIV4VideoSupport.Start(), CancellationToken.None)
            )
            .ConfigureAwait(false);
        Assert.Contains("require an API key", v45PreviewError.Message);

        var image = provider.Image("kling-image-4.0");
        var imageError = await Assert
            .ThrowsAsync<AiSdkException>(() =>
                image.DoGenerateAsync(
                    new Vercel.AI.Provider.ImageCallOptions("A red apple"),
                    CancellationToken.None
                )
            )
            .ConfigureAwait(false);
        Assert.Contains("require an API key", imageError.Message);
        Assert.Empty(server.Calls);

        server.Tasks = KlingAIVideoModelSupport.SuccessfulTaskResponse;
        var legacyVideo = (Vercel.AI.KlingAI.KlingAIVideoModel)provider.Video("kling-v3.0-t2v");
        await legacyVideo
            .DoStatusAsync(KlingAIVideoModelSupport.Status(), CancellationToken.None)
            .ConfigureAwait(false);
        var call = Assert.Single(server.Calls);
        var token = call.Header("Authorization")!.Substring("Bearer ".Length);
        Assert.Equal("legacy-ak", (string?)KlingAIJwt.Decode(token, 1)["iss"]);
    }
}
