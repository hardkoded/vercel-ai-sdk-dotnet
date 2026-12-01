// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;

namespace Vercel.AI.Mcp;

/// <summary>
/// Reads the OAuth schemas of <c>oauth-types.ts</c>. A value that does not match its schema throws a <see cref="JsonException"/>,
/// like a failed <c>zod</c> parse.
/// </summary>
internal static class OAuthSchema
{
    /// <summary>Maps to <c>SafeUrlSchema</c>: a parseable URL that does not use <c>javascript:</c>, <c>data:</c>, or <c>vbscript:</c>.</summary>
    public static string SafeUrl(string value, string name)
    {
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri))
        {
            throw new JsonException("Invalid URL for " + name + ".");
        }

        if (
            string.Equals(uri.Scheme, "javascript", StringComparison.OrdinalIgnoreCase)
            || string.Equals(uri.Scheme, "data", StringComparison.OrdinalIgnoreCase)
            || string.Equals(uri.Scheme, "vbscript", StringComparison.OrdinalIgnoreCase)
        )
        {
            throw new JsonException(
                "URL cannot use javascript:, data:, or vbscript: scheme (" + name + ")."
            );
        }

        return value;
    }

    public static JsonElement Object(JsonElement element)
    {
        if (element.ValueKind != JsonValueKind.Object)
        {
            throw new JsonException("Expected an object.");
        }

        return element;
    }

    public static string? OptionalString(JsonElement obj, string name)
    {
        if (!obj.TryGetProperty(name, out var value))
        {
            return null;
        }

        if (value.ValueKind != JsonValueKind.String)
        {
            throw new JsonException("Expected " + name + " to be a string.");
        }

        return value.GetString();
    }

    public static string RequiredString(JsonElement obj, string name)
    {
        return OptionalString(obj, name)
            ?? throw new JsonException("Missing required string " + name + ".");
    }

    public static string? OptionalUrl(JsonElement obj, string name, bool safe = true)
    {
        var value = OptionalString(obj, name);
        if (value == null)
        {
            return null;
        }

        return safe
            ? SafeUrl(value, name)
            : Uri.TryCreate(value, UriKind.Absolute, out _)
                ? value
                : throw new JsonException("Invalid URL for " + name + ".");
    }

    public static string RequiredUrl(JsonElement obj, string name, bool safe = true)
    {
        return OptionalUrl(obj, name, safe)
            ?? throw new JsonException("Missing required URL " + name + ".");
    }

    public static bool? OptionalBool(JsonElement obj, string name)
    {
        if (!obj.TryGetProperty(name, out var value))
        {
            return null;
        }

        if (value.ValueKind != JsonValueKind.True && value.ValueKind != JsonValueKind.False)
        {
            throw new JsonException("Expected " + name + " to be a boolean.");
        }

        return value.GetBoolean();
    }

    public static double? OptionalNumber(JsonElement obj, string name)
    {
        if (!obj.TryGetProperty(name, out var value))
        {
            return null;
        }

        if (value.ValueKind != JsonValueKind.Number)
        {
            throw new JsonException("Expected " + name + " to be a number.");
        }

        return value.GetDouble();
    }

    public static IReadOnlyList<string>? OptionalStringArray(
        JsonElement obj,
        string name,
        bool urls = false
    )
    {
        if (!obj.TryGetProperty(name, out var value))
        {
            return null;
        }

        if (value.ValueKind != JsonValueKind.Array)
        {
            throw new JsonException("Expected " + name + " to be an array.");
        }

        var result = new List<string>();
        foreach (var item in value.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.String)
            {
                throw new JsonException("Expected " + name + " items to be strings.");
            }

            var text = item.GetString()!;
            result.Add(urls ? SafeUrl(text, name) : text);
        }

        return result;
    }

    public static IReadOnlyList<string> RequiredStringArray(
        JsonElement obj,
        string name,
        bool urls = false
    )
    {
        return OptionalStringArray(obj, name, urls)
            ?? throw new JsonException("Missing required array " + name + ".");
    }

    public static void Set(JsonObject node, string name, string? value)
    {
        if (value != null)
        {
            node[name] = value;
        }
    }

    public static void Set(JsonObject node, string name, IReadOnlyList<string>? value)
    {
        if (value != null)
        {
            var array = new JsonArray();
            foreach (var item in value)
            {
                array.Add(item);
            }

            node[name] = array;
        }
    }

    public static void Set(JsonObject node, string name, bool? value)
    {
        if (value != null)
        {
            node[name] = value.Value;
        }
    }

    public static void Set(JsonObject node, string name, double? value)
    {
        if (value != null)
        {
            node[name] = value.Value;
        }
    }
}

