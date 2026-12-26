// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Vercel.AI.Google;
using Vercel.AI.Operations;
using Vercel.AI.ProviderUtils;
using AuthEdge = Vercel.AI.Google.GoogleVertexAuthEdge;

namespace Vercel.AI.Tests.Upstream.Google.GoogleVertexAuthEdge;

/// <summary>
/// Port of <c>google-vertex-auth-edge.test.ts</c>. Upstream mocks WebCrypto; here the JWT is signed with a generated key.
/// </summary>
[Collection(GoogleVertexEdgeEnvironment.Name)]
public sealed class GoogleVertexAuthEdgeTests : IDisposable
{
    private const string Prefix =
        "packages/google-vertex/src/edge/google-vertex-auth-edge.test.ts::Google Vertex Edge Auth::";
    private const string ClientEmail = "test@test.iam.gserviceaccount.com";
    private const string KeyId = "test-key-id";

    private static readonly string[] Variables =
    [
        "GOOGLE_CLIENT_EMAIL",
        "GOOGLE_PRIVATE_KEY",
        "GOOGLE_PRIVATE_KEY_ID",
    ];

    private readonly RSA _rsa = RSA.Create(2048);
    private readonly string _privateKey;
    private readonly string?[] _previous =
    [
        .. Variables.Select(Environment.GetEnvironmentVariable),
    ];
    private readonly Func<string> _runtime = ApiCall.GetRuntimeEnvironmentUserAgent;

    public GoogleVertexAuthEdgeTests()
    {
        // On one line, so that a value from the environment has no newlines, as upstream's mock key has none.
        _privateKey =
            "-----BEGIN PRIVATE KEY-----"
            + Convert.ToBase64String(_rsa.ExportPkcs8PrivateKey())
            + "-----END PRIVATE KEY-----";
        ApiCall.GetRuntimeEnvironmentUserAgent = () => "testenv";
    }

