// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Inworld;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using Vercel.AI.Util;
using InworldProviderType = Vercel.AI.Inworld.InworldProvider;
using InworldSpeechModelType = Vercel.AI.Inworld.InworldSpeechModel;
using InworldTranscriptionModelType = Vercel.AI.Inworld.InworldTranscriptionModel;

namespace Vercel.AI.Tests.InworldProvider;

public sealed class CreateInworldTests
{
    private const string Prefix = "packages/inworld/src/inworld-provider.test.ts::createInworld::";

    private static InworldProviderType Create() =>
        InworldProviderType.Create(new OpenAICompatibleOptions { ApiKey = "dGVzdC1rZXk=" });

    [Fact]
    [UpstreamTest(
        Prefix + "should create speech models",
        Coverage = UpstreamCoverage.Covered,
        Note = "provider('inworld-tts-2').speech is provider.Call(\"inworld-tts-2\").Speech, as C# has no callable objects."
    )]
    public void Should_create_speech_models()
    {
        var provider = Create();
        Assert.IsType<InworldSpeechModelType>(provider.Speech("inworld-tts-2"));
        Assert.IsType<InworldSpeechModelType>(provider.SpeechModel("inworld-tts-2-flash"));
        Assert.IsType<InworldSpeechModelType>(provider.Call("inworld-tts-2").Speech);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should create transcription models",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_create_transcription_models()
    {
        var provider = Create();
        Assert.IsType<InworldTranscriptionModelType>(provider.Transcription());
        Assert.IsType<InworldTranscriptionModelType>(
            provider.TranscriptionModel("inworld/inworld-stt-1")
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should default the transcription model id to `inworld/inworld-stt-1`",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_default_the_transcription_model_id_to_inworld_inworld_stt_1()
    {
        Assert.Equal("inworld/inworld-stt-1", Create().Transcription().ModelId);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should expose the speech model id and provider",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_expose_the_speech_model_id_and_provider()
    {
        var model = (InworldSpeechModelType)Create().Speech("inworld-tts-2");
        Assert.Equal("inworld-tts-2", model.ModelId);
        Assert.Equal("inworld.speech", model.Provider);
        Assert.Equal("v4", model.SpecificationVersion);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should expose the transcription model provider",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_expose_the_transcription_model_provider()
    {
        var model = (InworldTranscriptionModelType)Create().Transcription();
        Assert.Equal("inworld.transcription", model.Provider);
        Assert.Equal("v4", model.SpecificationVersion);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should throw for unsupported model types",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_throw_for_unsupported_model_types()
    {
        var provider = Create();
        Assert.Throws<NoSuchModelError>(() => provider.LanguageModel("inworld-tts-2"));
        Assert.Throws<NoSuchModelError>(() => provider.EmbeddingModel("inworld-tts-2"));
        Assert.Throws<NoSuchModelError>(() => provider.ImageModel("inworld-tts-2"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should report specification version v4",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_report_specification_version_v4()
    {
        Assert.Equal("v4", Create().SpecificationVersion);
    }
}
