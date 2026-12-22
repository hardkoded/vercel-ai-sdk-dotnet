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
                    null,
                    headers,
                    default
                )
                : new TranscriptionModelCall(AudioData, "audio/mpeg", null, headers, default);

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

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [UpstreamTest(
        Prefix + "transcription::should pass redactUsage %s as the redact_usage query parameter",
        Coverage = UpstreamCoverage.Covered,
        Commit = "2bb952675fb79e7ce97576296f54a4a2236bdf6a"
    )]
    public async Task Passes_redactUsage_as_the_redact_usage_query_parameter(bool redactUsage)
    {
        var handler = Handler("deepgram-transcription");
        var result = await Generate(
            handler,
            "{\"deepgram\":{\"redactUsage\":" + (redactUsage ? "true" : "false") + "}}"
        );

        Assert.Equal(
            new[] { redactUsage ? "true" : "false" },
            Query(handler).GetValues("redact_usage")
        );
        Assert.Empty(result.Warnings);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("{\"deepgram\":{\"redactUsage\":null}}")]
    [UpstreamTest(
        Prefix + "transcription::should not send redact_usage when redactUsage is %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = "2bb952675fb79e7ce97576296f54a4a2236bdf6a"
    )]
    public async Task Does_not_send_redact_usage_when_unset_or_null(string? providerOptions)
    {
        var handler = Handler("deepgram-transcription");
        await Generate(handler, providerOptions);

        Assert.Null(Query(handler).Get("redact_usage"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "transcription::should send each keyterm entry as its own query parameter",
        Coverage = UpstreamCoverage.Covered,
        Commit = "2bb952675fb79e7ce97576296f54a4a2236bdf6a"
    )]
    public async Task Sends_each_keyterm_entry_as_its_own_query_parameter()
    {
        var handler = Handler("deepgram-transcription");
        await Generate(
            handler,
            "{\"deepgram\":{\"keyterm\":[\"Acme\",\"Jane Doe\",\"one, two\",\"R&D\",\"C++\",\"Zürich\"]}}"
        );

        Assert.Equal(
            new[] { "Acme", "Jane Doe", "one, two", "R&D", "C++", "Zürich" },
            Query(handler).GetValues("keyterm")
        );
        Assert.Contains(
            "keyterm=Acme&keyterm=Jane+Doe&keyterm=one%2C+two&keyterm=R%26D&keyterm=C%2B%2B&keyterm=Z%C3%BCrich",
            handler.Calls[0].Uri.Query,
            StringComparison.Ordinal
        );
    }

    [Theory]
    [InlineData("[\"Acme\",\"\"]", "Acme", 1)]
    [InlineData("[\"  \",\"Acme\",\"\\t\"]", "Acme", 1)]
    [InlineData("[\" Acme \"]", " Acme ", 1)]
    [InlineData("[\"\"]", "", 0)]
    [InlineData("[\" \"]", "", 0)]
    [InlineData("[\"\\uFEFF\"]", "", 0)]
    [InlineData("[\"\\u0085\"]", "\u0085", 1)]
    [UpstreamTest(
        Prefix + "transcription::should skip empty and whitespace-only keyterm entries in %j",
        Coverage = UpstreamCoverage.Covered,
        Commit = "2bb952675fb79e7ce97576296f54a4a2236bdf6a"
    )]
    public async Task Skips_empty_and_whitespace_only_keyterm_entries(
        string keyterm,
        string expected,
        int count
    )
    {
        var handler = Handler("deepgram-transcription");
        await Generate(handler, "{\"deepgram\":{\"keyterm\":" + keyterm + "}}");

        Assert.Equal(
            count == 0 ? Array.Empty<string>() : expected.Split('|'),
            Query(handler).GetValues("keyterm") ?? Array.Empty<string>()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "transcription::should reject a keyterm list with a non-string entry",
        Coverage = UpstreamCoverage.Covered,
        Commit = "2bb952675fb79e7ce97576296f54a4a2236bdf6a"
    )]
    public async Task Rejects_a_keyterm_list_with_a_non_string_entry()
    {
        var handler = Handler("deepgram-transcription");
        var error = await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            Generate(handler, "{\"deepgram\":{\"keyterm\":[\"Acme\",42]}}")
        );

        Assert.Equal("providerOptions", error.Parameter);
        Assert.Empty(handler.Calls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "transcription::should send a single empty keyterm string as given",
        Coverage = UpstreamCoverage.Covered,
        Commit = "2bb952675fb79e7ce97576296f54a4a2236bdf6a"
    )]
    public async Task Sends_a_single_empty_keyterm_string_as_given()
    {
        var handler = Handler("deepgram-transcription");
        await Generate(handler, "{\"deepgram\":{\"keyterm\":\"\"}}");

        Assert.Equal(new[] { "" }, Query(handler).GetValues("keyterm"));
    }

    [Theory]
    [InlineData("\"true\"")]
    [InlineData("1")]
    [InlineData("\"yes\"")]
    [UpstreamTest(
        Prefix + "transcription::should reject a non-boolean redactUsage %j",
        Coverage = UpstreamCoverage.Covered,
        Commit = "2bb952675fb79e7ce97576296f54a4a2236bdf6a"
    )]
    public async Task Rejects_a_non_boolean_redactUsage(string redactUsage)
    {
        var handler = Handler("deepgram-transcription");
        var error = await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            Generate(handler, "{\"deepgram\":{\"redactUsage\":" + redactUsage + "}}")
        );

        Assert.Equal("providerOptions", error.Parameter);
        Assert.Empty(handler.Calls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "transcription::should send a single keyterm string as one query parameter",
        Coverage = UpstreamCoverage.Covered,
        Commit = "2bb952675fb79e7ce97576296f54a4a2236bdf6a"
    )]
    public async Task Sends_a_single_keyterm_string_as_one_query_parameter()
    {
        var handler = Handler("deepgram-transcription");
        await Generate(handler, "{\"deepgram\":{\"keyterm\":\"Jane Doe\"}}");

        Assert.Equal(new[] { "Jane Doe" }, Query(handler).GetValues("keyterm"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("{\"deepgram\":{\"keyterm\":null}}")]
    [InlineData("{\"deepgram\":{\"keyterm\":[]}}")]
    [UpstreamTest(
        Prefix + "transcription::should not send keyterm when keyterm is %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = "2bb952675fb79e7ce97576296f54a4a2236bdf6a"
    )]
    public async Task Does_not_send_keyterm_when_unset_null_or_an_empty_list(
        string? providerOptions
    )
    {
        var handler = Handler("deepgram-transcription");
        await Generate(handler, providerOptions);

        Assert.Null(Query(handler).Get("keyterm"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "transcription::should send keyterm, redactUsage and mipOptOut together",
        Coverage = UpstreamCoverage.Covered,
        Commit = "2bb952675fb79e7ce97576296f54a4a2236bdf6a"
    )]
    public async Task Sends_keyterm_redactUsage_and_mipOptOut_together()
    {
        var handler = Handler("deepgram-transcription");
        await Generate(
            handler,
            "{\"deepgram\":{\"keyterm\":[\"Acme\",\"Jane Doe\"],\"mipOptOut\":true,\"redactUsage\":true}}"
        );

        Assert.Equal(
            "?model=nova-3&keyterm=Acme&keyterm=Jane+Doe&mip_opt_out=true&redact_usage=true",
            handler.Calls[0].Uri.Query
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
                    OperationJson.ToDictionary(options),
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
