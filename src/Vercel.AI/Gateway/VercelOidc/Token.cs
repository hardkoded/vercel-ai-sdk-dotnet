// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Gateway.VercelCliConfig;
using Vercel.AI.Gateway.VercelCliExec;

namespace Vercel.AI.Gateway.VercelOidc;

/// <summary>Maps to <c>token.ts</c> in <c>@vercel/oidc</c>.</summary>
internal static class Token
{
    // .NET-only: concurrent refreshes would each spend the same refresh token, and a rejected one clears auth.json.
    private static readonly SemaphoreSlim s_refreshLock = new(1, 1);

    /// <summary>Refreshes the OIDC token from the cache, the Vercel CLI or, when the CLI cannot, the Vercel API and publishes it in <c>VERCEL_OIDC_TOKEN</c>.</summary>
    public static async Task RefreshTokenAsync(
        VercelOidcTokenOptions? options,
        CancellationToken cancellationToken
    )
    {
        var projectId = options?.Project;
        var teamId = options?.Team;
        if (projectId is null && teamId is null)
        {
            var projectInfo = TokenUtil.FindProjectInfo();
            projectId = projectInfo.ProjectId;
            teamId = projectInfo.TeamId;
        }
        else if (projectId is null || teamId is null)
        {
            var projectInfo = TokenUtil.FindProjectInfo();
            projectId ??= projectInfo.ProjectId;
            teamId ??= projectInfo.TeamId;
        }

        if (string.IsNullOrEmpty(projectId))
        {
            throw new VercelOidcTokenError(
                "Failed to refresh OIDC token: No project specified. Try re-linking your project with `vc link`"
            );
        }

        await s_refreshLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var maybeToken = TokenUtil.LoadToken(projectId!);
            if (
                maybeToken is null
                || TokenUtil.IsExpired(
                    TokenUtil.GetTokenPayload(maybeToken.Token),
                    options?.ExpirationBufferMs ?? 0
                )
            )
            {
                try
                {
                    maybeToken = await TokenUtil
                        .GetVercelOidcTokenFromCliAsync(projectId!, teamId, cancellationToken)
                        .ConfigureAwait(false);
                }
                catch (VercelOidcTokenError error) when (IsCliCompatibilityFailure(error))
                {
                    // Not part of the filter: .NET drops what a filter throws, such as an invalid config value.
                    if (RequiresCliLogin())
                    {
                        throw;
                    }

                    var authToken = await TokenUtil
                        .GetVercelTokenAsync(options, cancellationToken)
                        .ConfigureAwait(false);
                    maybeToken = await TokenUtil
                        .GetVercelOidcTokenAsync(authToken, projectId!, teamId, cancellationToken)
                        .ConfigureAwait(false);
                }

                TokenUtil.SaveToken(maybeToken, projectId!);
            }

            Environment.SetEnvironmentVariable(
                VercelEnvironment.OidcTokenEnvironmentVariable,
                maybeToken.Token
            );
        }
        finally
        {
            s_refreshLock.Release();
        }
    }

    private static bool IsCliCompatibilityFailure(VercelOidcTokenError error) =>
        error.InnerException
            is VercelCliError { Code: "VERCEL_CLI_NOT_FOUND" or "VERCEL_CLI_ERRORED" };

    /// <summary>
    /// True when only the CLI can use the login: it keeps it in the keyring, or it is a DPoP login, whose token is bound
    /// to a key only the CLI holds and is rejected when sent as <c>Bearer</c>.
    /// </summary>
    private static bool RequiresCliLogin()
    {
        var configDir = Paths.GetGlobalPathConfig();
        var dpop = Environment.GetEnvironmentVariable("__VERCEL_FF_DPOP");
        if (dpop == "1" || CliFiles.GetLikelyEffectiveCredStorage(configDir) == "keyring")
        {
            return true;
        }

        if (dpop == "0")
        {
            return false;
        }

        try
        {
            return CliFiles.ReadGlobalConfigFile(Paths.GetConfigFilePath(configDir))["dpopLogin"]
                    is JsonValue flag
                && flag.TryGetValue<bool>(out var dpopLogin)
                && dpopLogin;
        }
        catch (Exception exception)
            when (exception is FileNotFoundException or DirectoryNotFoundException)
        {
            return false;
        }
    }
}
