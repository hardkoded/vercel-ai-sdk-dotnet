// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using Vercel.AI.TogetherAI;
using static Vercel.AI.Tests.TogetherAITestSupport;

namespace Vercel.AI.Tests.TogetherAIImageModelTests;

/// <summary>Port of <c>togetherai-image-model.test.ts</c> &gt; <c>doGenerate</c> &gt; <c>warnings</c>.</summary>
public sealed class DoGenerateWarningsTests
{
    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-image-model.test.ts::doGenerate > warnings::should return aspectRatio warning when aspectRatio is provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Aspect_ratio_warns_and_is_not_sent()
    {
        var capture = new RequestCaptureHandler { ResponseBody = "{\"data\":[]}" };
        var model = Image(capture, "black-forest-labs/FLUX.1-dev");
        var result = await model.DoGenerateAsync(
            new ImageCallOptions("a cat") { AspectRatio = "16:9", Size = "1024x1024" },
            CancellationToken.None
        );
        Assert.Contains(result.CallWarnings, warning =>
            warning.Feature == "aspectRatio"
            && warning.Message
                == "This model does not support the `aspectRatio` option. Use `size` instead."
        );
        Assert.Null(JsonNode.Parse(capture.Requests[0].Body)!["aspect_ratio"]);
    }
}
