// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Google;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests;

/// <summary>Helpers shared by the tests ported from the split <c>GoogleCore</c> classes.</summary>
internal static class GoogleCoreTestSupport
{
    internal static void AssertCapabilities(
        string modelId,
        bool tools,
        bool fileSearch,
        bool gemini3
    )
    {
        var capabilities = GoogleModelCapability.Get(modelId);
        Assert.Equal(tools, capabilities.SupportsGemini2Tools);
        Assert.Equal(fileSearch, capabilities.SupportsFileSearch);
        Assert.Equal(gemini3, capabilities.UsesGemini3Features);
    }

    internal static GooglePartialArgument Arg(
        string path,
        string? text = null,
        bool? willContinue = null,
        double? number = null,
        bool? flag = null,
        bool hasNull = false
    )
    {
        var argument = new GooglePartialArgument
        {
            JsonPath = path,
            HasNull = hasNull,
            WillContinue = willContinue,
            NumberValue = number,
            BoolValue = flag,
        };
        if (text != null)
        {
            argument.HasString = true;
            argument.StringValue = text;
        }

        return argument;
    }

    internal static void AssertUpdate(
        GooglePartialArgumentsUpdate update,
        string json,
        string delta
    )
    {
        GoogleTestSupport.JsonEqual(update.Current, json);
        Assert.Equal(delta, update.TextDelta);
    }
}
