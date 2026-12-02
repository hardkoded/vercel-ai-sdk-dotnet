// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using Vercel.AI.Baseten;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.BasetenTestSupport;

namespace Vercel.AI.Tests.BasetenProviderTests;

/// <summary>Port of <c>baseten-provider.unit.test.ts</c> &gt; <c>BasetenProvider</c> &gt; <c>Provider interface</c>.</summary>
public sealed class ProviderInterfaceTests
{
    [Fact]
    [UpstreamTest(
        BasetenTestSupport.Provider
            + "Provider interface::should allow calling provider as function",
        Coverage = UpstreamCoverage.Covered
    )]
    public void The_language_model_factory_takes_an_optional_id()
    {
        var provider = BasetenProvider.Create(new OpenAICompatibleOptions { ApiKey = "secret" });
        Assert.IsType<OpenAICompatibleLanguageModel>(provider.LanguageModel(string.Empty));
        Assert.IsType<OpenAICompatibleLanguageModel>(provider.LanguageModel("test-model"));
    }
}
