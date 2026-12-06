// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Ui;
using Vercel.AI.Util;
using Api = Vercel.AI.Ui.CallCompletionApi;

namespace Vercel.AI.Tests.CallCompletionApi;

/// <summary>Port of <c>call-completion-api.test.ts</c> &gt; <c>callCompletionApi</c>.</summary>
public sealed class CallCompletionApiTests
{
    private const string Id = "packages/ai/src/ui/call-completion-api.test.ts::callCompletionApi::";
    private const string StateId =
        "packages/ai/src/ui/call-completion-api.test.ts::callCompletionApi > %s request state::";

    private static HttpResponseMessage Response(
        string? body,
        HttpStatusCode status = HttpStatusCode.OK
    )
    {
        var response = new HttpResponseMessage(status);
        response.Content = body is null ? null! : new StringContent(body, Encoding.UTF8);
        return response;
    }

    private static NamedException AbortError() => new("AbortError", "Aborted");

    private sealed class Recorder
    {
        public AbortController? Controller;
        public readonly List<bool> Loading = [];
        public readonly List<string> Completion = [];
        public readonly List<Exception?> Errors = [];
        public readonly List<Exception> OnErrors = [];

        public CallCompletionApiOptions Options(
            string prompt,
            CompletionFetch fetch,
            string? protocol = "text",
            Action<string, string>? onFinish = null,
            Action<Exception>? onError = null
        ) =>
            new()
            {
                Api = "/api/completion",
                Prompt = prompt,
                StreamProtocol = protocol,
                SetCompletion = Completion.Add,
                SetLoading = Loading.Add,
                SetError = Errors.Add,
                SetAbortController = value => Controller = value,
                GetAbortController = () => Controller,
                OnFinish = onFinish,
                OnError = onError ?? OnErrors.Add,
                Fetch = fetch,
            };
    }

