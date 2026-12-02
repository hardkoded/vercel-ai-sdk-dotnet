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

/// <summary>Port of <c>baseten-provider.unit.test.ts</c> &gt; <c>BasetenProvider</c> &gt; <c>chatModel</c> &gt; <c>errorStructure</c>.</summary>
public sealed class ChatModelErrorStructureTests
{
    [Fact]
    [UpstreamTest(
        BasetenTestSupport.Provider
            + "chatModel > errorStructure::should parse the string envelope the Model APIs return",
        Coverage = UpstreamCoverage.Covered
    )]
    public void The_error_reader_accepts_a_string_envelope()
    {
        Assert.Equal(
            "please check the model you provided",
            OpenAICompatibleTransforms.BasetenError(
                "{\"error\":\"please check the model you provided\"}"
            )
        );
    }

    [Fact]
    [UpstreamTest(
        BasetenTestSupport.Provider
            + "chatModel > errorStructure::should parse the object envelope a dedicated deployment returns",
        Coverage = UpstreamCoverage.Covered
    )]
    public void The_error_reader_accepts_an_object_envelope()
    {
        Assert.Equal(
            "The model `not-a-real-model` does not exist.",
            OpenAICompatibleTransforms.BasetenError(
                "{\"error\":{\"code\":404,\"message\":\"The model `not-a-real-model` does not exist.\",\"param\":\"model\",\"type\":\"NotFoundError\"}}"
            )
        );
    }

    [Fact]
    [UpstreamTest(
        BasetenTestSupport.Provider
            + "chatModel > errorStructure::should parse an error object with a null param and string code",
        Coverage = UpstreamCoverage.Covered
    )]
    public void The_error_reader_accepts_a_null_param_and_string_code()
    {
        Assert.Equal(
            "Invalid value for `temperature`.",
            OpenAICompatibleTransforms.BasetenError(
                "{\"error\":{\"message\":\"Invalid value for `temperature`.\",\"param\":null,\"code\":\"invalid_request_error\",\"type\":\"BadRequestError\"}}"
            )
        );
    }

    [Fact]
    [UpstreamTest(
        BasetenTestSupport.Provider
            + "chatModel > errorStructure::should ignore unknown keys alongside the error",
        Coverage = UpstreamCoverage.Covered
    )]
    public void The_error_reader_ignores_unknown_keys()
    {
        Assert.Equal(
            "Model not found",
            OpenAICompatibleTransforms.BasetenError(
                "{\"error\":{\"message\":\"Model not found\"},\"request_id\":\"chatcmpl-abc123\"}"
            )
        );
    }

    [Fact]
    [UpstreamTest(
        BasetenTestSupport.Provider
            + "chatModel > errorStructure::should reject an error object without a message",
        Coverage = UpstreamCoverage.Covered
    )]
    public void The_error_reader_rejects_an_object_without_a_message()
    {
        Assert.Null(OpenAICompatibleTransforms.BasetenError("{\"error\":{\"code\":404}}"));
    }
}
