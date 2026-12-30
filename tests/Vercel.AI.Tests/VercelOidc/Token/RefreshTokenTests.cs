// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Gateway.VercelCliExec;
using Vercel.AI.Gateway.VercelOidc;
using Vercel.AI.Tests.VercelOidc;
using RefreshToken = Vercel.AI.Gateway.VercelOidc.Token;

namespace Vercel.AI.Tests.VercelOidc.Token;

/// <summary>Port of <c>token.test.ts</c> &gt; <c>refreshToken</c> (in <c>@vercel/oidc</c>).</summary>
// The catalog covers vercel/ai only, and upstream is vercel/vercel packages/oidc, so these methods carry no UpstreamTest attribute.
public sealed class RefreshTokenTests : VercelOidcTestBase
{
    public RefreshTokenTests()
    {
        RemoveCli();
        WriteAuthJson("{\"token\":\"test\"}");
        WriteProjectJson("{\"projectId\":\"" + ProjectId + "\"}");
        Handler.OidcResponse = () => ScriptedHandler.Json("{\"token\":\"" + FreshToken + "\"}");
    }

    private static string FreshToken { get; } = CreateValidToken("fresh");

    private static string? Env => Environment.GetEnvironmentVariable("VERCEL_OIDC_TOKEN");

    private string SaveCached(string projectId, string token)
    {
        var path = Path.Combine(TokenDataDir, projectId + ".json");
        File.WriteAllText(path, "{\"token\":\"" + token + "\"}");
        return path;
    }

    private static Task RefreshAsync(VercelOidcTokenOptions? options = null) =>
        RefreshToken.RefreshTokenAsync(options, CancellationToken.None);

    [Fact]
    public async Task Should_correctly_load_saved_token_from_file()
    {
        var saved = CreateValidToken("saved");
        SaveCached(ProjectId, saved);

        await RefreshAsync();

        Assert.Equal(saved, Env);
    }

    [Fact]
    public async Task Should_correctly_save_token_to_file()
    {
        await RefreshAsync();

        Assert.Equal(FreshToken, Env);
        var saved = File.ReadAllText(Path.Combine(TokenDataDir, ProjectId + ".json"));
        Assert.Equal("{\"token\":\"" + FreshToken + "\"}", saved);
    }

    [Fact]
    public async Task Should_use_provided_team_and_project_instead_of_reading_project_json()
    {
        var rootDirCalls = 0;
        TokenIo.FindRootDirOverride = () =>
        {
            rootDirCalls++;
            return RootDir;
        };

        await RefreshAsync(
            new VercelOidcTokenOptions { Team = "team_custom456", Project = "prj_custom123" }
        );

        Assert.Equal(0, rootDirCalls);
        Assert.Equal(
            "https://api.vercel.com/v1/projects/prj_custom123/token?source=vercel-oidc-refresh&teamId=team_custom456",
            Handler.Requests.Last().RequestUri!.AbsoluteUri
        );
        Assert.True(File.Exists(Path.Combine(TokenDataDir, "prj_custom123.json")));
    }

    [Fact]
    public async Task Should_merge_provided_project_with_team_from_project_json()
    {
        WriteProjectJson("{\"projectId\":\"" + ProjectId + "\",\"orgId\":\"team_fromproject567\"}");

        await RefreshAsync(new VercelOidcTokenOptions { Project = "prj_custom234" });

        Assert.EndsWith(
            "&teamId=team_fromproject567",
            Handler.Requests.Last().RequestUri!.AbsoluteUri
        );
        Assert.Contains(
            "/projects/prj_custom234/",
            Handler.Requests.Last().RequestUri!.AbsoluteUri
        );
    }

    [Fact]
    public async Task Should_merge_provided_team_with_project_from_project_json()
    {
        WriteProjectJson("{\"projectId\":\"prj_fromjson123\",\"orgId\":\"original-team\"}");

        await RefreshAsync(new VercelOidcTokenOptions { Team = "team_custom789" });

        Assert.EndsWith("&teamId=team_custom789", Handler.Requests.Last().RequestUri!.AbsoluteUri);
        Assert.Contains(
            "/projects/prj_fromjson123/",
            Handler.Requests.Last().RequestUri!.AbsoluteUri
        );
    }

    [Fact]
    public async Task Should_use_cached_token_when_valid_with_custom_project()
    {
        var cached = CreateValidToken("cached-valid-token");
        SaveCached("prj_customcached123", cached);

        await RefreshAsync(
            new VercelOidcTokenOptions
            {
                Team = "team_customcached456",
                Project = "prj_customcached123",
            }
        );

        Assert.Empty(Handler.Requests);
        Assert.Equal(cached, Env);
    }

    [Fact]
    public async Task Should_refresh_token_when_cached_token_expires_within_buffer()
    {
        var expiresIn3Minutes = DateTimeOffset.UtcNow.ToUnixTimeSeconds() + 180;
        var path = SaveCached(
            "prj_buffertest123",
            CreateToken(expiresIn3Minutes, "expiring-soon-token")
        );

        await RefreshAsync(
            new VercelOidcTokenOptions
            {
                Team = "team_buffertest456",
                Project = "prj_buffertest123",
                ExpirationBufferMs = 300000,
            }
        );

        Assert.Single(Handler.Requests);
        Assert.Equal(FreshToken, Env);
        Assert.Equal("{\"token\":\"" + FreshToken + "\"}", File.ReadAllText(path));
    }

