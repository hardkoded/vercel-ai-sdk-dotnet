// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.InteropServices;

namespace Vercel.AI.Gateway.VercelCliExec;

/// <summary>The resolved executable, the arguments that precede the caller's, and the PATH of the child.</summary>
internal sealed record VercelCliInvocation(
    string Command,
    IReadOnlyList<string> CommandArgs,
    string ChildPath
);

/// <summary>
/// Maps to <c>lookup.ts</c> in <c>@vercel/cli-exec</c> with <c>localBin: false</c>. Only PATH is searched, without the
/// entries a checkout could supply: inside the project, any <c>node_modules/.bin</c>, or relative.
/// </summary>
internal static class Lookup
{
    // The limit of links one path can follow, as Linux has, so a cycle ends.
    private const int MaxLinks = 40;

    private static readonly AsyncLocal<string?> s_cwdOverride = new();
    private static readonly AsyncLocal<string?> s_pathOverride = new();

    private static bool IsWindows => RuntimeInformation.IsOSPlatform(OSPlatform.Windows);

    /// <summary>Test seam that replaces the working directory.</summary>
    internal static string? CwdOverride
    {
        get => s_cwdOverride.Value;
        set => s_cwdOverride.Value = value;
    }

    /// <summary>Test seam that replaces <c>PATH</c>.</summary>
    internal static string? PathOverride
    {
        get => s_pathOverride.Value;
        set => s_pathOverride.Value = value;
    }

    /// <summary>Resolves the <c>vercel</c> command from the trusted PATH entries, or throws.</summary>
    public static VercelCliInvocation ResolveCliInvocation(string cwd)
    {
        var (checkoutRoot, hasMarker) = GetCheckoutRoot(cwd);
        var pathValue = PathOverride ?? Environment.GetEnvironmentVariable("PATH") ?? "";
        var entries = new List<string>();
        var details = new List<string>
        {
            hasMarker
                ? $"Local bin lookup stopped at \"{checkoutRoot}\" (\"{Path.Combine(checkoutRoot, ".git")}\")."
                : $"No project root marker was found from \"{checkoutRoot}\"; local bin lookup reached the filesystem root.",
        };

        foreach (
            var entry in pathValue.Split(
                [Path.PathSeparator],
                StringSplitOptions.RemoveEmptyEntries
            )
        )
        {
            var directory = Path.GetFullPath(Path.Combine(cwd, entry));
            var reason = GetSkippedPathEntryReason(
                entry,
                directory,
                GetCanonicalPath(directory),
                checkoutRoot
            );
            if (reason is null)
            {
                entries.Add(entry);
            }
            else
            {
                details.Add($"Skipped \"{directory}\": {reason}.");
            }
        }

        var childPath = string.Join(Path.PathSeparator.ToString(), entries);
        var names = IsWindows ? new[] { "vercel.cmd", "vercel.exe", "vercel" } : ["vercel"];
        foreach (var name in names)
        {
            var realPath = FindCommandInPath(name, entries);
            if (realPath is null)
            {
                continue;
            }

            if (Path.GetExtension(realPath) is not (".js" or ".cjs" or ".mjs"))
            {
                return new VercelCliInvocation(realPath, [], childPath);
            }

            // Upstream runs a script with its own Node executable. .NET has none, so it is found in the same PATH.
            var node = FindCommandInPath(IsWindows ? "node.exe" : "node", entries);
            if (node is null)
            {
                details.Add($"Skipped \"{realPath}\": no node executable on PATH.");
                break;
            }

            var nodeDirectory = Path.GetDirectoryName(node)!;
            return new VercelCliInvocation(
                node,
                [realPath],
                entries.Contains(nodeDirectory)
                    ? childPath
                    : nodeDirectory + Path.PathSeparator + childPath
            );
        }

        throw new VercelCliError(
            "VERCEL_CLI_NOT_FOUND",
            "Unable to find a usable Vercel CLI installation.\n" + string.Join("\n", details)
        );
    }

    // The nearest ancestor with a .git entry, else the working directory itself.
    private static (string Root, bool HasMarker) GetCheckoutRoot(string cwd)
    {
        var searchRoot = GetCanonicalPath(cwd);
        for (
            var current = searchRoot;
            current is not null;
            current = Path.GetDirectoryName(current)
        )
        {
            var marker = Path.Combine(current, ".git");
            if (File.Exists(marker) || Directory.Exists(marker))
            {
                return (current, true);
            }
        }

        return (searchRoot, false);
    }

