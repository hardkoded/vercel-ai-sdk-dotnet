// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Gateway.VercelCliConfig;

namespace Vercel.AI.Tests.VercelCliConfig.GlobalPath;

/// <summary>Port of <c>global-path.test.ts</c> &gt; <c>getGlobalPathConfig</c> (in <c>@vercel/cli-config</c>).</summary>
// The catalog covers vercel/ai only, and upstream is vercel/vercel packages/cli-config, so these methods carry no UpstreamTest attribute.
public sealed class GetGlobalPathConfigTests : IDisposable
{
    // Every directory the lookup can reach points into a temporary home, so the machine's real Vercel CLI config never counts.
    private readonly string _root = Path.Combine(
        Path.GetTempPath(),
        "cli-config-global-path-" + Guid.NewGuid()
    );

    private readonly Dictionary<string, string?> _environment;

    public GetGlobalPathConfigTests()
    {
        var home = Path.Combine(_root, "home");
        _environment = new Dictionary<string, string?>
        {
            ["HOME"] = home,
            ["USERPROFILE"] = home,
            ["APPDATA"] = Path.Combine(_root, "Roaming"),
            ["LOCALAPPDATA"] = Path.Combine(_root, "Local"),
            ["XDG_DATA_DIRS"] = Path.Combine(_root, "system-data"),
        };
        Directory.CreateDirectory(_root);
        Paths.EnvironmentOverride = name => _environment.TryGetValue(name, out var v) ? v : null;
    }

    public void Dispose()
    {
        Paths.EnvironmentOverride = null;
        Paths.PlatformOverride = null;
        Directory.Delete(_root, recursive: true);
    }

    private string LegacyWindows() => Path.Combine(_root, "Roaming", "xdg.data", "com.vercel.cli");

    [Fact]
    public void Finds_config_that_xdg_app_paths_5_5_wrote_on_Windows()
    {
        Paths.PlatformOverride = "win32";
        Directory.CreateDirectory(LegacyWindows());

        Assert.Equal(LegacyWindows(), Paths.GetGlobalPathConfig());
    }

    [Fact]
    public void Looks_in_the_home_directory_when_APPDATA_is_unset()
    {
        Paths.PlatformOverride = "win32";
        _environment.Remove("APPDATA");
        var legacy = Path.Combine(
            _root,
            "home",
            "AppData",
            "Roaming",
            "xdg.data",
            "com.vercel.cli"
        );
        Directory.CreateDirectory(legacy);

        Assert.Equal(legacy, Paths.GetGlobalPathConfig());
    }

    [Fact]
    public void Prefers_the_current_directory_when_both_exist()
    {
        Paths.PlatformOverride = "win32";
        Directory.CreateDirectory(LegacyWindows());
        Directory.CreateDirectory(Paths.GetDataPath());

        Assert.Equal(Paths.GetDataPath(), Paths.GetGlobalPathConfig());
    }

    [Fact]
    public void Defaults_to_the_current_directory_when_neither_exists()
    {
        Paths.PlatformOverride = "win32";

        Assert.Equal(Paths.GetDataPath(), Paths.GetGlobalPathConfig());
    }

    [Fact]
    public void Ignores_the_5_5_directory_when_XDG_DATA_HOME_is_set()
    {
        Paths.PlatformOverride = "win32";
        _environment["XDG_DATA_HOME"] = Path.Combine(_root, "xdg-data");
        Directory.CreateDirectory(LegacyWindows());

        Assert.Equal(
            Path.Combine(_root, "xdg-data", "com.vercel.cli"),
            Paths.GetGlobalPathConfig()
        );
    }

    [Theory]
    [InlineData("darwin")]
    [InlineData("linux")]
    public void Ignores_the_Windows_directory_on_s(string platform)
    {
        Paths.PlatformOverride = platform;
        Directory.CreateDirectory(LegacyWindows());

        Assert.Equal(Paths.GetDataPath(), Paths.GetGlobalPathConfig());
    }
}
