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
        Coverage = UpstreamCoverage.Partial,
        Note = "A C# method group has no identity, so the test asserts the alias is obsolete and builds the same tool as Create, not toBe."
    )]
    public void KeepsExperimentalCreateWebFetchToolAsADeprecatedAliasOfCreateWebFetchTool()
    {
#pragma warning disable CS0618
        var alias = WebFetchTools.ExperimentalCreateWebFetchTool();
#pragma warning restore CS0618
        var created = WebFetchTools.Create();

        Assert.NotNull(
            typeof(WebFetchTools)
                .GetMethod(nameof(WebFetchTools.ExperimentalCreateWebFetchTool))!
                .GetCustomAttributes(typeof(ObsoleteAttribute), false)
                .SingleOrDefault()
        );
        Assert.Equal(created.Name, alias.Name);
        Assert.Equal(created.Description, alias.Description);

        var options = new WebFetchToolOptions { AllowedDomains = new[] { "example.com" } };
#pragma warning disable CS0618
        var aliasWithOptions = WebFetchTools.ExperimentalCreateWebFetchTool(options);
#pragma warning restore CS0618
        Assert.Equal(WebFetchTools.Create(options).Description, aliasWithOptions.Description);
        Assert.Contains("example.com", aliasWithOptions.Description);
    }
}
