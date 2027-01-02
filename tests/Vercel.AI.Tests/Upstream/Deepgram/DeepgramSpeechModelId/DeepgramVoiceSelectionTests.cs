// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Web;
using Vercel.AI.Deepgram;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.MoreProviders;
using Vercel.AI.Tests.Upstream.ProviderUtils;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.Deepgram.DeepgramSpeechStream.SpeechStreamSupport;

namespace Vercel.AI.Tests.Upstream.Deepgram.DeepgramSpeechModelId;

/// <summary>
/// Port of <c>deepgram-speech-model-id.test.ts</c> &gt; <c>Deepgram voice selection in $path</c>. The first argument of
/// each test is the path: <c>false</c> is <c>doGenerate</c>, <c>true</c> is <c>doStream</c>.
/// </summary>
[Collection("MockWebSocket")]
public sealed class DeepgramVoiceSelectionTests
{
    private const string Prefix =
        "packages/deepgram/src/deepgram-speech-model-id.test.ts::Deepgram voice selection in $path::";

    private const string Commit = "1b3488c5f9833178778449f449b0884ca7783235";

    private readonly List<Uri> _requestUrls = [];

    public DeepgramVoiceSelectionTests()
    {
        MockWebSocket.Reset();
    }

    [Theory]
    [InlineData(false, "aura-2", "thalia", null, "aura-2-thalia-en")]
    [InlineData(false, "aura-2", "celeste", "es", "aura-2-celeste-es")]
    [InlineData(false, "flux", "haley", null, "flux-haley-en")]
    [InlineData(false, "aura", "2-thalia", null, "aura-2-thalia-en")]
    [InlineData(false, "aura", "aura-asteria-en", null, "aura-asteria-en")]
    [InlineData(false, "aura-2", "aura-2-thalia-en", null, "aura-2-thalia-en")]
    [InlineData(false, "aura-2", " aura-2-thalia-en ", null, "aura-2-thalia-en")]
    [InlineData(false, "aura-2", "aura-2-celeste-es", null, "aura-2-celeste-es")]
    [InlineData(false, "aura-2", "aura-2-celeste-es", "es", "aura-2-celeste-es")]
    [InlineData(false, "flux", "flux-carmen-es", null, "flux-carmen-es")]
    [InlineData(false, "aura", "aura-asteria", null, "aura-asteria-en")]
    [InlineData(false, "aura-2", "aura-2-thalia", null, "aura-2-thalia-en")]
    [InlineData(false, "aura-2", "aura-2-celeste", "es", "aura-2-celeste-es")]
    [InlineData(false, "flux", "flux-carmen", "es", "flux-carmen-es")]
    [InlineData(false, "aura", null, null, "aura-asteria-en")]
    [InlineData(false, "aura-2", null, null, "aura-2-thalia-en")]
    [InlineData(false, "aura-2", "  ", null, "aura-2-thalia-en")]
    [InlineData(false, "aura-2", null, "en", "aura-2-thalia-en")]
    [InlineData(false, "aura-2", null, "", "aura-2-thalia-en")]
    [InlineData(false, "flux", null, null, "flux-alexis-en")]
    [InlineData(false, "aura-2-helena-en", null, null, "aura-2-helena-en")]
    [InlineData(false, "flux-kit-en", null, null, "flux-kit-en")]
    [InlineData(true, "aura-2", "thalia", null, "aura-2-thalia-en")]
    [InlineData(true, "aura-2", "celeste", "es", "aura-2-celeste-es")]
    [InlineData(true, "flux", "haley", null, "flux-haley-en")]
    [InlineData(true, "aura", "2-thalia", null, "aura-2-thalia-en")]
    [InlineData(true, "aura", "aura-asteria-en", null, "aura-asteria-en")]
    [InlineData(true, "aura-2", "aura-2-thalia-en", null, "aura-2-thalia-en")]
    [InlineData(true, "aura-2", " aura-2-thalia-en ", null, "aura-2-thalia-en")]
    [InlineData(true, "aura-2", "aura-2-celeste-es", null, "aura-2-celeste-es")]
    [InlineData(true, "aura-2", "aura-2-celeste-es", "es", "aura-2-celeste-es")]
    [InlineData(true, "flux", "flux-carmen-es", null, "flux-carmen-es")]
    [InlineData(true, "aura", "aura-asteria", null, "aura-asteria-en")]
    [InlineData(true, "aura-2", "aura-2-thalia", null, "aura-2-thalia-en")]
    [InlineData(true, "aura-2", "aura-2-celeste", "es", "aura-2-celeste-es")]
    [InlineData(true, "flux", "flux-carmen", "es", "flux-carmen-es")]
    [InlineData(true, "aura", null, null, "aura-asteria-en")]
    [InlineData(true, "aura-2", null, null, "aura-2-thalia-en")]
    [InlineData(true, "aura-2", "  ", null, "aura-2-thalia-en")]
    [InlineData(true, "aura-2", null, "en", "aura-2-thalia-en")]
    [InlineData(true, "aura-2", null, "", "aura-2-thalia-en")]
    [InlineData(true, "flux", null, null, "flux-alexis-en")]
    [InlineData(true, "aura-2-helena-en", null, null, "aura-2-helena-en")]
    [InlineData(true, "flux-kit-en", null, null, "flux-kit-en")]
    [UpstreamTest(
        Prefix + "uses %s with %j as %s, without warnings",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Uses_the_voice_without_warnings(
        bool streaming,
        string modelId,
        string? voice,
        string? language,
        string id
    )
    {
        Assert.Empty(await SpeakAsync(streaming, modelId, voice, language));
        Assert.Equal(id, RequestedModel());
    }

    [Theory]
    [InlineData(
        false,
        "aura-2",
        "aura-2-celeste-es",
        "en",
        "aura-2-celeste-es",
        "unsupported",
        "Deepgram voice \"aura-2-celeste-es\" includes its language. Language parameter \"en\" was ignored."
    )]
    [InlineData(
        false,
        "aura-2",
        "aura-2-celeste-es",
        "e\nn",
        "aura-2-celeste-es",
        "unsupported",
        "Deepgram voice \"aura-2-celeste-es\" includes its language. Language parameter \"e\\nn\" was ignored."
    )]
    [InlineData(
        false,
        "flux",
        "flux-carmen-es",
        "auto",
        "flux-carmen-es",
        "compatibility",
        "Deepgram TTS models do not support automatic language detection. Language \"es\" was used instead."
    )]
    [InlineData(
        false,
        "aura-2",
        null,
        "auto",
        "aura-2-thalia-en",
        "compatibility",
        "Deepgram TTS models do not support automatic language detection. Language \"en\" was used instead."
    )]
    [InlineData(
        true,
        "aura-2",
        "aura-2-celeste-es",
        "en",
        "aura-2-celeste-es",
        "unsupported",
        "Deepgram voice \"aura-2-celeste-es\" includes its language. Language parameter \"en\" was ignored."
    )]
    [InlineData(
        true,
        "aura-2",
        "aura-2-celeste-es",
        "e\nn",
        "aura-2-celeste-es",
        "unsupported",
        "Deepgram voice \"aura-2-celeste-es\" includes its language. Language parameter \"e\\nn\" was ignored."
    )]
    [InlineData(
        true,
        "flux",
        "flux-carmen-es",
        "auto",
        "flux-carmen-es",
        "compatibility",
        "Deepgram TTS models do not support automatic language detection. Language \"es\" was used instead."
    )]
    [InlineData(
        true,
        "aura-2",
        null,
        "auto",
        "aura-2-thalia-en",
        "compatibility",
        "Deepgram TTS models do not support automatic language detection. Language \"en\" was used instead."
    )]
    [UpstreamTest(
        Prefix + "uses %s with %j as %s, with a warning",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Uses_the_voice_with_a_warning(
        bool streaming,
        string modelId,
        string? voice,
        string? language,
        string id,
        string type,
        string details
    )
    {
        var warning = Assert.Single(await SpeakAsync(streaming, modelId, voice, language));
        Assert.Equal((type, "language", details), warning);
        Assert.Equal(id, RequestedModel());
    }

    [Theory]
    [InlineData(false, "aura", "aura-2-thalia-en", "aura-2")]
    [InlineData(false, "aura", "aura-2-thalia", "aura-2")]
    [InlineData(false, "aura-2", "aura-asteria-en", "aura")]
    [InlineData(false, "aura-2", "flux-haley-en", "flux")]
    [InlineData(false, "flux", "aura-2-thalia-en", "aura-2")]
    [InlineData(true, "aura", "aura-2-thalia-en", "aura-2")]
    [InlineData(true, "aura", "aura-2-thalia", "aura-2")]
    [InlineData(true, "aura-2", "aura-asteria-en", "aura")]
    [InlineData(true, "aura-2", "flux-haley-en", "flux")]
    [InlineData(true, "flux", "aura-2-thalia-en", "aura-2")]
    [UpstreamTest(
        Prefix + "rejects %s with voice %s before any request",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_a_voice_of_another_family_before_any_request(
        bool streaming,
        string modelId,
        string voice,
        string otherFamily
    )
    {
        var error = await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            SpeakAsync(streaming, modelId, voice, null)
        );

        Assert.Equal("voice", error.Parameter);
        Assert.Equal(
            $"Invalid argument for parameter voice: Deepgram voice \"{voice}\" belongs to \"{otherFamily}\" and cannot be used with speech model \"{modelId}\". Use a \"{modelId}\" voice, or the speech model \"{otherFamily}\".",
            error.Message
        );
        AssertNoRequest();
    }

    [Theory]
    [InlineData(false, "aura", "es", "asteria")]
    [InlineData(false, "aura-2", "es", "thalia")]
    [InlineData(false, "flux", "ja", "alexis")]
    [InlineData(true, "aura", "es", "asteria")]
    [InlineData(true, "aura-2", "es", "thalia")]
    [InlineData(true, "flux", "ja", "alexis")]
    [UpstreamTest(
        Prefix + "requires a voice for %s in language %s before any request",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Requires_a_voice_for_another_language_before_any_request(
        bool streaming,
        string modelId,
        string language,
        string defaultVoice
    )
    {
        var error = await Assert.ThrowsAsync<AiSdkException>(() =>
            SpeakAsync(streaming, modelId, null, language)
        );

        Assert.Equal(
            $"Deepgram speech model \"{modelId}\" requires a `voice` to be set for language \"{language}\": the default voice \"{defaultVoice}\" is English. Set `voice` to a voice that speaks this language.",
            error.Message
        );
        AssertNoRequest();
    }

    private string? RequestedModel() =>
        HttpUtility.ParseQueryString(
            Assert.Single(_requestUrls.Concat(MockWebSocket.Instances.Select(s => s.Url))).Query
        )["model"];

    private void AssertNoRequest()
    {
        Assert.Empty(_requestUrls);
        Assert.Empty(MockWebSocket.Instances);
    }

    // Maps to `generate` and `stream`: both return the warnings.
    private async Task<List<(string Type, string? Feature, string? Details)>> SpeakAsync(
        bool streaming,
        string modelId,
        string? voice,
        string? language
    )
    {
        if (streaming)
        {
            var result = await DoStreamAsync(
                Model(modelId),
                Text("Hello"),
                voice: voice,
                language: language
            );
            await using var reader = result.Stream.GetAsyncEnumerator();
            var first = reader.MoveNextAsync().AsTask();
            Assert.Single(MockWebSocket.Instances).Open();
            Assert.True(await first);
            Assert.Equal("stream-start", reader.Current.Type);
            return reader.Current.Warnings!.Select(w => (w.Type, w.Feature, w.Details)).ToList();
        }

        var handler = new ParityHandler(request =>
        {
            _requestUrls.Add(request.Uri);
            return ParityHandler.Bytes(new byte[1], "audio/mp3", []);
        });
        var model = (DeepgramProvider.DeepgramSpeechModel)
            DeepgramProvider
                .Create(new DeepgramOptions { ApiKey = "test-key" }, handler)
                .SpeechModel(modelId);
        var generated = await model.GenerateAsync(
            new DeepgramSpeechRequest("Hello") { Voice = voice, Language = language },
            CancellationToken.None
        );
        return generated
            .Warnings.Select(w =>
                w switch
                {
                    UnsupportedWarning u => (u.Type, (string?)u.Feature, u.Details),
                    CompatibilityWarning c => (c.Type, c.Feature, c.Details),
                    _ => (w.Type, null, null),
                }
            )
            .ToList();
    }
}
