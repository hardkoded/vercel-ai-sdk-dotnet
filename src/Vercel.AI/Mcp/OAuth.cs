// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Mcp;

/// <summary>Outcome of <see cref="OAuth.AuthAsync"/>. Maps to <c>AuthResult</c>.</summary>
public enum AuthResult
{
    /// <summary>The provider now holds valid tokens.</summary>
    Authorized,

    /// <summary>The user was sent to the authorization server.</summary>
    Redirect,
}

/// <summary>What <see cref="IOAuthClientProvider.InvalidateCredentials"/> deletes.</summary>
public enum OAuthInvalidationScope
{
    /// <summary>Everything.</summary>
    All,

    /// <summary>Client information.</summary>
    Client,

    /// <summary>Tokens.</summary>
    Tokens,

    /// <summary>The PKCE verifier.</summary>
    Verifier,
}

/// <summary>Authorization server the stored credentials are bound to. Maps to <c>OAuthAuthorizationServerInformation</c>.</summary>
public sealed class OAuthAuthorizationServerInformation
{
    /// <summary>Issuer identifier.</summary>
    public string? Issuer { get; set; }

    /// <summary>Authorization server URL.</summary>
    public string AuthorizationServerUrl { get; set; } = string.Empty;

    /// <summary>Token endpoint.</summary>
    public string TokenEndpoint { get; set; } = string.Empty;
}

/// <summary>The token generation a credential invalidation targets. Maps to the <c>context</c> argument of <c>invalidateCredentials</c>.</summary>
public sealed class OAuthInvalidationContext
{
    /// <summary>Creates the context.</summary>
    public OAuthInvalidationContext(OAuthTokens tokens)
    {
        Tokens = tokens;
    }

    /// <summary>The tokens being invalidated.</summary>
    public OAuthTokens Tokens { get; }
}

/// <summary>
/// Stores OAuth state for one MCP server and sends the user to the authorization server. Maps to <c>OAuthClientProvider</c>.
/// Members typed as a delegate are optional in upstream: return <c>null</c> to leave one out.
/// </summary>
public interface IOAuthClientProvider
{
    /// <summary>Redirect URL registered for the client.</summary>
    string RedirectUrl { get; }

    /// <summary>Client metadata used for dynamic registration.</summary>
    OAuthClientMetadata ClientMetadata { get; }

    /// <summary>
    /// Adds custom client authentication to token requests. When it is set, it replaces the default authentication logic. Receives the
    /// request headers, the form parameters, the authorization server URL, and its metadata.
    /// </summary>
    Func<
        HeaderCollection,
        UrlSearchParams,
        string,
        AuthorizationServerMetadata?,
        Task
    >? AddClientAuthentication { get; }

    /// <summary>
    /// Deletes credentials the server has rejected. For tokens, the context identifies the generation being invalidated, so providers
    /// that share storage can compare and delete atomically and keep a concurrent refresh's tokens.
    /// </summary>
    Func<OAuthInvalidationScope, OAuthInvalidationContext?, Task>? InvalidateCredentials { get; }

    /// <summary>
    /// Whether the current client information came from dynamic client registration. When omitted, the client is treated as
    /// pre-registered and is not invalidated after a client authentication error.
    /// </summary>
    Func<Task<bool>>? IsClientInformationDynamicallyRegistered { get; }

    /// <summary>Saves client information after dynamic registration.</summary>
    Func<OAuthClientInformation, Task>? SaveClientInformation { get; }

    /// <summary>Returns the authorization server the credentials are bound to.</summary>
    Func<Task<OAuthAuthorizationServerInformation?>>? AuthorizationServerInformation { get; }

    /// <summary>Saves the authorization server the credentials are bound to.</summary>
    Func<OAuthAuthorizationServerInformation, Task>? SaveAuthorizationServerInformation { get; }

    /// <summary>
    /// Validates an authorization server URL discovered from protected resource metadata before its metadata is fetched. Receives the
    /// MCP server URL and the authorization server URL. It does not bind client credentials to that server.
    /// </summary>
    Func<string, string, Task>? ValidateAuthorizationServerURL { get; }

    /// <summary>Creates the OAuth <c>state</c> parameter.</summary>
    Func<Task<string>>? State { get; }

    /// <summary>Saves the OAuth <c>state</c> parameter.</summary>
    Func<string, Task>? SaveState { get; }

    /// <summary>Returns the saved OAuth <c>state</c> parameter.</summary>
    Func<Task<string?>>? StoredState { get; }

    /// <summary>
    /// Overrides protected resource validation and selection. Receives the canonical server URL and the advertised resource. Return a
    /// resource URL or throw to reject it. Returning <c>null</c> uses the canonical MCP server URL without its fragment.
    /// </summary>
    Func<string, string?, Task<Uri?>>? ValidateResourceURL { get; }

    /// <summary>Returns the current tokens, or <c>null</c>.</summary>
    Task<OAuthTokens?> TokensAsync();

    /// <summary>Saves tokens.</summary>
    Task SaveTokensAsync(OAuthTokens tokens);

    /// <summary>Sends the user to <paramref name="authorizationUrl"/>.</summary>
    Task RedirectToAuthorizationAsync(Uri authorizationUrl);

    /// <summary>Saves the PKCE code verifier.</summary>
    Task SaveCodeVerifierAsync(string codeVerifier);

    /// <summary>Returns the saved PKCE code verifier.</summary>
    Task<string> CodeVerifierAsync();

    /// <summary>
    /// Returns client credentials. Pre-registered confidential clients must specify their authorization server's <c>issuer</c> or
    /// provide stored authorization server information.
    /// </summary>
    Task<OAuthClientInformation?> ClientInformationAsync();
}

/// <summary>The server demands authorization that the provider could not complete. Maps to <c>UnauthorizedError</c>.</summary>
public sealed class UnauthorizedError : Exception
{
    /// <summary>Creates the error.</summary>
    public UnauthorizedError(string message = "Unauthorized")
        : base(message) { }
}

/// <summary>The parameters of a <c>WWW-Authenticate: Bearer</c> challenge that OAuth reads.</summary>
public sealed class WWWAuthenticateParams
{
    /// <summary>The <c>resource_metadata</c> URL.</summary>
    public Uri? ResourceMetadataUrl { get; set; }

    /// <summary>The <c>scope</c> value.</summary>
    public string? Scope { get; set; }
}

/// <summary>
/// An ordered list of form parameters. Maps to the JavaScript <c>URLSearchParams</c> that upstream uses to build token requests
/// and authorization URLs.
/// </summary>
public sealed class UrlSearchParams
{
    private readonly List<KeyValuePair<string, string>> _items =
        new List<KeyValuePair<string, string>>();

    /// <summary>Creates an empty list.</summary>
    public UrlSearchParams() { }

    /// <summary>Creates a list from <paramref name="values"/>.</summary>
    public UrlSearchParams(IEnumerable<KeyValuePair<string, string>> values)
    {
        _items.AddRange(values);
    }

    /// <summary>Parses a query string, with or without the leading <c>?</c>.</summary>
    public static UrlSearchParams Parse(string? query)
    {
        var result = new UrlSearchParams();
        if (string.IsNullOrEmpty(query))
        {
            return result;
        }

        var text = query!.StartsWith("?", StringComparison.Ordinal) ? query.Substring(1) : query;
        foreach (var part in text.Split(['&'], StringSplitOptions.RemoveEmptyEntries))
        {
            var separator = part.IndexOf('=');
            var name = separator < 0 ? part : part.Substring(0, separator);
            var value = separator < 0 ? string.Empty : part.Substring(separator + 1);
            result.Append(Decode(name), Decode(value));
        }

        return result;
    }

    /// <summary>The first value of <paramref name="name"/>, or <c>null</c>.</summary>
    public string? Get(string name)
    {
        foreach (var item in _items)
        {
            if (string.Equals(item.Key, name, StringComparison.Ordinal))
            {
                return item.Value;
            }
        }

        return null;
    }

    /// <summary>Every value of <paramref name="name"/>.</summary>
    public IReadOnlyList<string> GetAll(string name)
    {
        return _items
            .Where(item => string.Equals(item.Key, name, StringComparison.Ordinal))
            .Select(item => item.Value)
            .ToList();
    }

    /// <summary>Returns whether <paramref name="name"/> is present.</summary>
    public bool Has(string name) => Get(name) != null;

    /// <summary>Appends a parameter.</summary>
    public void Append(string name, string value)
    {
        _items.Add(new KeyValuePair<string, string>(name, value));
    }

