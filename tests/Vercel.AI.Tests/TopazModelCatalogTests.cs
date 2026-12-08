// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.Topaz;

namespace Vercel.AI.Tests;

public sealed class TopazModelCatalogTests
{
    [Fact]
    public void Catalog_contains_the_known_model_ids()
    {
        Assert.Contains("wonder-3.5", TopazModelCatalog.Entries.Keys);
        Assert.Contains("proteus", TopazModelCatalog.Entries.Keys);
        Assert.Contains("starlight-precise-2.6", TopazModelCatalog.Entries.Keys);
    }

    [Fact]
    public void Image_model_entry_maps_request_config_and_supported_options()
    {
        var entry = TopazModelCatalog.Entries["wonder-3.5"];
        var imageConfig = entry.RequestConfig!.Image!;
        Assert.Equal("Wonder 3.5", imageConfig.ApiModelId);
        Assert.Equal(2000, imageConfig.PollIntervalMillis);
        Assert.Equal(600000, imageConfig.PollTimeoutMillis);

        var options = entry.ProviderOptions!.Image!;
        Assert.True(options["webhookUrl"].IsSupported);
        Assert.True(options["pollIntervalMillis"].IsSupported);

        var capabilities = entry.Capabilities!.Image!;
        Assert.True(capabilities.FileInput.IsSupported);
        Assert.False(capabilities.MaskInput.IsSupported);
        Assert.Equal(1, capabilities.MaxImagesPerCall);
        Assert.Contains("32000 pixels", capabilities.SizesDescription);
    }

    [Fact]
    public void Video_proteus_model_entry_supports_proteus_options_only()
    {
        var entry = TopazModelCatalog.Entries["proteus"];
        var options = entry.ProviderOptions!.Video!;
        Assert.True(options["grain"].IsSupported);
        Assert.True(options["source"].IsSupported);
        Assert.False(options["sharpness"].IsSupported);
        Assert.False(options["sharpness"].IsUnknown);
        Assert.True(options["videoType"].IsSupported);

        var filter = options["filter"];
        Assert.False(filter.IsSupported);
        Assert.False(filter.IsUnknown);
        Assert.NotNull(filter.Condition);
    }

    [Fact]
    public void Video_starlight_model_entry_supports_starlight_options_only()
    {
        var entry = TopazModelCatalog.Entries["starlight-precise-2.6"];
        var options = entry.ProviderOptions!.Video!;
        Assert.True(options["sharpness"].IsSupported);
        Assert.True(options["source"].IsSupported);
        Assert.False(options["grain"].IsSupported);
        Assert.False(options["grain"].IsUnknown);
    }

    [Fact]
    public void Lookup_returns_image_metadata_for_a_known_image_model()
    {
        var result = TopazModelCapabilitiesLookup.Get("wonder-3.5");
        Assert.NotNull(result);
        Assert.Equal("topaz", result.Provider);
        Assert.True(result.Endpoints.ContainsKey("image"));
        var image = result.Endpoints["image"];
        var options = image.ProviderOptions;
        Assert.NotNull(options);
        Assert.True(options["webhookUrl"].Support.IsSupported);
    }

    [Fact]
    public void Image_entry_for_an_unknown_id_maps_onto_itself_with_unknown_options()
    {
        var entry = TopazModelCatalog.GetTopazImageModelEntry("some-image-model");
        var imageConfig = entry.RequestConfig!.Image!;
        Assert.Equal("some-image-model", imageConfig.ApiModelId);
        Assert.Equal(2000, imageConfig.PollIntervalMillis);
        Assert.Equal(600000, imageConfig.PollTimeoutMillis);

        var options = entry.ProviderOptions!.Image!;
        Assert.True(options["webhookUrl"].IsUnknown);
        Assert.False(options["webhookUrl"].IsSupported);
        Assert.True(entry.Capabilities!.Image!.FileInput.IsSupported);
    }

    [Fact]
    public void Image_entry_for_a_raw_api_id_is_known()
    {
        var entry = TopazModelCatalog.GetTopazImageModelEntry("Wonder 3.5");
        Assert.Equal("Wonder 3.5", entry.RequestConfig!.Image!.ApiModelId);
        Assert.True(entry.ProviderOptions!.Image!["webhookUrl"].IsSupported);
    }

    [Fact]
    public void Video_entry_maps_api_model_ids_and_unknown_ids_onto_themselves()
    {
        var proteusEntry = TopazModelCatalog.GetTopazVideoModelEntry("proteus");
        Assert.Equal("prob-4", proteusEntry.RequestConfig!.Video!.ApiModelId);

        var starlight = TopazModelCatalog.GetTopazVideoModelEntry("starlight-precise-2.6");
        Assert.Equal("slp-2.6", starlight.RequestConfig!.Video!.ApiModelId);

        var rawProteus = TopazModelCatalog.GetTopazVideoModelEntry("prob-4");
        Assert.Equal("prob-4", rawProteus.RequestConfig!.Video!.ApiModelId);
        Assert.True(rawProteus.ProviderOptions!.Video!["grain"].IsSupported);

        var unknown = TopazModelCatalog.GetTopazVideoModelEntry("some-video-model");
        Assert.Equal("some-video-model", unknown.RequestConfig!.Video!.ApiModelId);
        var options = unknown.ProviderOptions!.Video!;
        Assert.True(options["source"].IsUnknown);
        Assert.True(options["grain"].IsUnknown);
        Assert.True(options["sharpness"].IsUnknown);
        Assert.False(options["filter"].IsUnknown);
        Assert.NotNull(options["filter"].Condition);
    }

    [Fact]
    public void Lookup_returns_null_for_an_unknown_model()
    {
        Assert.Null(TopazModelCapabilitiesLookup.Get("not-a-topaz-model"));
    }
}
