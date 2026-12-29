// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.InteropServices;

namespace Vercel.AI.Gateway.VercelCliConfig;

/// <summary>
/// Maps to <c>paths.ts</c> in <c>@vercel/cli-config</c>, with the data directories of <c>xdg-app-paths</c> 5.1.0.
/// </summary>
internal static class Paths
{
    private static readonly AsyncLocal<string?> s_globalPathConfigOverride = new();
    private static readonly AsyncLocal<string?> s_platformOverride = new();
    private static readonly AsyncLocal<Func<string, string?>?> s_environmentOverride = new();

    /// <summary>Test seam that replaces <see cref="GetGlobalPathConfig"/>.</summary>
    internal static string? GlobalPathConfigOverride
    {
        get => s_globalPathConfigOverride.Value;
        set => s_globalPathConfigOverride.Value = value;
    }

    /// <summary>Test seam for <c>process.platform</c>: <c>win32</c>, <c>darwin</c> or <c>linux</c>.</summary>
    internal static string? PlatformOverride
    {
        get => s_platformOverride.Value;
        set => s_platformOverride.Value = value;
    }

    /// <summary>Test seam that replaces the environment variables.</summary>
    internal static Func<string, string?>? EnvironmentOverride
    {
        get => s_environmentOverride.Value;
        set => s_environmentOverride.Value = value;
    }

    private static string Platform =>
        PlatformOverride
        ?? (
            RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "win32"
            : RuntimeInformation.IsOSPlatform(OSPlatform.OSX) ? "darwin"
            : "linux"
        );

    /// <summary>Canonical platform application-data directory for the Vercel CLI.</summary>
    public static string GetDataPath() => GetDataDirectories("com.vercel.cli")[0];

    /// <summary>The directory of the CLI's <c>config.json</c> and <c>auth.json</c>.</summary>
    public static string GetGlobalPathConfig()
    {
        var overridden = GlobalPathConfigOverride;
        if (overridden is not null)
        {
            return overridden;
        }

        var vercelDirectories = GetDataDirectories("com.vercel.cli");
        List<string> possibleConfigPaths = [.. vercelDirectories];
        var legacyWindowsDirectory = GetLegacyWindowsDataDirectory();
        if (legacyWindowsDirectory is not null)
        {
            possibleConfigPaths.Add(legacyWindowsDirectory);
        }

        possibleConfigPaths.Add(Path.Combine(HomeDirectory(), ".now"));
        possibleConfigPaths.AddRange(GetDataDirectories("now"));

        return possibleConfigPaths.FirstOrDefault(IsReadableDirectory) ?? vercelDirectories[0];
    }

    /// <summary>The path of the CLI's <c>config.json</c> in its directory.</summary>
    public static string GetConfigFilePath(string configDir) =>
        Path.Combine(configDir, "config.json");

    // lstat: a link to a directory does not count.
    private static bool IsReadableDirectory(string targetPath)
    {
        try
        {
            var attributes = File.GetAttributes(targetPath);
            return (attributes & FileAttributes.Directory) != 0
                && (attributes & FileAttributes.ReparsePoint) == 0;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return false;
        }
    }

    private static List<string> GetDataDirectories(string appName)
    {
        var xdgDataHome = Variable("XDG_DATA_HOME");
        var data = Platform switch
        {
            _ when xdgDataHome is not null => Path.Combine(xdgDataHome, appName),
            "win32" => Path.Combine(RoamingDirectory(), appName, "Data"),
            "darwin" => Path.Combine(HomeDirectory(), "Library", "Application Support", appName),
            _ => Path.Combine(HomeDirectory(), ".local", "share", appName),
        };

        List<string> directories = [data];
        var dataDirs = Variable("XDG_DATA_DIRS");
        if (dataDirs is not null)
        {
            directories.AddRange(
                dataDirs.Split(Path.PathSeparator).Select(dir => Path.Combine(dir, appName))
            );
        }

        return directories;
    }

    // Where xdg-app-paths 5.5 put the data directory on Windows.
    private static string? GetLegacyWindowsDataDirectory() =>
        Platform != "win32" || Variable("XDG_DATA_HOME") is not null
            ? null
            : Path.Combine(RoamingDirectory(), "xdg.data", "com.vercel.cli");

    private static string RoamingDirectory() =>
        Variable("APPDATA") ?? Path.Combine(HomeDirectory(), "AppData", "Roaming");

    private static string HomeDirectory() =>
        Variable(Platform == "win32" ? "USERPROFILE" : "HOME")
        ?? Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

    // As JavaScript's ||: an empty variable is unset.
    private static string? Variable(string name)
    {
        var value = EnvironmentOverride is { } environment
            ? environment(name)
            : Environment.GetEnvironmentVariable(name);
        return string.IsNullOrEmpty(value) ? null : value;
    }
}
