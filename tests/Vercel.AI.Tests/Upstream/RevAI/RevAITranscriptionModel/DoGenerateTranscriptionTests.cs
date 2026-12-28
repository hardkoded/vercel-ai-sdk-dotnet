// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.RevAI;
using Vercel.AI.Tests.MoreProviders;
using static Vercel.AI.Tests.Upstream.RevAI.RevAITranscriptionModel.RevAITranscriptionModelSupport;

namespace Vercel.AI.Tests.Upstream.RevAI.RevAITranscriptionModel;

/// <summary>Port of <c>revai-transcription-model.test.ts</c> &gt; <c>doGenerate</c> &gt; <c>transcription</c>.</summary>
public sealed class DoGenerateTranscriptionTests
{
    private const string Prefix =
        "packages/revai/src/revai-transcription-model.test.ts::doGenerate > transcription::";
    private const string Transcript =
        "{\"monologues\":[{\"speaker\":0,\"elements\":[{\"type\":\"text\",\"value\":\"Hello\",\"ts\":0,\"end_ts\":1},{\"type\":\"punct\",\"value\":\" \"},{\"type\":\"text\",\"value\":\"world\",\"ts\":1,\"end_ts\":2}]}]}";

    [Fact]
    [UpstreamTest(
        Prefix
            + "should encode the job ID as a single URL path segment in the poll and transcript URLs",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_encode_the_job_ID_as_a_single_URL_path_segment_in_the_poll_and_transcript_URLs()
    {
        var jobId = "abc/../../internal";
        var encodedJobId = Uri.EscapeDataString(jobId);
        var handler = new ParityHandler(call =>
        {
            if (call.Uri.AbsolutePath.EndsWith("/transcript", StringComparison.Ordinal))
            {
                return ParityHandler.Json(Transcript);
            }

            return call.Method == HttpMethod.Get
                ? ParityHandler.Json(
                    "{\"id\":\"" + jobId + "\",\"status\":\"transcribed\",\"language\":\"en\"}"
                )
                : ParityHandler.Json(
                    "{\"id\":\""
                        + jobId
                        + "\",\"status\":\"in_progress\",\"type\":\"async\",\"language\":\"en\"}"
                );
        });
        var provider = RevAIProvider.Create(
            new RevAIOptions { ApiKey = "test-api-key", PollDelay = _ => Task.CompletedTask },
            handler
        );
        var audio = new AudioInput(new byte[] { 1, 2, 3, 4 }, "audio/mp3", "audio.mp3");

        await (
            (RevAIProvider.RevAITranscriptionModel)provider.TranscriptionModel("machine")
        ).TranscribeAsync(audio, null, CancellationToken.None);

        Assert.Equal(
            "https://api.rev.ai/speechtotext/v1/jobs/" + encodedJobId,
            handler.Calls[1].Uri.AbsoluteUri
        );
        Assert.Equal(
            "https://api.rev.ai/speechtotext/v1/jobs/" + encodedJobId + "/transcript",
            handler.Calls[2].Uri.AbsoluteUri
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "should pass the model", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_pass_the_model()
    {
        var handler = RevaiHandler();
        var provider = RevAIProvider.Create(
            new RevAIOptions { ApiKey = "test-api-key", PollDelay = _ => Task.CompletedTask },
            handler
        );
        await (
            (RevAIProvider.RevAITranscriptionModel)provider.TranscriptionModel("machine")
        ).TranscribeAsync(Audio(), null, CancellationToken.None);
        Assert.Contains("name=\"media\"", handler.Calls[0].Text, StringComparison.Ordinal);
        Assert.Contains(
            "{\"transcriber\":\"machine\"}",
            handler.Calls[0].Text,
            StringComparison.Ordinal
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "should pass headers", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_pass_headers()
    {
        var handler = RevaiHandler();
        var options = new RevAIOptions
        {
            ApiKey = "test-api-key",
            PollDelay = _ => Task.CompletedTask,
        };
        options.Headers["Custom-Provider-Header"] = "provider-header-value";
        var provider = RevAIProvider.Create(options, handler);
        var request = new RevAITranscriptionRequest
        {
            Headers = new Dictionary<string, string>
            {
                ["Custom-Request-Header"] = "request-header-value",
            },
        };
        await (
            (RevAIProvider.RevAITranscriptionModel)provider.TranscriptionModel("machine")
        ).TranscribeAsync(Audio(), request, CancellationToken.None);
        var call = handler.Calls[0];
        Assert.Equal("Bearer test-api-key", call.Header("Authorization"));
        Assert.StartsWith(
            "multipart/form-data",
            call.Header("Content-Type"),
            StringComparison.OrdinalIgnoreCase
        );
        Assert.Equal("provider-header-value", call.Header("Custom-Provider-Header"));
        Assert.Equal("request-header-value", call.Header("Custom-Request-Header"));
        Assert.Contains(
            "ai-sdk/revai/" + AiSdkVersion.Version,
            call.Header("User-Agent"),
            StringComparison.Ordinal
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should extract the transcription text",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_extract_the_transcription_text()
    {
        var handler = RevaiHandler();
        var provider = RevAIProvider.Create(
            new RevAIOptions { ApiKey = "test-api-key", PollDelay = _ => Task.CompletedTask },
            handler
        );
        var result = await (
            (RevAIProvider.RevAITranscriptionModel)provider.TranscriptionModel("machine")
        ).TranscribeAsync(Audio(), null, CancellationToken.None);
        Assert.Equal("Hello from the Sal, A-I-S-D-K.", result.Text);
        Assert.Equal(2.145, result.DurationInSeconds, 3);
        Assert.Equal(5, result.Segments.Count);
        Assert.Equal("Hello", result.Segments[0].Text);
        Assert.Equal("A-I-S-D-K", result.Segments[4].Text);
    }

    private static string ConfigOf(ParityCall call)
    {
        var text = call.Text;
        var marker = "name=\"config\"";
        var start = text.IndexOf(marker, StringComparison.Ordinal);
        start = text.IndexOf('{', start);
        var end = text.IndexOf('}', start);
        return text.Substring(start, end - start + 1);
    }

    private static Task<RevAITranscriptionResult> Run(
        ParityHandler handler,
        RevAITranscriptionRequest? request,
        RevAIOptions? options = null
    )
    {
        options ??= new RevAIOptions();
        options.ApiKey = "test-api-key";
        options.PollDelay ??= _ => Task.CompletedTask;
        var provider = RevAIProvider.Create(options, handler);
        return (
            (RevAIProvider.RevAITranscriptionModel)provider.TranscriptionModel("machine")
        ).TranscribeAsync(Audio(), request, CancellationToken.None);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "keeps polling settings out of the submitted job with %o",
        Coverage = UpstreamCoverage.Covered,
        Commit = "38c0718ed24a730fe66c82d8ae494f2135f2e8e6"
    )]
    public async Task Keeps_polling_settings_out_of_the_submitted_job()
    {
        var handler = RevaiHandler();
        await Run(handler, new RevAITranscriptionRequest { PollTimeoutMs = 120000 });
        Assert.Equal("{\"transcriber\":\"machine\"}", ConfigOf(handler.Calls[0]));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "treats an undefined timeout like an omitted option",
        Coverage = UpstreamCoverage.Covered,
        Commit = "38c0718ed24a730fe66c82d8ae494f2135f2e8e6"
    )]
    public async Task Treats_an_undefined_timeout_like_an_omitted_option()
    {
        var handler = RevaiHandler();
        await Run(handler, new RevAITranscriptionRequest());
        await Run(handler, new RevAITranscriptionRequest { PollTimeoutMs = null });
        Assert.Equal(ConfigOf(handler.Calls[0]), ConfigOf(handler.Calls[3]));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "preserves job options when overriding the timeout",
        Coverage = UpstreamCoverage.Covered,
        Commit = "38c0718ed24a730fe66c82d8ae494f2135f2e8e6"
    )]
    public async Task Preserves_job_options_when_overriding_the_timeout()
    {
        var handler = RevaiHandler();
        await Run(
            handler,
            new RevAITranscriptionRequest { Config = new() { ["language"] = "fr" } }
        );
        await Run(
            handler,
            new RevAITranscriptionRequest
            {
                Config = new() { ["language"] = "fr" },
                PollTimeoutMs = 120000,
            }
        );
        Assert.Contains("\"language\":\"fr\"", ConfigOf(handler.Calls[0]));
        Assert.Equal(ConfigOf(handler.Calls[0]), ConfigOf(handler.Calls[3]));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects an invalid polling timeout before submission",
        Coverage = UpstreamCoverage.Covered,
        Commit = "38c0718ed24a730fe66c82d8ae494f2135f2e8e6"
    )]
    public async Task Rejects_an_invalid_polling_timeout_before_submission()
    {
        var handler = RevaiHandler();
        await Assert.ThrowsAsync<ArgumentException>(() =>
            Run(handler, new RevAITranscriptionRequest { PollTimeoutMs = 0 })
        );
        Assert.Empty(handler.Calls);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(120000)]
    [UpstreamTest(
        Prefix + "polls according to a timeout of %s ms",
        Coverage = UpstreamCoverage.Covered,
        Commit = "38c0718ed24a730fe66c82d8ae494f2135f2e8e6"
    )]
    public async Task Polls_according_to_a_timeout_of_ms(int? pollTimeoutMs)
    {
        var now = DateTimeOffset.UnixEpoch;
        var polls = 0;
        var handler = new ParityHandler(call =>
        {
            if (call.Uri.AbsolutePath.EndsWith("/transcript", StringComparison.Ordinal))
            {
                return ParityHandler.Json("{\"monologues\":[]}");
            }

            if (call.Method == HttpMethod.Get && ++polls == 1)
            {
                now = now.AddMilliseconds(61000);
            }

            return ParityHandler.Json(
                call.Method == HttpMethod.Get && polls > 1
                    ? "{\"id\":\"job\",\"status\":\"transcribed\"}"
                    : "{\"id\":\"job\",\"status\":\"in_progress\"}"
            );
        });
        var request = new RevAITranscriptionRequest
        {
            PollTimeoutMs = pollTimeoutMs,
            Config = pollTimeoutMs == null ? null : new() { ["language"] = "fr" },
        };
        var options = new RevAIOptions { Clock = () => now };
        if (pollTimeoutMs == null)
        {
            await Assert.ThrowsAsync<Vercel.AI.Util.AiSdkError>(() =>
                Run(handler, request, options)
            );
        }
        else
        {
            var result = await Run(handler, request, options);
            Assert.Equal(string.Empty, result.Text);
        }

        Assert.Equal(pollTimeoutMs == null ? 1 : 2, polls);
    }
}
