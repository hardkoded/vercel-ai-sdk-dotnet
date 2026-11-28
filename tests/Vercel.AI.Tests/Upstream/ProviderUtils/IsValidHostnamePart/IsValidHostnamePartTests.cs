// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Tests.Upstream.ProviderUtils.IsValidHostnamePart;

/// <summary>Port of <c>is-valid-hostname-part.test.ts</c> &gt; <c>isValidHostnamePart</c>.</summary>
public sealed class IsValidHostnamePartTests
{
    private const string P =
        "packages/provider-utils/src/is-valid-hostname-part.test.ts::isValidHostnamePart::";

    [Theory]
    [MemberData(nameof(AcceptsCases))]
    [UpstreamTest(P + "accepts %j", Coverage = UpstreamCoverage.Covered)]
    public void Accepts(string value)
    {
        Assert.True(HostnameParts.IsValidHostnamePart(value));
    }

    [Theory]
    [MemberData(nameof(RejectsCases))]
    [UpstreamTest(P + "rejects %j", Coverage = UpstreamCoverage.Covered)]
    public void Rejects(string value)
    {
        Assert.False(HostnameParts.IsValidHostnamePart(value));
    }

    public static IEnumerable<object[]> AcceptsCases()
    {
        yield return Row("a");
        yield return Row("0");
        yield return Row("us-east-1");
        yield return Row("MY-resource");
        yield return Row("global");
        yield return Row(new string('a', 63));
    }

    public static IEnumerable<object[]> RejectsCases()
    {
        yield return Row(string.Empty);
        yield return Row(new string('a', 64));
        yield return Row("-a");
        yield return Row("a-");
        yield return Row("a.b");
        yield return Row("a_b");
        yield return Row("é");
        yield return Row("user@internal:8080/#");
        yield return Row("evil.example.com/#");
        yield return Row("169.254.169.254:80/x#");
        yield return Row("us-east-1/../..");
        yield return Row("us east 1");
        yield return Row("a\n");
        yield return Row("a\r");
        yield return Row("a\t");
        yield return Row("a\0");
        yield return Row("%61");
    }

    private static object[] Row(string value)
    {
        return new object[] { value };
    }
}
