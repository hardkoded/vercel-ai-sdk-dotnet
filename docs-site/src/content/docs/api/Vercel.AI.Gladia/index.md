---
title: "Vercel.AI.Gladia"
description: "Public types in the `Vercel.AI.Gladia` namespace."
editUrl: false
sidebar:
  label: "Vercel.AI.Gladia"
---

[API reference](/api/)

Public types in the `Vercel.AI.Gladia` namespace.

## Classes

| Type | Summary |
| --- | --- |
| [GladiaError](/api/Vercel.AI.Gladia/GladiaError/) | Parses Gladia error JSON. |
| [GladiaErrorData](/api/Vercel.AI.Gladia/GladiaErrorData/) | Parsed Gladia error payload. |
| [GladiaErrorParseResult](/api/Vercel.AI.Gladia/GladiaErrorParseResult/) | Result of parsing a Gladia error body. |
| [GladiaModelCapabilitiesLookup](/api/Vercel.AI.Gladia/GladiaModelCapabilitiesLookup/) | Public model capability lookup. Upstream gladiaModelCapabilities. |
| [GladiaOptions](/api/Vercel.AI.Gladia/GladiaOptions/) | Gladia settings. |
| [GladiaProvider](/api/Vercel.AI.Gladia/GladiaProvider/) | Gladia pre-recorded transcription provider. |
| [GladiaProvider.GladiaTranscriptionModel](/api/Vercel.AI.Gladia/GladiaProvider.GladiaTranscriptionModel/) | Uploads audio, starts a pre-recorded job, and reads the result. |
| [GladiaServiceCollectionExtensions](/api/Vercel.AI.Gladia/GladiaServiceCollectionExtensions/) | Registers Gladia. |
| [GladiaTranscriptionJobResultException](/api/Vercel.AI.Gladia/GladiaTranscriptionJobResultException/) | Cause of the TranscriptionJobFailed error. Carries the Gladia result that upstream passes as cause. .NET-only: a JavaScript cause can be any value, but an Exception cause must be an exception. |
| [GladiaTranscriptionRequest](/api/Vercel.AI.Gladia/GladiaTranscriptionRequest/) | Headers and extra pre-recorded fields for one Gladia transcription. |
| [GladiaTranscriptionResponse](/api/Vercel.AI.Gladia/GladiaTranscriptionResponse/) | Gladia response metadata. |
| [GladiaTranscriptionResult](/api/Vercel.AI.Gladia/GladiaTranscriptionResult/) | Gladia transcription, including utterance metadata. |
| [GladiaTranscriptionSegment](/api/Vercel.AI.Gladia/GladiaTranscriptionSegment/) | One Gladia utterance mapped to a segment. |
