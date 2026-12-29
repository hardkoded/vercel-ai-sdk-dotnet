// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Gateway.VercelOidc;

namespace Vercel.AI.Tests.VercelCliConfig.CliConfig;

/// <summary>Port of <c>cli-config.test.ts</c> &gt; <c>cli-config schema</c> (in <c>@vercel/cli-config</c>), for the credential storage tests. Since <c>@vercel/oidc</c> 6.0.4 the code under test is its <c>cli-files.ts</c>.</summary>
// The catalog covers vercel/ai only, and upstream is vercel/vercel packages/cli-config, so these methods carry no UpstreamTest attribute.
[Collection("GatewayAuthEnvironment")]
public sealed class CliConfigSchemaTests : IDisposable
{
    private readonly string _configDir = Path.Combine(
        Path.GetTempPath(),
        "vercel-cli-config-" + Guid.NewGuid()
    );

    private readonly string? _previousStorage = Environment.GetEnvironmentVariable(
        "VERCEL_TOKEN_STORAGE"
    );

    public CliConfigSchemaTests()
    {
        Directory.CreateDirectory(_configDir);
        Environment.SetEnvironmentVariable("VERCEL_TOKEN_STORAGE", null);
    }

    public void Dispose()
    {
        Environment.SetEnvironmentVariable("VERCEL_TOKEN_STORAGE", _previousStorage);
        Directory.Delete(_configDir, recursive: true);
    }

    private void Write(string name, string json) =>
        File.WriteAllText(Path.Combine(_configDir, name), json);

    private string Storage() => CliFiles.GetLikelyEffectiveCredStorage(_configDir);

    [Fact]
    public void Treats_keyring_as_the_likely_backend_when_explicitly_configured()
    {
        Write("config.json", "{\"credStorage\":\"keyring\"}");

        Assert.Equal("keyring", Storage());
    }

    [Fact]
    public void Uses_VERCEL_TOKEN_STORAGE_over_config_json_for_the_likely_backend()
    {
        Write("config.json", "{\"credStorage\":\"file\"}");
        Environment.SetEnvironmentVariable("VERCEL_TOKEN_STORAGE", "keyring");

        Assert.Equal("keyring", Storage());
    }

    [Fact]
    public void Uses_VERCEL_TOKEN_STORAGE_without_parsing_config_json_for_the_likely_backend()
    {
        Write("config.json", "{");
        Environment.SetEnvironmentVariable("VERCEL_TOKEN_STORAGE", "keyring");

        Assert.Equal("keyring", Storage());
    }

    [Fact]
    public void Treats_auto_as_file_when_auth_json_contains_usable_token_data()
    {
        Write("config.json", "{\"credStorage\":\"auto\"}");
        Write("auth.json", "{\"refreshToken\":\"refresh_123\"}");

        Assert.Equal("file", Storage());
    }

    [Fact]
    public void Treats_auto_as_keyring_when_auth_json_lacks_usable_token_data()
    {
        Write("config.json", "{\"credStorage\":\"auto\"}");
        Write("auth.json", "{\"expiresAt\":123}");

        Assert.Equal("keyring", Storage());
    }

    [Fact]
    public void Defaults_the_likely_backend_to_file_when_credStorage_is_unset()
    {
        Write("config.json", "{}");

        Assert.Equal("file", Storage());
    }
}