/// <summary>OAuth 2.1 token response. Maps to <c>OAuthTokensSchema</c>.</summary>
public sealed class OAuthTokens
{
    /// <summary>Access token.</summary>
    public string AccessToken { get; set; } = string.Empty;

    /// <summary>OpenID Connect ID token.</summary>
    public string? IdToken { get; set; }

    /// <summary>Token type, such as <c>Bearer</c>.</summary>
    public string TokenType { get; set; } = string.Empty;

    /// <summary>Lifetime in seconds.</summary>
    public double? ExpiresIn { get; set; }

    /// <summary>Granted scope.</summary>
    public string? Scope { get; set; }

    /// <summary>Refresh token.</summary>
    public string? RefreshToken { get; set; }

    /// <summary>Issuer of the authorization server that issued the tokens.</summary>
    public string? Issuer { get; set; }

    /// <summary>URL of the authorization server that issued the tokens.</summary>
    public string? AuthorizationServer { get; set; }

    /// <summary>Token endpoint that issued the tokens.</summary>
    public string? TokenEndpoint { get; set; }

    /// <summary>Returns a shallow copy, like <c>{ ...tokens }</c>.</summary>
    public OAuthTokens Clone() => (OAuthTokens)MemberwiseClone();

    /// <summary>Reads a token response. Unknown properties are dropped.</summary>
    public static OAuthTokens FromJson(JsonElement element)
    {
        var obj = OAuthSchema.Object(element);
        return new OAuthTokens
        {
            AccessToken = OAuthSchema.RequiredString(obj, "access_token"),
            IdToken = OAuthSchema.OptionalString(obj, "id_token"),
            TokenType = OAuthSchema.RequiredString(obj, "token_type"),
            ExpiresIn = OAuthSchema.OptionalNumber(obj, "expires_in"),
            Scope = OAuthSchema.OptionalString(obj, "scope"),
            RefreshToken = OAuthSchema.OptionalString(obj, "refresh_token"),
            Issuer = OAuthSchema.OptionalUrl(obj, "issuer"),
            AuthorizationServer = OAuthSchema.OptionalUrl(obj, "authorization_server"),
            TokenEndpoint = OAuthSchema.OptionalUrl(obj, "token_endpoint"),
        };
    }

    /// <summary>Writes the token response as JSON.</summary>
    public JsonObject ToJson()
    {
        var node = new JsonObject
        {
            ["access_token"] = AccessToken,
            ["token_type"] = TokenType,
        };
        OAuthSchema.Set(node, "id_token", IdToken);
        OAuthSchema.Set(node, "expires_in", ExpiresIn);
        OAuthSchema.Set(node, "scope", Scope);
        OAuthSchema.Set(node, "refresh_token", RefreshToken);
        OAuthSchema.Set(node, "issuer", Issuer);
        OAuthSchema.Set(node, "authorization_server", AuthorizationServer);
        OAuthSchema.Set(node, "token_endpoint", TokenEndpoint);
        return node;
    }
}

/// <summary>OAuth 2.0 Protected Resource Metadata (RFC 9728). Maps to <c>OAuthProtectedResourceMetadataSchema</c>.</summary>
public sealed class OAuthProtectedResourceMetadata
{
    /// <summary>Resource identifier.</summary>
    public string Resource { get; set; } = string.Empty;