    /// <summary>Replaces the first parameter named <paramref name="name"/> and removes the others, or appends it.</summary>
    public void Set(string name, string value)
    {
        var index = _items.FindIndex(item =>
            string.Equals(item.Key, name, StringComparison.Ordinal)
        );
        if (index < 0)
        {
            Append(name, value);
            return;
        }

        _items[index] = new KeyValuePair<string, string>(name, value);
        for (var i = _items.Count - 1; i > index; i--)
        {
            if (string.Equals(_items[i].Key, name, StringComparison.Ordinal))
            {
                _items.RemoveAt(i);
            }
        }
    }

    /// <summary>Entries in order.</summary>
    public IReadOnlyList<KeyValuePair<string, string>> Entries() => _items;

    /// <summary>Serializes as <c>application/x-www-form-urlencoded</c>.</summary>
    public override string ToString()
    {
        return string.Join("&", _items.Select(item => Encode(item.Key) + "=" + Encode(item.Value)));
    }

    /// <summary>Returns <paramref name="url"/> with its query replaced by these parameters.</summary>
    public Uri ApplyTo(Uri url)
    {
        var query = ToString();
        return new Uri(
            url.GetLeftPart(UriPartial.Path)
                + (query.Length == 0 ? string.Empty : "?" + query)
                + url.Fragment
        );
    }

    private static string Encode(string value)
    {
        var builder = new StringBuilder();
        foreach (var b in Encoding.UTF8.GetBytes(value))
        {
            var c = (char)b;
            if (
                (c >= 'a' && c <= 'z')
                || (c >= 'A' && c <= 'Z')
                || (c >= '0' && c <= '9')
                || c == '*'
                || c == '-'
                || c == '.'
                || c == '_'
            )
            {
                builder.Append(c);
            }
            else if (c == ' ')
            {
                builder.Append('+');
            }
            else
            {
                builder.Append('%').Append(b.ToString("X2", CultureInfo.InvariantCulture));
            }
        }

        return builder.ToString();
    }

    private static string Decode(string value)
    {
        var bytes = new List<byte>();
        for (var i = 0; i < value.Length; i++)
        {
            var c = value[i];
            if (c == '+')
            {
                bytes.Add((byte)' ');
            }
            else if (
                c == '%'
                && i + 2 < value.Length + 0
                && Uri.IsHexDigit(value[i + 1])
                && Uri.IsHexDigit(value[i + 2])
            )
            {
                bytes.Add(Convert.ToByte(value.Substring(i + 1, 2), 16));
                i += 2;
            }
            else
            {
                bytes.AddRange(Encoding.UTF8.GetBytes(c.ToString()));
            }
        }

        return Encoding.UTF8.GetString(bytes.ToArray());
    }
}

/// <summary>The OAuth client of the MCP SDK. Maps to the functions exported by <c>oauth.ts</c>.</summary>
public static class OAuth
{
    private const long MaxResponseBytes = 4L * 1024L * 1024L;
    private static readonly TimeSpan RegexTimeout = TimeSpan.FromSeconds(1);

    private static readonly Regex ResourceMetadataPattern = new Regex(
        "(?:^|[,\\s])resource_metadata=\"([^\"]*)\"",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant,
        RegexTimeout
    );

    private static readonly Regex ScopePattern = new Regex(
        "(?:^|[,\\s])scope=\"([^\"]*)\"",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant,
        RegexTimeout
    );

    // Replaces the PKCE generator in tests, like the mocked pkce-challenge module of upstream's tests.
    private static readonly AsyncLocal<Func<(string Verifier, string Challenge)>?> PkceOverride =
        new AsyncLocal<Func<(string Verifier, string Challenge)>?>();

    /// <summary>Reads the parameters of a <c>Bearer</c> challenge in the <c>WWW-Authenticate</c> header of <paramref name="response"/>.</summary>
    public static WWWAuthenticateParams ExtractWWWAuthenticateParams(HttpResponseMessage response)
    {
        if (response == null)
        {
            throw new ArgumentNullException(nameof(response));
        }

        return ExtractWWWAuthenticateParams(
            response.Headers.TryGetValues("WWW-Authenticate", out var values)
                ? string.Join(", ", values)
                : null
        );
    }

    /// <summary>Reads the parameters of a <c>Bearer</c> challenge in the <c>WWW-Authenticate</c> header of <paramref name="response"/>.</summary>
    public static WWWAuthenticateParams ExtractWWWAuthenticateParams(DownloadResponse response)
    {
        if (response == null)
        {
            throw new ArgumentNullException(nameof(response));
        }

        return ExtractWWWAuthenticateParams(response.Headers.Get("www-authenticate"));
    }

    /// <summary>Reads the parameters of a <c>Bearer</c> challenge from the value of a <c>WWW-Authenticate</c> header.</summary>
    public static WWWAuthenticateParams ExtractWWWAuthenticateParams(string? header)
    {
        var result = new WWWAuthenticateParams();
        if (string.IsNullOrEmpty(header))
        {
            return result;
        }

        var parts = header!.Split(' ');
        var type = parts[0];
        var scheme = parts.Length > 1 ? parts[1] : null;
        if (
            !string.Equals(type, "bearer", StringComparison.OrdinalIgnoreCase)
            || string.IsNullOrEmpty(scheme)
        )
        {
            return result;
        }

        var resourceMetadata = ResourceMetadataPattern.Match(header);
        result.Scope = ScopePattern.Match(header) is { Success: true } scope
            ? scope.Groups[1].Value
            : null;
        if (
            resourceMetadata.Success
            && Uri.TryCreate(resourceMetadata.Groups[1].Value, UriKind.Absolute, out var url)
        )
        {
            result.ResourceMetadataUrl = url;
        }

        return result;
    }

    /// <summary>Extracts the OAuth 2.0 Protected Resource Metadata URL from a <c>WWW-Authenticate</c> header (RFC 9728).</summary>
    public static Uri? ExtractResourceMetadataUrl(HttpResponseMessage response)
    {
        return ExtractWWWAuthenticateParams(response).ResourceMetadataUrl;
    }

    /// <summary>Extracts the OAuth 2.0 Protected Resource Metadata URL from a <c>WWW-Authenticate</c> header (RFC 9728).</summary>
    public static Uri? ExtractResourceMetadataUrl(DownloadResponse response)
    {
        return ExtractWWWAuthenticateParams(response).ResourceMetadataUrl;
    }

    /// <summary>Discovers the protected resource metadata of <paramref name="serverUrl"/> (RFC 9728).</summary>
    public static async Task<OAuthProtectedResourceMetadata> DiscoverOAuthProtectedResourceMetadataAsync(
        string serverUrl,
        string? protocolVersion = null,
        Uri? resourceMetadataUrl = null,
        DownloadFetch? fetchFn = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await DiscoverMetadataWithFallbackAsync(
                serverUrl,
                "oauth-protected-resource",
                fetchFn,
                protocolVersion,
                resourceMetadataUrl,
                // The configured MCP server is trusted as a request target. Redirects crossing its origin are still validated
                // before they are followed.
                Origin(new Uri(serverUrl)),
                cancellationToken
            )
            .ConfigureAwait(false);

        if (response == null || response.Status == 404)
        {
            throw new InvalidOperationException(
                "Resource server does not implement OAuth 2.0 Protected Resource Metadata."
            );
        }

        if (!response.Ok)
        {
            throw new InvalidOperationException(
                "HTTP "
                    + response.Status.ToString(CultureInfo.InvariantCulture)
                    + " trying to load well-known OAuth protected resource metadata."
            );
        }

        return OAuthProtectedResourceMetadata.FromJson(ParseOAuthResponse(response));
    }