    public void Dispose()
    {
        for (var i = 0; i < Variables.Length; i++)
        {
            Environment.SetEnvironmentVariable(Variables[i], _previous[i]);
        }

        ApiCall.GetRuntimeEnvironmentUserAgent = _runtime;
        _rsa.Dispose();
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should generate a valid JWT token",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_generate_a_valid_JWT_token()
    {
        using var handler = new TokenHandler();

        var token = await Generate(Credentials(), handler).ConfigureAwait(false);

        Assert.Equal("mock.jwt.token", token);
        var parts = handler.Assertion.Split('.');
        Assert.Equal(3, parts.Length);

        var header = Decode(parts[0]);
        Assert.Equal("RS256", header.GetProperty("alg").GetString());
        Assert.Equal("JWT", header.GetProperty("typ").GetString());
        Assert.Equal(KeyId, header.GetProperty("kid").GetString());

        var payload = Decode(parts[1]);
        Assert.Equal(ClientEmail, payload.GetProperty("iss").GetString());
        Assert.Equal(
            "https://www.googleapis.com/auth/cloud-platform",
            payload.GetProperty("scope").GetString()
        );
        Assert.Equal("https://oauth2.googleapis.com/token", payload.GetProperty("aud").GetString());
        Assert.Equal(
            3600,
            payload.GetProperty("exp").GetInt64() - payload.GetProperty("iat").GetInt64()
        );
        Assert.True(
            _rsa.VerifyData(
                Encoding.UTF8.GetBytes(parts[0] + "." + parts[1]),
                Bytes(parts[2]),
                HashAlgorithmName.SHA256,
                RSASignaturePadding.Pkcs1
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should throw error with invalid credentials",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_throw_error_with_invalid_credentials()
    {
        using var handler = new TokenHandler(HttpStatusCode.BadRequest, "Bad Request");

        var error = await Assert
            .ThrowsAsync<InvalidOperationException>(() => Generate(Credentials(), handler))
            .ConfigureAwait(false);

        Assert.Equal("Token request failed: Bad Request", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should load credentials from environment variables",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_load_credentials_from_environment_variables()
    {
        SetEnvironment(ClientEmail, _privateKey, KeyId);
        using var handler = new TokenHandler();

        var token = await Generate(null, handler).ConfigureAwait(false);

        Assert.NotEmpty(token);
        Assert.Equal(3, token.Split('.').Length);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should throw error when client email is missing",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_throw_error_when_client_email_is_missing()
    {
        SetEnvironment(null, _privateKey, KeyId);
        using var handler = new TokenHandler();

        var error = await Assert
            .ThrowsAsync<InvalidOperationException>(() => Generate(null, handler))
            .ConfigureAwait(false);

        Assert.Contains(
            "Google client email setting is missing. Pass it using the 'clientEmail' parameter or the GOOGLE_CLIENT_EMAIL environment variable.",
            error.Message
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should throw error when private key is missing",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_throw_error_when_private_key_is_missing()
    {
        SetEnvironment(ClientEmail, null, KeyId);
        using var handler = new TokenHandler();

        var error = await Assert
            .ThrowsAsync<InvalidOperationException>(() => Generate(null, handler))
            .ConfigureAwait(false);

        Assert.Contains(
            "Google private key setting is missing. Pass it using the 'privateKey' parameter or the GOOGLE_PRIVATE_KEY environment variable.",
            error.Message
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should work with or without private key ID",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_work_with_or_without_private_key_ID()
    {
        SetEnvironment(ClientEmail, _privateKey, KeyId);
        using var handler = new TokenHandler();

        var tokenWithKeyId = await Generate(null, handler).ConfigureAwait(false);
        Assert.NotEmpty(tokenWithKeyId);

        Environment.SetEnvironmentVariable("GOOGLE_PRIVATE_KEY_ID", null);

        var tokenWithoutKeyId = await Generate(null, handler).ConfigureAwait(false);
        Assert.NotEmpty(tokenWithoutKeyId);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle newlines in private key from env vars",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_newlines_in_private_key_from_env_vars()
    {
        SetEnvironment(ClientEmail, _privateKey.Replace("\n", "\\n"), KeyId);
        using var handler = new TokenHandler();

        var token = await Generate(null, handler).ConfigureAwait(false);

        Assert.NotEmpty(token);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should throw error on fetch failure",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_throw_error_on_fetch_failure()
    {
        using var handler = new TokenHandler
        {
            Failure = new HttpRequestException("Network error"),
        };

        var error = await Assert
            .ThrowsAsync<HttpRequestException>(() => Generate(Credentials(), handler))
            .ConfigureAwait(false);

        Assert.Equal("Network error", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should throw error when token request fails",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_throw_error_when_token_request_fails()
    {
        using var handler = new TokenHandler(HttpStatusCode.Unauthorized, "Unauthorized");

        var error = await Assert
            .ThrowsAsync<InvalidOperationException>(() => Generate(Credentials(), handler))
            .ConfigureAwait(false);

        Assert.Equal("Token request failed: Unauthorized", error.Message);
    }

    [Fact]
    [UpstreamTest(Prefix + "should work without privateKeyId", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_work_without_privateKeyId()
    {
        using var handler = new TokenHandler();

        var token = await Generate(new GoogleCredentials(ClientEmail, _privateKey), handler)
            .ConfigureAwait(false);

        Assert.NotEmpty(token);
        var parts = handler.Assertion.Split('.');
        Assert.Equal(3, parts.Length);
        Assert.False(Decode(parts[0]).TryGetProperty("kid", out _));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should include correct user-agent header",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_correct_user_agent_header()
    {
        using var handler = new TokenHandler();

        await Generate(Credentials(), handler).ConfigureAwait(false);

        Assert.Equal("https://oauth2.googleapis.com/token", handler.Url);
        Assert.Equal(
            "ai-sdk-google-vertex/" + AiSdkVersion.Version + " testenv",
            handler.UserAgent
        );
    }

    private GoogleCredentials Credentials() => new(ClientEmail, _privateKey, KeyId);

    private static void SetEnvironment(string? clientEmail, string? privateKey, string? keyId)
    {
        Environment.SetEnvironmentVariable("GOOGLE_CLIENT_EMAIL", clientEmail);
        Environment.SetEnvironmentVariable("GOOGLE_PRIVATE_KEY", privateKey);
        Environment.SetEnvironmentVariable("GOOGLE_PRIVATE_KEY_ID", keyId);
    }

    private static async Task<string> Generate(GoogleCredentials? credentials, TokenHandler handler)
    {
        using var client = new HttpClient(handler, disposeHandler: false);
        return await AuthEdge
            .GenerateAuthTokenAsync(credentials, client, CancellationToken.None)
            .ConfigureAwait(false);
    }

    private static byte[] Bytes(string base64Url)
    {
        var base64 = base64Url.Replace('-', '+').Replace('_', '/');
        return Convert.FromBase64String(
            base64.PadRight(base64.Length + (4 - base64.Length % 4) % 4, '=')
        );
    }

    private static JsonElement Decode(string part)
    {
        using var document = JsonDocument.Parse(Bytes(part));
        return document.RootElement.Clone();
    }

    private sealed class TokenHandler(
        HttpStatusCode status = HttpStatusCode.OK,
        string reason = "OK"
    ) : HttpMessageHandler
    {
        public Exception? Failure { get; init; }

        public string Url { get; private set; } = string.Empty;

        public string UserAgent { get; private set; } = string.Empty;

        public string Assertion { get; private set; } = string.Empty;

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            if (Failure is not null)
            {
                throw Failure;
            }

            Url = request.RequestUri!.AbsoluteUri;
            UserAgent = request.Headers.UserAgent.ToString();
            var body = await request.Content!.ReadAsStringAsync(cancellationToken);
            Assertion = Uri.UnescapeDataString(body.Split("assertion=")[1]);
            return new HttpResponseMessage(status)
            {
                ReasonPhrase = reason,
                Content = new StringContent("{\"access_token\":\"mock.jwt.token\"}"),
            };
        }
    }
}