    /// <summary>Authorization servers that can issue tokens for the resource.</summary>
    public IReadOnlyList<string>? AuthorizationServers { get; set; }

    /// <summary>URL of the resource's JSON Web Key Set.</summary>
    public string? JwksUri { get; set; }

    /// <summary>Scopes the resource supports.</summary>
    public IReadOnlyList<string>? ScopesSupported { get; set; }

    /// <summary>Bearer token methods the resource supports.</summary>
    public IReadOnlyList<string>? BearerMethodsSupported { get; set; }

    /// <summary>Signing algorithms the resource supports.</summary>
    public IReadOnlyList<string>? ResourceSigningAlgValuesSupported { get; set; }

    /// <summary>Human-readable resource name.</summary>
    public string? ResourceName { get; set; }

    /// <summary>Resource documentation URL.</summary>
    public string? ResourceDocumentation { get; set; }

    /// <summary>Resource policy URL.</summary>
    public string? ResourcePolicyUri { get; set; }

    /// <summary>Resource terms of service URL.</summary>
    public string? ResourceTosUri { get; set; }

    /// <summary>Whether tokens are bound to client certificates.</summary>
    public bool? TlsClientCertificateBoundAccessTokens { get; set; }

    /// <summary>Authorization details types the resource supports.</summary>
    public IReadOnlyList<string>? AuthorizationDetailsTypesSupported { get; set; }

    /// <summary>DPoP signing algorithms the resource supports.</summary>
    public IReadOnlyList<string>? DpopSigningAlgValuesSupported { get; set; }

    /// <summary>Whether DPoP-bound tokens are required.</summary>
    public bool? DpopBoundAccessTokensRequired { get; set; }

    /// <summary>Reads protected resource metadata. Unknown properties are ignored.</summary>
    public static OAuthProtectedResourceMetadata FromJson(JsonElement element)
    {
        var obj = OAuthSchema.Object(element);
        return new OAuthProtectedResourceMetadata
        {
            Resource = OAuthSchema.RequiredUrl(obj, "resource", safe: false),
            AuthorizationServers = OAuthSchema.OptionalStringArray(
                obj,
                "authorization_servers",
                urls: true
            ),
            JwksUri = OAuthSchema.OptionalUrl(obj, "jwks_uri", safe: false),
            ScopesSupported = OAuthSchema.OptionalStringArray(obj, "scopes_supported"),
            BearerMethodsSupported = OAuthSchema.OptionalStringArray(
                obj,
                "bearer_methods_supported"
            ),
            ResourceSigningAlgValuesSupported = OAuthSchema.OptionalStringArray(
                obj,
                "resource_signing_alg_values_supported"
            ),
            ResourceName = OAuthSchema.OptionalString(obj, "resource_name"),
            ResourceDocumentation = OAuthSchema.OptionalString(obj, "resource_documentation"),
            ResourcePolicyUri = OAuthSchema.OptionalUrl(obj, "resource_policy_uri", safe: false),
            ResourceTosUri = OAuthSchema.OptionalUrl(obj, "resource_tos_uri", safe: false),
            TlsClientCertificateBoundAccessTokens = OAuthSchema.OptionalBool(
                obj,
                "tls_client_certificate_bound_access_tokens"
            ),
            AuthorizationDetailsTypesSupported = OAuthSchema.OptionalStringArray(
                obj,
                "authorization_details_types_supported"
            ),
            DpopSigningAlgValuesSupported = OAuthSchema.OptionalStringArray(
                obj,
                "dpop_signing_alg_values_supported"
            ),
            DpopBoundAccessTokensRequired = OAuthSchema.OptionalBool(
                obj,
                "dpop_bound_access_tokens_required"
            ),
        };
    }
}

/// <summary>
/// Authorization server metadata, either <see cref="OAuthMetadata"/> or <see cref="OpenIdProviderDiscoveryMetadata"/>.
/// Maps to <c>AuthorizationServerMetadata</c>.
/// </summary>
public abstract class AuthorizationServerMetadata
{
    /// <summary>Issuer identifier.</summary>
    public string Issuer { get; set; } = string.Empty;

