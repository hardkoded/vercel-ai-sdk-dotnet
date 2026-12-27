// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Google.Apis.Auth.OAuth2;
using Vercel.AI.ProviderUtils;
using GoogleApisCredential = Google.Apis.Auth.OAuth2.GoogleCredential;

namespace Vercel.AI.Google;

/// <summary>
/// Authentication options for Application Default Credentials. Maps to <c>GoogleAuthOptions</c> of <c>google-auth-library</c>.
/// </summary>
public sealed class GoogleAuthOptions
{
    /// <summary>OAuth scopes. Defaults to <c>https://www.googleapis.com/auth/cloud-platform</c>.</summary>
    public IReadOnlyList<string>? Scopes { get; set; }

    /// <summary>Path of a service account or authorized user JSON key file. Maps to <c>keyFile</c>.</summary>
    public string? KeyFile { get; set; }

    /// <summary>Project id. Maps to <c>projectId</c>.</summary>
    public string? ProjectId { get; set; }

    internal GoogleAuthOptions Copy() =>
        new()
        {
            Scopes = Scopes,
            KeyFile = KeyFile,
            ProjectId = ProjectId,
        };
}

/// <summary>Maps to <c>GoogleAuth</c> of <c>google-auth-library</c>: the client that returns an access token.</summary>
internal interface IGoogleAuth
{
    /// <summary>Returns the access token, or null when none is received.</summary>
    Task<string?> GetAccessTokenAsync(CancellationToken cancellationToken);
}

/// <summary>Port of <c>google-vertex-auth-google-auth-library.ts</c> (<c>createAuthTokenGenerator</c>).</summary>
public static class GoogleAuthLibrary
{
    internal const string CloudPlatformScope = "https://www.googleapis.com/auth/cloud-platform";

    /// <summary>
    /// Creates one token generator for <paramref name="options"/>. The credential is resolved once and reused.
    /// The generator returns null when no token is received.
    /// </summary>
    public static Func<CancellationToken, Task<string?>> CreateAuthTokenGenerator(
        GoogleAuthOptions? options = null
    ) => CreateAuthTokenGenerator(options, static o => new GoogleAuth(o));

    internal static Func<CancellationToken, Task<string?>> CreateAuthTokenGenerator(
        GoogleAuthOptions? options,
        Func<GoogleAuthOptions, IGoogleAuth> createGoogleAuth
    )
    {
        var merged = options?.Copy() ?? new GoogleAuthOptions();
        merged.Scopes ??= [CloudPlatformScope];
        var auth = createGoogleAuth(merged);
        return auth.GetAccessTokenAsync;
    }

    private sealed class GoogleAuth(GoogleAuthOptions options) : IGoogleAuth
    {
        private readonly object _gate = new();
        private Task<GoogleApisCredential>? _credential;

        public async Task<string?> GetAccessTokenAsync(CancellationToken cancellationToken)
        {
            var credential = await GetCredential().ConfigureAwait(false);
            return await ((ITokenAccess)credential)
                .GetAccessTokenForRequestAsync(cancellationToken: cancellationToken)
                .ConfigureAwait(false);
        }

        private Task<GoogleApisCredential> GetCredential()
        {
            lock (_gate)
            {
                // A failed lookup is not cached, so a later call retries.
                if (_credential is null || _credential.IsFaulted || _credential.IsCanceled)
                {
                    _credential = LoadAsync();
                }

                return _credential;
            }
        }

        private async Task<GoogleApisCredential> LoadAsync()
        {
            var credential = string.IsNullOrEmpty(options.KeyFile)
                ? await GoogleApisCredential.GetApplicationDefaultAsync().ConfigureAwait(false)
                : await FromKeyFileAsync(options.KeyFile!).ConfigureAwait(false);
            return credential.CreateScoped(options.Scopes);
        }

        private static async Task<GoogleApisCredential> FromKeyFileAsync(string keyFile)
        {
            // Reads the key file's "type", like google-auth-library, and builds the matching credential.
            string json;
#if NET
            json = await File.ReadAllTextAsync(keyFile).ConfigureAwait(false);
#else
            json = await Task.Run(() => File.ReadAllText(keyFile)).ConfigureAwait(false);
#endif
#pragma warning disable RS0030 // The caller's credentials file. Upstream's google-auth-library uses JSON.parse.
            using var document = JsonStrings.ParseDocument(json);
#pragma warning restore RS0030
            var type = document.RootElement.TryGetProperty("type", out var t)
                ? t.GetStringValue()
                : null;
            return type switch
            {
                "service_account" => CredentialFactory
                    .FromFile<ServiceAccountCredential>(keyFile)
                    .ToGoogleCredential(),
                "authorized_user" => CredentialFactory
                    .FromFile<UserCredential>(keyFile)
                    .ToGoogleCredential(),
                // Other types (external_account, impersonated_service_account) use the generic loader.
                // The key file is developer configuration, not untrusted input.
#pragma warning disable CS0618
                _ => GoogleApisCredential.FromFile(keyFile),
#pragma warning restore CS0618
            };
        }
    }
}
