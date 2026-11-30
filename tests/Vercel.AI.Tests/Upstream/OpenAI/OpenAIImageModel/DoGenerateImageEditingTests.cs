// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Net.Http;
using System.Text;
using Vercel.AI.OpenAI;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.OpenAI.OpenAIImageModel;

/// <summary>Port of <c>openai-image-model.test.ts</c> &gt; <c>doGenerate - image editing</c>.</summary>
public sealed class DoGenerateImageEditingTests
{
    [Theory]
    [InlineData("image")]
    [InlineData("mask")]
    [InlineData("markup")]
    [UpstreamTest(
        "packages/openai/src/image/openai-image-model.test.ts::doGenerate - image editing::should forward the abort signal when downloading a URL %s",
        Coverage = UpstreamCoverage.Partial,
        Note = "HttpClient hands the handler a linked token, so identity with the caller token cannot be asserted. The test checks that cancelling the caller token cancels the download and that no API call is sent.",
        Commit = "2ebc78b65435926718879f85a1a85687b053c542"
    )]
    public async Task Should_cancel_the_download_when_the_caller_token_is_cancelled(
        string downloadTarget
    )
    {
        using var controller = new CancellationTokenSource();
        var capture = new OpenAICapture { ResponseJson = "{\"data\":[{\"b64_json\":\"AQID\"}]}" };
        var downloadHandler = new BlockingHandler(capture);
        var png = new byte[] { 137, 80, 78, 71 };
        var model = new Vercel.AI.OpenAI.OpenAIImageModel(
            OpenAIProvider.Create(new OpenAIOptions { ApiKey = "test-api-key" }, downloadHandler),
            "gpt-image-1"
        );
        var call = new OpenAIImageCall("edit")
        {
            Files =
                downloadTarget == "image"
                    ? new[] { OpenAIImageFile.FromUrl("https://example.com/image.png") }
                    : new[] { new OpenAIImageFile(png, "image/png", "image.png") },
            Mask =
                downloadTarget == "mask"
                    ? OpenAIImageFile.FromUrl("https://example.com/mask.png")
                    : null,
            ProviderOptions =
                downloadTarget == "markup"
                    ? OpenAITestSupport.Json(
                        "{\"openai\":{\"markup\":\"https://example.com/markup.png\"}}"
                    )
                    : null,
        };

        var operation = model.GenerateAsync(call, controller.Token);
        var observed = operation.ContinueWith(
            task => task.IsFaulted || task.IsCanceled,
            TaskScheduler.Default
        );
        var signal = await downloadHandler.Started.Task.WaitAsync(TimeSpan.FromSeconds(10));
        controller.Cancel();

        Assert.True(await observed.WaitAsync(TimeSpan.FromSeconds(10)));
        Assert.True(signal.IsCancellationRequested);
        Assert.Equal(0, capture.Calls);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/image/openai-image-model.test.ts::doGenerate - image editing::should send image as form data with base64 string input",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_image_as_form_data_with_base64_string_input()
    {
        var capture = new OpenAICapture
        {
            ResponseJson = "{\"created\":1,\"data\":[{\"b64_json\":\"AQID\"}]}",
        };
        var model = new Vercel.AI.OpenAI.OpenAIImageModel(
            OpenAITestSupport.Provider(capture),
            "gpt-image-1"
        );

        await model.DoGenerateAsync(
            new ImageCallOptions("A cute baby sea otter")
            {
                Files = [ImageModelFile.FromBase64("iVBORw0KGgo=", "image/png")],
            },
            CancellationToken.None
        );

        Assert.Equal(
            "gpt-image-1",
            Encoding.UTF8.GetString(capture.Parts.Single(part => part.Name == "model").Data)
        );
        Assert.Contains(capture.Parts, part => part.Name == "image");
    }

    private sealed class BlockingHandler(HttpMessageHandler api) : HttpMessageHandler
    {
        public TaskCompletionSource<CancellationToken> Started { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            if (request.RequestUri!.Host != "example.com")
            {
                return await new HttpMessageInvoker(api, disposeHandler: false)
                    .SendAsync(request, cancellationToken)
                    .ConfigureAwait(false);
            }

            Started.TrySetResult(cancellationToken);
            await Task.Delay(Timeout.Infinite, cancellationToken).ConfigureAwait(false);
            return new HttpResponseMessage(HttpStatusCode.OK);
        }
    }
}
