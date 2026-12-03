// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Web;
using Vercel.AI.Deepgram;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.MoreProviders;

namespace Vercel.AI.Tests.Upstream.Deepgram.DeepgramTranscriptionModel;

/// <summary>Port of <c>deepgram-transcription-model.test.ts</c> &gt; <c>doGenerate &gt; transcription</c>.</summary>
public sealed class DoGenerateTranscriptionTests
{
    private const string Prefix =
        "packages/deepgram/src/deepgram-transcription-model.test.ts::doGenerate > transcription::";

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [UpstreamTest(
        Prefix + "should pass mipOptOut %s as the mip_opt_out query parameter",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_mipOptOut_as_the_mip_opt_out_query_parameter(bool mipOptOut)
    {
        var handler = TranscriptHandler();
        await Transcribe(handler, "{\"mipOptOut\":" + (mipOptOut ? "true" : "false") + "}");
        Assert.Equal(mipOptOut ? "true" : "false", Query(handler)["mip_opt_out"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not send mip_opt_out when mipOptOut is unset",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_send_mip_opt_out_when_mipOptOut_is_unset()
    {
        var handler = TranscriptHandler();
        await Transcribe(handler, null);
        Assert.Null(Query(handler)["mip_opt_out"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not send mip_opt_out when mipOptOut is null",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_send_mip_opt_out_when_mipOptOut_is_null()
    {
        var handler = TranscriptHandler();
        await Transcribe(handler, "{\"mipOptOut\":null}");
        Assert.Null(Query(handler)["mip_opt_out"]);
    }

    private static Task<DeepgramTranscriptionResult> Transcribe(
        ParityHandler handler,
        string? deepgram
    )
    {
        var options = new DeepgramOptions
        {
            ApiKey = "test-api-key",
            Clock = () => DateTimeOffset.UnixEpoch,
        };
        var request = new DeepgramTranscriptionRequest
        {
            ProviderOptions =
                deepgram == null
                    ? null
                    : JsonDocument.Parse("{\"deepgram\":" + deepgram + "}").RootElement.Clone(),
        };
        return DeepgramProvider
            .Create(options, handler)
            .TranscribeAsync(
                "nova-3",
                new AudioInput(new byte[] { 1, 2, 3 }, "audio/wav", null),
                request,
                CancellationToken.None
            );
    }

    private static ParityHandler TranscriptHandler()
    {
        var json = File.ReadAllText(
            Path.Combine(AppContext.BaseDirectory, "Fixtures", "deepgram-transcription.json")
        );
        return new ParityHandler(_ => ParityHandler.Json(json));
    }

    private static System.Collections.Specialized.NameValueCollection Query(ParityHandler handler)
    {
        return HttpUtility.ParseQueryString(handler.Calls[0].Uri.Query);
    }
}
