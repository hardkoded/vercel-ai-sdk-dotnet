// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Google;

/// <summary>
/// Port of <c>google-vertex-provider.ts</c> and the <c>*-provider-node.ts</c> files of the Anthropic, MaaS and xAI partner providers:
/// the providers that authenticate with Application Default Credentials.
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
    ) => CreateGoogleVertex(options, handler, GoogleAuthLibrary.CreateAuthTokenGenerator);

    internal static GoogleVertexProvider CreateGoogleVertex(
        VertexOptions? options,
        HttpMessageHandler? handler,
        Func<GoogleAuthOptions?, Func<CancellationToken, Task<string?>>> createAuthTokenGenerator
    )
    {
        options = options?.Copy() ?? new VertexOptions();
        if (HasApiKey(options))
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

    // Upstream: a string or unset apiKey is loaded from GOOGLE_VERTEX_API_KEY. A function is always truthy.
    internal static bool HasApiKey(VertexOptions options) =>
        options.ApiKey?.IsDynamic == true
        || !string.IsNullOrEmpty(options.ApiKey?.StaticValue)
        || !string.IsNullOrEmpty(
            Environment.GetEnvironmentVariable(options.ApiKeyEnvironmentVariable)
        );

    /// <summary>
    /// Port of <c>createGoogleVertexAnthropic</c> of <c>google-vertex-anthropic-provider-node.ts</c>.
    /// Unless <see cref="GoogleVertexAnthropicOptions.GenerateAuthToken"/> is set, one token generator is created for the provider
    /// from <see cref="GoogleVertexAnthropicOptions.GoogleAuthOptions"/>.
    /// </summary>
    public static GoogleVertexAnthropicProvider CreateGoogleVertexAnthropic(
        GoogleVertexAnthropicOptions? options = null,
        HttpMessageHandler? handler = null
    ) => CreateGoogleVertexAnthropic(options, handler, GoogleAuthLibrary.CreateAuthTokenGenerator);

    internal static GoogleVertexAnthropicProvider CreateGoogleVertexAnthropic(
        GoogleVertexAnthropicOptions? options,
        HttpMessageHandler? handler,
        Func<GoogleAuthOptions?, Func<CancellationToken, Task<string?>>> createAuthTokenGenerator
    )
    {
        options = options?.Copy() ?? new GoogleVertexAnthropicOptions();
        if (options.GenerateAuthToken is null)
        {
            var generateAuthToken = ToTokenFunction(
                createAuthTokenGenerator(options.GoogleAuthOptions)
            );
            options.GenerateAuthToken = async cancellationToken =>
                await generateAuthToken(cancellationToken).ConfigureAwait(false);
        }
        return GoogleVertexAnthropicProvider.Create(options, handler);
    }

    /// <summary>
    /// Port of <c>createGoogleVertexMaas</c> of <c>google-vertex-maas-provider-node.ts</c>.
    /// One token generator is created for the provider from <see cref="GoogleVertexPartnerOptions.GoogleAuthOptions"/>.
    /// </summary>
    public static GoogleVertexMaasProvider CreateGoogleVertexMaas(
        GoogleVertexPartnerOptions options,
        HttpMessageHandler? handler = null
    ) => CreateGoogleVertexMaas(options, handler, GoogleAuthLibrary.CreateAuthTokenGenerator);

    internal static GoogleVertexMaasProvider CreateGoogleVertexMaas(
        GoogleVertexPartnerOptions options,
        HttpMessageHandler? handler,
        Func<GoogleAuthOptions?, Func<CancellationToken, Task<string?>>> createAuthTokenGenerator
    ) => new(WithAuthTokenGenerator(options, createAuthTokenGenerator), handler);

    /// <summary>
    /// Port of <c>createGoogleVertexXai</c> of <c>google-vertex-xai-provider-node.ts</c>.
    /// One token generator is created for the provider from <see cref="GoogleVertexPartnerOptions.GoogleAuthOptions"/>.
    /// </summary>
    public static GoogleVertexXaiProvider CreateGoogleVertexXai(
        GoogleVertexPartnerOptions options,
        HttpMessageHandler? handler = null
    ) => CreateGoogleVertexXai(options, handler, GoogleAuthLibrary.CreateAuthTokenGenerator);

    internal static GoogleVertexXaiProvider CreateGoogleVertexXai(
        GoogleVertexPartnerOptions options,
        HttpMessageHandler? handler,
        Func<GoogleAuthOptions?, Func<CancellationToken, Task<string?>>> createAuthTokenGenerator
    ) => new(WithAuthTokenGenerator(options, createAuthTokenGenerator), handler);

    // A caller-supplied token generator is kept. Upstream has no such option for MaaS and xAI, so this is .NET-only.
    private static GoogleVertexPartnerOptions WithAuthTokenGenerator(
        GoogleVertexPartnerOptions options,
        Func<GoogleAuthOptions?, Func<CancellationToken, Task<string?>>> createAuthTokenGenerator
    )
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        options = options.Copy();
        options.GenerateAuthToken ??= ToTokenFunction(
            createAuthTokenGenerator(options.GoogleAuthOptions)
        );
        return options;
    }

    private static Func<CancellationToken, Task<string>> ToTokenFunction(
        Func<CancellationToken, Task<string?>> generateAuthToken
    ) =>
        async cancellationToken =>
            await generateAuthToken(cancellationToken).ConfigureAwait(false)
            ?? throw new InvalidOperationException(
                "Application Default Credentials returned no access token."
            );
}
