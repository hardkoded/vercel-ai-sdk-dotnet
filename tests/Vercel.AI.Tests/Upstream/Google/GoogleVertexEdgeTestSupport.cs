// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;

namespace Vercel.AI.Tests.Upstream.Google;

/// <summary>Classes that read or set the Google environment variables the edge providers use.</summary>
[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class GoogleVertexEdgeEnvironment
{
    public const string Name = "GoogleVertexEdgeEnvironment";
}

/// <summary>Stands in for upstream's mock of <c>generateAuthToken</c>.</summary>
internal sealed class FakeAuthToken(string token = "mock-auth-token")
{
    public List<GoogleCredentials?> Calls { get; } = [];

    public Task<string> Generate(
        GoogleCredentials? credentials,
        CancellationToken cancellationToken
    )
    {
        Calls.Add(credentials);
        return Task.FromResult(token);
    }
}