    /// <summary>
    /// Builds the discovery URLs to try for authorization server metadata, in priority order: OAuth metadata at the given URL, OAuth
    /// metadata at the root when the URL has a path, then the OIDC metadata endpoints.
    /// </summary>
    public static IReadOnlyList<(Uri Url, string Type, string ExpectedIssuer)> BuildDiscoveryUrls(
        string authorizationServerUrl
    )
    {
        var url = new Uri(authorizationServerUrl);
        var origin = Origin(url);
        var hasPath = url.AbsolutePath != "/";
        var urlsToTry = new List<(Uri Url, string Type, string ExpectedIssuer)>();

        if (!hasPath)
        {
            urlsToTry.Add(
                (new Uri(origin + "/.well-known/oauth-authorization-server"), "oauth", origin)
            );
            urlsToTry.Add((new Uri(origin + "/.well-known/openid-configuration"), "oidc", origin));
            return urlsToTry;
        }

        var pathname = url.AbsolutePath;
        if (pathname.EndsWith("/", StringComparison.Ordinal))
        {
            pathname = pathname.Substring(0, pathname.Length - 1);
        }

        var pathIssuer = origin + pathname;
        urlsToTry.Add(
            (
                new Uri(origin + "/.well-known/oauth-authorization-server" + pathname),
                "oauth",
                pathIssuer
            )
        );
        urlsToTry.Add(
            (new Uri(origin + "/.well-known/oauth-authorization-server"), "oauth", origin)
        );
        urlsToTry.Add(
            (new Uri(origin + "/.well-known/openid-configuration" + pathname), "oidc", pathIssuer)
        );
        // The path is appended to the origin as text, never resolved as a URL reference: a pathname beginning with // would
        // otherwise replace the authorization server host.
        urlsToTry.Add(
            (new Uri(origin + pathname + "/.well-known/openid-configuration"), "oidc", pathIssuer)
        );
        return urlsToTry;
    }

    /// <summary>Discovers the metadata of an authorization server (RFC 8414, then OpenID Connect Discovery).</summary>
    public static async Task<AuthorizationServerMetadata?> DiscoverAuthorizationServerMetadataAsync(
        string authorizationServerUrl,
        DownloadFetch? fetchFn = null,
        string? protocolVersion = null,
        string? trustedOrigin = null,
        CancellationToken cancellationToken = default
    )
    {
        var headers = new HeaderCollection();
        headers.Add("MCP-Protocol-Version", protocolVersion ?? McpClient.LatestProtocolVersion);

        var authorizationServerOrigin = Origin(new Uri(authorizationServerUrl));
        var urlsToTry = BuildDiscoveryUrls(authorizationServerUrl);

        // Check all candidates before any request so discovery cannot bypass an application's authorization server
        // validation by changing the origin.
        if (urlsToTry.Any(item => Origin(item.Url) != authorizationServerOrigin))
        {
            throw new MCPClientOAuthError(
                "OAuth discovery URL changed authorization-server origin"
            );
        }

        foreach (var (endpointUrl, type, expectedIssuer) in urlsToTry)
        {
            var response = await FetchWithCorsRetryAsync(
                    endpointUrl,
                    headers,
                    fetchFn,
                    trustedOrigin,
                    cancellationToken
                )
                .ConfigureAwait(false);

            if (response == null)
            {
                // A CORS error occurred. Do not throw, because the endpoint may not allow CORS. Try the other endpoints.
                continue;
            }

            if (!response.Ok)
            {
                // Continue looking for any 4xx response code.
                if (response.Status >= 400 && response.Status < 500)
                {
                    continue;
                }

                throw new InvalidOperationException(
                    "HTTP "
                        + response.Status.ToString(CultureInfo.InvariantCulture)
                        + " trying to load "
                        + (type == "oauth" ? "OAuth" : "OpenID provider")
                        + " metadata from "
                        + endpointUrl.AbsoluteUri
                );
            }

            if (type == "oauth")
            {
                var metadata = OAuthMetadata.FromJson(ParseOAuthResponse(response));
                AssertMetadataIssuerMatches(metadata, expectedIssuer);
                return metadata;
            }
            else
            {
                var metadata = OpenIdProviderDiscoveryMetadata.FromJson(
                    ParseOAuthResponse(response)
                );
                AssertMetadataIssuerMatches(metadata, expectedIssuer);

                // The MCP specification requires OIDC providers to support S256 PKCE.
                if (metadata.CodeChallengeMethodsSupported?.Contains("S256") != true)
                {
                    throw new InvalidOperationException(
                        "Incompatible OIDC provider at "
                            + endpointUrl.AbsoluteUri
                            + ": does not support S256 code challenge method required by MCP specification"
                    );
                }

                return metadata;
            }
        }

        return null;
    }

    /// <summary>Starts the authorization code flow with PKCE. Returns the authorization URL and the code verifier to save.</summary>
    public static async Task<(Uri AuthorizationUrl, string CodeVerifier)> StartAuthorizationAsync(
        string authorizationServerUrl,
        OAuthClientInformation clientInformation,
        string redirectUrl,
        AuthorizationServerMetadata? metadata = null,
        string? scope = null,
        string? state = null,
        Uri? resource = null
    )
    {
        const string responseType = "code";
        const string codeChallengeMethod = "S256";

        Uri authorizationUrl;
        if (metadata != null)
        {
            authorizationUrl = new Uri(metadata.AuthorizationEndpoint);

            if (!metadata.ResponseTypesSupported.Contains(responseType))
            {
                throw new InvalidOperationException(
                    "Incompatible auth server: does not support response type " + responseType
                );
            }

            if (metadata.CodeChallengeMethodsSupported?.Contains(codeChallengeMethod) != true)
            {
                throw new InvalidOperationException(
                    "Incompatible auth server: does not support code challenge method "
                        + codeChallengeMethod
                );
            }
        }
        else
        {
            authorizationUrl = new Uri(new Uri(authorizationServerUrl), "/authorize");
        }

        var (codeVerifier, codeChallenge) = CreatePkceChallenge();
        var query = UrlSearchParams.Parse(authorizationUrl.Query);
        query.Set("response_type", responseType);
        query.Set("client_id", clientInformation.ClientId);
        query.Set("code_challenge", codeChallenge);
        query.Set("code_challenge_method", codeChallengeMethod);
        query.Set("redirect_uri", redirectUrl);

        if (!string.IsNullOrEmpty(state))
        {
            query.Set("state", state!);
        }

        if (!string.IsNullOrEmpty(scope))
        {
            query.Set("scope", scope!);
        }

        if (scope?.Contains("offline_access") == true)
        {
            // The OIDC-only offline_access scope needs prompt=consent, so the user is asked to grant offline access.
            // https://openid.net/specs/openid-connect-core-1_0.html#OfflineAccess
            query.Append("prompt", "consent");
        }

        if (resource != null)
        {
            query.Set("resource", OAuthResources.ResourceUrlStripSlash(resource));
        }

        await Task.CompletedTask.ConfigureAwait(false);
        return (query.ApplyTo(authorizationUrl), codeVerifier);
    }

    /// <summary>
    /// Exchanges an authorization code for tokens. Picks the best client authentication method the server supports, or falls back
    /// to a default when the metadata is missing.
    /// </summary>
    public static async Task<OAuthTokens> ExchangeAuthorizationAsync(
        string authorizationServerUrl,
        OAuthClientInformation clientInformation,
        string authorizationCode,
        string codeVerifier,
        string redirectUri,
        AuthorizationServerMetadata? metadata = null,
        Uri? resource = null,
        Func<
            HeaderCollection,
            UrlSearchParams,
            string,
            AuthorizationServerMetadata?,
            Task
        >? addClientAuthentication = null,
        DownloadFetch? fetchFn = null,
        string? trustedOrigin = null,
        CancellationToken cancellationToken = default
    )
    {
        const string grantType = "authorization_code";
        trustedOrigin ??= GetTrustedLoopbackOrigin(authorizationServerUrl);

        var tokenUrl = metadata?.TokenEndpoint is { Length: > 0 } endpoint
            ? new Uri(endpoint)
            : new Uri(new Uri(authorizationServerUrl), "/token");
        AssertSafeOAuthEndpoint(tokenUrl, Origin(tokenUrl) == trustedOrigin);

        if (
            metadata?.GrantTypesSupported != null
            && !metadata.GrantTypesSupported.Contains(grantType)
        )
        {
            throw new InvalidOperationException(
                "Incompatible auth server: does not support grant type " + grantType
            );
        }

        var headers = new HeaderCollection();
        headers.Add("Content-Type", "application/x-www-form-urlencoded");
        headers.Add("Accept", "application/json");
        var parameters = new UrlSearchParams();
        parameters.Append("grant_type", grantType);
        parameters.Append("code", authorizationCode);
        parameters.Append("code_verifier", codeVerifier);
        parameters.Append("redirect_uri", redirectUri);

        await AuthenticateClientAsync(
                addClientAuthentication,
                clientInformation,
                headers,
                parameters,
                authorizationServerUrl,
                metadata
            )
            .ConfigureAwait(false);

        if (resource != null)
        {
            parameters.Set("resource", OAuthResources.ResourceUrlStripSlash(resource));
        }

        var response = await PostAsync(
                tokenUrl,
                headers,
                parameters.ToString(),
                fetchFn,
                trustedOrigin,
                cancellationToken
            )
            .ConfigureAwait(false);

        if (!response.Ok)
        {
            throw ParseErrorResponse(response);
        }

        return OAuthTokens.FromJson(ParseOAuthResponse(response));
    }

