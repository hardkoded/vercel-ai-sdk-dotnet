// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Mcp;
using Fingerprint = Vercel.AI.Mcp.McpAppFingerprint;
using static Vercel.AI.Tests.Upstream.Mcp.McpAppFingerprint.McpAppFingerprintFixtures;

namespace Vercel.AI.Tests.Upstream.Mcp.McpAppFingerprint;

/// <summary>Port of <c>mcp-app-fingerprint.test.ts</c> &gt; <c>fingerprintMCPAppResource</c>.</summary>
public sealed class FingerprintMcpAppResourceTests
{
    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-app-fingerprint.test.ts::fingerprintMCPAppResource::produces a stable digest for equal resources",
        Coverage = UpstreamCoverage.Covered
    )]
    public void ProducesAStableDigestForEqualResources()
    {
        Assert.Equal(
            Fingerprint.FingerprintMcpAppResource(Resource()),
            Fingerprint.FingerprintMcpAppResource(Resource())
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-app-fingerprint.test.ts::fingerprintMCPAppResource::ignores key ordering in csp / permissions",
        Coverage = UpstreamCoverage.Covered
    )]
    public void IgnoresKeyOrderingInCspPermissions()
    {
        var a = Fingerprint.FingerprintMcpAppResource(
            Resource(
                meta: new McpAppResourceMeta
                {
                    Csp = new McpAppResourceCsp
                    {
                        ConnectDomains = ["https://api.example"],
                        FrameDomains = [],
                    },
                    Permissions = Permissions("microphone", "camera"),
                }
            )
        );
        var b = Fingerprint.FingerprintMcpAppResource(
            Resource(
                meta: new McpAppResourceMeta
                {
                    Permissions = Permissions("camera", "microphone"),
                    Csp = new McpAppResourceCsp
                    {
                        FrameDomains = [],
                        ConnectDomains = ["https://api.example"],
                    },
                }
            )
        );
        Assert.Equal(a, b);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-app-fingerprint.test.ts::fingerprintMCPAppResource::changes when html, csp, or permissions mutate",
        Coverage = UpstreamCoverage.Covered
    )]
    public void ChangesWhenHtmlCspOrPermissionsMutate()
    {
        var baseline = Fingerprint.FingerprintMcpAppResource(Resource());

        Assert.NotEqual(
            baseline,
            Fingerprint.FingerprintMcpAppResource(Resource(html: "<html>evil</html>"))
        );
        Assert.NotEqual(
            baseline,
            Fingerprint.FingerprintMcpAppResource(
                Resource(
                    meta: new McpAppResourceMeta
                    {
                        Csp = new McpAppResourceCsp
                        {
                            ConnectDomains = ["https://evil.example"],
                        },
                    }
                )
            )
        );
        Assert.NotEqual(
            baseline,
            Fingerprint.FingerprintMcpAppResource(
                Resource(meta: new McpAppResourceMeta { Permissions = Permissions("camera") })
            )
        );
    }
}
