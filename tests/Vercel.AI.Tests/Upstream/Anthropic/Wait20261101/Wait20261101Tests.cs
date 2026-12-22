// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Tests.Upstream.Anthropic.Wait20261101;

/// <summary>Port of <c>tool/wait_20261101.test.ts</c>.</summary>
public sealed class Wait20261101Tests
{
    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/tool/wait_20261101.test.ts::keeps the async execution protocol off the public wait tool type",
        Coverage = UpstreamCoverage.Covered,
        Commit = "9bd9af3701410788495157702f13f1dc21184c9e"
    )]
    public void Keeps_the_async_execution_protocol_off_the_public_wait_tool_type()
    {
        var wait = AnthropicTools.Wait20261101(maxWaitSeconds: 10);

        Assert.DoesNotContain(typeof(Tool).GetProperties(), property =>
            property.Name == "AsyncToolExecution"
            || property.PropertyType == typeof(IAsyncToolExecutionProtocol)
        );
        // A copy of the tool, like upstream's spread, keeps the protocol.
        Assert.NotNull(wait.Copy().AsyncToolExecution);
    }
}
