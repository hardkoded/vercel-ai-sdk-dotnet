// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json;
using Vercel.AI.Meta;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.MetaImageModel.MetaImageModelTestSupport;
using MetaImageModelType = Vercel.AI.Meta.MetaImageModel;
using MetaProviderType = Vercel.AI.Meta.MetaProvider;

namespace Vercel.AI.Tests.MetaImageModel;

public sealed class ImageGenerationTests
{
    private const string Id = Prefix + " > image generation::";

    [Fact]
    [UpstreamTest(
        Id + "sends the request to the generations endpoint",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Sends_the_request_to_the_generations_endpoint()
    {
        var (_, model, handler) = Create();

        await model.DoGenerateAsync(
            Call(
                n: 2,
                size: "1792x1024",
                headers: new Dictionary<string, string> { ["x-custom-header"] = "custom" }
            ),
            CancellationToken.None
        );

        var call = handler.Calls[0];
        Assert.Equal(GenerationsUrl, call.Uri.AbsoluteUri);
        Assert.Equal("Bearer test-api-key", call.Header("Authorization"));
        Assert.StartsWith(
            "application/json",
            call.Header("Content-Type"),
            StringComparison.Ordinal
        );
        Assert.Equal("custom", call.Header("x-custom-header"));
        Assert.Contains(
            "ai-sdk/meta/" + AiSdkVersion.Version,
            call.Header("User-Agent"),
            StringComparison.Ordinal
        );
        AssertJsonEqual(
            "{\"model\":\"muse-image-1.0\",\"prompt\":\""
                + PromptText
                + "\",\"n\":2,\"size\":\"1792x1024\",\"response_format\":\"b64_json\"}",
            call.Text
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "sends the Meta options",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Sends_the_Meta_options()
    {
        var (_, model, handler) = Create();

        await model.DoGenerateAsync(
            Call(
                providerOptions: "{\"meta\":{\"outputFormat\":\"png\",\"reasoningStrength\":\"low\",\"moderation\":\"low\",\"temperature\":0.4,\"user\":\"user-1\",\"toolEnablement\":{\"enableImageSearch\":false,\"enableShell\":true}}}"
            ),
            CancellationToken.None
        );

        AssertJsonEqual(
            "{\"model\":\"muse-image-1.0\",\"prompt\":\""
                + PromptText
                + "\",\"n\":1,\"response_format\":\"b64_json\",\"output_format\":\"png\",\"reasoning_strength\":\"low\",\"moderation\":\"low\",\"temperature\":0.4,\"user\":\"user-1\",\"tool_enablement\":{\"enable_image_search\":false,\"enable_shell\":true}}",
            handler.Calls[0].Text
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "returns the images, usage, and response information",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Returns_the_images_usage_and_response_information()
    {
        var (provider, _, handler) = Create();
        var testDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        using var client = new HttpClient(handler, disposeHandler: false);
        var model = new MetaImageModelType(
            "muse-image-1.0",
            new MetaImageModelConfig(
                "meta.image",
                "https://api.meta.ai/v1",
                _ =>
                    Task.FromResult<IReadOnlyDictionary<string, string?>>(
                        new Dictionary<string, string?>
                        {
                            ["authorization"] = "Bearer test-api-key",
                        }
                    ),
                client
            )
            {
                CurrentDate = () => testDate,
            }
        );

        var result = await model.DoGenerateAsync(Call(), CancellationToken.None);

        Assert.Equal(
            new object?[] { "UklGRnKXAQBXRUJQVlA4WAoAAAAEAAAAfwcA/wQAVlA4IBpMAQBw9wWdASqABwAF" },
            result.Images
        );
        Assert.Empty(result.Warnings);
        Assert.Equal(4012, result.Usage!.InputTokens);
        Assert.Equal(638, result.Usage.OutputTokens);
        Assert.Equal(4650, result.Usage.TotalTokens);
        // the request asks for no size, and Meta reports the one it generated:
        AssertJsonEqual(
            "{\"meta\":{\"images\":[{\"created\":1796852784,\"size\":\"1920x1280\",\"background\":\"opaque\",\"outputFormat\":\"webp\"}]}}",
            result.ProviderMetadata!.Value.GetRawText()
        );
        Assert.Equal(testDate, result.Response.Timestamp);
        Assert.Equal("muse-image-1.0", result.Response.ModelId);
        Assert.Equal("req_abc123", result.Response.Headers!["x-request-id"]);
        Assert.NotNull(provider);
    }

    [Fact]
    [UpstreamTest(
        Id + "returns the revised prompts",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Returns_the_revised_prompts()
    {
        var (_, model, _) = Create(
            "{\"created\":1714502400,\"data\":[{\"b64_json\":\"base64-image-1\",\"revised_prompt\":\"A red fox.\"}]}"
        );

        var result = await model.DoGenerateAsync(Call(), CancellationToken.None);

        AssertJsonEqual(
            "{\"meta\":{\"images\":[{\"revisedPrompt\":\"A red fox.\",\"created\":1714502400}]}}",
            result.ProviderMetadata!.Value.GetRawText()
        );
        Assert.Null(result.Usage);
    }

    [Fact]
    [UpstreamTest(
        Id + "warns about unsupported settings",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Warns_about_unsupported_settings()
    {
        var (_, model, handler) = Create();

        var result = await model.DoGenerateAsync(
            Call(aspectRatio: "16:9", seed: 123),
            CancellationToken.None
        );

        Assert.Equal(2, result.Warnings.Count);
        AssertUnsupported(
            result.Warnings[0],
            "aspectRatio",
            "This model does not support aspect ratio. Use `size` instead, which sets the aspect ratio."
        );
        AssertUnsupported(result.Warnings[1], "seed", null);
        Assert.False(Json(handler.Calls[0].Text).TryGetProperty("aspect_ratio", out _));
    }

    [Fact]
    [UpstreamTest(
        Id + "throws the error message from the API",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Throws_the_error_message_from_the_API()
    {
        var (_, model, _) = Create(
            "{\"error\":{\"message\":\"moderation is not supported for this model\",\"type\":\"invalid_request_error\",\"param\":\"moderation\",\"code\":\"unsupported_parameter\"}}",
            HttpStatusCode.BadRequest
        );

        var error = await Assert.ThrowsAnyAsync<ApiException>(() =>
            model.DoGenerateAsync(Call(), CancellationToken.None)
        );

        Assert.Equal("moderation is not supported for this model", error.Message);
        Assert.Equal(400, error.StatusCode);
    }
}