    private static string? GetSkippedPathEntryReason(
        string entry,
        string directory,
        string canonicalDirectory,
        string checkoutRoot
    )
    {
        if (IsSubpath(checkoutRoot, canonicalDirectory))
        {
            return "PATH entry is inside the project";
        }

        if (IsNodeModulesBin(directory) || IsNodeModulesBin(canonicalDirectory))
        {
            return "PATH entry is a node_modules/.bin directory";
        }

        return IsAbsolute(entry) ? null : "PATH entry is relative";
    }

    // Node's path.isAbsolute: "C:tools" is rooted but relative to the drive's working directory.
    private static bool IsAbsolute(string entry) =>
        Path.IsPathRooted(entry)
        && !(
            IsWindows
            && entry.Length >= 2
            && entry[1] == ':'
            && (entry.Length == 2 || (entry[2] != '\\' && entry[2] != '/'))
        );

    private static bool IsSubpath(string parent, string child)
    {
        var comparison = IsWindows ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        var root = TrimSeparator(parent);
        var path = TrimSeparator(child);
        return path.Equals(root, comparison)
            || path.StartsWith(root + Path.DirectorySeparatorChar, comparison);
    }

    private static string TrimSeparator(string path) =>
        path.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

    private static bool IsNodeModulesBin(string directory)
    {
        var path = TrimSeparator(directory);
        return Path.GetFileName(path) == ".bin"
            && Path.GetFileName(Path.GetDirectoryName(path)) == "node_modules";
    }

    private static string? FindCommandInPath(string command, List<string> directories)
    {
        foreach (var directory in directories)
        {
            var candidate = Path.Combine(directory, command);
            try
            {
                if (File.Exists(candidate) && IsExecutable(candidate))
                {
                    return GetCanonicalPath(candidate);
                }
            }
            catch (Exception exception)
                when (exception is IOException or UnauthorizedAccessException)
            {
                // An unusable PATH entry: keep searching.
            }
        }

        return null;
    }

    private static bool IsExecutable(string file)
    {
        const int anyExecute = 0x40 | 0x8 | 0x1;
#if NET
        if (OperatingSystem.IsWindows())
        {
            return true;
        }

        return ((int)File.GetUnixFileMode(file) & anyExecute) != 0;
#else
        if (IsWindows)
        {
            return true;
        }

        var getMode = typeof(File).GetMethod("GetUnixFileMode", [typeof(string)]);
        return getMode is null || (Convert.ToInt32(getMode.Invoke(null, [file])) & anyExecute) != 0;
#endif
    }

    // Node's realpath: resolves the links of every component, those inside a link target included.
    private static string GetCanonicalPath(string path)
    {
        var full = Path.GetFullPath(path);
        var current = Path.GetPathRoot(full)!;
        var pending = new Stack<string>();
        Push(pending, full.Substring(current.Length));
        var links = 0;
        while (pending.Count > 0)
        {
            var segment = pending.Pop();
            if (segment == ".")
            {
                continue;
            }

            if (segment == "..")
            {
                current = Path.GetDirectoryName(current) ?? current;
                continue;
            }

            var next = Path.Combine(current, segment);
            var target = links < MaxLinks ? LinkTarget(next) : null;
            if (target is null)
            {
                current = next;
                continue;
            }

            links++;
            if (Path.IsPathRooted(target))
            {
                current = Path.GetPathRoot(Path.GetFullPath(target))!;
                target = Path.GetFullPath(target).Substring(current.Length);
            }

            Push(pending, target);
        }

        return current;
    }

    private static void Push(Stack<string> pending, string path)
    {
        var segments = path.Split(
            [Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar],
            StringSplitOptions.RemoveEmptyEntries
        );
        for (var index = segments.Length - 1; index >= 0; index--)
        {
            pending.Push(segments[index]);
        }
    }

    // A component that cannot be read is kept as written.
    private static string? LinkTarget(string path)
    {
        try
        {
#if NET
            return new FileInfo(path).LinkTarget;
#else
            // netstandard2.0 has no link API; .NET 6 and later has it.
            return typeof(FileSystemInfo).GetProperty("LinkTarget")?.GetValue(new FileInfo(path))
                as string;
#endif
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }
}
