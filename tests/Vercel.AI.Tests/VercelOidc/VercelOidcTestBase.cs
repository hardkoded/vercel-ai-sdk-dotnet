// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using System.Net;
using System.Text;
using System.Text.Json;
using Vercel.AI.Gateway;
using Vercel.AI.Gateway.VercelCliConfig;
using Vercel.AI.Gateway.VercelCliExec;
using Vercel.AI.Gateway.VercelOidc;

namespace Vercel.AI.Tests.VercelOidc;

/// <summary>Shared setup for the <c>@vercel/oidc</c> tests: a temp project root, a temp user data directory and a scripted HTTP handler.</summary>
[Collection("GatewayAuthEnvironment")]
public abstract class VercelOidcTestBase : IDisposable
{
    protected const string ProjectId = "prj_test123";
    protected const string TeamId = "team_test456";

    private static readonly string[] EnvironmentVariables =
    [
        VercelEnvironment.OidcTokenEnvironmentVariable,
        "VERCEL_OIDC_TOKEN_FILE",
        "VERCEL_TOKEN_STORAGE",
        "__VERCEL_FF_DPOP",
    ];

    private readonly Dictionary<string, string?> _previousEnvironment = [];

    protected VercelOidcTestBase()
    {
        foreach (var name in EnvironmentVariables)
        {
            _previousEnvironment[name] = Environment.GetEnvironmentVariable(name);
            Environment.SetEnvironmentVariable(name, null);
        }

        RootDir = Path.Combine(Path.GetTempPath(), "test-" + Guid.NewGuid());
        UserDataDir = Path.Combine(RootDir, "data");
        CliDataDir = Path.Combine(UserDataDir, "com.vercel.cli");
        TokenDataDir = Path.Combine(UserDataDir, "com.vercel.token");
        Directory.CreateDirectory(CliDataDir);
        Directory.CreateDirectory(TokenDataDir);
        Directory.CreateDirectory(Path.Combine(RootDir, ".vercel"));
        TokenIo.FindRootDirOverride = () => RootDir;
        TokenIo.GetUserDataDirOverride = () => UserDataDir;
        Paths.GlobalPathConfigOverride = CliDataDir;
        Handler = new ScriptedHandler();
        OAuth.HandlerOverride = Handler;
        OAuth.ResetTokenEndpointCache();

        // A global Vercel CLI install outside the project. Nothing is run: the process is scripted.
        ToolsDir = Path.Combine(Path.GetTempPath(), "test-tools-" + Guid.NewGuid());
        GlobalCli = CreateFakeCli(ToolsDir);
        Lookup.CwdOverride = RootDir;
        Lookup.PathOverride = ToolsDir;
        Exec.RunOverride = (start, _) =>
        {
            CliRuns.Add(start);
            return CliRun();
        };
    }

    private string ToolsDir { get; }

    /// <summary>The <c>vercel</c> executable on PATH.</summary>
    protected string GlobalCli { get; }

    /// <summary>The CLI processes that were started.</summary>
    protected List<ProcessStartInfo> CliRuns { get; } = [];

    /// <summary>What the scripted CLI prints, or throws.</summary>
    private protected Func<Task<ExecVercelCliResult>> CliRun { get; set; } =
        () => Task.FromResult(new ExecVercelCliResult("{\"token\":\"cli-token\"}", ""));

    /// <summary>Makes the CLI unavailable, so a login in <c>auth.json</c> is read instead.</summary>
    private protected void RemoveCli() =>
        CliRun = () =>
            throw new VercelCliError("VERCEL_CLI_NOT_FOUND", "Unable to find Vercel CLI command");

    /// <summary>Makes the CLI answer with a token again.</summary>
    private protected void InstallCli() =>
        CliRun = () => Task.FromResult(new ExecVercelCliResult("{\"token\":\"cli-token\"}", ""));

    /// <summary>The arguments of the single CLI run.</summary>
    protected IEnumerable<string> CliArguments() => Assert.Single(CliRuns).ArgumentList;