    /// <summary>Authorization endpoint.</summary>
    public string AuthorizationEndpoint { get; set; } = string.Empty;

    /// <summary>Token endpoint.</summary>
    public string TokenEndpoint { get; set; } = string.Empty;

    /// <summary>Dynamic client registration endpoint.</summary>
    public string? RegistrationEndpoint { get; set; }

    /// <summary>Whether the server returns <c>iss</c> in authorization responses.</summary>
    public bool? AuthorizationResponseIssParameterSupported { get; set; }

    /// <summary>Whether the server supports client ID metadata documents.</summary>
    public bool? ClientIdMetadataDocumentSupported { get; set; }

    /// <summary>Scopes the server supports.</summary>
    public IReadOnlyList<string>? ScopesSupported { get; set; }

    /// <summary>Response types the server supports.</summary>
    public IReadOnlyList<string> ResponseTypesSupported { get; set; } = [];

    /// <summary>Grant types the server supports.</summary>
    public IReadOnlyList<string>? GrantTypesSupported { get; set; }

    /// <summary>PKCE code challenge methods the server supports.</summary>
    public IReadOnlyList<string>? CodeChallengeMethodsSupported { get; set; }

    /// <summary>Client authentication methods of the token endpoint.</summary>
    public IReadOnlyList<string>? TokenEndpointAuthMethodsSupported { get; set; }

    internal void ReadCommon(JsonElement obj)
    {
        Issuer = OAuthSchema.RequiredString(obj, "issuer");
        AuthorizationEndpoint = OAuthSchema.RequiredUrl(obj, "authorization_endpoint");
        TokenEndpoint = OAuthSchema.RequiredUrl(obj, "token_endpoint");
        RegistrationEndpoint = OAuthSchema.OptionalUrl(obj, "registration_endpoint");
        AuthorizationResponseIssParameterSupported = OAuthSchema.OptionalBool(
            obj,
            "authorization_response_iss_parameter_supported"
        );
        ClientIdMetadataDocumentSupported = OAuthSchema.OptionalBool(
            obj,
            "client_id_metadata_document_supported"
        );
        ScopesSupported = OAuthSchema.OptionalStringArray(obj, "scopes_supported");
        ResponseTypesSupported = OAuthSchema.RequiredStringArray(obj, "response_types_supported");
        GrantTypesSupported = OAuthSchema.OptionalStringArray(obj, "grant_types_supported");
        CodeChallengeMethodsSupported = OAuthSchema.OptionalStringArray(
            obj,
            "code_challenge_methods_supported"
        );
        TokenEndpointAuthMethodsSupported = OAuthSchema.OptionalStringArray(
            obj,
            "token_endpoint_auth_methods_supported"
        );
    }
}

/// <summary>OAuth 2.0 authorization server metadata (RFC 8414). Maps to <c>OAuthMetadataSchema</c>.</summary>
public sealed class OAuthMetadata : AuthorizationServerMetadata
{
    /// <summary>Signing algorithms for token endpoint client authentication.</summary>
    public IReadOnlyList<string>? TokenEndpointAuthSigningAlgValuesSupported { get; set; }

    /// <summary>Reads OAuth authorization server metadata. Unknown properties are ignored.</summary>
    public static OAuthMetadata FromJson(JsonElement element)
    {
        var obj = OAuthSchema.Object(element);
        var metadata = new OAuthMetadata
        {
            TokenEndpointAuthSigningAlgValuesSupported = OAuthSchema.OptionalStringArray(
                obj,
                "token_endpoint_auth_signing_alg_values_supported"
            ),
        };
        metadata.ReadCommon(obj);
        return metadata;
    }
}

