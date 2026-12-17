// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Tests.MoreProviders;
using MetaProviderType = Vercel.AI.Meta.MetaProvider;

namespace Vercel.AI.Tests.MetaGenerateVideo;

/// <summary>Port of <c>meta-generate-video.test.ts</c> &gt; <c>Meta experimental_generateVideo</c>.</summary>
public sealed class MetaExperimentalGenerateVideoTests
{
    private const string Commit = "78da9a2fb30eea0e4d3c01e783bc3500c6faca54";
    private const string Id =
        "packages/meta/src/meta-generate-video.test.ts::Meta experimental_generateVideo::";
    private const string VideosUrl = "https://api.meta.ai/v1/videos";

    private static readonly byte[] Mp4Bytes = [0x00, 0x00, 0x00, 0x18, 0x66, 0x74, 0x79, 0x70];

    private static readonly Regex VideoUrlPattern = new(
        @"\Ahttps://api\.meta\.ai/v1/videos/(video_\d+)(/content)?\z",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1)
    );

    private static HttpResponseMessage JsonResponse(string body, int status = 200)
    {
        var response = new HttpResponseMessage((HttpStatusCode)status)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        };
        response.Headers.TryAddWithoutValidation("retry-after-ms", "1");
        return response;
    }

    private static string Job(string id, string status) =>
        "{\"id\":\""
        + id
        + "\",\"status\":\""
        + status
        + "\",\"size\":\"1280x720\",\"seconds\":\"4\""
        + (
            status == "completed"
                ? ",\"usage\":{\"output_video_seconds\":4,\"input_video_seconds\":0,\"input_images\":0}"
                : ""
        )
        + "}";

    /// <summary>
    /// Fake Meta API that numbers created jobs <c>video_1</c>, <c>video_2</c>, ... and fails the first status or content
    /// request with <paramref name="failStatusOnce"/> / <paramref name="failContentOnce"/> when set.
    /// </summary>
    private static (int[] Counts, MetaProviderType Meta) CreateMetaApi(
        int? failStatusOnce = null,
        int? failContentOnce = null
    )
    {
        // create, status, content
        var counts = new int[3];
        HttpResponseMessage Failure(int status) =>
            JsonResponse(
                "{\"error\":{\"message\":\"HTTP " + status + "\",\"type\":\"server_error\"}}",
                status
            );

        var handler = new ParityHandler(call =>
        {
            var url = call.Uri.AbsoluteUri;
            if (call.Method == HttpMethod.Post && url == VideosUrl)
            {
                var created = Interlocked.Increment(ref counts[0]);
                return JsonResponse(Job("video_" + created, "queued"));
            }

            var match = VideoUrlPattern.Match(url);
            if (match.Success && !match.Groups[2].Success)
            {
                var status = Interlocked.Increment(ref counts[1]);
                return status == 1 && failStatusOnce != null
                    ? Failure(failStatusOnce.Value)
                    : JsonResponse(Job(match.Groups[1].Value, "completed"));
            }

            if (match.Success)
            {
                var content = Interlocked.Increment(ref counts[2]);
                return content == 1 && failContentOnce != null
                    ? Failure(failContentOnce.Value)
                    : ParityHandler.Bytes(Mp4Bytes, "video/mp4");
            }

            throw new InvalidOperationException("Unexpected request: " + call.Method + " " + url);
        });
        return (
            counts,
            MetaProviderType.Create(
                new OpenAICompatibleOptions { ApiKey = "test-api-key" },
                handler
            )
        );
    }

    [Theory]
    [InlineData("429 on the status poll", 429, null, 1, 2, 1)]
    [InlineData("429 on the content download", null, 429, 1, 2, 2)]
    [InlineData("503 on the content download", null, 503, 1, 2, 2)]
    [UpstreamTest(
        Id + "retries a transient $name without creating a second job",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Retries_a_transient_failure_without_creating_a_second_job(
        string name,
        int? failStatusOnce,
        int? failContentOnce,
        int create,
        int status,
        int content
    )
    {
        Assert.NotEmpty(name);
        var (counts, meta) = CreateMetaApi(failStatusOnce, failContentOnce);

        var result = await GenerateVideo.GenerateVideoAsync(
            new GenerateVideoRequest
            {
                Model = meta.Video("muse-video-2.0"),
                Prompt = new VideoPrompt("A paper boat on a quiet stream."),
                Duration = 4,
                PollIntervalMs = 1,
            }
        );

        Assert.Equal([create, status, content], counts);
        Assert.Equal("video/mp4", result.Video.MediaType);
        Assert.Equal(Mp4Bytes, result.Video.Data);
        var providerMeta = result.ProviderMetadata.GetProperty("meta");
        Assert.Equal("video_1", providerMeta.GetProperty("id").GetString());
        Assert.Equal(4, providerMeta.GetProperty("seconds").GetInt32());
        var usage = providerMeta.GetProperty("usage");
        Assert.Equal(4, usage.GetProperty("outputVideoSeconds").GetInt32());
        Assert.Equal(0, usage.GetProperty("inputVideoSeconds").GetInt32());
        Assert.Equal(0, usage.GetProperty("inputImages").GetInt32());
        var videos = providerMeta.GetProperty("videos");
        Assert.Equal(1, videos.GetArrayLength());
        Assert.Equal("video_1", videos[0].GetProperty("id").GetString());
        Assert.Equal(4, videos[0].GetProperty("seconds").GetInt32());
    }

    [Fact]
    [UpstreamTest(
        Id + "concatenates providerMetadata.meta.videos across n > 1 jobs",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Concatenates_providerMetadata_meta_videos_across_n_greater_than_1_jobs()
    {
        var (counts, meta) = CreateMetaApi();

        var result = await GenerateVideo.GenerateVideoAsync(
            new GenerateVideoRequest
            {
                Model = meta.Video("muse-video-2.0"),
                Prompt = new VideoPrompt("A sailboat on calm water."),
                Duration = 4,
                N = 2,
                PollIntervalMs = 1,
            }
        );

        Assert.Equal(2, counts[0]);
        Assert.Equal(2, result.Videos.Count);
        Assert.Equal(
            ["video_1", "video_2"],
            result
                .ProviderMetadata.GetProperty("meta")
                .GetProperty("videos")
                .EnumerateArray()
                .Select(video => video.GetProperty("id").GetString()!)
                .ToArray()
        );
        Assert.Equal(
            ["video_1", "video_2"],
            result
                .Responses.Select(response =>
                    response
                        .ProviderMetadata!.Value.GetProperty("meta")
                        .GetProperty("id")
                        .GetString()!
                )
                .ToArray()
        );
    }
}
