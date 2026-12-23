// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ModelCapabilitiesDocs.Scripts;

// Run from the repo root: dotnet run --project scripts/Vercel.AI.ModelCapabilitiesDocs.Scripts [-- --check]
return await GenerateModelCapabilitiesDocs.MainAsync(args, Directory.GetCurrentDirectory());
