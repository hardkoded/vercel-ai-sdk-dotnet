// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Gateway;

/// <summary>Known AI Gateway model ids. Maps to <c>GatewayTranscriptionModelId</c>; any other string is accepted too.</summary>
public static class GatewayTranscriptionModelId
{
    // BEGIN GENERATED GATEWAY MODEL IDS
    /// <summary><c>assemblyai/stt-3.7</c>.</summary>
    public const string AssemblyaiStt37 = "assemblyai/stt-3.7";

    /// <summary><c>assemblyai/stt-3.7-realtime</c>.</summary>
    public const string AssemblyaiStt37Realtime = "assemblyai/stt-3.7-realtime";

    /// <summary><c>assemblyai/stt-3.7-realtime-agent</c>.</summary>
    public const string AssemblyaiStt37RealtimeAgent = "assemblyai/stt-3.7-realtime-agent";

    /// <summary><c>assemblyai/universal-2</c>.</summary>
    public const string AssemblyaiUniversal2 = "assemblyai/universal-2";

    /// <summary><c>assemblyai/universal-3.6-pro-realtime</c>.</summary>
    public const string AssemblyaiUniversal36ProRealtime = "assemblyai/universal-3.6-pro-realtime";

    /// <summary><c>deepgram/flux-general-en</c>.</summary>
    public const string DeepgramFluxGeneralEn = "deepgram/flux-general-en";

    /// <summary><c>deepgram/flux-general-multi</c>.</summary>
    public const string DeepgramFluxGeneralMulti = "deepgram/flux-general-multi";

    /// <summary><c>deepgram/nova-3</c>.</summary>
    public const string DeepgramNova3 = "deepgram/nova-3";

    /// <summary><c>deepgram/nova-3-medical</c>.</summary>
    public const string DeepgramNova3Medical = "deepgram/nova-3-medical";

    /// <summary><c>elevenlabs/scribe-v2</c>.</summary>
    public const string ElevenlabsScribeV2 = "elevenlabs/scribe-v2";

    /// <summary><c>elevenlabs/scribe-v2-realtime</c>.</summary>
    public const string ElevenlabsScribeV2Realtime = "elevenlabs/scribe-v2-realtime";

    /// <summary><c>elevenlabs/scribe-v3</c>.</summary>
    public const string ElevenlabsScribeV3 = "elevenlabs/scribe-v3";

    /// <summary><c>elevenlabs/scribe-v3-live</c>.</summary>
    public const string ElevenlabsScribeV3Live = "elevenlabs/scribe-v3-live";

    /// <summary><c>fish-audio/transcribe-1</c>.</summary>
    public const string FishAudioTranscribe1 = "fish-audio/transcribe-1";

    /// <summary><c>fish-audio/transcribe-2-pro</c>.</summary>
    public const string FishAudioTranscribe2Pro = "fish-audio/transcribe-2-pro";

    /// <summary><c>google/gemini-3.5-transcribe</c>.</summary>
    public const string GoogleGemini35Transcribe = "google/gemini-3.5-transcribe";

    /// <summary><c>google/gemini-3.5-transcribe-live</c>.</summary>
    public const string GoogleGemini35TranscribeLive = "google/gemini-3.5-transcribe-live";

    /// <summary><c>google/gemini-transcribe-1</c>.</summary>
    public const string GoogleGeminiTranscribe1 = "google/gemini-transcribe-1";

    /// <summary><c>google/gemini-transcribe-live-1</c>.</summary>
    public const string GoogleGeminiTranscribeLive1 = "google/gemini-transcribe-live-1";

    /// <summary><c>inworld/inworld-stt-1</c>.</summary>
    public const string InworldInworldStt1 = "inworld/inworld-stt-1";

    /// <summary><c>inworld/inworld-stt-1.5</c>.</summary>
    public const string InworldInworldStt15 = "inworld/inworld-stt-1.5";

    /// <summary><c>microsoft/mai-transcribe-2</c>.</summary>
    public const string MicrosoftMaiTranscribe2 = "microsoft/mai-transcribe-2";

    /// <summary><c>microsoft/mai-transcribe-2-streaming</c>.</summary>
    public const string MicrosoftMaiTranscribe2Streaming = "microsoft/mai-transcribe-2-streaming";

    /// <summary><c>microsoft/mai-transcribe-2.5</c>.</summary>
    public const string MicrosoftMaiTranscribe25 = "microsoft/mai-transcribe-2.5";

    /// <summary><c>mistral/voxtral-mini-transcribe-3</c>.</summary>
    public const string MistralVoxtralMiniTranscribe3 = "mistral/voxtral-mini-transcribe-3";

    /// <summary><c>mistral/voxtral-mini-transcribe-3.1</c>.</summary>
    public const string MistralVoxtralMiniTranscribe31 = "mistral/voxtral-mini-transcribe-3.1";

    /// <summary><c>mistral/voxtral-mini-transcribe-realtime-3.1</c>.</summary>
    public const string MistralVoxtralMiniTranscribeRealtime31 =
        "mistral/voxtral-mini-transcribe-realtime-3.1";

    /// <summary><c>mistral/voxtral-small-transcribe-3</c>.</summary>
    public const string MistralVoxtralSmallTranscribe3 = "mistral/voxtral-small-transcribe-3";

    /// <summary><c>mistral/voxtral-small-transcribe-3.1</c>.</summary>
    public const string MistralVoxtralSmallTranscribe31 = "mistral/voxtral-small-transcribe-3.1";

    /// <summary><c>openai/gpt-4o-mini-transcribe</c>.</summary>
    public const string OpenaiGpt4oMiniTranscribe = "openai/gpt-4o-mini-transcribe";

    /// <summary><c>openai/gpt-4o-transcribe</c>.</summary>
    public const string OpenaiGpt4oTranscribe = "openai/gpt-4o-transcribe";

    /// <summary><c>openai/gpt-live-transcribe</c>.</summary>
    public const string OpenaiGptLiveTranscribe = "openai/gpt-live-transcribe";

    /// <summary><c>openai/gpt-realtime-whisper</c>.</summary>
    public const string OpenaiGptRealtimeWhisper = "openai/gpt-realtime-whisper";

    /// <summary><c>openai/gpt-transcribe</c>.</summary>
    public const string OpenaiGptTranscribe = "openai/gpt-transcribe";

    /// <summary><c>openai/whisper-1</c>.</summary>
    public const string OpenaiWhisper1 = "openai/whisper-1";

    /// <summary><c>spacexai/grok-stt</c>.</summary>
    public const string SpacexaiGrokStt = "spacexai/grok-stt";
    // END GENERATED GATEWAY MODEL IDS
}
