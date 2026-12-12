// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.WebFetch;

namespace Vercel.AI.Tests.Upstream.WebFetchToolIndex;

/// <summary>Port of <c>index.test.ts</c> &gt; <c>exports</c>.</summary>
public sealed class ExportsTests
{
    [Fact]
    [UpstreamTest(
        "packages/tool-web-fetch/src/index.test.ts::exports::keeps experimental_createWebFetchTool as a deprecated alias of createWebFetchTool",
        Coverage = UpstreamCoverage.Covered,
        Note = "A C# method group has no identity, so the test asserts the alias builds the same tool as Create."
    )]
    public void KeepsExperimentalCreateWebFetchToolAsADeprecatedAliasOfCreateWebFetchTool()
    {
#pragma warning disable CS0618
        var alias = WebFetchTools.ExperimentalCreateWebFetchTool();
#pragma warning restore CS0618
        var created = WebFetchTools.Create();

        Assert.Equal(created.Name, alias.Name);
        Assert.Equal(created.Description, alias.Description);
    }
}
