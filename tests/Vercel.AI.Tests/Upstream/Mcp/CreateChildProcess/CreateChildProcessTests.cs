// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using System.Runtime.InteropServices;
using Vercel.AI.Mcp;

namespace Vercel.AI.Tests.Upstream.Mcp.CreateChildProcess;

public sealed class CreateChildProcessTests
{
    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-stdio/create-child-process.test.ts::createChildProcess::should reject line breaks in arguments on Windows",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Stdio_command_rejects_line_breaks_on_windows()
    {
        var error = Assert.Throws<ArgumentException>(() =>
            StdioEnvironment.ValidateCommand("npx", new[] { "safe\r\necho unsafe" }, windows: true)
        );
        Assert.Equal(
            "Stdio MCP commands and arguments must not contain line breaks on Windows.",
            error.Message
        );
        StdioEnvironment.ValidateCommand("npx", new[] { "safe\r\necho unsafe" }, windows: false);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-stdio/create-child-process.test.ts::createChildProcess::should spawn a child process",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Stdio_spawns_a_child_with_the_default_environment()
    {
        var options = new StdioMcpOptions(HostPath()) { Arguments = new[] { "--version" } };
        Assert.Equal(
            StdioEnvironment.GetEnvironment(null),
            EnvironmentOf(StdioMcpTransport.CreateStartInfo(options))
        );
        using var transport = StdioMcpTransport.Start(options);
        Assert.True(transport.ProcessId > 0);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-stdio/create-child-process.test.ts::createChildProcess::should spawn a child process with custom env",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Stdio_adds_the_custom_environment()
    {
        var custom = new Dictionary<string, string> { ["FOO"] = "bar" };
        var environment = EnvironmentOf(
            StdioMcpTransport.CreateStartInfo(
                new StdioMcpOptions(HostPath()) { Environment = custom }
            )
        );
        Assert.Equal(StdioEnvironment.GetEnvironment(custom), environment);
        Assert.Equal("bar", environment["FOO"]);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-stdio/create-child-process.test.ts::createChildProcess::should spawn a child process with args",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Stdio_passes_the_command_and_arguments()
    {
        var start = StdioMcpTransport.CreateStartInfo(
            new StdioMcpOptions(HostPath()) { Arguments = new[] { "-c", "echo", "test" } }
        );
        Assert.Equal(HostPath(), start.FileName);
        Assert.Equal("\"-c\" \"echo\" \"test\"", start.Arguments);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-stdio/create-child-process.test.ts::createChildProcess::should spawn a child process with cwd",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Stdio_spawns_in_the_working_directory()
    {
        var options = new StdioMcpOptions(HostPath())
        {
            Arguments = new[] { "--version" },
            WorkingDirectory = Path.GetTempPath(),
        };
        Assert.Equal(
            Path.GetTempPath(),
            StdioMcpTransport.CreateStartInfo(options).WorkingDirectory
        );
        using var transport = StdioMcpTransport.Start(options);
        Assert.True(transport.ProcessId > 0);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-stdio/create-child-process.test.ts::createChildProcess::should spawn a child process with stderr",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Stdio_pipes_stderr_when_asked()
    {
        using var piped = StdioMcpTransport.Start(
            new StdioMcpOptions(HostPath())
            {
                Arguments = new[] { "--version" },
                RedirectStandardError = true,
            }
        );
        Assert.True(piped.ProcessId > 0);
        Assert.NotNull(piped.StandardError);
        using var inherited = StdioMcpTransport.Start(
            new StdioMcpOptions(HostPath()) { Arguments = new[] { "--version" } }
        );
        Assert.Null(inherited.StandardError);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-stdio/create-child-process.test.ts::createChildProcess::should spawn a child process with custom shell option",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Stdio_spawns_a_child_with_custom_shell_option()
    {
        var options = new StdioMcpOptions(HostPath()) { Shell = true };
        var start = StdioMcpTransport.CreateStartInfo(options);
        Assert.NotEqual(HostPath(), start.FileName);
        using var transport = StdioMcpTransport.Start(options);
        Assert.True(transport.ProcessId > 0);
    }

    [SkippableFact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-stdio/create-child-process.test.ts::createChildProcess::should spawn npx on Windows",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_spawn_npx_on_Windows()
    {
        Skip.IfNot(RuntimeInformation.IsOSPlatform(OSPlatform.Windows));
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        using var process = Process.Start(
            StdioMcpTransport.CreateStartInfo(
                new StdioMcpOptions("npx")
                {
                    Arguments = new[] { "--version" },
                    Environment = new Dictionary<string, string>
                    {
                        ["PATH"] = System.Environment.GetEnvironmentVariable("PATH")!,
                    },
                    RedirectStandardError = true,
                }
            )
        )!;
        var stdout = await process.StandardOutput.ReadToEndAsync();
        await process.WaitForExitAsync(timeout.Token);
        Assert.Equal(0, process.ExitCode);
        Assert.Matches(@"^\d+\.\d+\.\d+", stdout.Trim());
    }

    [SkippableFact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-stdio/create-child-process.test.ts::createChildProcess::should escape command shim arguments on Windows",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_escape_command_shim_arguments_on_Windows()
    {
        Skip.IfNot(RuntimeInformation.IsOSPlatform(OSPlatform.Windows));
        var cwd = Path.Combine(Path.GetTempPath(), "ai-sdk-mcp-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(cwd);
        var markerPath = Path.Combine(cwd, "injected.txt");
        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            using var process = Process.Start(
                StdioMcpTransport.CreateStartInfo(
                    new StdioMcpOptions(
                        Path.Combine(
                            AppContext.BaseDirectory,
                            "Upstream",
                            "Mcp",
                            "CreateChildProcess",
                            "__fixtures__",
                            "exit.cmd"
                        )
                    )
                    {
                        Arguments = new[] { "safe & type nul > \"" + markerPath + "\"" },
                        WorkingDirectory = cwd,
                        RedirectStandardError = true,
                    }
                )
            )!;
            await process.WaitForExitAsync(timeout.Token);
            Assert.Equal(0, process.ExitCode);
            Assert.False(File.Exists(markerPath));
        }
        finally
        {
            Directory.Delete(cwd, recursive: true);
        }
    }

    private static string HostPath()
    {
        return System.Environment.ProcessPath!;
    }

    private static Dictionary<string, string> EnvironmentOf(
        System.Diagnostics.ProcessStartInfo start
    )
    {
        var environment = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var pair in start.Environment)
        {
            environment[pair.Key] = pair.Value!;
        }

        return environment;
    }
}
