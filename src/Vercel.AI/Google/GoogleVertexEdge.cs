// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Google;

/// <summary>
/// Port of <c>google-vertex-provider-edge.ts</c> and the <c>*-provider-edge.ts</c> files of the Anthropic, MaaS and xAI partner providers:
/// the providers that sign in with a service account through <see cref="GoogleVertexAuthEdge"/>, without Application Default Credentials.
/// A token generator that the options already hold is kept.
/// </summary>
public static class GoogleVertexEdge
{
    /// <summary>
    /// Creates a Vertex provider. With an API key (option or <c>GOOGLE_VERTEX_API_KEY</c>) the options pass through unchanged.
    /// Otherwise each request gets a token for <see cref="VertexOptions.GoogleCredentials"/>.
    /// </summary>
    public static GoogleVertexProvider CreateGoogleVertex(
        VertexOptions? options = null,
        HttpMessageHandler? handler = null
    ) => CreateGoogleVertex(options, handler, GoogleVertexAuthEdge.GenerateAuthTokenAsync);

    internal static GoogleVertexProvider CreateGoogleVertex(
        VertexOptions? options,
        HttpMessageHandler? handler,
        Func<GoogleCredentials?, CancellationToken, Task<string>> generateAuthToken
    )
    {
        options = options?.Copy() ?? new VertexOptions();
        if (!GoogleVertexNode.HasApiKey(options))
        {
            var credentials = options.GoogleCredentials;
            options.GenerateAuthToken ??= cancellationToken =>
                generateAuthToken(credentials, cancellationToken);
        }

        return GoogleVertexProvider.Create(options, handler);
    }

    /// <summary>
    /// Creates an Anthropic on Vertex provider. Unless <see cref="GoogleVertexAnthropicOptions.GenerateAuthToken"/> is set,
    /// each request gets a token for <see cref="GoogleVertexAnthropicOptions.GoogleCredentials"/>.
    /// </summary>
    public static GoogleVertexAnthropicProvider CreateGoogleVertexAnthropic(
        GoogleVertexAnthropicOptions? options = null,
        HttpMessageHandler? handler = null
    ) => CreateGoogleVertexAnthropic(options, handler, GoogleVertexAuthEdge.GenerateAuthTokenAsync);

    internal static GoogleVertexAnthropicProvider CreateGoogleVertexAnthropic(
        GoogleVertexAnthropicOptions? options,
        HttpMessageHandler? handler,
        Func<GoogleCredentials?, CancellationToken, Task<string>> generateAuthToken
    )
    {
        options = options?.Copy() ?? new GoogleVertexAnthropicOptions();
        var credentials = options.GoogleCredentials;
        options.GenerateAuthToken ??= async cancellationToken =>
            await generateAuthToken(credentials, cancellationToken).ConfigureAwait(false);
        return GoogleVertexAnthropicProvider.Create(options, handler);
    }

    /// <summary>
    /// Creates a Vertex MaaS provider. Unless <see cref="GoogleVertexPartnerOptions.GenerateAuthToken"/> is set,
    /// each request gets a token for <see cref="GoogleVertexPartnerOptions.GoogleCredentials"/>.
    /// </summary>
    public static GoogleVertexMaasProvider CreateGoogleVertexMaas(
        GoogleVertexPartnerOptions options,
        HttpMessageHandler? handler = null
    ) => CreateGoogleVertexMaas(options, handler, GoogleVertexAuthEdge.GenerateAuthTokenAsync);

    internal static GoogleVertexMaasProvider CreateGoogleVertexMaas(
        GoogleVertexPartnerOptions options,
        HttpMessageHandler? handler,
        Func<GoogleCredentials?, CancellationToken, Task<string>> generateAuthToken
    ) => new(WithAuthTokenGenerator(options, generateAuthToken), handler);

    /// <summary>
    /// Creates a Vertex xAI provider. Unless <see cref="GoogleVertexPartnerOptions.GenerateAuthToken"/> is set,
    /// each request gets a token for <see cref="GoogleVertexPartnerOptions.GoogleCredentials"/>.
    /// </summary>
    public static GoogleVertexXaiProvider CreateGoogleVertexXai(
        GoogleVertexPartnerOptions options,
        HttpMessageHandler? handler = null
    ) => CreateGoogleVertexXai(options, handler, GoogleVertexAuthEdge.GenerateAuthTokenAsync);

    internal static GoogleVertexXaiProvider CreateGoogleVertexXai(
        GoogleVertexPartnerOptions options,
        HttpMessageHandler? handler,
        Func<GoogleCredentials?, CancellationToken, Task<string>> generateAuthToken
    ) => new(WithAuthTokenGenerator(options, generateAuthToken), handler);

    private static GoogleVertexPartnerOptions WithAuthTokenGenerator(
        GoogleVertexPartnerOptions options,
        Func<GoogleCredentials?, CancellationToken, Task<string>> generateAuthToken
    )
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        options = options.Copy();
        var credentials = options.GoogleCredentials;
        options.GenerateAuthToken ??= cancellationToken =>
            generateAuthToken(credentials, cancellationToken);
        return options;
    }
}
