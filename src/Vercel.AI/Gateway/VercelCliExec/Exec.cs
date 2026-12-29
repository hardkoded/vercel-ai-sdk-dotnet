// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using Vercel.AI.Mcp;

namespace Vercel.AI.Gateway.VercelCliExec;

/// <summary>Captured output of a successful CLI execution. Maps to <c>ExecVercelCliResult</c>.</summary>
internal sealed record ExecVercelCliResult(string Stdout, string Stderr);

/// <summary>
/// Maps to <c>exec.ts</c> in <c>@vercel/cli-exec</c> with <c>localBin: false</c>, the only way <c>@vercel/oidc</c>
/// calls it: project-local CLIs and the PATH entries a checkout could supply are never used.
/// </summary>
internal static class Exec
{
    // .NET-only: upstream sets no timeout; every process wait here has a bound.
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(60);

    private static readonly AsyncLocal<Func<
        ProcessStartInfo,
        CancellationToken,
        Task<ExecVercelCliResult>
    >?> s_runOverride = new();

    /// <summary>Test seam that replaces running the resolved process.</summary>
    internal static Func<
        ProcessStartInfo,
        CancellationToken,
        Task<ExecVercelCliResult>
    >? RunOverride
    {
        get => s_runOverride.Value;
        set => s_runOverride.Value = value;
    }

    /// <summary>Resolves and runs the Vercel CLI with <paramref name="args"/>.</summary>
    public static Task<ExecVercelCliResult> ExecVercelCliAsync(
        IReadOnlyList<string> args,
        CancellationToken cancellationToken
    )
    {
        var start = CreateStartInfo(args);
        var run = RunOverride;
        return run is null ? RunAsync(start, cancellationToken) : run(start, cancellationToken);
    }

    private static ProcessStartInfo CreateStartInfo(IReadOnlyList<string> args)
    {
        var cwd = Path.GetFullPath(Lookup.CwdOverride ?? Directory.GetCurrentDirectory());
        if (!Directory.Exists(cwd))
        {
            throw new VercelCliError(
                "VERCEL_CLI_INVALID_CWD",
                $"Working directory \"{cwd}\" does not exist or is not a directory."
            );
        }

        var invocation = Lookup.ResolveCliInvocation(cwd);
        var arguments = invocation.CommandArgs.Concat(args).ToList();
        var start = new ProcessStartInfo
        {
            FileName = invocation.Command,
            WorkingDirectory = cwd,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        start.Environment["PATH"] = invocation.ChildPath;
        // .NET-only: the npm vercel.cmd shim calls a bare "node", which cmd.exe would look up in the project first.
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            start.Environment["NoDefaultCurrentDirectoryInExePath"] = "1";
        }

        // cross-spawn: a .cmd shim needs cmd.exe and its escaping.
        if (
            RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
            && CrossSpawn.ParseWindows(
                invocation.Command,
                arguments,
                new Dictionary<string, string> { ["PATH"] = invocation.ChildPath },
                cwd,
                File.Exists,
                Environment.GetEnvironmentVariable("ComSpec") ?? "cmd.exe"
            )
                is { Arguments: { } commandLine } spawn
        )
        {
            start.FileName = spawn.FileName;
            start.Arguments = commandLine;
            return start;
        }

#if NET
        foreach (var argument in arguments)
        {
            start.ArgumentList.Add(argument);
        }
#else
        start.Arguments = string.Join(
            " ",
            arguments.Select(argument => "\"" + argument.Replace("\"", "\\\"") + "\"")
        );
#endif
        return start;
    }

    private static async Task<ExecVercelCliResult> RunAsync(
        ProcessStartInfo start,
        CancellationToken cancellationToken
    )
    {
        cancellationToken.ThrowIfCancellationRequested();
        var command = start.FileName;
        using var process = new Process { StartInfo = start, EnableRaisingEvents = true };
        var exited = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        process.Exited += (_, _) => exited.TrySetResult(true);
        try
        {
            process.Start();
        }
        catch (Win32Exception error)
        {
            throw ToVercelCliError(command, error);
        }

        try
        {
            process.StandardInput.Close();
            var stdout = process.StandardOutput.ReadToEndAsync();
            var stderr = process.StandardError.ReadToEndAsync();
            var completed = Task.WhenAll(exited.Task, stdout, stderr);
            using var delayCancellation = CancellationTokenSource.CreateLinkedTokenSource(
                cancellationToken
            );
            var delay = Task.Delay(Timeout, delayCancellation.Token);
            if (await Task.WhenAny(completed, delay).ConfigureAwait(false) != completed)
            {
                cancellationToken.ThrowIfCancellationRequested();
                throw new VercelCliError(
                    "VERCEL_CLI_TIMED_OUT",
                    $"Timed out while executing Vercel CLI command \"{command}\"."
                );
            }

            delayCancellation.Cancel();
            await completed.ConfigureAwait(false);
            var output = StripFinalNewline(await stdout.ConfigureAwait(false));
            var errorOutput = StripFinalNewline(await stderr.ConfigureAwait(false));
            if (process.ExitCode != 0)
            {
                throw new VercelCliError(
                    "VERCEL_CLI_ERRORED",
                    $"Command failed with exit code {process.ExitCode}: {command} {DisplayArguments(start)}",
                    errorOutput,
                    exitCode: process.ExitCode
                );
            }

            return new ExecVercelCliResult(output, errorOutput);
        }
        finally
        {
            KillTree(process);
        }
    }

    private static VercelCliError ToVercelCliError(string command, Win32Exception error) =>
        error.NativeErrorCode switch
        {
            2 => new VercelCliError(
                "VERCEL_CLI_NOT_FOUND",
                $"Unable to find Vercel CLI command \"{command}\".",
                cause: error
            ),
            // EPERM and EACCES on Unix, ERROR_ACCESS_DENIED on Windows.
            1 or 5 or 13 => new VercelCliError(
                "VERCEL_CLI_PERMISSION_DENIED",
                $"Permission denied while executing Vercel CLI command \"{command}\".",
                cause: error
            ),
            _ => new VercelCliError(
                "VERCEL_CLI_EXEC_FAILED",
                $"Could not execute Vercel CLI command \"{command}\".",
                cause: error
            ),
        };

    private static string DisplayArguments(ProcessStartInfo start)
    {
#if NET
        if (start.ArgumentList.Count > 0)
        {
            return string.Join(" ", start.ArgumentList);
        }
#endif
        return start.Arguments;
    }

    private static string StripFinalNewline(string text)
    {
        if (text.EndsWith("\n", StringComparison.Ordinal))
        {
            text = text.Substring(0, text.Length - 1);
        }

        return text.EndsWith("\r", StringComparison.Ordinal)
            ? text.Substring(0, text.Length - 1)
            : text;
    }

    private static void KillTree(Process process)
    {
        try
        {
            if (process.HasExited)
            {
                return;
            }

#if NET
            process.Kill(entireProcessTree: true);
#else
            // netstandard2.0 has no tree kill; .NET Core 3.0 and later has it.
            var killTree = typeof(Process).GetMethod(
                "Kill",
                BindingFlags.Public | BindingFlags.Instance,
                null,
                [typeof(bool)],
                null
            );
            if (killTree is null)
            {
                process.Kill();
            }
            else
            {
                killTree.Invoke(process, [true]);
            }
#endif
        }
        catch (Exception exception)
            when (exception
                    is InvalidOperationException
                        or Win32Exception
                        or TargetInvocationException
            )
        {
            // The process is already gone.
        }
    }
}
