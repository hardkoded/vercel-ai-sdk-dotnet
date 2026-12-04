// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Mcp;
using Fingerprint = Vercel.AI.Mcp.McpAppFingerprint;

namespace Vercel.AI.Tests.Upstream.Mcp.McpAppFingerprint;

/// <summary>Port of <c>mcp-app-fingerprint.test.ts</c> &gt; <c>detectMCPAppResourceDrift</c>.</summary>
public sealed class DetectMcpAppResourceDriftTests
{
    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-app-fingerprint.test.ts::detectMCPAppResourceDrift::flags a changed fingerprint",
        Coverage = UpstreamCoverage.Covered
    )]
    public void FlagsAChangedFingerprint()
    {
        Assert.True(Fingerprint.DetectMcpAppResourceDrift("a", "b"));
        Assert.False(Fingerprint.DetectMcpAppResourceDrift("a", "a"));
    }
}