/// <summary>
/// OpenID Connect Discovery 1.0 provider metadata, which may include the OAuth 2.0 <c>code_challenge_methods_supported</c> field.
/// Maps to <c>OpenIdProviderDiscoveryMetadataSchema</c>.
/// </summary>
public sealed class OpenIdProviderDiscoveryMetadata : AuthorizationServerMetadata
{
    /// <summary>UserInfo endpoint.</summary>
    public string? UserinfoEndpoint { get; set; }

    /// <summary>JSON Web Key Set URL.</summary>
    public string JwksUri { get; set; } = string.Empty;

    /// <summary>Subject identifier types the provider supports.</summary>
    public IReadOnlyList<string> SubjectTypesSupported { get; set; } = [];

    /// <summary>ID token signing algorithms the provider supports.</summary>
    public IReadOnlyList<string> IdTokenSigningAlgValuesSupported { get; set; } = [];

    /// <summary>Claims the provider supports.</summary>
    public IReadOnlyList<string>? ClaimsSupported { get; set; }

    /// <summary>Reads OpenID Connect provider metadata. Unknown properties are ignored.</summary>
    public static OpenIdProviderDiscoveryMetadata FromJson(JsonElement element)
    {
        var obj = OAuthSchema.Object(element);
        var metadata = new OpenIdProviderDiscoveryMetadata
        {
            UserinfoEndpoint = OAuthSchema.OptionalUrl(obj, "userinfo_endpoint"),
            JwksUri = OAuthSchema.RequiredUrl(obj, "jwks_uri"),
            SubjectTypesSupported = OAuthSchema.RequiredStringArray(
                obj,
                "subject_types_supported"
            ),
            IdTokenSigningAlgValuesSupported = OAuthSchema.RequiredStringArray(
                obj,
                "id_token_signing_alg_values_supported"
            ),
            ClaimsSupported = OAuthSchema.OptionalStringArray(obj, "claims_supported"),
        };
        metadata.ReadCommon(obj);
        return metadata;
    }
}

/// <summary>OAuth client credentials. Maps to <c>OAuthClientInformationSchema</c>.</summary>
public class OAuthClientInformation
{
    /// <summary>Client identifier.</summary>
    public string ClientId { get; set; } = string.Empty;

    /// <summary>Client secret.</summary>
    public string? ClientSecret { get; set; }

    /// <summary>When the client ID was issued, in seconds since the epoch.</summary>
    public double? ClientIdIssuedAt { get; set; }

    /// <summary>When the client secret expires, in seconds since the epoch.</summary>
    public double? ClientSecretExpiresAt { get; set; }

    /// <summary>Issuer the credentials are bound to.</summary>
    public string? Issuer { get; set; }

    /// <summary>Authorization server URL the credentials are bound to.</summary>
    public string? AuthorizationServer { get; set; }

    /// <summary>Token endpoint the credentials are bound to.</summary>
    public string? TokenEndpoint { get; set; }

    /// <summary>Returns a shallow copy, like <c>{ ...clientInformation }</c>.</summary>
    public OAuthClientInformation Clone() => (OAuthClientInformation)MemberwiseClone();

    /// <summary>Reads client information. Unknown properties are dropped.</summary>
    public static OAuthClientInformation FromJson(JsonElement element)
    {
        var information = new OAuthClientInformation();
        information.ReadInformation(OAuthSchema.Object(element));
        return information;
    }

    /// <summary>Writes the client information as JSON.</summary>
    public virtual JsonObject ToJson()
    {
        var node = new JsonObject { ["client_id"] = ClientId };
        OAuthSchema.Set(node, "client_secret", ClientSecret);
        OAuthSchema.Set(node, "client_id_issued_at", ClientIdIssuedAt);
        OAuthSchema.Set(node, "client_secret_expires_at", ClientSecretExpiresAt);
        OAuthSchema.Set(node, "issuer", Issuer);
        OAuthSchema.Set(node, "authorization_server", AuthorizationServer);
        OAuthSchema.Set(node, "token_endpoint", TokenEndpoint);
        return node;
    }

