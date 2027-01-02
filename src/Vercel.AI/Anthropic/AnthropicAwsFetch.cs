// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Anthropic;

/// <summary>AWS credentials used to sign Claude Platform requests.</summary>
public sealed class AnthropicAwsCredentials
{
    /// <summary>Creates credentials.</summary>
    public AnthropicAwsCredentials(
        string region,
        string accessKeyId,
        string secretAccessKey,
        string? sessionToken = null
    )
    {
        Region = region ?? string.Empty;
        AccessKeyId = accessKeyId ?? string.Empty;
        SecretAccessKey = secretAccessKey ?? string.Empty;
        SessionToken = sessionToken;
    }

    /// <summary>AWS region.</summary>
    public string Region { get; }

    /// <summary>Access key id.</summary>
    public string AccessKeyId { get; }

    /// <summary>Secret access key.</summary>
    public string SecretAccessKey { get; }

    /// <summary>Optional session token.</summary>
    public string? SessionToken { get; }
}

/// <summary>A request after the Claude Platform fetch wrapper has applied user-agent and SigV4.</summary>
public sealed class AnthropicAwsPreparedCall
{
    /// <summary>Creates a prepared call.</summary>
    public AnthropicAwsPreparedCall(
        string method,
        string url,
        string? body,
        IReadOnlyDictionary<string, string> headers,
        bool signed
    )
    {
        Method = method;
        Url = url;
        Body = body;
        Headers = headers;
        Signed = signed;
    }

    /// <summary>HTTP method.</summary>
    public string Method { get; }

    /// <summary>Request URL.</summary>
    public string Url { get; }

    /// <summary>Body. Unchanged when the caller passed a string.</summary>
    public string? Body { get; }

    /// <summary>Lower-case headers, including signing headers when <see cref="Signed"/> is true.</summary>
    public IReadOnlyDictionary<string, string> Headers { get; }

    /// <summary>True when the body was signed.</summary>
    public bool Signed { get; }
}

/// <summary>
/// Claude Platform on AWS fetch behavior. GET and POST requests without a body skip signing.
/// POST bodies are signed for service <c>aws-external-anthropic</c>.
/// </summary>
public static class AnthropicAwsFetch
{
    /// <summary>
    /// The suffix of this package in the user agent. Every AWS request appends it, and the runtime user agent, to a
    /// configured <c>user-agent</c>.
    /// </summary>
    public static readonly string UserAgent = "ai-sdk-anthropic-aws/" + AiSdkVersion.Version;

    /// <summary>SigV4 service name.</summary>
    public const string Service = "aws-external-anthropic";

    /// <summary>
    /// Prepares a call. Non-POST requests and POST requests without a body are not signed.
    /// String bodies are left unchanged. Byte bodies are decoded as UTF-8. Other objects are JSON.
    /// </summary>
    public static AnthropicAwsPreparedCall Prepare(
        string url,
        string? method,
        string? body,
        byte[]? binaryBody,
        JsonNode? objectBody,
        IReadOnlyDictionary<string, string?>? headers,
        IReadOnlyDictionary<string, string?>? requestHeaders,
        AnthropicAwsCredentials credentials,
        DateTimeOffset? utcNow = null
    )
    {
        var verb = string.IsNullOrEmpty(method) ? "GET" : method!.ToUpperInvariant();
        var merged = Merge(headers, requestHeaders);
        string? text = body;
        if (text == null && binaryBody != null)
        {
            text = Encoding.UTF8.GetString(binaryBody);
        }
        else if (text == null && objectBody != null)
        {
            text = objectBody.StringifyJson();
        }

        merged = ProviderValues.WithUserAgentSuffix(
            merged!,
            UserAgent,
            ApiCall.GetRuntimeEnvironmentUserAgent()
        );
        if (verb != "POST" || string.IsNullOrEmpty(text))
        {
            return new AnthropicAwsPreparedCall(verb, url, text, merged, false);
        }

        Sign(
            url,
            verb,
            Encoding.UTF8.GetBytes(text),
            merged,
            credentials,
            utcNow ?? DateTimeOffset.UtcNow
        );
        return new AnthropicAwsPreparedCall(verb, url, text, merged, true);
    }

