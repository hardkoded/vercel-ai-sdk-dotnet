// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Tests.MoreProviders;
using static Vercel.AI.Tests.Upstream.Fal.FalImageModel.FalImageModelSupport;
using FalImageModelType = Vercel.AI.Fal.FalImageModel;
using FalProviderType = Vercel.AI.Fal.FalProvider;

namespace Vercel.AI.Tests.Upstream.Fal.FalImageModel;

/// <summary>Port of <c>fal-image-model.test.ts</c> &gt; <c>FalImageModel</c> &gt; <c>doGenerate</c> &gt; <c>providerMetaData</c>.</summary>
public sealed class DoGenerateProviderMetaDataTests
{
    [Fact]
    [UpstreamTest(
        ImagePrefix + "doGenerate > providerMetaData::for lora",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task For_lora()
    {
        var latents =
            "\"debug_latents\":{\"url\":\"<debug_latents url>\",\"content_type\":\"<debug_latents content_type>\",\"file_name\":\"<debug_latents file_name>\",\"file_data\":\"<debug_latents file_data>\",\"file_size\":123},"
            + "\"debug_per_pass_latents\":{\"url\":\"<debug_per_pass_latents url>\",\"content_type\":\"<debug_per_pass_latents content_type>\",\"file_name\":\"<debug_per_pass_latents file_name>\",\"file_data\":\"<debug_per_pass_latents file_data>\",\"file_size\":456}";
        var handler = Server(
            "{\"images\":[{\"url\":\"https://api.example.com/image.png\",\"width\":1024,\"height\":1024,\"content_type\":\"image/png\",\"file_data\":\"<image file_data>\",\"file_size\":123,\"file_name\":\"<image file_name>\"}],"
                + "\"prompt\":\"<prompt>\",\"seed\":123,\"has_nsfw_concepts\":[true],"
                + latents
                + "}"
        );
        var result = await Generate(handler, Call());
        JsonAssert.Equal(
            result.ProviderMetadata!.Value,
            "{\"fal\":{\"images\":[{\"width\":1024,\"height\":1024,\"contentType\":\"image/png\",\"fileName\":\"<image file_name>\",\"fileData\":\"<image file_data>\",\"fileSize\":123,\"nsfw\":true}],\"seed\":123,"
                + latents
                + "}}"
        );
    }

    [Fact]
    [UpstreamTest(
        ImagePrefix + "doGenerate > providerMetaData::for lcm",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task For_lcm()
    {
        var handler = Server(
            "{\"images\":[{\"url\":\"https://api.example.com/image.png\",\"width\":1024,\"height\":1024}],\"seed\":123,\"num_inference_steps\":456,\"nsfw_content_detected\":[false]}"
        );
        var result = await Generate(handler, Call());
        JsonAssert.Equal(
            result.ProviderMetadata!.Value,
            "{\"fal\":{\"images\":[{\"width\":1024,\"height\":1024,\"nsfw\":false}],\"seed\":123,\"num_inference_steps\":456}}"
        );
    }
}