    [Theory]
    [InlineData("abort")]
    [InlineData("success")]
    [InlineData("error")]
    [UpstreamTest(
        Id + "should clear the current request after %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldClearTheCurrentRequestAfter(string outcome)
    {
        var recorder = new Recorder();
        var error = new InvalidOperationException("Request failed");
        var finished = new List<(string, string)>();
        var onErrorCalls = new List<Exception>();

        var result = await Api.CallAsync(
            recorder.Options(
                "hello",
                (_, _) =>
                {
                    if (outcome == "abort")
                    {
                        recorder.Controller!.Abort();
                        throw AbortError();
                    }

                    if (outcome == "error")
                    {
                        throw error;
                    }

                    return Task.FromResult(Response("hello world"));
                },
                onFinish: (prompt, completion) => finished.Add((prompt, completion)),
                onError: onErrorCalls.Add
            )
        );

        Assert.Null(recorder.Controller);
        Assert.Equal([true, false], recorder.Loading);
        if (outcome == "success")
        {
            Assert.Equal("hello world", result);
            Assert.Equal([("hello", "hello world")], finished);
        }
        else if (outcome == "abort")
        {
            Assert.Null(result);
            Assert.Empty(onErrorCalls);
        }
        else
        {
            Assert.Same(error, recorder.Errors[^1]);
            Assert.Equal([error], onErrorCalls);
        }
    }

    [Theory]
    [InlineData("text", "abort")]
    [InlineData("text", "success")]
    [InlineData("text", "error")]
    [InlineData("data", "abort")]
    [InlineData("data", "success")]
    [InlineData("data", "error")]
    [UpstreamTest(
        StateId + "should preserve a newer request when the previous request ends with %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldPreserveANewerRequestWhenThePreviousRequestEndsWith(
        string streamProtocol,
        string outcome
    )
    {
        var recorder = new Recorder();
        var first = new TaskCompletionSource<HttpResponseMessage>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );

        var firstCall = Api.CallAsync(
            recorder.Options("first", (_, _) => first.Task, streamProtocol)
        );
        if (outcome == "abort")
        {
            recorder.Controller!.Abort();
            first.SetException(AbortError());
        }

        var second = Api.CallAsync(
            recorder.Options(
                "second",
                (_, init) =>
                {
                    var source = new TaskCompletionSource<HttpResponseMessage>(
                        TaskCreationOptions.RunContinuationsAsynchronously
                    );
                    init.Signal.AddAbortHandler(() => source.TrySetException(AbortError()));
                    return source.Task;
                },
                streamProtocol
            )
        );
        var secondController = recorder.Controller!;

        if (outcome == "success")
        {
            first.SetResult(
                Response(
                    streamProtocol == "text"
                        ? "first completion"
                        : "data: {\"type\":\"text-delta\",\"id\":\"0\",\"delta\":\"first completion\"}\n\n"
                )
            );
        }
        else if (outcome == "error")
        {
            first.SetException(new InvalidOperationException("First request failed"));
        }

        await firstCall;

        Assert.Same(secondController, recorder.Controller);
        Assert.True(recorder.Loading[^1]);
        Assert.Equal(string.Empty, recorder.Completion[^1]);
        Assert.Null(recorder.Errors[^1]);

        // The replacement request must still be cancellable after the old one settles.
        recorder.Controller!.Abort();
        Assert.True(secondController.Signal.Aborted);
        Assert.Null(await second);
        Assert.Null(recorder.Controller);
        Assert.False(recorder.Loading[^1]);
    }

    [Theory]
    [InlineData("onFinish")]
    [InlineData("onError")]
    [UpstreamTest(
        Id + "should preserve a request started from %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldPreserveARequestStartedFrom(string callback)
    {
        var recorder = new Recorder();
        Task<string?>? second = null;
        void StartSecond() => second = Api.CallAsync(recorder.Options("second", (_, init) =>
                {
                    var source = new TaskCompletionSource<HttpResponseMessage>(
                        TaskCreationOptions.RunContinuationsAsynchronously
                    );
                    init.Signal.AddAbortHandler(() => source.TrySetException(AbortError()));
                    return source.Task;
                }));

        var options = recorder.Options(
            "first",
            (_, _) =>
            {
                if (callback == "onError")
                {
                    throw new InvalidOperationException("First request failed");
                }

                return Task.FromResult(Response("first completion"));
            },
            onFinish: callback == "onFinish" ? (_, _) => StartSecond() : null,
            onError: callback == "onError" ? _ => StartSecond() : null
        );
        await Api.CallAsync(options);

        Assert.True(recorder.Loading[^1]);
        Assert.Null(recorder.Errors[^1]);
        Assert.NotNull(recorder.Controller);
        recorder.Controller!.Abort();
        Assert.Null(await second!);
        Assert.Null(recorder.Controller);
        Assert.False(recorder.Loading[^1]);
    }

    [Fact]
    [UpstreamTest(
        Id + "should set APICallError for a non-OK response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldSetAPICallErrorForANonOKResponse()
    {
        var recorder = new Recorder();

        await Api.CallAsync(
            recorder.Options("hello", (_, _) =>
                Task.FromResult(Response(string.Empty, HttpStatusCode.BadGateway))
            )
        );

        var error = Assert.IsType<ApiException>(recorder.Errors[1]);
        Assert.True(ApiException.IsInstance(error));
        Assert.Equal("AI_APICallError", error.ErrorName);
        Assert.Equal("Failed to fetch the chat response.", error.Message);
        Assert.Equal("/api/completion", error.Url);
        Assert.Null(error.RequestBodyValues);
        Assert.Equal(502, error.StatusCode);
        Assert.Equal(string.Empty, error.ResponseBody);
        Assert.True(error.IsRetryable);
        Assert.Same(error, recorder.OnErrors.Single());
    }

    [Fact]
    [UpstreamTest(
        Id + "should set EmptyResponseBodyError for a response without a body",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldSetEmptyResponseBodyErrorForAResponseWithoutABody()
    {
        var recorder = new Recorder();

        await Api.CallAsync(recorder.Options("hello", (_, _) => Task.FromResult(Response(null))));
        await Api.CallAsync(
            recorder.Options("hello", (_, _) => Task.FromResult(Response(string.Empty)))
        );

        Assert.IsType<EmptyResponseBodyError>(recorder.Errors[3]);
        var error = Assert.IsType<EmptyResponseBodyError>(recorder.Errors[1]);
        Assert.True(EmptyResponseBodyError.IsInstance(error));
        Assert.Equal("AI_EmptyResponseBodyError", error.ErrorName);
        Assert.Equal("The response body is empty.", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Id + "should set UIMessageStreamError for an error stream chunk",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldSetUIMessageStreamErrorForAnErrorStreamChunk()
    {
        var recorder = new Recorder();
        var chunk = new JsonObject
        {
            ["type"] = "error",
            ["errorText"] = "The completion stream failed.",
        };

        await Api.CallAsync(
            recorder.Options(
                "hello",
                (_, _) => Task.FromResult(Response("data: " + chunk.ToJsonString() + "\n\n")),
                "data"
            )
        );

        var error = Assert.IsType<UIMessageStreamError>(recorder.Errors[1]);
        Assert.True(UIMessageStreamError.IsInstance(error));
        Assert.Equal("AI_UIMessageStreamError", error.ErrorName);
        Assert.Equal("The completion stream failed.", error.Message);
        Assert.Equal("error", error.ChunkType);
        Assert.Equal(string.Empty, error.ChunkId);
    }

    [Fact]
    [UpstreamTest(
        Id + "should set InvalidArgumentError for an unknown stream protocol",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldSetInvalidArgumentErrorForAnUnknownStreamProtocol()
    {
        var recorder = new Recorder();

        await Api.CallAsync(
            recorder.Options("hello", (_, _) => Task.FromResult(Response("unused")), "unknown")
        );

        var error = Assert.IsType<InvalidArgumentError>(recorder.Errors[1]);
        Assert.True(InvalidArgumentError.IsInstance(error));
        Assert.Equal("AI_InvalidArgumentError", error.ErrorName);
        Assert.Equal("streamProtocol", error.Parameter);
        Assert.Equal("unknown", error.Value);
        Assert.Equal(
            "Invalid argument for parameter streamProtocol: Unknown stream protocol: unknown",
            error.Message
        );
    }
}