    // Signs an outgoing request with the exact bytes of its body, and adds only the signing headers.
    internal static void SignRequest(
        HttpRequestMessage request,
        byte[] body,
        AnthropicAwsCredentials credentials,
        DateTimeOffset utcNow
    )
    {
        request.Headers.Remove("authorization");
        request.Headers.Remove("x-amz-date");
        request.Headers.Remove("x-amz-security-token");
        var headers = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var header in request.Headers)
        {
            var name = header.Key.ToLowerInvariant();
            var value = string.Join(", ", header.Value);
            // As aws4fetch, these are never signed: the transport can rewrite them on the way out.
            if (
                value.Length > 0
                && name
                    is not (
                        "user-agent"
                        or "connection"
                        or "expect"
                        or "range"
                        or "x-amzn-trace-id"
                    )
            )
            {
                headers[name] = value;
            }
        }

        Sign(
            request.RequestUri!.AbsoluteUri,
            request.Method.Method,
            body,
            headers,
            credentials,
            utcNow
        );
        // As aws4fetch behind fetch, the URL's host is signed and sent, whatever Host the caller set.
        request.Headers.Host = headers["host"];
        request.Headers.TryAddWithoutValidation("authorization", headers["authorization"]);
        request.Headers.TryAddWithoutValidation("x-amz-date", headers["x-amz-date"]);
        if (headers.TryGetValue("x-amz-security-token", out var token))
        {
            request.Headers.TryAddWithoutValidation("x-amz-security-token", token);
        }
    }

    /// <summary>
    /// Adds <c>x-api-key</c> and the AWS user-agent suffix without signing.
    /// The API key replaces any caller-supplied <c>x-api-key</c>.
    /// </summary>
    public static AnthropicAwsPreparedCall PrepareApiKey(
        string apiKey,
        string url,
        string? method,
        string? body,
        IReadOnlyDictionary<string, string?>? headers
    )
    {
        var merged = new Dictionary<string, string>(StringComparer.Ordinal);
        Copy(merged, headers);
        merged = ProviderValues.WithUserAgentSuffix(
            merged!,
            UserAgent,
            ApiCall.GetRuntimeEnvironmentUserAgent()
        );
        merged["x-api-key"] = apiKey ?? string.Empty;
        return new AnthropicAwsPreparedCall(method ?? string.Empty, url, body, merged, false);
    }

    private static Dictionary<string, string> Merge(
        IReadOnlyDictionary<string, string?>? headers,
        IReadOnlyDictionary<string, string?>? requestHeaders
    )
    {
        var merged = new Dictionary<string, string>(StringComparer.Ordinal);
        Copy(merged, requestHeaders);
        Copy(merged, headers);
        return merged;
    }

    private static void Copy(
        Dictionary<string, string> target,
        IReadOnlyDictionary<string, string?>? headers
    )
    {
        if (headers == null)
        {
            return;
        }

        foreach (var pair in headers)
        {
            if (string.IsNullOrEmpty(pair.Key) || pair.Value == null || pair.Value.Length == 0)
            {
                continue;
            }

            target[pair.Key.ToLowerInvariant()] = pair.Value;
        }
    }

    private static void Sign(
        string url,
        string method,
        byte[] body,
        Dictionary<string, string> headers,
        AnthropicAwsCredentials credentials,
        DateTimeOffset utcNow
    )
    {
        var uri = new Uri(url);
        var amzDate = utcNow.UtcDateTime.ToString(
            "yyyyMMdd'T'HHmmss'Z'",
            CultureInfo.InvariantCulture
        );
        var dateStamp = utcNow.UtcDateTime.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
        headers["host"] = uri.IsDefaultPort
            ? uri.Host
            : uri.Host + ":" + uri.Port.ToString(CultureInfo.InvariantCulture);
        headers["x-amz-date"] = amzDate;
        if (!string.IsNullOrEmpty(credentials.SessionToken))
        {
            headers["x-amz-security-token"] = credentials.SessionToken!;
        }

        var payloadHash = Hex(Sha256(body));
        var names = new List<string>(headers.Keys);
        names.Sort(StringComparer.Ordinal);
        var canonicalHeaders = new StringBuilder();
        var signed = new StringBuilder();
        foreach (var name in names)
        {
            if (!IsAscii(headers[name]))
            {
                continue;
            }

            canonicalHeaders.Append(name).Append(':').Append(headers[name].Trim()).Append('\n');
            if (signed.Length > 0)
            {
                signed.Append(';');
            }

            signed.Append(name);
        }

        var path = string.IsNullOrEmpty(uri.AbsolutePath) ? "/" : uri.AbsolutePath;
        var canonical =
            method
            + "\n"
            + path
            + "\n"
            + uri.Query.TrimStart('?')
            + "\n"
            + canonicalHeaders
            + "\n"
            + signed
            + "\n"
            + payloadHash;
        var scope = dateStamp + "/" + credentials.Region + "/" + Service + "/aws4_request";
        var stringToSign =
            "AWS4-HMAC-SHA256\n"
            + amzDate
            + "\n"
            + scope
            + "\n"
            + Hex(Sha256(Encoding.UTF8.GetBytes(canonical)));
        var key = Hmac(
            Hmac(
                Hmac(
                    Hmac(Encoding.UTF8.GetBytes("AWS4" + credentials.SecretAccessKey), dateStamp),
                    credentials.Region
                ),
                Service
            ),
            "aws4_request"
        );
        var signature = Hex(Hmac(key, stringToSign));
        headers["authorization"] =
            "AWS4-HMAC-SHA256 Credential="
            + credentials.AccessKeyId
            + "/"
            + scope
            + ", SignedHeaders="
            + signed
            + ", Signature="
            + signature;
    }

    // SigV4 header values must be ASCII. Other values are sent but left out of the signature.
    private static bool IsAscii(string value)
    {
        foreach (var c in value)
        {
            if (c > 0x7F)
            {
                return false;
            }
        }

        return true;
    }

    private static byte[] Sha256(byte[] data)
    {
        using (var sha = SHA256.Create())
        {
            return sha.ComputeHash(data);
        }
    }

    private static byte[] Hmac(byte[] key, string data)
    {
        using (var hmac = new HMACSHA256(key))
        {
            return hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
        }
    }

    private static string Hex(byte[] data)
    {
        var builder = new StringBuilder(data.Length * 2);
        foreach (var value in data)
        {
            builder.Append(value.ToString("x2", CultureInfo.InvariantCulture));
        }

        return builder.ToString();
    }
}

