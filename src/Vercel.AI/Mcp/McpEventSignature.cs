// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Mcp;

/// <summary>Standard Webhooks v1 signing of MCP event deliveries. Maps to <c>mcp-event-signature.ts</c>.</summary>
public static class McpEventSignature
{
    private static readonly Regex Timestamp = new(
        @"^[0-9]+\z",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1)
    );

    private static readonly Regex Base64Body = new(
        @"^[A-Za-z0-9+/]+={0,2}\z",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1)
    );

    /// <summary>Creates a signing secret: <c>whsec_</c> and 32 random bytes in base64. Maps to <c>createMCPEventSecret</c>.</summary>
    public static string CreateMcpEventSecret()
    {
        var bytes = new byte[32];
        using var random = RandomNumberGenerator.Create();
        random.GetBytes(bytes);
        return "whsec_" + Convert.ToBase64String(bytes);
    }

    /// <summary>Decodes a signing secret into its 24 to 64 random bytes. Maps to <c>decodeMCPEventSecret</c>.</summary>
    public static byte[] DecodeMcpEventSecret(string secret)
    {
        var encoded = secret.Length >= 6 ? secret.Substring(6) : string.Empty;
        if (!secret.StartsWith("whsec_", StringComparison.Ordinal) || !Base64Body.IsMatch(encoded))
        {
            throw new MCPClientError("Invalid MCP event signing secret");
        }

        byte[] bytes;
        try
        {
            bytes = ByteEncoding.FromBase64(encoded);
        }
        catch (FormatException error)
        {
            throw new MCPClientError("Invalid MCP event signing secret", cause: error);
        }

        if (bytes.Length < 24 || bytes.Length > 64)
        {
            throw new MCPClientError("MCP event signing secrets must contain 24–64 random bytes");
        }

        return bytes;
    }

    /// <summary>Authenticates the exact body bytes of a delivery. Maps to <c>verifyMCPEventSignature</c>.</summary>
    public static bool VerifyMcpEventSignature(
        HttpHeaders headers,
        byte[] body,
        string secret,
        DateTimeOffset? now = null
    )
    {
        var id = FirstValue(headers, "webhook-id");
        var timestamp = FirstValue(headers, "webhook-timestamp");
        var signatures = FirstValue(headers, "webhook-signature");
        if (
            string.IsNullOrEmpty(id)
            || string.IsNullOrEmpty(timestamp)
            || string.IsNullOrEmpty(signatures)
            || !Timestamp.IsMatch(timestamp!)
            || !double.TryParse(
                timestamp,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out var seconds
            )
            || Math.Abs((now ?? DateTimeOffset.UtcNow).ToUnixTimeMilliseconds() / 1000.0 - seconds)
                > 300
        )
        {
            return false;
        }

        var key = DecodeMcpEventSecret(secret);
        var prefix = Encoding.UTF8.GetBytes(id + "." + timestamp + ".");
        var message = new byte[prefix.Length + body.Length];
        Buffer.BlockCopy(prefix, 0, message, 0, prefix.Length);
        Buffer.BlockCopy(body, 0, message, prefix.Length, body.Length);
        byte[] expected;
        using (var hmac = new HMACSHA256(key))
        {
            expected = hmac.ComputeHash(message);
        }

        foreach (var signature in signatures!.Split(' '))
        {
            var parts = signature.Split(',');
            if (parts.Length < 2 || parts[0] != "v1" || parts[1].Length == 0)
            {
                continue;
            }

            try
            {
                if (FixedTimeEquals(expected, ByteEncoding.FromBase64(parts[1])))
                {
                    return true;
                }
            }
            catch (FormatException)
            {
                // A malformed signature must not hide another valid rotation signature.
            }
        }

        return false;
    }

    private static string? FirstValue(HttpHeaders headers, string name) =>
        headers.TryGetValues(name, out var values) ? string.Join(" ", values) : null;

    private static bool FixedTimeEquals(byte[] left, byte[] right)
    {
        var difference = left.Length ^ right.Length;
        for (var i = 0; i < left.Length && i < right.Length; i++)
        {
            difference |= left[i] ^ right[i];
        }

        return difference == 0;
    }
}