    [Fact]
    public async Task Should_use_cached_token_when_it_does_not_expire_within_buffer()
    {
        var expiresIn10Minutes = DateTimeOffset.UtcNow.ToUnixTimeSeconds() + 600;
        var cached = CreateToken(expiresIn10Minutes, "valid-cached-token");
        SaveCached("prj_buffervalid123", cached);

        await RefreshAsync(
            new VercelOidcTokenOptions
            {
                Team = "team_buffervalid456",
                Project = "prj_buffervalid123",
                ExpirationBufferMs = 300000,
            }
        );

        Assert.Empty(Handler.Requests);
        Assert.Equal(cached, Env);
    }

    private void UseKeyring()
    {
        InstallCli();
        WriteConfigJson("{\"credStorage\":\"keyring\"}");
    }

    private void UseDpopLogin(string value = "1")
    {
        InstallCli();
        Environment.SetEnvironmentVariable("__VERCEL_FF_DPOP", value);
    }

    [Fact]
    public async Task Should_use_cli_exec_when_keyring_backed_credentials_are_likely()
    {
        UseKeyring();

        await RefreshAsync();

        Assert.Equal(["project", "token", ProjectId, "--format=json"], CliArguments());
        Assert.Empty(Handler.Requests);
        Assert.Equal("cli-token", Env);
    }

    [Fact]
    public async Task Should_pass_scope_to_cli_exec_when_team_is_known()
    {
        UseKeyring();

        await RefreshAsync(
            new VercelOidcTokenOptions { Team = "team_customscope123", Project = ProjectId }
        );

        Assert.Equal(
            ["project", "token", ProjectId, "--format=json", "--scope", "team_customscope123"],
            CliArguments()
        );
    }

    [Fact]
    public async Task Should_use_cli_exec_with_a_DPoP_login()
    {
        UseDpopLogin();

        await RefreshAsync();

        Assert.Equal(["project", "token", ProjectId, "--format=json"], CliArguments());
        Assert.Empty(Handler.Requests);
        Assert.Equal("cli-token", Env);
    }

    [Fact]
    public async Task Should_read_auth_json_directly_unless_VERCEL_FF_DPOP_is_exactly_1()
    {
        UseDpopLogin("0");
        RemoveCli();

        await RefreshAsync();

        // Since @vercel/oidc 6.0.2 the CLI is tried first. auth.json is the fallback.
        Assert.Single(CliRuns);
        Assert.Equal(
            "Bearer test",
            Handler.Requests.Last().Headers.GetValues("Authorization").Single()
        );
        Assert.Equal(FreshToken, Env);
    }

    [Theory]
    [InlineData("keyring storage")]
    [InlineData("a DPoP login")]
    public async Task With_s_should_not_pass_an_option_shaped_project_json_value_to_the_cli(
        string setup
    )
    {
        if (setup == "keyring storage")
        {
            UseKeyring();
        }
        else
        {
            UseDpopLogin();
        }

        foreach (
            var project in new[]
            {
                "{\"projectId\":\"--api=https://example.com\"}",
                "{\"projectId\":\"" + ProjectId + "\",\"orgId\":\"--api=https://example.com\"}",
                "{\"projectId\":\"" + ProjectId + "\",\"orgId\":\"-A\"}",
            }
        )
        {
            WriteProjectJson(project);

            var error = await Assert.ThrowsAsync<VercelOidcTokenError>(() => RefreshAsync());

            Assert.Contains("is not a valid", error.Message);
        }

        Assert.Empty(CliRuns);
    }

    [Fact]
    public async Task Should_pass_a_project_slug_to_the_cli()
    {
        UseDpopLogin();

        await RefreshAsync(new VercelOidcTokenOptions { Project = "my-app.v2", Team = "my_team" });

        Assert.Equal(
            ["project", "token", "my-app.v2", "--format=json", "--scope", "my_team"],
            CliArguments()
        );
    }

    [Fact]
    public async Task Should_fail_with_a_cli_specific_error_for_malformed_cli_json_output()
    {
        UseKeyring();
        CliRun = () => Task.FromResult(new ExecVercelCliResult("{\"nope\":\"missing-token\"}", ""));

        var error = await Assert.ThrowsAsync<VercelOidcTokenError>(() => RefreshAsync());

        Assert.Contains(
            "Failed to refresh OIDC token with the Vercel CLI: Vercel OIDC token is malformed. Expected a string-valued token property.",
            error.Message
        );
    }

    [Fact]
    public async Task Should_include_cli_stderr_when_cli_exec_fails()
    {
        UseKeyring();
        CliRun = () =>
            throw new VercelCliError(
                "VERCEL_CLI_ERRORED",
                "Command failed with exit code 1",
                "Project not found for this scope"
            );

        var error = await Assert.ThrowsAsync<VercelOidcTokenError>(() => RefreshAsync());

        Assert.Contains(
            "Failed to refresh OIDC token with the Vercel CLI: Command failed with exit code 1\nProject not found for this scope",
            error.Message
        );
    }
}