    /// <summary>
    /// Exchanges a refresh token for new tokens. Keeps the original refresh token when the response has none.
    /// </summary>
    public static async Task<OAuthTokens> RefreshAuthorizationAsync(
        string authorizationServerUrl,
        OAuthClientInformation clientInformation,
        string refreshToken,
        AuthorizationServerMetadata? metadata = null,
        Uri? resource = null,
        Func<
            HeaderCollection,
            UrlSearchParams,
            string,
            AuthorizationServerMetadata?,
            Task
        >? addClientAuthentication = null,
        DownloadFetch? fetchFn = null,
        string? trustedOrigin = null,
        CancellationToken cancellationToken = default
    )
    {
        const string grantType = "refresh_token";
        trustedOrigin ??= GetTrustedLoopbackOrigin(authorizationServerUrl);

        Uri tokenUrl;
        if (metadata != null)
        {
            tokenUrl = new Uri(metadata.TokenEndpoint);

            if (
                metadata.GrantTypesSupported != null
                && !metadata.GrantTypesSupported.Contains(grantType)
            )
            {
                throw new InvalidOperationException(
                    "Incompatible auth server: does not support grant type " + grantType
                );
            }
        }
        else
        {
            tokenUrl = new Uri(new Uri(authorizationServerUrl), "/token");
        }

        AssertSafeOAuthEndpoint(tokenUrl, Origin(tokenUrl) == trustedOrigin);

        var headers = new HeaderCollection();
        headers.Add("Content-Type", "application/x-www-form-urlencoded");
        headers.Add("Accept", "application/json");
        var parameters = new UrlSearchParams();
        parameters.Append("grant_type", grantType);
        parameters.Append("refresh_token", refreshToken);

        await AuthenticateClientAsync(
                addClientAuthentication,
                clientInformation,
                headers,
                parameters,
                authorizationServerUrl,
                metadata
            )
            .ConfigureAwait(false);

        if (resource != null)
        {
            parameters.Set("resource", OAuthResources.ResourceUrlStripSlash(resource));
        }

        var response = await PostAsync(
                tokenUrl,
                headers,
                parameters.ToString(),
                fetchFn,
                trustedOrigin,
                cancellationToken
            )
            .ConfigureAwait(false);
        if (!response.Ok)
        {
            throw ParseErrorResponse(response);
        }

        // { refresh_token: refreshToken, ...(await response.json()) }: the response wins when it has a refresh token.
        var tokens = OAuthTokens.FromJson(ParseOAuthResponse(response));
        tokens.RefreshToken ??= refreshToken;
        return tokens;
    }

    /// <summary>Performs OAuth 2.0 Dynamic Client Registration (RFC 7591).</summary>
    public static async Task<OAuthClientInformationFull> RegisterClientAsync(
        string authorizationServerUrl,
        OAuthClientMetadata clientMetadata,
        AuthorizationServerMetadata? metadata = null,
        DownloadFetch? fetchFn = null,
        string? trustedOrigin = null,
        CancellationToken cancellationToken = default
    )
    {
        trustedOrigin ??= GetTrustedLoopbackOrigin(authorizationServerUrl);

        Uri registrationUrl;
        if (metadata != null)
        {
            if (metadata.RegistrationEndpoint == null)
            {
                throw new InvalidOperationException(
                    "Incompatible auth server: does not support dynamic client registration"
                );
            }

            registrationUrl = new Uri(metadata.RegistrationEndpoint);
        }
        else
        {
            registrationUrl = new Uri(new Uri(authorizationServerUrl), "/register");
        }

        AssertSafeOAuthEndpoint(registrationUrl, Origin(registrationUrl) == trustedOrigin);

        var body = clientMetadata.ToJson();
        body["application_type"] = clientMetadata.ApplicationType
            ?? InferOAuthApplicationType(clientMetadata.RedirectUris);
        var headers = new HeaderCollection();
        headers.Add("Content-Type", "application/json");
        var response = await PostAsync(
                registrationUrl,
                headers,
                body.StringifyJson(),
                fetchFn,
                trustedOrigin,
                cancellationToken
            )
            .ConfigureAwait(false);

        if (!response.Ok)
        {
            throw ParseErrorResponse(response);
        }

        return OAuthClientInformationFull.FromJson(ParseOAuthResponse(response));
    }

    /// <summary>
    /// Parses an OAuth error response. A standard OAuth 2.0 error becomes the matching error type. Anything else becomes a
    /// <see cref="ServerError"/> that includes the status and the raw body.
    /// </summary>
    public static MCPClientOAuthError ParseErrorResponse(DownloadResponse response)
    {
        if (response == null)
        {
            throw new ArgumentNullException(nameof(response));
        }

        return ParseErrorResponse(ReadText(response), response.Status);
    }

    /// <summary>
    /// Parses an OAuth error response. A standard OAuth 2.0 error becomes the matching error type. Anything else becomes a
    /// <see cref="ServerError"/> that includes the status and the raw body.
    /// </summary>
    public static MCPClientOAuthError ParseErrorResponse(string body, int? statusCode = null)
    {
        try
        {
            using var document = JsonStrings.ParseDocument(body);
            var result = OAuthErrorResponse.FromJson(document.RootElement);
            return OAuthErrors.Create(
                result.Error,
                result.ErrorDescription ?? string.Empty,
                result.ErrorUri
            );
        }
        catch (JsonException error)
        {
            // Not a valid OAuth error response. Tell the user the raw data anyway.
            return new ServerError(
                (
                    statusCode is > 0
                        ? "HTTP " + statusCode.Value.ToString(CultureInfo.InvariantCulture) + ": "
                        : string.Empty
                )
                    + "Invalid OAuth error response: "
                    + error.Message
                    + ". Raw body: "
                    + body
            );
        }
    }

