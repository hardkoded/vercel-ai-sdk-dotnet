// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Google.Apis.Auth.OAuth2;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Google;

/// <summary>A Google Cloud service account. Maps to <c>GoogleCredentials</c>.</summary>
public sealed class GoogleCredentials
{
    /// <summary>Creates credentials.</summary>
    /// <param name="clientEmail">The client email of the service account.</param>
    /// <param name="privateKey">The PKCS#8 PEM private key of the service account.</param>
    /// <param name="privateKeyId">The private key id, sent as the <c>kid</c> of the JWT.</param>
    public GoogleCredentials(string clientEmail, string privateKey, string? privateKeyId = null)
    {
        ClientEmail = clientEmail ?? throw new ArgumentNullException(nameof(clientEmail));
        PrivateKey = privateKey ?? throw new ArgumentNullException(nameof(privateKey));
        PrivateKeyId = privateKeyId;
    }

    /// <summary>The client email of the service account.</summary>
    public string ClientEmail { get; }

    /// <summary>The PKCS#8 PEM private key of the service account.</summary>
    public string PrivateKey { get; }

    /// <summary>The private key id.</summary>
    public string? PrivateKeyId { get; }
}

/// <summary>
/// Port of <c>google-vertex-auth-edge.ts</c>: signs a service account JWT and exchanges it for an access token,
/// without Application Default Credentials.
/// </summary>
public static class GoogleVertexAuthEdge
{
    private const string TokenUrl = "https://oauth2.googleapis.com/token";
    private const string PemHeader = "-----BEGIN PRIVATE KEY-----";
    private const string PemFooter = "-----END PRIVATE KEY-----";

    private static readonly HttpClient SharedClient = new();

    /// <summary>
    /// Returns an access token for <paramref name="credentials"/>, or for the service account of the
    /// <c>GOOGLE_CLIENT_EMAIL</c>, <c>GOOGLE_PRIVATE_KEY</c> and <c>GOOGLE_PRIVATE_KEY_ID</c> environment variables.
    /// Each call requests a new token. Maps to <c>generateAuthToken</c>.
    /// </summary>
    /// <exception cref="InvalidOperationException">The environment does not hold the credentials, or the token request failed.</exception>
    public static Task<string> GenerateAuthTokenAsync(
        GoogleCredentials? credentials = null,
        CancellationToken cancellationToken = default
    ) => GenerateAuthTokenAsync(credentials, SharedClient, cancellationToken);

    internal static async Task<string> GenerateAuthTokenAsync(
        GoogleCredentials? credentials,
        HttpClient httpClient,
        CancellationToken cancellationToken
    )
    {
        var jwt = BuildJwt(credentials ?? LoadCredentials());

        using var request = new HttpRequestMessage(HttpMethod.Post, TokenUrl)
        {
            Content = new FormUrlEncodedContent(
                new Dictionary<string, string>
                {
                    ["grant_type"] = "urn:ietf:params:oauth:grant-type:jwt-bearer",
                    ["assertion"] = jwt,
                }
            ),
        };
        var headers = ProviderValues.WithUserAgentSuffix(
            null,
            "ai-sdk-google-vertex/" + Operations.AiSdkVersion.Version,
            ApiCall.GetRuntimeEnvironmentUserAgent()
        );
        foreach (var pair in headers)
        {
            request.Headers.TryAddWithoutValidation(pair.Key, pair.Value);
        }

        using var response = await httpClient
            .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
            .ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException("Token request failed: " + response.ReasonPhrase);
        }

        var bytes = await ResponseBodies
            .ReadResponseWithSizeLimitAsync(
                response,
                TokenUrl,
                cancellationToken: cancellationToken
            )
            .ConfigureAwait(false);

        // The request body holds the signed JWT, which must not end up in errors.
        return ResponseHandlers.ParseJsonResponse(
            Encoding.UTF8.GetString(bytes),
            (int)response.StatusCode,
            TokenUrl,
            JsonStreams.ExtractResponseHeaders(response),
            static value =>
                value.ValueKind == JsonValueKind.Object
                && value.TryGetProperty("access_token", out var token)
                && token.ValueKind == JsonValueKind.String
                    ? token.GetStringValue()!
                    : throw new InvalidDataException("access_token must be a string."),
            requestBodyValues: new Dictionary<string, object?>(),
            holdsSecret: true
        );
    }

    private static GoogleCredentials LoadCredentials() =>
        new(
            LoadSetting("clientEmail", "GOOGLE_CLIENT_EMAIL", "Google client email"),
            LoadSetting("privateKey", "GOOGLE_PRIVATE_KEY", "Google private key"),
            Environment.GetEnvironmentVariable("GOOGLE_PRIVATE_KEY_ID")
        );

    private static string LoadSetting(
        string settingName,
        string environmentVariableName,
        string description
    )
    {
        return Environment.GetEnvironmentVariable(environmentVariableName)
            ?? throw new InvalidOperationException(
                "Failed to load Google credentials: "
                    + $"{description} setting is missing. Pass it using the '{settingName}' parameter "
                    + $"or the {environmentVariableName} environment variable."
            );
    }

    private static string BuildJwt(GoogleCredentials credentials)
    {
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        // Only include kid in the header if a private key id is provided.
        var header = new JsonObject { ["alg"] = "RS256", ["typ"] = "JWT" };
        if (!string.IsNullOrEmpty(credentials.PrivateKeyId))
        {
            header["kid"] = JsonStrings.Node(credentials.PrivateKeyId!);
        }

        var payload = new JsonObject
        {
            ["iss"] = JsonStrings.Node(credentials.ClientEmail),
            ["scope"] = GoogleAuthLibrary.CloudPlatformScope,
            ["aud"] = TokenUrl,
            ["exp"] = now + 3600,
            ["iat"] = now,
        };

        var signingInput =
            Base64Url(Encoding.UTF8.GetBytes(header.StringifyJson()))
            + "."
            + Base64Url(Encoding.UTF8.GetBytes(payload.StringifyJson()));

        using var privateKey = ImportPrivateKey(credentials.PrivateKey);
        var signature = privateKey.SignData(
            Encoding.UTF8.GetBytes(signingInput),
            HashAlgorithmName.SHA256,
            RSASignaturePadding.Pkcs1
        );
        return signingInput + "." + Base64Url(signature);
    }

    private static RSA ImportPrivateKey(string pemKey)
    {
        // Remove the header, the footer and any whitespace.
        var contents = pemKey.Replace(PemHeader, "").Replace(PemFooter, "");
        var binary = Convert.FromBase64String(
            string.Concat(contents.Where(c => !char.IsWhiteSpace(c)))
        );

        // Google.Apis.Auth reads PKCS#8 on netstandard2.0, where RSA cannot.
        var pem = PemHeader + "\n" + Convert.ToBase64String(binary) + "\n" + PemFooter;
        return new ServiceAccountCredential.Initializer("unused").FromPrivateKey(pem).Key;
    }

    private static string Base64Url(byte[] bytes) =>
        Convert.ToBase64String(bytes).Replace('+', '-').Replace('/', '_').TrimEnd('=');
}
