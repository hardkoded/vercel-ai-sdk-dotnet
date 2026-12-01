// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Google;

/// <summary>
/// Port of <c>google-vertex-provider.ts</c>: the Vertex provider that authenticates with Application Default Credentials.
/// <see cref="GoogleVertexProvider"/> is the port of <c>google-vertex-provider-base.ts</c>.
/// </summary>
public static class GoogleVertexNode
{
    /// <summary>
    /// Creates a Vertex provider. With an API key (option or <c>GOOGLE_VERTEX_API_KEY</c>) the options pass through unchanged.
    /// Otherwise one token generator is created for the provider from <see cref="VertexOptions.GoogleAuthOptions"/>,
    /// with <see cref="VertexOptions.Project"/> as the project id unless the auth options set one.
    /// </summary>
    public static GoogleVertexProvider CreateGoogleVertex(
        VertexOptions? options = null,
        HttpMessageHandler? handler = null
    ) =>
        CreateGoogleVertex(
            options,
            handler,
            GoogleAuthLibrary.CreateAuthTokenGenerator
        );

    internal static GoogleVertexProvider CreateGoogleVertex(
        VertexOptions? options,
        HttpMessageHandler? handler,
        Func<GoogleAuthOptions?, Func<CancellationToken, Task<string?>>> createAuthTokenGenerator
    )
    {
        options = options?.Copy() ?? new VertexOptions();
        // Upstream: a string or unset apiKey is loaded from GOOGLE_VERTEX_API_KEY. A function is always truthy.
        var hasApiKey =
            options.ApiKey?.IsDynamic == true
            || !string.IsNullOrEmpty(options.ApiKey?.StaticValue)
            || !string.IsNullOrEmpty(
                Environment.GetEnvironmentVariable(options.ApiKeyEnvironmentVariable)
            );
        if (hasApiKey)
        {
            return GoogleVertexProvider.Create(options, handler);
        }

        // A caller-supplied token generator is kept. Upstream has no such option, so this is .NET-only.
        if (options.GenerateAuthToken is not null)
        {
            return GoogleVertexProvider.Create(options, handler);
        }

        var googleAuthOptions = options.GoogleAuthOptions;
        if (!string.IsNullOrEmpty(options.Project))
        {
            googleAuthOptions = googleAuthOptions?.Copy() ?? new GoogleAuthOptions();
            googleAuthOptions.ProjectId ??= options.Project;
        }

        var generateAuthToken = createAuthTokenGenerator(googleAuthOptions);
        options.GenerateAuthToken = async cancellationToken =>
            await generateAuthToken(cancellationToken).ConfigureAwait(false)
            ?? throw new InvalidOperationException(
                "Application Default Credentials returned no access token."
            );
        return GoogleVertexProvider.Create(options, handler);
    }
}