    /// <summary>
    /// Runs the OAuth flow for <paramref name="serverUrl"/>: discovers metadata, registers the client when needed, refreshes or
    /// exchanges tokens, or redirects the user to the authorization server.
    /// </summary>
    /// <param name="provider">Stores credentials and redirects the user.</param>
    /// <param name="serverUrl">MCP server URL.</param>
    /// <param name="authorizationCode">The code from the authorization callback.</param>
    /// <param name="callbackState">The <c>state</c> from the authorization callback.</param>
    /// <param name="callbackIssuer">The <c>iss</c> parameter of the authorization response.</param>
    /// <param name="scope">Scope to request, such as the one from a <c>WWW-Authenticate</c> challenge.</param>
    /// <param name="resourceMetadataUrl">Protected resource metadata URL from a <c>WWW-Authenticate</c> challenge.</param>
    /// <param name="fetchFn">Fetch used for OAuth requests.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    public static async Task<AuthResult> AuthAsync(
        IOAuthClientProvider provider,
        string serverUrl,
        string? authorizationCode = null,
        string? callbackState = null,
        string? callbackIssuer = null,
        string? scope = null,
        Uri? resourceMetadataUrl = null,
        DownloadFetch? fetchFn = null,
        CancellationToken cancellationToken = default
    )
    {
        var refreshAttempt = new RefreshAttempt();
        try
        {
            return await AuthInternalAsync(
                    provider,
                    serverUrl,
                    authorizationCode,
                    callbackState,
                    callbackIssuer,
                    scope,
                    resourceMetadataUrl,
                    fetchFn,
                    refreshAttempt,
                    null,
                    cancellationToken
                )
                .ConfigureAwait(false);
        }
        catch (Exception error) when (error is InvalidClientError or UnauthorizedClientError)
        {
            if (
                authorizationCode != null
                || provider.IsClientInformationDynamicallyRegistered == null
                || !await provider.IsClientInformationDynamicallyRegistered().ConfigureAwait(false)
            )
            {
                throw;
            }

            if (provider.InvalidateCredentials != null)
            {
                await provider
                    .InvalidateCredentials(OAuthInvalidationScope.All, null)
                    .ConfigureAwait(false);
            }

            return await AuthInternalAsync(
                    provider,
                    serverUrl,
                    authorizationCode,
                    callbackState,
                    callbackIssuer,
                    scope,
                    resourceMetadataUrl,
                    fetchFn,
                    null,
                    null,
                    cancellationToken
                )
                .ConfigureAwait(false);
        }
        catch (InvalidGrantError) when (refreshAttempt.Tokens != null)
        {
            // Keep the binding validated before the refresh, even when deleting the rejected tokens removes the provider's only
            // copy of that binding.
            var retryAuthorizationServerInformation =
                GetAuthorizationServerInformationFromCredentials(refreshAttempt.Tokens);
            // Only invalidate the tokens used by a failed refresh.
            if (provider.InvalidateCredentials != null)
            {
                await provider
                    .InvalidateCredentials(
                        OAuthInvalidationScope.Tokens,
                        new OAuthInvalidationContext(refreshAttempt.Tokens)
                    )
                    .ConfigureAwait(false);
            }

            return await AuthInternalAsync(
                    provider,
                    serverUrl,
                    authorizationCode,
                    callbackState,
                    callbackIssuer,
                    scope,
                    resourceMetadataUrl,
                    fetchFn,
                    null,
                    retryAuthorizationServerInformation,
                    cancellationToken
                )
                .ConfigureAwait(false);
        }
    }

    /// <summary>Validates and selects the resource value sent to the authorization server.</summary>
    public static async Task<Uri> SelectResourceURLAsync(
        string serverUrl,
        IOAuthClientProvider provider,
        OAuthProtectedResourceMetadata? resourceMetadata = null
    )
    {
        var defaultResource = new Uri(OAuthResources.ResourceUrlFromServerUrl(serverUrl));

        if (provider.ValidateResourceURL != null)
        {
            var resource = await provider
                .ValidateResourceURL(defaultResource.AbsoluteUri, resourceMetadata?.Resource)
                .ConfigureAwait(false);
            return resource ?? defaultResource;
        }

        if (resourceMetadata == null)
        {
            return defaultResource;
        }

        if (
            !OAuthResources.CheckResourceAllowed(
                defaultResource.AbsoluteUri,
                resourceMetadata.Resource
            )
        )
        {
            throw new InvalidOperationException(
                "Protected resource "
                    + resourceMetadata.Resource
                    + " does not match expected "
                    + defaultResource.AbsoluteUri
                    + " (or origin)"
            );
        }

        return new Uri(resourceMetadata.Resource);
    }

    // Replaces the PKCE generator for the current async flow. Tests use it, like upstream mocks the pkce-challenge module.
    internal static IDisposable OverridePkceChallenge(
        Func<(string Verifier, string Challenge)> create
    )
    {
        var previous = PkceOverride.Value;
        PkceOverride.Value = create;
        return new PkceScope(previous);
    }

    private static async Task<AuthResult> AuthInternalAsync(
        IOAuthClientProvider provider,
        string serverUrl,
        string? authorizationCode,
        string? callbackState,
        string? callbackIssuer,
        string? scope,
        Uri? resourceMetadataUrl,
        DownloadFetch? fetchFn,
        RefreshAttempt? refreshAttempt,
        OAuthAuthorizationServerInformation? retryAuthorizationServerInformation,
        CancellationToken cancellationToken
    )
    {
        OAuthProtectedResourceMetadata? resourceMetadata = null;
        string? authorizationServerUrl = null;
        OAuthClientInformation? clientInformation = null;
        OAuthAuthorizationServerInformation? callbackAuthorizationServerInformation = null;

        // Reject Protected Resource Metadata URLs outside the configured MCP server origin.
        AssertResourceMetadataUrlSameOrigin(serverUrl, resourceMetadataUrl);

        // Discover PRM and select its advertised authorization server.
        try
        {
            resourceMetadata = await DiscoverOAuthProtectedResourceMetadataAsync(
                    serverUrl,
                    resourceMetadataUrl: resourceMetadataUrl,
                    fetchFn: fetchFn,
                    cancellationToken: cancellationToken
                )
                .ConfigureAwait(false);
            if (resourceMetadata.AuthorizationServers is { Count: > 0 })
            {
                authorizationServerUrl = resourceMetadata.AuthorizationServers[0];
            }
        }
        catch (Exception error) when (error is not OperationCanceledException) { }

        // A callback may not have the original PRM URL from the authentication challenge. Use the authorization server pinned
        // before redirecting when rediscovery does not select one.
        if (authorizationCode != null)
        {
            clientInformation = await provider.ClientInformationAsync().ConfigureAwait(false);
            if (clientInformation != null)
            {
                callbackAuthorizationServerInformation =
                    await GetStoredAuthorizationServerInformationAsync(
                            provider,
                            clientInformation,
                            null
                        )
                        .ConfigureAwait(false);
            }
        }

        // Reuse the callback pin, then fall back to the legacy MCP-as-AS behavior.
        authorizationServerUrl ??= callbackAuthorizationServerInformation?.AuthorizationServerUrl
            ?? serverUrl;

        var parsedServerUrl = new Uri(serverUrl);
        var parsedAuthorizationServerUrl = new Uri(authorizationServerUrl);
        var serverOrigin = Origin(parsedServerUrl);
        var authorizationServerOrigin = Origin(parsedAuthorizationServerUrl);
        var trustedAuthorizationServerOrigin =
            authorizationServerOrigin == serverOrigin
            || (
                IsOAuthLoopbackHost(parsedServerUrl.Host)
                && IsOAuthLoopbackHost(parsedAuthorizationServerUrl.Host)
            )
                ? authorizationServerOrigin
                : null;

        // An authorization server selected by response metadata is untrusted until its target has passed the SSRF guard. A
        // same-origin server is already the developer-configured MCP request target.
        if (trustedAuthorizationServerOrigin == null)
        {
            AssertSafeOAuthEndpoint(new Uri(authorizationServerUrl));
        }

        // Validate and select the resource value sent to the AS.
        var resource = await SelectResourceURLAsync(serverUrl, provider, resourceMetadata)
            .ConfigureAwait(false);

        // Let applications constrain discovered AS URLs before metadata fetches.
        if (provider.ValidateAuthorizationServerURL != null)
        {
            await provider
                .ValidateAuthorizationServerURL(serverUrl, authorizationServerUrl)
                .ConfigureAwait(false);
        }

        // Discover AS metadata and derive the credential pin for this flow.
        var metadata = await DiscoverAuthorizationServerMetadataAsync(
                authorizationServerUrl,
                fetchFn,
                trustedOrigin: trustedAuthorizationServerOrigin,
                cancellationToken: cancellationToken
            )
            .ConfigureAwait(false);
        var currentAuthorizationServerInformation = CreateAuthorizationServerInformation(
            authorizationServerUrl,
            metadata
        );
        if (retryAuthorizationServerInformation != null)
        {
            AssertAuthorizationServerInformationMatches(
                retryAuthorizationServerInformation,
                currentAuthorizationServerInformation
            );
        }

        var clientMetadata = provider.ClientMetadata;
        var selectedScope = SelectScope(scope, resourceMetadata, clientMetadata);

        // Load or register client credentials with the AS pin attached.
        if (authorizationCode == null)
        {
            clientInformation = await provider.ClientInformationAsync().ConfigureAwait(false);
        }

        var tokens =
            authorizationCode == null ? await provider.TokensAsync().ConfigureAwait(false) : null;
        if (clientInformation != null)
        {
            // A flow pin must never override the issuer attached to the credentials.
            if (
                clientInformation.Issuer != null
                && clientInformation.Issuer != currentAuthorizationServerInformation.Issuer
            )
            {
                throw new AuthorizationServerMismatchError(
                    "OAuth authorization server does not match the issuer of the client credentials"
                );
            }

            var clientAuthorizationServerInformation =
                GetAuthorizationServerInformationFromCredentials(clientInformation);
            if (clientAuthorizationServerInformation != null)
            {
                AssertAuthorizationServerInformationMatches(
                    clientAuthorizationServerInformation,
                    currentAuthorizationServerInformation
                );
            }

            var storedAuthorizationServerInformation = callbackAuthorizationServerInformation
                ?? await GetStoredAuthorizationServerInformationAsync(
                        provider,
                        clientInformation,
                        tokens
                    )
                    .ConfigureAwait(false)
                ?? retryAuthorizationServerInformation;
            if (storedAuthorizationServerInformation != null)
            {
                AssertAuthorizationServerInformationMatches(
                    storedAuthorizationServerInformation,
                    currentAuthorizationServerInformation
                );
            }

            // Do not turn an MCP server's choice of AS into a trust binding for an existing secret. Dynamic registration below
            // binds newly issued credentials.
            if (
                (clientInformation.ClientSecret != null || provider.AddClientAuthentication != null)
                && clientInformation.Issuer == null
                && storedAuthorizationServerInformation == null
            )
            {
                throw new AuthorizationServerMismatchError(
                    "OAuth client credentials must be bound to an authorization server: configure their issuer or store authorization server information"
                );
            }
        }

        // Resolve the existing token's binding before registration can create a new one.
        var refreshAuthorizationServerInformation =
            tokens?.RefreshToken != null
                ? await GetStoredAuthorizationServerInformationAsync(
                        provider,
                        clientInformation,
                        tokens
                    )
                    .ConfigureAwait(false)
                : null;
        if (tokens?.RefreshToken != null)
        {
            if (refreshAuthorizationServerInformation != null)
            {
                AssertAuthorizationServerInformationMatches(
                    refreshAuthorizationServerInformation,
                    currentAuthorizationServerInformation
                );
            }
            else
            {
                if (provider.InvalidateCredentials != null)
                {
                    await provider
                        .InvalidateCredentials(
                            OAuthInvalidationScope.Tokens,
                            new OAuthInvalidationContext(tokens.Clone())
                        )
                        .ConfigureAwait(false);
                }

                // Do not persist a new binding alongside an unbound token, even if the optional invalidation hook is missing or
                // leaves tokens in storage.
                if ((await provider.TokensAsync().ConfigureAwait(false))?.RefreshToken != null)
                {
                    throw new MCPClientOAuthError(
                        "Stored OAuth tokens without an authorization server binding must be cleared before starting authorization"
                    );
                }
            }
        }

        if (clientInformation == null)
        {
            if (authorizationCode != null)
            {
                throw new InvalidOperationException(
                    "Existing OAuth client information is required when exchanging an authorization code"
                );
            }

            if (provider.SaveClientInformation == null)
            {
                throw new InvalidOperationException(
                    "OAuth client information must be saveable for dynamic registration"
                );
            }

            var registrationMetadata = clientMetadata.Clone();
            registrationMetadata.Scope = selectedScope;
            var fullInformation = await RegisterClientAsync(
                    authorizationServerUrl,
                    registrationMetadata,
                    metadata,
                    fetchFn,
                    trustedAuthorizationServerOrigin,
                    cancellationToken
                )
                .ConfigureAwait(false);

            clientInformation = AddAuthorizationServerInformationToClientInformation(
                fullInformation,
                currentAuthorizationServerInformation
            );
            await provider.SaveClientInformation(clientInformation).ConfigureAwait(false);
        }

        // On callback, validate state and AS pin before code exchange.
        if (authorizationCode != null)
        {
            if (provider.StoredState != null)
            {
                var expectedState = await provider.StoredState().ConfigureAwait(false);
                if (expectedState != null && expectedState != callbackState)
                {
                    throw new InvalidOperationException(
                        "OAuth state parameter mismatch - possible CSRF attack"
                    );
                }
            }

            var storedAuthorizationServerInformation = callbackAuthorizationServerInformation
                ?? await GetStoredAuthorizationServerInformationAsync(
                        provider,
                        clientInformation,
                        null
                    )
                    .ConfigureAwait(false);
            if (storedAuthorizationServerInformation == null)
            {
                throw new MCPClientOAuthError(
                    "Stored OAuth authorization server metadata is required when exchanging an authorization code"
                );
            }

            ValidateAuthorizationResponseIssuer(
                callbackIssuer,
                storedAuthorizationServerInformation.Issuer
                    ?? metadata?.Issuer
                    ?? authorizationServerUrl
            );
            AssertAuthorizationServerInformationMatches(
                storedAuthorizationServerInformation,
                currentAuthorizationServerInformation
            );

            var codeVerifier = await provider.CodeVerifierAsync().ConfigureAwait(false);
            var exchanged = await ExchangeAuthorizationAsync(
                    authorizationServerUrl,
                    clientInformation,
                    authorizationCode,
                    codeVerifier,
                    provider.RedirectUrl,
                    metadata,
                    resource,
                    provider.AddClientAuthentication,
                    fetchFn,
                    trustedAuthorizationServerOrigin,
                    cancellationToken
                )
                .ConfigureAwait(false);

            await provider
                .SaveTokensAsync(
                    AddAuthorizationServerInformationToTokens(
                        exchanged,
                        currentAuthorizationServerInformation
                    )
                )
                .ConfigureAwait(false);
            return AuthResult.Authorized;
        }

        // Refresh only when stored credentials match the current AS pin.
        if (tokens?.RefreshToken != null && refreshAuthorizationServerInformation != null)
        {
            try
            {
                if (refreshAttempt != null)
                {
                    refreshAttempt.Tokens = tokens.Clone();
                }

                // Attempt to refresh the token.
                var newTokens = await RefreshAuthorizationAsync(
                        authorizationServerUrl,
                        clientInformation,
                        tokens.RefreshToken,
                        metadata,
                        resource,
                        provider.AddClientAuthentication,
                        fetchFn,
                        trustedAuthorizationServerOrigin,
                        cancellationToken
                    )
                    .ConfigureAwait(false);

                await provider
                    .SaveTokensAsync(
                        AddAuthorizationServerInformationToTokens(
                            newTokens,
                            currentAuthorizationServerInformation
                        )
                    )
                    .ConfigureAwait(false);
                return AuthResult.Authorized;
            }
            catch (Exception error)
                when (error is not OperationCanceledException
                    && (error is not MCPClientOAuthError || error is ServerError)
                )
            {
                // Could not refresh OAuth tokens. A ServerError or an unknown error is not fatal: continue to a new flow. Any
                // other OAuth error is rethrown so it can be fixed and retried.
            }
        }

        // Start authorization and persist the AS pin before redirecting.
        var state = provider.State != null ? await provider.State().ConfigureAwait(false) : null;
        if (!string.IsNullOrEmpty(state) && provider.SaveState != null)
        {
            await provider.SaveState(state!).ConfigureAwait(false);
        }

        // Start a new authorization flow.
        var (authorizationUrl, newCodeVerifier) = await StartAuthorizationAsync(
                authorizationServerUrl,
                clientInformation,
                provider.RedirectUrl,
                metadata,
                selectedScope,
                state,
                resource
            )
            .ConfigureAwait(false);

        var savedAuthorizationServerInformation = await SaveAuthorizationServerInformationAsync(
                provider,
                clientInformation,
                currentAuthorizationServerInformation
            )
            .ConfigureAwait(false);
        if (!savedAuthorizationServerInformation)
        {
            throw new MCPClientOAuthError(
                "OAuth authorization server metadata must be saveable before starting authorization"
            );
        }

        await provider.SaveCodeVerifierAsync(newCodeVerifier).ConfigureAwait(false);
        await provider.RedirectToAuthorizationAsync(authorizationUrl).ConfigureAwait(false);
        return AuthResult.Redirect;
    }

    private static string Origin(Uri uri)
    {
        var port = uri.IsDefaultPort
            ? string.Empty
            : ":" + uri.Port.ToString(CultureInfo.InvariantCulture);
        return uri.Scheme + "://" + uri.Host + port;
    }

    private static string NormalizeUrl(string url) => new Uri(url).AbsoluteUri;

    // Loopback HTTP(S) is allowed for local MCP OAuth (RFC 8252 section 7.3, RFC 6761 section 6.3).
    private static bool IsOAuthLoopbackHost(string hostname)
    {
        var normalized = hostname.ToLowerInvariant().TrimEnd('.');
        return normalized == "localhost"
            || normalized.EndsWith(".localhost", StringComparison.Ordinal)
            || normalized == "127.0.0.1"
            || normalized == "[::1]"
            || normalized == "::1";
    }

    // Guards metadata-derived OAuth URLs before they are requested. Loopback is allowed only when the caller has established that it
    // belongs to a locally configured OAuth server. Every other target uses the shared URL guard.
    private static void AssertSafeOAuthEndpoint(Uri endpointUrl, bool allowLoopback = false)
    {
        if (
            allowLoopback
            && (endpointUrl.Scheme == "http" || endpointUrl.Scheme == "https")
            && IsOAuthLoopbackHost(endpointUrl.Host)
        )
        {
            return;
        }

        try
        {
            Download.ValidateDownloadUrl(endpointUrl.AbsoluteUri);
        }
        catch (DownloadError error)
        {
            throw new MCPClientOAuthError(
                "OAuth endpoint URL is not allowed: " + endpointUrl.AbsoluteUri,
                error
            );
        }
    }

    private static string? GetTrustedLoopbackOrigin(string authorizationServerUrl)
    {
        var url = new Uri(authorizationServerUrl);
        return IsOAuthLoopbackHost(url.Host) ? Origin(url) : null;
    }

    private static void ValidateAuthorizationResponseIssuer(
        string? callbackIssuer,
        string expectedIssuer
    )
    {
        if (callbackIssuer != null && callbackIssuer != expectedIssuer)
        {
            throw new MCPClientOAuthError(
                "OAuth authorization response issuer "
                    + callbackIssuer
                    + " does not match expected issuer "
                    + expectedIssuer
            );
        }
    }

    private static OAuthAuthorizationServerInformation CreateAuthorizationServerInformation(
        string authorizationServerUrl,
        AuthorizationServerMetadata? metadata
    )
    {
        return new OAuthAuthorizationServerInformation
        {
            Issuer = metadata?.Issuer ?? authorizationServerUrl,
            AuthorizationServerUrl = NormalizeUrl(authorizationServerUrl),
            TokenEndpoint = NormalizeUrl(
                metadata?.TokenEndpoint is { Length: > 0 } endpoint
                    ? endpoint
                    : new Uri(new Uri(authorizationServerUrl), "/token").AbsoluteUri
            ),
        };
    }

    private static OAuthTokens AddAuthorizationServerInformationToTokens(
        OAuthTokens tokens,
        OAuthAuthorizationServerInformation authorizationServerInformation
    )
    {
        var result = tokens.Clone();
        result.Issuer = authorizationServerInformation.Issuer;
        result.AuthorizationServer = authorizationServerInformation.AuthorizationServerUrl;
        result.TokenEndpoint = authorizationServerInformation.TokenEndpoint;
        return result;
    }

    private static OAuthClientInformation AddAuthorizationServerInformationToClientInformation(
        OAuthClientInformation clientInformation,
        OAuthAuthorizationServerInformation authorizationServerInformation
    )
    {
        var result = (OAuthClientInformation)clientInformation.Clone();
        result.Issuer = authorizationServerInformation.Issuer;
        result.AuthorizationServer = authorizationServerInformation.AuthorizationServerUrl;
        result.TokenEndpoint = authorizationServerInformation.TokenEndpoint;
        return result;
    }

    private static OAuthAuthorizationServerInformation? GetAuthorizationServerInformationFromCredentials(
        OAuthTokens? tokens
    )
    {
        return tokens == null
            ? null
            : FromCredentials(tokens.Issuer, tokens.AuthorizationServer, tokens.TokenEndpoint);
    }

    private static OAuthAuthorizationServerInformation? GetAuthorizationServerInformationFromCredentials(
        OAuthClientInformation? clientInformation
    )
    {
        return clientInformation == null
            ? null
            : FromCredentials(
                clientInformation.Issuer,
                clientInformation.AuthorizationServer,
                clientInformation.TokenEndpoint
            );
    }

    private static OAuthAuthorizationServerInformation? FromCredentials(
        string? issuer,
        string? authorizationServer,
        string? tokenEndpoint
    )
    {
        if (string.IsNullOrEmpty(authorizationServer) || string.IsNullOrEmpty(tokenEndpoint))
        {
            return null;
        }

        return new OAuthAuthorizationServerInformation
        {
            Issuer = issuer,
            AuthorizationServerUrl = NormalizeUrl(authorizationServer!),
            TokenEndpoint = NormalizeUrl(tokenEndpoint!),
        };
    }

    private static async Task<OAuthAuthorizationServerInformation?> GetStoredAuthorizationServerInformationAsync(
        IOAuthClientProvider provider,
        OAuthClientInformation? clientInformation,
        OAuthTokens? tokens
    )
    {
        var tokenAuthorizationServerInformation = GetAuthorizationServerInformationFromCredentials(
            tokens
        );
        if (tokenAuthorizationServerInformation != null)
        {
            return tokenAuthorizationServerInformation;
        }

        var providerAuthorizationServerInformation =
            provider.AuthorizationServerInformation == null
                ? null
                : await provider.AuthorizationServerInformation().ConfigureAwait(false);
        if (providerAuthorizationServerInformation != null)
        {
            return new OAuthAuthorizationServerInformation
            {
                Issuer = providerAuthorizationServerInformation.Issuer,
                AuthorizationServerUrl = NormalizeUrl(
                    providerAuthorizationServerInformation.AuthorizationServerUrl
                ),
                TokenEndpoint = NormalizeUrl(providerAuthorizationServerInformation.TokenEndpoint),
            };
        }

        return GetAuthorizationServerInformationFromCredentials(clientInformation);
    }

    private static async Task<bool> SaveAuthorizationServerInformationAsync(
        IOAuthClientProvider provider,
        OAuthClientInformation clientInformation,
        OAuthAuthorizationServerInformation authorizationServerInformation
    )
    {
        if (provider.SaveAuthorizationServerInformation != null)
        {
            await provider
                .SaveAuthorizationServerInformation(authorizationServerInformation)
                .ConfigureAwait(false);
            return true;
        }

        if (provider.SaveClientInformation != null)
        {
            await provider
                .SaveClientInformation(
                    AddAuthorizationServerInformationToClientInformation(
                        clientInformation,
                        authorizationServerInformation
                    )
                )
                .ConfigureAwait(false);
            return true;
        }

        return false;
    }

    private static void AssertResourceMetadataUrlSameOrigin(
        string serverUrl,
        Uri? resourceMetadataUrl
    )
    {
        if (resourceMetadataUrl == null)
        {
            return;
        }

        var expectedOrigin = Origin(new Uri(serverUrl));
        if (Origin(resourceMetadataUrl) != expectedOrigin)
        {
            throw new MCPClientOAuthError(
                "OAuth protected resource metadata URL "
                    + resourceMetadataUrl.AbsoluteUri
                    + " must have the same origin as the MCP server URL "
                    + expectedOrigin
            );
        }
    }

    private static void AssertAuthorizationServerInformationMatches(
        OAuthAuthorizationServerInformation storedAuthorizationServerInformation,
        OAuthAuthorizationServerInformation currentAuthorizationServerInformation
    )
    {
        if (
            (
                storedAuthorizationServerInformation.Issuer != null
                && currentAuthorizationServerInformation.Issuer != null
                && storedAuthorizationServerInformation.Issuer
                    != currentAuthorizationServerInformation.Issuer
            )
            || storedAuthorizationServerInformation.AuthorizationServerUrl
                != currentAuthorizationServerInformation.AuthorizationServerUrl
            || storedAuthorizationServerInformation.TokenEndpoint
                != currentAuthorizationServerInformation.TokenEndpoint
        )
        {
            throw new AuthorizationServerMismatchError(
                "OAuth authorization server metadata does not match the metadata that issued the stored credentials"
            );
        }
    }

    private static string? SelectScope(
        string? scope,
        OAuthProtectedResourceMetadata? resourceMetadata,
        OAuthClientMetadata clientMetadata
    )
    {
        if (!string.IsNullOrEmpty(scope))
        {
            return scope;
        }

        var resourceScopes =
            resourceMetadata?.ScopesSupported == null
                ? null
                : string.Join(" ", resourceMetadata.ScopesSupported);
        if (!string.IsNullOrEmpty(resourceScopes))
        {
            return resourceScopes;
        }

        return clientMetadata.Scope;
    }

    // Constructs the well-known path for auth-related metadata discovery.
    private static string BuildWellKnownPath(string wellKnownPrefix, string pathname)
    {
        if (pathname.EndsWith("/", StringComparison.Ordinal))
        {
            pathname = pathname.Substring(0, pathname.Length - 1);
        }

        return "/.well-known/" + wellKnownPrefix + pathname;
    }

    private static async Task<DownloadResponse?> FetchWithCorsRetryAsync(
        Uri url,
        HeaderCollection? headers,
        DownloadFetch? fetchFn,
        string? trustedOrigin,
        CancellationToken cancellationToken
    )
    {
        try
        {
            return await Download
                .FetchUntrustedUrlAsync(
                    url.AbsoluteUri,
                    headers,
                    untrustedFirstHopHeaders: ["mcp-protocol-version"],
                    abortSignal: cancellationToken,
                    fetch: (hopUrl, request) =>
                        Download.FetchWithValidatedEndpointAsync(
                            hopUrl,
                            request,
                            fetchFn,
                            trustedOrigin,
                            "manual",
                            true
                        ),
                    trustedOrigin: trustedOrigin
                )
                .ConfigureAwait(false);
        }
        catch (HttpRequestException)
        {
            // A network failure is a TypeError in fetch. Retry once without the custom header, then give up.
            if (headers != null)
            {
                return await FetchWithCorsRetryAsync(
                        url,
                        null,
                        fetchFn,
                        trustedOrigin,
                        cancellationToken
                    )
                    .ConfigureAwait(false);
            }

            return null;
        }
    }

    private static Task<DownloadResponse?> TryMetadataDiscoveryAsync(
        Uri url,
        string protocolVersion,
        DownloadFetch? fetchFn,
        string? trustedOrigin,
        CancellationToken cancellationToken
    )
    {
        var headers = new HeaderCollection();
        headers.Add("MCP-Protocol-Version", protocolVersion);
        return FetchWithCorsRetryAsync(url, headers, fetchFn, trustedOrigin, cancellationToken);
    }

    // Whether discovery should fall back to the root URL.
    private static bool ShouldAttemptFallback(DownloadResponse? response, string pathname)
    {
        return response == null
            || (response.Status >= 400 && response.Status < 500 && pathname != "/");
    }

    private static async Task<DownloadResponse?> DiscoverMetadataWithFallbackAsync(
        string serverUrl,
        string wellKnownType,
        DownloadFetch? fetchFn,
        string? protocolVersion,
        Uri? metadataUrl,
        string? trustedOrigin,
        CancellationToken cancellationToken
    )
    {
        var issuer = new Uri(serverUrl);
        protocolVersion ??= McpClient.LatestProtocolVersion;

        Uri url;
        if (metadataUrl != null)
        {
            url = metadataUrl;
        }
        else
        {
            url = new Uri(
                Origin(issuer)
                    + BuildWellKnownPath(wellKnownType, issuer.AbsolutePath)
                    + issuer.Query
            );
        }

        var response = await TryMetadataDiscoveryAsync(
                url,
                protocolVersion,
                fetchFn,
                trustedOrigin,
                cancellationToken
            )
            .ConfigureAwait(false);

        if (metadataUrl == null && ShouldAttemptFallback(response, issuer.AbsolutePath))
        {
            var rootUrl = new Uri(Origin(issuer) + "/.well-known/" + wellKnownType);
            response = await TryMetadataDiscoveryAsync(
                    rootUrl,
                    protocolVersion,
                    fetchFn,
                    trustedOrigin,
                    cancellationToken
                )
                .ConfigureAwait(false);
        }

        return response;
    }

    private static void AssertMetadataIssuerMatches(
        AuthorizationServerMetadata metadata,
        string expectedIssuer
    )
    {
        var issuerMatches =
            metadata.Issuer == expectedIssuer
            || (
                expectedIssuer == Origin(new Uri(expectedIssuer))
                && metadata.Issuer == expectedIssuer + "/"
            );

        if (!issuerMatches)
        {
            throw new MCPClientOAuthError(
                "OAuth authorization server metadata issuer "
                    + metadata.Issuer
                    + " does not match expected issuer "
                    + expectedIssuer
            );
        }
    }

    // Picks the client authentication method: client_secret_basic, then client_secret_post (both need a secret), then none.
    private static string SelectClientAuthMethod(
        OAuthClientInformation clientInformation,
        IReadOnlyList<string> supportedMethods
    )
    {
        var hasClientSecret = clientInformation.ClientSecret != null;

        if (supportedMethods.Count == 0)
        {
            return hasClientSecret ? "client_secret_post" : "none";
        }

        if (hasClientSecret && supportedMethods.Contains("client_secret_basic"))
        {
            return "client_secret_basic";
        }

        if (hasClientSecret && supportedMethods.Contains("client_secret_post"))
        {
            return "client_secret_post";
        }

        if (supportedMethods.Contains("none"))
        {
            return "none";
        }

        return hasClientSecret ? "client_secret_post" : "none";
    }

    private static Task AuthenticateClientAsync(
        Func<
            HeaderCollection,
            UrlSearchParams,
            string,
            AuthorizationServerMetadata?,
            Task
        >? addClientAuthentication,
        OAuthClientInformation clientInformation,
        HeaderCollection headers,
        UrlSearchParams parameters,
        string authorizationServerUrl,
        AuthorizationServerMetadata? metadata
    )
    {
        if (addClientAuthentication != null)
        {
            return addClientAuthentication(headers, parameters, authorizationServerUrl, metadata);
        }

        var method = SelectClientAuthMethod(
            clientInformation,
            metadata?.TokenEndpointAuthMethodsSupported ?? []
        );
        ApplyClientAuthentication(method, clientInformation, headers, parameters);
        return Task.CompletedTask;
    }

    private static void ApplyClientAuthentication(
        string method,
        OAuthClientInformation clientInformation,
        HeaderCollection headers,
        UrlSearchParams parameters
    )
    {
        var clientId = clientInformation.ClientId;
        var clientSecret = clientInformation.ClientSecret;

        switch (method)
        {
            case "client_secret_basic":
                if (string.IsNullOrEmpty(clientSecret))
                {
                    throw new InvalidOperationException(
                        "client_secret_basic authentication requires a client_secret"
                    );
                }

                headers.Set(
                    "Authorization",
                    "Basic "
                        + Convert.ToBase64String(
                            Encoding.UTF8.GetBytes(clientId + ":" + clientSecret)
                        )
                );
                return;
            case "client_secret_post":
                // POST body authentication (RFC 6749 section 2.3.1).
                parameters.Set("client_id", clientId);
                if (!string.IsNullOrEmpty(clientSecret))
                {
                    parameters.Set("client_secret", clientSecret!);
                }

                return;
            case "none":
                // Public client authentication (RFC 6749 section 2.1).
                parameters.Set("client_id", clientId);
                return;
            default:
                throw new InvalidOperationException(
                    "Unsupported client authentication method: " + method
                );
        }
    }

    private static string InferOAuthApplicationType(IReadOnlyList<string> redirectUris)
    {
        static bool IsNativeRedirectUri(string redirectUri)
        {
            var url = new Uri(redirectUri);
            var isHttp = url.Scheme == "http" || url.Scheme == "https";
            return (isHttp && IsOAuthLoopbackHost(url.Host)) || !isHttp;
        }

        return redirectUris.All(IsNativeRedirectUri) ? "native" : "web";
    }

    private static Task<DownloadResponse> PostAsync(
        Uri url,
        HeaderCollection headers,
        string body,
        DownloadFetch? fetchFn,
        string? trustedOrigin,
        CancellationToken cancellationToken
    )
    {
        var request = new DownloadRequest(headers, cancellationToken, "error")
        {
            Method = "POST",
            Body = Encoding.UTF8.GetBytes(body),
            MaxBytes = MaxResponseBytes,
            ReadErrorBody = true,
        };
        return Download.FetchWithValidatedEndpointAsync(
            url.AbsoluteUri,
            request,
            fetchFn,
            trustedOrigin,
            requireDnsValidation: true
        );
    }

    private static string ReadText(DownloadResponse response)
    {
        return response.Body == null ? string.Empty : Encoding.UTF8.GetString(response.Body);
    }

    // Maps to parseOAuthResponse. The parser's own message can quote the text, which can include
    // tokens and client secrets, so the error holds neither the message nor the exception.
    private static JsonElement ParseOAuthResponse(DownloadResponse response)
    {
        try
        {
            return SecureJson.Parse(ReadText(response));
        }
        catch (Exception error) when (error is JsonException or InvalidOperationException)
        {
            throw new JsonException("The OAuth response is not valid JSON.");
        }
    }

    private static (string Verifier, string Challenge) CreatePkceChallenge()
    {
        var overrideChallenge = PkceOverride.Value;
        if (overrideChallenge != null)
        {
            return overrideChallenge();
        }

        // RFC 7636: a 43 character verifier from 32 random bytes, and its S256 challenge.
        var bytes = new byte[32];
        using (var random = RandomNumberGenerator.Create())
        {
            random.GetBytes(bytes);
        }

        var verifier = ToBase64Url(bytes);
        using var sha256 = SHA256.Create();
        return (verifier, ToBase64Url(sha256.ComputeHash(Encoding.ASCII.GetBytes(verifier))));
    }

    private static string ToBase64Url(byte[] bytes)
    {
        return Convert.ToBase64String(bytes).Replace('+', '-').Replace('/', '_').TrimEnd('=');
    }

    private sealed class RefreshAttempt
    {
        public OAuthTokens? Tokens { get; set; }
    }

    private sealed class PkceScope(Func<(string Verifier, string Challenge)>? previous)
        : IDisposable
    {
        public void Dispose() => PkceOverride.Value = previous;
    }
}