/// <summary>
/// API-key fetch wrapper. The transport is read when the call is sent, not when the wrapper is created.
/// </summary>
public sealed class AnthropicAwsApiKeyFetch
{
    private readonly string? _apiKey;
    private readonly Resolvable<string>? _resolvableApiKey;

    /// <summary>Creates a wrapper for the static <paramref name="apiKey"/>.</summary>
    public AnthropicAwsApiKeyFetch(string apiKey)
    {
        _apiKey = apiKey ?? string.Empty;
    }

    /// <summary>
    /// Creates a wrapper for an API key that is resolved before each request and must resolve to a non-empty key when it is a callback or a task.
    /// </summary>
    public AnthropicAwsApiKeyFetch(Resolvable<string> apiKey)
    {
        _resolvableApiKey = apiKey ?? throw new ArgumentNullException(nameof(apiKey));
    }

    /// <summary>Optional transport. When unset, the prepared call is returned directly.</summary>
    public Func<AnthropicAwsPreparedCall, AnthropicAwsPreparedCall>? Transport { get; set; }

    /// <summary>
    /// Resolves the API key, applies it and the user-agent, then invokes <see cref="Transport"/> if one is set.
    /// A callback or task that resolves to an empty key throws.
    /// </summary>
    public async Task<AnthropicAwsPreparedCall> SendAsync(
        string url,
        string? method,
        string? body,
        IReadOnlyDictionary<string, string?>? headers,
        CancellationToken cancellationToken = default
    )
    {
        var apiKey = _apiKey;
        if (_resolvableApiKey is not null)
        {
            apiKey = await _resolvableApiKey.ResolveAsync(cancellationToken).ConfigureAwait(false);
            if (_resolvableApiKey.IsDynamic)
            {
                apiKey = apiKey?.Trim();
                if (string.IsNullOrEmpty(apiKey))
                {
                    throw new LoadAPIKeyError("Anthropic AWS API key must be a non-empty string.");
                }
            }
        }

        return Send(url, method, body, headers, apiKey ?? string.Empty);
    }

    /// <summary>Applies the static API key and user-agent, then invokes <see cref="Transport"/> if one is set.</summary>
    public AnthropicAwsPreparedCall Send(
        string url,
        string? method,
        string? body,
        IReadOnlyDictionary<string, string?>? headers
    )
    {
        if (_resolvableApiKey is not null)
        {
            throw new InvalidOperationException(
                "Use SendAsync for an API key that is resolved per request."
            );
        }

        return Send(url, method, body, headers, _apiKey!);
    }

    private AnthropicAwsPreparedCall Send(
        string url,
        string? method,
        string? body,
        IReadOnlyDictionary<string, string?>? headers,
        string apiKey
    )
    {
        var prepared = AnthropicAwsFetch.PrepareApiKey(apiKey, url, method, body, headers);
        var transport = Transport;
        return transport == null ? prepared : transport(prepared);
    }
}
