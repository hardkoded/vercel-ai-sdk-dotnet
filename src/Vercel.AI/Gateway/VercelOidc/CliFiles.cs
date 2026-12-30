// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Gateway.VercelCliConfig;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Gateway.VercelOidc;

/// <summary>The login in the Vercel CLI <c>auth.json</c>.</summary>
internal sealed class AuthConfig
{
    public string? Token { get; set; }

    public double? ExpiresAt { get; set; }

    public string? RefreshToken { get; set; }
}

/// <summary>
/// Maps to <c>cli-files.ts</c> in <c>@vercel/oidc</c>: the CLI's <c>auth.json</c> and <c>config.json</c>, read as plain
/// JSON. Only the fields this package reads are checked.
/// </summary>
internal static class CliFiles
{
    private const string DefaultCredStorage = "file";
    private const string TokenStorageEnvironmentVariable = "VERCEL_TOKEN_STORAGE";

    private static readonly string[] CredStorageValues = ["auto", "file", "keyring"];

    /// <summary>The login in <c>auth.json</c>, or null when it is missing, unreadable or a field has the wrong type.</summary>
    public static AuthConfig? TryReadAuthConfig(string configDir)
    {
        try
        {
            if (ReadJsonFile(Path.Combine(configDir, "auth.json")) is not JsonObject value)
            {
                return null;
            }

            var authConfig = new AuthConfig();
            if (value.TryGetPropertyValue("token", out var token))
            {
                if (token is not JsonValue text || !text.TryGetValue<string>(out var t))
                {
                    return null;
                }

                authConfig.Token = t;
            }

            if (value.TryGetPropertyValue("refreshToken", out var refreshToken))
            {
                if (refreshToken is not JsonValue text || !text.TryGetValue<string>(out var r))
                {
                    return null;
                }

                authConfig.RefreshToken = r;
            }

            if (value.TryGetPropertyValue("expiresAt", out var expiresAt))
            {
                if (
                    expiresAt is not JsonValue number
                    || !number.TryGetValue<double>(out var e)
                    || !IsFinite(e)
                )
                {
                    return null;
                }

                authConfig.ExpiresAt = e;
            }

            return authConfig;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return null;
        }
    }

    /// <summary>Replaces <c>auth.json</c> with the login, readable by its owner only.</summary>
    public static void WriteAuthConfig(string configDir, AuthConfig authConfig)
    {
        // JSON.parse reads a number too large for a double as Infinity, which cannot be written back.
        if (authConfig.ExpiresAt is { } expiry && !IsFinite(expiry))
        {
            throw new InvalidDataException("The login to save has a field of the wrong type.");
        }

        var content = new JsonObject();
        if (authConfig.Token is not null)
        {
            content["token"] = authConfig.Token;
        }

        if (authConfig.RefreshToken is not null)
        {
            content["refreshToken"] = authConfig.RefreshToken;
        }

        if (authConfig.ExpiresAt is not null)
        {
            content["expiresAt"] = authConfig.ExpiresAt;
        }

        if (!Directory.Exists(configDir))
        {
            Directory.CreateDirectory(configDir);
            FileModes.RestrictDirectory(configDir);
        }

        var json = content.StringifyJson(new JsonSerializerOptions { WriteIndented = true });
        FileModes.WriteRestricted(
            Path.Combine(configDir, "auth.json"),
            json.Replace("\r\n", "\n") + "\n"
        );
    }

    /// <summary>The CLI <c>config.json</c>. It must hold an object whose <c>dpopLogin</c>, when set, is a boolean.</summary>
    public static JsonObject ReadGlobalConfigFile(string configPath)
    {
        if (ReadJsonFile(configPath) is not JsonObject value)
        {
            throw new InvalidDataException("Expected the CLI config file to hold a JSON object.");
        }

        if (
            value.TryGetPropertyValue("dpopLogin", out var dpopLogin)
            && !(dpopLogin is JsonValue flag && flag.TryGetValue<bool>(out _))
        )
        {
            throw new InvalidDataException(
                $"Invalid value for `dpopLogin`: {dpopLogin?.StringifyJson() ?? "null"}. Expected a boolean."
            );
        }

        return value;
    }

    /// <summary>
    /// Returns <c>file</c> or <c>keyring</c>, from <c>VERCEL_TOKEN_STORAGE</c>, else the <c>credStorage</c> of the CLI
    /// <c>config.json</c>. An unknown value throws.
    /// </summary>
    public static string GetLikelyEffectiveCredStorage(string configDir)
    {
        var credStorageOverride = Environment.GetEnvironmentVariable(
            TokenStorageEnvironmentVariable
        );
        string? credStorage = null;
        if (credStorageOverride is not null)
        {
            credStorage = ParseCredStorage(
                JsonValue.Create(credStorageOverride),
                TokenStorageEnvironmentVariable
            );
        }
        else
        {
            try
            {
                var config = ReadGlobalConfigFile(Paths.GetConfigFilePath(configDir));
                if (config.TryGetPropertyValue("credStorage", out var value))
                {
                    credStorage = ParseCredStorage(value, "credStorage");
                }
            }
            catch (Exception exception)
                when (exception is FileNotFoundException or DirectoryNotFoundException)
            {
                // No config file: the default storage applies.
            }
        }

        if (credStorage == "keyring")
        {
            return "keyring";
        }

        if (credStorage != "auto")
        {
            return DefaultCredStorage;
        }

        return HasUsableTokenData(TryReadAuthConfig(configDir)) ? "file" : "keyring";
    }

    private static JsonNode? ReadJsonFile(string filePath)
    {
        // ReadAllText drops a byte order mark.
        var content = File.ReadAllText(filePath);
#pragma warning disable RS0030 // Upstream's @vercel/oidc uses JSON.parse.
        return JsonStrings.ParseNode(content);
#pragma warning restore RS0030
    }

    private static string ParseCredStorage(JsonNode? value, string source)
    {
        if (
            value is JsonValue text
            && text.TryGetValue<string>(out var storage)
            && CredStorageValues.Contains(storage)
        )
        {
            return storage;
        }

        throw new InvalidDataException(
            $"Invalid value for `{source}`: {value?.StringifyJson() ?? "null"}. Expected one of: {string.Join(", ", CredStorageValues.Select(storage => "\"" + storage + "\""))}."
        );
    }

    private static bool HasUsableTokenData(AuthConfig? authConfig) =>
        !string.IsNullOrEmpty(authConfig?.Token) || !string.IsNullOrEmpty(authConfig?.RefreshToken);

    private static bool IsFinite(double value) => !double.IsNaN(value) && !double.IsInfinity(value);
}
