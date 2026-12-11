// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;
using Vercel.AI.Tests.Upstream;
using InworldProviderType = Vercel.AI.Inworld.InworldProvider;

namespace Vercel.AI.Tests.InworldError;

public sealed class InworldErrorDataSchemaTests
{
    private const string Prefix =
        "packages/inworld/src/inworld-error.test.ts::inworldErrorDataSchema::";

    [Fact]
    [UpstreamTest(
        Prefix + "should parse an Inworld gRPC-style error",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_parse_an_Inworld_gRPC_style_error()
    {
        const string error =
            "{\"code\":5,\"message\":\"Unknown voice: John not found!\",\"details\":[]}";
        var result = JsonParsing.SafeParse(error, InworldProviderType.ErrorSchema);
        Assert.True(result.Success);
        JsonAssert.Equal(result.Value!.Value, error);
        JsonAssert.Equal(result.RawValue!.Value, error);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should parse an error with structured details",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_parse_an_error_with_structured_details()
    {
        const string error =
            "{\"code\":3,\"message\":\"Unsupported audio encoding.\",\"details\":[{\"@type\":\"type.googleapis.com/google.rpc.BadRequest\"}]}";
        Assert.True(JsonParsing.SafeParse(error, InworldProviderType.ErrorSchema).Success);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should tolerate a payload without message or details",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_tolerate_a_payload_without_message_or_details()
    {
        Assert.True(
            JsonParsing.SafeParse("{\"code\":16}", InworldProviderType.ErrorSchema).Success
        );
    }
}
