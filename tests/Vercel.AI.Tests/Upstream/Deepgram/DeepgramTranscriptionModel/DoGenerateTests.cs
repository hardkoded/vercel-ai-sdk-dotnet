// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Deepgram;
using Vercel.AI.Operations;
using Vercel.AI.Tests.MoreProviders;

namespace Vercel.AI.Tests.Upstream.Deepgram.DeepgramTranscriptionModel;

/// <summary>Port of <c>deepgram-transcription-model.test.ts</c> &gt; <c>doGenerate</c>.</summary>
public sealed class DoGenerateTests
{
    private const string Prefix =
        "packages/deepgram/src/deepgram-transcription-model.test.ts::doGenerate > ";

    private static readonly byte[] AudioData = { 1, 2, 3, 4, 5 };

    [Theory]
    [InlineData("a base64 string")]
    [InlineData("a Uint8Array")]
    [UpstreamTest(
        Prefix + "transcription::should upload %s as the binary audio",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0e37b9792e63c9a1e857a274e9a574c1674c9df1"
    )]
    public async Task Uploads_the_audio_as_binary(string label)
    {
        var handler = Handler("deepgram-transcription");
        var headers = new Dictionary<string, string>();
        var call =
            label == "a base64 string"
                ? new TranscriptionModelCall(
                    Convert.ToBase64String(AudioData),
                    "audio/mpeg",
                    default,
                    headers,
                    default
                )
                : new TranscriptionModelCall(AudioData, "audio/mpeg", default, headers, default);

        await Model(handler).DoGenerateAsync(call, CancellationToken.None);

        Assert.Equal(AudioData, handler.Calls[0].Body);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [UpstreamTest(
        Prefix + "transcription::should pass mipOptOut %s as the mip_opt_out query parameter",
        Coverage = UpstreamCoverage.Covered,
        Commit = "29dc37561de0db9e8dad6c6d348d12bf6789dbe2"
    )]
    public async Task Passes_mipOptOut_as_the_mip_opt_out_query_parameter(bool mipOptOut)
    {
        var handler = Handler("deepgram-transcription");
        await Generate(
            handler,
            "{\"deepgram\":{\"mipOptOut\":" + (mipOptOut ? "true" : "false") + "}}"
        );

        Assert.Equal(mipOptOut ? "true" : "false", Query(handler).Get("mip_opt_out"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "transcription::should not send mip_opt_out when mipOptOut is unset",
        Coverage = UpstreamCoverage.Covered,
        Commit = "29dc37561de0db9e8dad6c6d348d12bf6789dbe2"
    )]
    public async Task Does_not_send_mip_opt_out_when_unset()
    {
        var handler = Handler("deepgram-transcription");
        await Generate(handler, null);

        Assert.Null(Query(handler).Get("mip_opt_out"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "transcription::should not send mip_opt_out when mipOptOut is null",
        Coverage = UpstreamCoverage.Covered,
        Commit = "29dc37561de0db9e8dad6c6d348d12bf6789dbe2"
    )]
    public async Task Does_not_send_mip_opt_out_when_null()
    {
        var handler = Handler("deepgram-transcription");
        await Generate(handler, "{\"deepgram\":{\"mipOptOut\":null}}");

        Assert.Null(Query(handler).Get("mip_opt_out"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "transcription::should send each redact entry as its own query parameter",
        Coverage = UpstreamCoverage.Covered,
        Commit = "29dc37561de0db9e8dad6c6d348d12bf6789dbe2"
    )]
    public async Task Sends_each_redact_entry_as_its_own_query_parameter()
    {
        var handler = Handler("deepgram-transcription");
        await Generate(handler, "{\"deepgram\":{\"redact\":[\"pci\",\"ssn\"]}}");

        Assert.Equal(new[] { "pci", "ssn" }, Query(handler).GetValues("redact"));
        Assert.Contains(
            "redact=pci&redact=ssn",
            handler.Calls[0].Uri.Query,
            StringComparison.Ordinal
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "audio without samples::should return an empty transcript with the reported duration",
        Coverage = UpstreamCoverage.Covered,
        Commit = "29dc37561de0db9e8dad6c6d348d12bf6789dbe2"
    )]
    public async Task Returns_an_empty_transcript_with_the_reported_duration()
    {
        var result = await Generate(Handler("deepgram-transcription-empty-audio"), null);

        Assert.Equal(string.Empty, result.Text);
        Assert.Empty(result.Segments);
        Assert.Null(result.Language);
        Assert.Equal(0, result.DurationInSeconds);
        Assert.Equal("{\"seconds\":0}", result.Usage!.Value.GetRawText());
    }

    private static Task<TranscriptionModelResult> Generate(
        ParityHandler handler,
        string? providerOptions
    )
    {
        var options = providerOptions is null
            ? default
            : JsonDocument.Parse(providerOptions).RootElement.Clone();
        return Model(handler)
            .DoGenerateAsync(
                new TranscriptionModelCall(
                    AudioData,
                    "audio/wav",
                    options,
                    new Dictionary<string, string>(),
                    default
                ),
                CancellationToken.None
            );
    }

    private static DeepgramProvider.DeepgramTranscriptionModel Model(ParityHandler handler)
    {
        var options = new DeepgramOptions
        {
            ApiKey = "test-api-key",
            Clock = () => DateTimeOffset.UnixEpoch,
        };
        return (DeepgramProvider.DeepgramTranscriptionModel)
            DeepgramProvider.Create(options, handler).TranscriptionModel("nova-3");
    }

    private static ParityHandler Handler(string fixture)
    {
        var json = File.ReadAllText(
            Path.Combine(AppContext.BaseDirectory, "Fixtures", fixture + ".json")
        );
        return new ParityHandler(_ => ParityHandler.Json(json));
    }

    private static System.Collections.Specialized.NameValueCollection Query(ParityHandler handler)
    {
        return System.Web.HttpUtility.ParseQueryString(handler.Calls[0].Uri.Query);
    }
}