    internal void ReadInformation(JsonElement obj)
    {
        ClientId = OAuthSchema.RequiredString(obj, "client_id");
        ClientSecret = OAuthSchema.OptionalString(obj, "client_secret");
        ClientIdIssuedAt = OAuthSchema.OptionalNumber(obj, "client_id_issued_at");
        ClientSecretExpiresAt = OAuthSchema.OptionalNumber(obj, "client_secret_expires_at");
        Issuer = OAuthSchema.OptionalUrl(obj, "issuer");
        AuthorizationServer = OAuthSchema.OptionalUrl(obj, "authorization_server");
        TokenEndpoint = OAuthSchema.OptionalUrl(obj, "token_endpoint");
    }
}

/// <summary>OAuth client metadata for dynamic registration (RFC 7591). Maps to <c>OAuthClientMetadataSchema</c>.</summary>
public class OAuthClientMetadata
{
    /// <summary>Redirect URIs.</summary>
    public IReadOnlyList<string> RedirectUris { get; set; } = [];

    /// <summary><c>native</c> or <c>web</c>.</summary>
    public string? ApplicationType { get; set; }

    /// <summary>Client authentication method of the token endpoint.</summary>
    public string? TokenEndpointAuthMethod { get; set; }

    /// <summary>Grant types the client uses.</summary>
    public IReadOnlyList<string>? GrantTypes { get; set; }

    /// <summary>Response types the client uses.</summary>
    public IReadOnlyList<string>? ResponseTypes { get; set; }

    /// <summary>Client name.</summary>
    public string? ClientName { get; set; }

    /// <summary>Client home page URL.</summary>
    public string? ClientUri { get; set; }

    /// <summary>Client logo URL.</summary>
    public string? LogoUri { get; set; }

    /// <summary>Space-separated scopes.</summary>
    public string? Scope { get; set; }

    /// <summary>Contact addresses.</summary>
    public IReadOnlyList<string>? Contacts { get; set; }

    /// <summary>Terms of service URL.</summary>
    public string? TosUri { get; set; }

    /// <summary>Privacy policy URL.</summary>
    public string? PolicyUri { get; set; }

    /// <summary>JSON Web Key Set URL.</summary>
    public string? JwksUri { get; set; }

    /// <summary>Inline JSON Web Key Set.</summary>
    public JsonElement? Jwks { get; set; }

    /// <summary>Software identifier.</summary>
    public string? SoftwareId { get; set; }

    /// <summary>Software version.</summary>
    public string? SoftwareVersion { get; set; }

    /// <summary>Software statement.</summary>
    public string? SoftwareStatement { get; set; }

    /// <summary>Returns a shallow copy, like <c>{ ...clientMetadata }</c>.</summary>
    public OAuthClientMetadata Clone() => (OAuthClientMetadata)MemberwiseClone();

    /// <summary>Reads client metadata. Unknown properties are dropped.</summary>
    public static OAuthClientMetadata FromJson(JsonElement element)
    {
        var metadata = new OAuthClientMetadata();
        metadata.ReadMetadata(OAuthSchema.Object(element));
        return metadata;
    }

    /// <summary>Writes the client metadata as JSON.</summary>
    public virtual JsonObject ToJson()
    {
        var node = new JsonObject();
        WriteMetadata(node);
        return node;
    }

    internal void WriteMetadata(JsonObject node)
    {
        OAuthSchema.Set(node, "redirect_uris", RedirectUris);
        OAuthSchema.Set(node, "application_type", ApplicationType);
        OAuthSchema.Set(node, "token_endpoint_auth_method", TokenEndpointAuthMethod);
        OAuthSchema.Set(node, "grant_types", GrantTypes);
        OAuthSchema.Set(node, "response_types", ResponseTypes);
        OAuthSchema.Set(node, "client_name", ClientName);
        OAuthSchema.Set(node, "client_uri", ClientUri);
        OAuthSchema.Set(node, "logo_uri", LogoUri);
        OAuthSchema.Set(node, "scope", Scope);
        OAuthSchema.Set(node, "contacts", Contacts);
        OAuthSchema.Set(node, "tos_uri", TosUri);
        OAuthSchema.Set(node, "policy_uri", PolicyUri);
        OAuthSchema.Set(node, "jwks_uri", JwksUri);
        if (Jwks != null)
        {
            node["jwks"] = JsonNode.Parse(Jwks.Value.GetRawText());
        }

        OAuthSchema.Set(node, "software_id", SoftwareId);
        OAuthSchema.Set(node, "software_version", SoftwareVersion);
        OAuthSchema.Set(node, "software_statement", SoftwareStatement);
    }

