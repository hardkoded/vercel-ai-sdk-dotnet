// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.AmazonBedrock;
using Vercel.AI.Google;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Tests;

/// <summary>Amazon Bedrock runtime region validation.</summary>
public sealed class BedrockRuntimeRegionValidationTests
{
    [Theory]
    [InlineData("evil.example.com/#")]
    [InlineData("user@internal:8080/#")]
    [InlineData("us-east-1/../..")]
    [InlineData("us east 1")]
    [InlineData("")]
    [InlineData("region\n")]
    public async Task RejectsBeforeFetching(string region)
    {
        var handler = new ScriptedHandler();
        var provider = AmazonBedrockProvider.Create(
            new AmazonBedrockOptions
            {
                Region = region,
                AccessKeyId = "AKIA",
                SecretAccessKey = "secret",
                UtcNow = () => new DateTimeOffset(2020, 1, 1, 0, 0, 0, TimeSpan.Zero),
            },
            handler
        );
        var error = await Assert.ThrowsAsync<ArgumentException>(() =>
            provider.LanguageModel("m").DoGenerateAsync(Prompt(), CancellationToken.None)
        );
        Assert.Contains("AWS region must be a single DNS label", error.Message);
        Assert.Equal(0, handler.Calls);
    }

    private static LanguageModelCallOptions Prompt()
    {
        return new LanguageModelCallOptions
        {
            Prompt = new ModelMessage[] { new UserModelMessage("hi") },
        };
    }
}
