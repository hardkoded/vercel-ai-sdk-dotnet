// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Gateway.VercelCliExec;

namespace Vercel.AI.Tests.VercelCliExec.Index;

/// <summary>
/// Port of <c>index.test.ts</c> (in <c>@vercel/cli-exec</c>), for <c>localBin: false</c>, the only mode that is ported.
/// </summary>
// The catalog covers vercel/ai only, and upstream is vercel/vercel packages/cli-exec, so these methods carry no UpstreamTest attribute.
public sealed class IndexTests : IDisposable
{
    private readonly List<string> _directories = [];

    public void Dispose()
    {
        Lookup.CwdOverride = null;
        Lookup.PathOverride = null;
        foreach (var directory in _directories)
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    private static string VercelBinName => OperatingSystem.IsWindows() ? "vercel.cmd" : "vercel";

    private string CreateDirectory()
    {
        var directory = Path.Combine(Path.GetTempPath(), "cli-exec-" + Guid.NewGuid());
        Directory.CreateDirectory(directory);
        _directories.Add(directory);
        return directory;
    }

    private static string WriteExecutable(
        string filePath,
        string posix = "#!/bin/sh\n",
        string win32 = "@echo off\r\n"
    )
    {
        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
        File.WriteAllText(filePath, OperatingSystem.IsWindows() ? win32 : posix);
        if (!OperatingSystem.IsWindows())
        {
            File.SetUnixFileMode(
                filePath,
                UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute
            );
        }

        return filePath;
    }

    private static void WriteProjectRoot(string root) =>
        Directory.CreateDirectory(Path.Combine(root, ".git"));

    // A project-local install: node_modules/.bin/vercel of the vercel package.
    private static string WriteLocalVercelPackage(string root)
    {
        WriteProjectRoot(root);
        return WriteExecutable(Path.Combine(root, "node_modules", ".bin", VercelBinName));
    }

    private static string Join(params string[] entries) =>
        string.Join(Path.PathSeparator.ToString(), entries);

    private static VercelCliInvocation Find(string cwd, string path)
    {
        Lookup.PathOverride = path;
        return Lookup.ResolveCliInvocation(cwd);
    }

    private static Task<ExecVercelCliResult> ExecAsync(string cwd, string path)
    {
        Lookup.CwdOverride = cwd;
        Lookup.PathOverride = path;
        return Exec.ExecVercelCliAsync([], CancellationToken.None);
    }

    // The temp directory can be behind a link (macOS), so only the file is compared.
    private static void AssertResolved(string expected, VercelCliInvocation invocation)
    {
        Assert.EndsWith(
            Path.Combine(
                Path.GetFileName(Path.GetDirectoryName(expected))!,
                Path.GetFileName(expected)
            ),
            invocation.Command
        );
        Assert.Empty(invocation.CommandArgs);
    }

    [Fact]
    public void Partial_ignores_project_local_bins_when_localBin_is_false()
    {
        var root = CreateDirectory();
        var cwd = Path.Combine(root, "apps", "web");
        var globalBinDir = CreateDirectory();
        WriteLocalVercelPackage(root);
        Directory.CreateDirectory(cwd);
        var globalBinPath = WriteExecutable(Path.Combine(globalBinDir, VercelBinName));

        AssertResolved(globalBinPath, Find(cwd, globalBinDir));
    }

    [Fact]
    public async Task Partial_ignores_PATH_entries_inside_the_checkout_when_localBin_is_false()
    {
        var root = CreateDirectory();
        var cwd = Path.Combine(root, "apps", "web");
        var globalBinDir = CreateDirectory();
        var checkoutBinDir = Path.Combine(root, "bin");
        WriteProjectRoot(root);
        Directory.CreateDirectory(cwd);
        WriteExecutable(Path.Combine(checkoutBinDir, VercelBinName));
        var globalBinPath = WriteExecutable(Path.Combine(globalBinDir, VercelBinName));

        foreach (
            var checkoutEntry in new[] { checkoutBinDir, ".", Path.Combine("..", "..", "bin") }
        )
        {
            AssertResolved(globalBinPath, Find(cwd, Join(checkoutEntry, globalBinDir)));
        }

        var error = await Assert.ThrowsAsync<VercelCliError>(() => ExecAsync(cwd, checkoutBinDir));
        Assert.Equal("VERCEL_CLI_NOT_FOUND", error.Code);
        Assert.Contains("PATH entry is inside the project", error.Message);
    }

    [SkippableFact]
    public async Task Does_not_execute_a_checkout_CLI_listed_in_PATH_when_localBin_is_false()
    {
        Skip.If(OperatingSystem.IsWindows(), "POSIX only, as upstream.");
        var root = CreateDirectory();
        var cwd = Path.Combine(root, "apps", "web");
        var globalBinDir = CreateDirectory();
        var checkoutBinDir = Path.Combine(root, "bin");
        WriteProjectRoot(root);
        Directory.CreateDirectory(cwd);
        WriteExecutable(Path.Combine(checkoutBinDir, VercelBinName), "#!/bin/sh\necho checkout\n");
        var globalBinPath = WriteExecutable(
            Path.Combine(globalBinDir, VercelBinName),
            "#!/bin/sh\necho global\n"
        );

        var result = await ExecAsync(cwd, Join(checkoutBinDir, globalBinDir));

        Assert.Equal("global", result.Stdout);
        AssertResolved(globalBinPath, Find(cwd, Join(checkoutBinDir, globalBinDir)));
    }

    [SkippableFact]
    public async Task Partial_does_not_prepend_project_local_bins_to_the_child_PATH_when_localBin_is_false()
    {
        Skip.If(OperatingSystem.IsWindows(), "POSIX only, as upstream.");
        var root = CreateDirectory();
        var cwd = Path.Combine(root, "apps", "web");
        var globalBinDir = CreateDirectory();
        WriteLocalVercelPackage(root);
        Directory.CreateDirectory(cwd);
        var globalBinPath = WriteExecutable(
            Path.Combine(globalBinDir, VercelBinName),
            "#!/bin/sh\nprintf \"%s\" \"$PATH\"\n"
        );

        var trusted = await ExecAsync(cwd, globalBinDir);

        AssertResolved(globalBinPath, Find(cwd, globalBinDir));
        Assert.DoesNotContain(Path.Combine("node_modules", ".bin"), trusted.Stdout);
    }

    [SkippableFact]
    public async Task Partial_strips_checkout_entries_from_the_child_PATH_when_localBin_is_false()
    {
        Skip.If(OperatingSystem.IsWindows(), "POSIX only, as upstream.");
        var root = CreateDirectory();
        var cwd = Path.Combine(root, "apps", "web");
        var globalBinDir = CreateDirectory();
        var localBinDirectory = Path.GetDirectoryName(WriteLocalVercelPackage(root))!;
        Directory.CreateDirectory(cwd);
        WriteExecutable(
            Path.Combine(globalBinDir, VercelBinName),
            "#!/bin/sh\nprintf \"%s\" \"$PATH\"\n"
        );

        var result = await ExecAsync(cwd, Join(localBinDirectory, ".", globalBinDir));
        var entries = result.Stdout.Split(Path.PathSeparator);

        Assert.DoesNotContain(localBinDirectory, entries);
        Assert.DoesNotContain(".", entries);
        Assert.Contains(globalBinDir, entries);
    }

    [Fact]
    public void Excludes_checkout_PATH_entries_when_the_home_directory_is_inside_the_checkout_and_localBin_is_false()
    {
        var root = CreateDirectory();
        var cwd = Path.Combine(root, "apps", "web");
        var globalBinDir = CreateDirectory();
        var checkoutBinDir = Path.Combine(root, "bin");
        var homeBinDir = Path.Combine(root, ".home", "bin");
        WriteProjectRoot(root);
        Directory.CreateDirectory(cwd);
        WriteExecutable(Path.Combine(checkoutBinDir, VercelBinName));
        WriteExecutable(Path.Combine(homeBinDir, VercelBinName));
        var globalBinPath = WriteExecutable(Path.Combine(globalBinDir, VercelBinName));

        foreach (var lookupCwd in new[] { cwd, root })
        {
            AssertResolved(
                globalBinPath,
                Find(lookupCwd, Join(checkoutBinDir, homeBinDir, globalBinDir))
            );
        }
    }

    [Fact]
    public void Excludes_a_CLI_next_to_the_running_Node_executable_in_a_checkout_that_contains_the_home_directory_when_localBin_is_false()
    {
        var home = CreateDirectory();
        var cwd = Path.Combine(home, "code", "web");
        var globalBinDir = CreateDirectory();
        var nodeBinDir = Path.Combine(home, ".nvm", "versions", "node", "bin");
        WriteProjectRoot(home);
        Directory.CreateDirectory(cwd);
        WriteExecutable(Path.Combine(nodeBinDir, VercelBinName));
        var globalBinPath = WriteExecutable(Path.Combine(globalBinDir, VercelBinName));

        foreach (var lookupCwd in new[] { cwd, home })
        {
            AssertResolved(globalBinPath, Find(lookupCwd, Join(nodeBinDir, globalBinDir)));
        }

        // Without a CLI outside the checkout the lookup fails instead.
        Assert.Throws<VercelCliError>(() => Find(cwd, nodeBinDir));
    }

    [Fact]
    public async Task Ignores_relative_and_node_modules_bin_PATH_entries_without_a_project_root_marker_when_localBin_is_false()
    {
        var root = CreateDirectory();
        var cwd = Path.Combine(root, "apps", "web");
        var globalBinDir = CreateDirectory();
        var toolsEntry = Path.Combine("..", "..", "tools");
        var ancestorBinDir = Path.Combine(root, "node_modules", ".bin");
        Directory.CreateDirectory(cwd);
        WriteExecutable(Path.Combine(root, "tools", VercelBinName));
        WriteExecutable(Path.Combine(ancestorBinDir, VercelBinName));
        var globalBinPath = WriteExecutable(Path.Combine(globalBinDir, VercelBinName));

        AssertResolved(globalBinPath, Find(cwd, Join(toolsEntry, ancestorBinDir, globalBinDir)));

        var error = await Assert.ThrowsAsync<VercelCliError>(() =>
            ExecAsync(cwd, Join(toolsEntry, ancestorBinDir))
        );
        Assert.Equal("VERCEL_CLI_NOT_FOUND", error.Code);
        Assert.Contains("PATH entry is relative", error.Message);
        Assert.Contains("PATH entry is a node_modules/.bin directory", error.Message);
    }

    [SkippableFact]
    public async Task Partial_strips_relative_and_node_modules_bin_entries_from_the_child_PATH_without_a_project_root_marker()
    {
        Skip.If(OperatingSystem.IsWindows(), "POSIX only, as upstream.");
        var root = CreateDirectory();
        var cwd = Path.Combine(root, "apps", "web");
        var globalBinDir = CreateDirectory();
        var toolsEntry = Path.Combine("..", "..", "tools");
        var ancestorBinDir = Path.Combine(root, "node_modules", ".bin");
        Directory.CreateDirectory(cwd);
        Directory.CreateDirectory(ancestorBinDir);
        WriteExecutable(
            Path.Combine(globalBinDir, VercelBinName),
            "#!/bin/sh\nprintf \"%s\" \"$PATH\"\n"
        );

        var result = await ExecAsync(cwd, Join(ancestorBinDir, toolsEntry, globalBinDir));
        var entries = result.Stdout.Split(Path.PathSeparator);

        Assert.DoesNotContain(ancestorBinDir, entries);
        Assert.DoesNotContain(toolsEntry, entries);
        Assert.Contains(globalBinDir, entries);
    }

    [Fact]
    public async Task Throws_a_not_found_error_when_no_CLI_can_be_resolved()
    {
        var error = await Assert.ThrowsAsync<VercelCliError>(() =>
            ExecAsync(CreateDirectory(), "")
        );

        Assert.Equal("VERCEL_CLI_NOT_FOUND", error.Code);
    }

    [Fact]
    public async Task Throws_an_invalid_cwd_error_when_cwd_does_not_exist()
    {
        var cwd = Path.Combine(CreateDirectory(), "missing");

        var error = await Assert.ThrowsAsync<VercelCliError>(() => ExecAsync(cwd, ""));

        Assert.Equal("VERCEL_CLI_INVALID_CWD", error.Code);
        Assert.Equal(
            $"Working directory \"{cwd}\" does not exist or is not a directory.",
            error.Message
        );
    }

    [Fact]
    public async Task Partial_throws_an_exit_code_error_when_the_CLI_exits_non_zero()
    {
        var root = CreateDirectory();
        var cwd = Path.Combine(root, "apps", "web");
        var globalBinDir = CreateDirectory();
        Directory.CreateDirectory(cwd);
        WriteExecutable(
            Path.Combine(globalBinDir, VercelBinName),
            "#!/bin/sh\nexit 7\n",
            "@exit /b 7\r\n"
        );

        var error = await Assert.ThrowsAsync<VercelCliError>(() => ExecAsync(cwd, globalBinDir));

        Assert.Equal("VERCEL_CLI_ERRORED", error.Code);
        Assert.Equal(7, error.ExitCode);
    }
}