    protected static string CreateFakeCli(string directory)
    {
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, OperatingSystem.IsWindows() ? "vercel.exe" : "vercel");
        File.WriteAllText(path, "");
        if (!OperatingSystem.IsWindows())
        {
            File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserExecute);
        }

        return path;
    }

    protected string RootDir { get; }

    protected string UserDataDir { get; }

    protected string CliDataDir { get; }

    protected string TokenDataDir { get; }

    protected ScriptedHandler Handler { get; }

    public void Dispose()
    {
        TokenIo.FindRootDirOverride = null;
        TokenIo.GetUserDataDirOverride = null;
        Paths.GlobalPathConfigOverride = null;
        OAuth.HandlerOverride = null;
        OAuth.ResetTokenEndpointCache();
        OidcRuntime.NowOverride = null;
        OidcRuntime.RandomOverride = null;
        OidcRuntime.DelayOverride = null;
        OidcRuntime.TimeoutOverride = null;
        Lookup.CwdOverride = null;
        Lookup.PathOverride = null;
        Exec.RunOverride = null;
        foreach (var pair in _previousEnvironment)
        {
            Environment.SetEnvironmentVariable(pair.Key, pair.Value);
        }

        Directory.Delete(ToolsDir, recursive: true);
        if (Directory.Exists(RootDir))
        {
            Directory.Delete(RootDir, recursive: true);
        }
    }

    protected void WriteAuthJson(string json) =>
        File.WriteAllText(Path.Combine(CliDataDir, "auth.json"), json);

    protected void WriteConfigJson(string json) =>
        File.WriteAllText(Path.Combine(CliDataDir, "config.json"), json);

    protected void WriteProjectJson(string json) =>
        File.WriteAllText(Path.Combine(RootDir, ".vercel", "project.json"), json);

    protected static string CreateExpiredToken() => CreateToken(1, "fake_signature");

    protected static string CreateValidToken(string value = "valid-token") =>
        CreateToken(DateTimeOffset.UtcNow.ToUnixTimeSeconds() + 43200, "fake_signature_" + value);

    protected static string CreateToken(long exp, string signature)
    {
        var header = Base64Url("{\"alg\":\"RS256\",\"typ\":\"JWT\"}");
        var payload = Base64Url("{\"sub\":\"test-sub\",\"exp\":" + exp + ",\"iat\":" + exp + "}");
        return header + "." + payload + "." + signature;
    }

    private static string Base64Url(string text) =>
        Convert
            .ToBase64String(Encoding.UTF8.GetBytes(text))
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');

    /// <summary>Answers each request from a script and records it.</summary>
    protected sealed class ScriptedHandler : HttpMessageHandler
    {
        public List<HttpRequestMessage> Requests { get; } = [];

        public List<string> Bodies { get; } = [];

        /// <summary>Response for the OIDC refresh call to <c>api.vercel.com</c>.</summary>
        public Func<HttpResponseMessage>? OidcResponse { get; set; }

        /// <summary>Response for the audience exchange at <c>oidc.vercel.com</c>.</summary>
        public Func<HttpResponseMessage>? ExchangeResponse { get; set; }

        /// <summary>Response for the OAuth token endpoint.</summary>
        public Func<HttpResponseMessage>? TokenEndpointResponse { get; set; }

        public static HttpResponseMessage Json(
            string json,
            HttpStatusCode status = HttpStatusCode.OK
        ) => new(status) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            Requests.Add(request);
            Bodies.Add(
                request.Content is null
                    ? ""
                    : await request.Content.ReadAsStringAsync().ConfigureAwait(false)
            );
            var url = request.RequestUri!.AbsoluteUri;
            if (url == "https://vercel.com/.well-known/openid-configuration")
            {
                return Json("{\"token_endpoint\":\"https://vercel.com/oauth/token\"}");
            }

            if (url == "https://vercel.com/oauth/token" && TokenEndpointResponse is not null)
            {
                return TokenEndpointResponse();
            }

            if (
                url.StartsWith("https://api.vercel.com/v1/projects/", StringComparison.Ordinal)
                && OidcResponse is not null
            )
            {
                return OidcResponse();
            }

            if (url == "https://oidc.vercel.com/~token" && ExchangeResponse is not null)
            {
                return ExchangeResponse();
            }

            throw new HttpRequestException("Unexpected request: " + url);
        }
    }
}