    internal void ReadMetadata(JsonElement obj)
    {
        RedirectUris = OAuthSchema.RequiredStringArray(obj, "redirect_uris", urls: true);
        ApplicationType = OAuthSchema.OptionalString(obj, "application_type");
        if (ApplicationType != null && ApplicationType != "native" && ApplicationType != "web")
        {
            throw new JsonException("application_type must be native or web.");
        }

        TokenEndpointAuthMethod = OAuthSchema.OptionalString(obj, "token_endpoint_auth_method");
        GrantTypes = OAuthSchema.OptionalStringArray(obj, "grant_types");
        ResponseTypes = OAuthSchema.OptionalStringArray(obj, "response_types");
        ClientName = OAuthSchema.OptionalString(obj, "client_name");
        ClientUri = OAuthSchema.OptionalUrl(obj, "client_uri");
        LogoUri = OAuthSchema.OptionalUrl(obj, "logo_uri");
        Scope = OAuthSchema.OptionalString(obj, "scope");
        Contacts = OAuthSchema.OptionalStringArray(obj, "contacts");
        TosUri = OAuthSchema.OptionalUrl(obj, "tos_uri");
        PolicyUri = OAuthSchema.OptionalString(obj, "policy_uri");
        JwksUri = OAuthSchema.OptionalUrl(obj, "jwks_uri");
        Jwks = obj.TryGetProperty("jwks", out var jwks) ? jwks.Clone() : null;
        SoftwareId = OAuthSchema.OptionalString(obj, "software_id");
        SoftwareVersion = OAuthSchema.OptionalString(obj, "software_version");
        SoftwareStatement = OAuthSchema.OptionalString(obj, "software_statement");
    }
}

/// <summary>Client credentials together with the client metadata they were registered with. Maps to <c>OAuthClientInformationFullSchema</c>.</summary>
public sealed class OAuthClientInformationFull : OAuthClientInformation
{
    /// <summary>The registered client metadata.</summary>
    public OAuthClientMetadata Metadata { get; set; } = new OAuthClientMetadata();

    /// <summary>Reads a registration response. Unknown properties are dropped.</summary>
    public static new OAuthClientInformationFull FromJson(JsonElement element)
    {
        var obj = OAuthSchema.Object(element);
        var full = new OAuthClientInformationFull();
        full.Metadata.ReadMetadata(obj);
        full.ReadInformation(obj);
        return full;
    }

    /// <summary>Writes the credentials and the client metadata as one JSON object.</summary>
    public override JsonObject ToJson()
    {
        var node = Metadata.ToJson();
        var information = base.ToJson();
        foreach (var property in information.ToList())
        {
            information.Remove(property.Key);
            node[property.Key] = property.Value;
        }

        return node;
    }
}

/// <summary>OAuth 2.0 error response. Maps to <c>OAuthErrorResponseSchema</c>.</summary>
internal sealed class OAuthErrorResponse
{
    public string Error { get; set; } = string.Empty;

    public string? ErrorDescription { get; set; }

    public string? ErrorUri { get; set; }

    public static OAuthErrorResponse FromJson(JsonElement element)
    {
        var obj = OAuthSchema.Object(element);
        return new OAuthErrorResponse
        {
            Error = OAuthSchema.RequiredString(obj, "error"),
            ErrorDescription = OAuthSchema.OptionalString(obj, "error_description"),
            ErrorUri = OAuthSchema.OptionalString(obj, "error_uri"),
        };
    }
}
