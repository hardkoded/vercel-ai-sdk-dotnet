// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Gateway.VercelCliConfig;

/// <summary>Maps to <c>cred-storage.ts</c> in <c>@vercel/cli-config</c>: where the Vercel CLI keeps its login.</summary>
internal static class CredStorage
{
    private const string TokenStorageEnvironmentVariable = "VERCEL_TOKEN_STORAGE";

    /// <summary>
    /// Returns <c>file</c> or <c>keyring</c>, from <c>VERCEL_TOKEN_STORAGE</c>, else the <c>credStorage</c> of the CLI
    /// <c>config.json</c>. An unknown value throws.
    /// </summary>
    public static string GetLikelyEffectiveCredStorage(string configDir)
    {
        var credStorageOverride = Environment.GetEnvironmentVariable(
            TokenStorageEnvironmentVariable
        );
        if (credStorageOverride is not null)
        {
            return GetLikelyConfiguredCredStorage(
                configDir,
                ParseCredStorage(
                    JsonValue.Create(credStorageOverride),
                    TokenStorageEnvironmentVariable
                )
            );
        }

        string? credStorage = null;
        try
        {
            var text = File.ReadAllText(Path.Combine(configDir, "config.json"));
#pragma warning disable RS0030 // Upstream's @vercel/cli-config uses JSON.parse.
            var config = JsonStrings.ParseNode(text) as JsonObject;
#pragma warning restore RS0030
            if (config is null)
            {
                throw new InvalidDataException("The Vercel CLI config.json is not a JSON object.");
            }

            if (config.ContainsKey("credStorage"))
            {
                credStorage = ParseCredStorage(config["credStorage"], "credStorage");
            }
        }
        catch (Exception exception)
            when (exception is FileNotFoundException or DirectoryNotFoundException)
        {
            // No config file: the default storage applies.
        }

        return GetLikelyConfiguredCredStorage(configDir, credStorage);
    }

    private static string ParseCredStorage(JsonNode? value, string source)
    {
        if (
            value is JsonValue text
            && text.TryGetValue<string>(out var storage)
            && storage is "auto" or "file" or "keyring"
        )
        {
            return storage;
        }

        throw new InvalidDataException(
            $"Invalid value for `{source}`: {value?.StringifyJson() ?? "null"}. Expected one of: \"auto\", \"file\", \"keyring\"."
        );
    }

    private static string GetLikelyConfiguredCredStorage(string configDir, string? credStorage)
    {
        if (credStorage == "keyring")
        {
            return "keyring";
        }

        return credStorage == "auto" ? GetLikelyAutoCredStorage(configDir) : "file";
    }

    private static string GetLikelyAutoCredStorage(string configDir)
    {
        try
        {
#pragma warning disable RS0030 // Upstream's @vercel/cli-config uses JSON.parse.
            var auth =
                JsonStrings.ParseNode(File.ReadAllText(Path.Combine(configDir, "auth.json")))
                as JsonObject;
#pragma warning restore RS0030
            return HasText(auth, "token") || HasText(auth, "refreshToken") ? "file" : "keyring";
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return "keyring";
        }
    }

    private static bool HasText(JsonObject? obj, string name) =>
        obj?[name] is JsonValue value && value.TryGetValue<string>(out var text) && text.Length > 0;
}
