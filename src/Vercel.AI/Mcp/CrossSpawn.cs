// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.RegularExpressions;

namespace Vercel.AI.Mcp;

/// <summary>
/// Windows command resolution and argument escaping. Upstream <c>createChildProcess</c> spawns through
/// <c>cross-spawn</c>, which resolves <c>npx</c> to its <c>.cmd</c> shim through PATH and PATHEXT and escapes
/// the arguments for <c>cmd.exe</c>. This is the same algorithm.
/// </summary>
internal static class CrossSpawn
{
    private static readonly Regex CmdShim = new(
        @"node_modules[\\/]\.bin[\\/][^\\/]+\.cmd\z",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1)
    );

    private const string MetaChars = "()][%!^\"`<>&|;, *?";

    /// <summary>
    /// Returns the file name and arguments to start for <paramref name="command"/> on Windows, or
    /// <c>null</c> when the command is not found. A <c>null</c> argument string means the caller quotes the arguments.
    /// </summary>
    public static (string FileName, string? Arguments)? ParseWindows(
        string command,
        IReadOnlyList<string>? arguments,
        IReadOnlyDictionary<string, string> environment,
        string? workingDirectory,
        Func<string, bool> fileExists,
        string comSpec
    )
    {
        var resolved = ResolveCommand(command, environment, workingDirectory, fileExists);
        if (resolved is null)
        {
            return null;
        }

        if (IsExecutable(resolved))
        {
            return (resolved, null);
        }

        var isCmdShim = IsCmdShim(resolved);
        var parts = new List<string> { EscapeCommand(Path.GetFullPath(resolved)) };
        if (arguments is not null)
        {
            foreach (var argument in arguments)
            {
                parts.Add(EscapeArgument(argument, isCmdShim));
            }
        }

        return (comSpec, "/d /s /c \"" + string.Join(" ", parts) + "\"");
    }

    public static string EscapeCommand(string command)
    {
        var builder = new StringBuilder(command.Length);
        foreach (var character in command)
        {
            if (MetaChars.IndexOf(character) >= 0)
            {
                builder.Append('^');
            }

            builder.Append(character);
        }

        return builder.ToString();
    }

    public static string EscapeArgument(string argument, bool doubleEscapeMetaChars)
    {
        // Double the backslashes that precede a quote, then escape the quote.
        var builder = new StringBuilder(argument.Length + 2);
        var backslashes = 0;
        foreach (var character in argument)
        {
            if (character == '\\')
            {
                backslashes++;
                continue;
            }

            if (character == '"')
            {
                builder.Append('\\', backslashes * 2).Append("\\\"");
            }
            else
            {
                builder.Append('\\', backslashes).Append(character);
            }

            backslashes = 0;
        }

        // Double the trailing backslashes, so they do not escape the closing quote.
        builder.Append('\\', backslashes * 2);
        var escaped = EscapeMetaChars("\"" + builder + "\"");
        return doubleEscapeMetaChars ? EscapeMetaChars(escaped) : escaped;
    }

    private static string EscapeMetaChars(string value)
    {
        return EscapeCommand(value);
    }

    private static bool IsExecutable(string file)
    {
        return file.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)
            || file.EndsWith(".com", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsCmdShim(string file)
    {
        return CmdShim.IsMatch(file);
    }

    private static string? ResolveCommand(
        string command,
        IReadOnlyDictionary<string, string> environment,
        string? workingDirectory,
        Func<string, bool> fileExists
    )
    {
        var extensions = new List<string>();
        if (command.IndexOf('.') >= 0)
        {
            extensions.Add(string.Empty);
        }

        var pathExt = Lookup(environment, "PATHEXT") ?? ".COM;.EXE;.BAT;.CMD";
        foreach (var extension in pathExt.Split(';'))
        {
            if (extension.Length > 0)
            {
                extensions.Add(extension);
            }
        }

        var hasDirectory = command.IndexOf('\\') >= 0 || command.IndexOf('/') >= 0;
        var directories = new List<string>();
        if (hasDirectory)
        {
            directories.Add(string.Empty);
        }
        else
        {
            // Windows searches the working directory before PATH.
            directories.Add(
                string.IsNullOrEmpty(workingDirectory)
                    ? System.Environment.CurrentDirectory
                    : workingDirectory!
            );
            foreach (var entry in (Lookup(environment, "PATH") ?? string.Empty).Split(';'))
            {
                var directory = entry.Trim().Trim('"');
                if (directory.Length > 0)
                {
                    directories.Add(directory);
                }
            }
        }

        foreach (var directory in directories)
        {
            var baseName = directory.Length == 0 ? command : Path.Combine(directory, command);
            foreach (var extension in extensions)
            {
                var candidate = baseName + extension;
                if (fileExists(candidate))
                {
                    return candidate;
                }
            }
        }

        return null;
    }

    private static string? Lookup(IReadOnlyDictionary<string, string> environment, string key)
    {
        foreach (var pair in environment)
        {
            if (string.Equals(pair.Key, key, StringComparison.OrdinalIgnoreCase))
            {
                return pair.Value;
            }
        }

        return null;
    }
}
