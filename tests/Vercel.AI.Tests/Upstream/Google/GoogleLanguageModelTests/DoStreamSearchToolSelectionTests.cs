// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.GoogleLanguageModelTests;

/// <summary>Port of <c>google-language-model.test.ts</c> &gt; <c>doStream</c> &gt; <c>search tool selection</c>.</summary>
public sealed class DoStreamSearchToolSelectionTests
{
    private const string Prefix =
        "packages/google/src/google-language-model.test.ts::doStream > search tool selection::";

    private static async Task<(
        List<LanguageModelStreamPart> Events,
        RecordingHandler Handler
    )> RunAsync(string modelId)
    {
        var handler = DoStreamSupport.PrepareStreamResponse([""]);
        var options = GoogleTestSupport.Hello();
        options.ProviderOptions = GoogleTestSupport.ProviderOptions(
            """{"google":{"providerTools":[{"id":"google.google_search","name":"google_search","args":{}}]}}"""
        );
        var events = await DoStreamSupport.StreamAsync(handler, modelId, options);
        return (events, handler);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use googleSearch for gemini-2.0-pro",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_googleSearch_for_gemini_2_0_pro()
    {
        var (_, handler) = await RunAsync("gemini-2.0-pro");

        using var body = JsonDocument.Parse(handler.Body);
        GoogleTestSupport.JsonEqual(
            body.RootElement.GetProperty("tools"),
            """[{"googleSearch":{}}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use googleSearch for gemini-2.0-flash-exp",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_googleSearch_for_gemini_2_0_flash_exp()
    {
        var (_, handler) = await RunAsync("gemini-2.0-flash-exp");

        using var body = JsonDocument.Parse(handler.Body);
        GoogleTestSupport.JsonEqual(
            body.RootElement.GetProperty("tools"),
            """[{"googleSearch":{}}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should warn for google search on non-gemini-2 models",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_warn_for_google_search_on_non_gemini_2_models()
    {
        var (events, _) = await RunAsync("gemini-1.0-pro");

        var start = Assert.IsType<StreamStartStreamPart>(events[0]);
        var warning = Assert.Single(start.Warnings);
        Assert.Equal("unsupported", warning.Type);
        Assert.Equal("provider-defined tool google.google_search", warning.Feature);
        Assert.Contains("Google Search requires Gemini 2.0 or newer.", warning.Message);
    }
}
