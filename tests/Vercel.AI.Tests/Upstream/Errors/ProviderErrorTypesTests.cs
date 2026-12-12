// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Prompt;
using Vercel.AI.Provider;
using Vercel.AI.Util;

namespace Vercel.AI.Tests.Upstream.Errors;

/// <summary>
/// The provider error types ported for <c>NoContentGeneratedError</c>, <c>LoadAPIKeyError</c>,
/// <c>LoadSettingError</c>, <c>InvalidStreamPartError</c>, and <c>InvalidMessageRoleError</c>.
/// Upstream has no runtime test file for these types at the parity commit; the load errors are
/// also asserted through the KlingAI, Tencent, and QuiverAI tests that upstream checks.
/// </summary>
public sealed class ProviderErrorTypesTests
{
    [Fact]
    public void NoContentGeneratedError_DefaultsItsMessageAndMarker()
    {
        var error = new NoContentGeneratedError();

        Assert.Equal("AI_NoContentGeneratedError", error.ErrorName);
        Assert.Equal("No content generated.", error.Message);
        Assert.True(NoContentGeneratedError.IsInstance(error));
        Assert.False(NoContentGeneratedError.IsInstance(new InvalidOperationException("x")));
        Assert.False(NoContentGeneratedError.IsInstance(null));
    }

    [Fact]
    public void NoContentGeneratedError_AcceptsACustomMessage()
    {
        var error = new NoContentGeneratedError("The provider returned nothing.");

        Assert.Equal("The provider returned nothing.", error.Message);
    }

    [Fact]
    public void LoadAPIKeyError_CarriesItsMarker()
    {
        var error = new LoadAPIKeyError("A key is missing.");

        Assert.Equal("AI_LoadAPIKeyError", error.ErrorName);
        Assert.Equal("A key is missing.", error.Message);
        Assert.True(LoadAPIKeyError.IsInstance(error));
        Assert.False(LoadAPIKeyError.IsInstance(new LoadSettingError("A key is missing.")));
    }

    [Fact]
    public void LoadSettingError_CarriesItsMarker()
    {
        var error = new LoadSettingError("A setting is missing.");

        Assert.Equal("AI_LoadSettingError", error.ErrorName);
        Assert.Equal("A setting is missing.", error.Message);
        Assert.True(LoadSettingError.IsInstance(error));
        Assert.False(LoadSettingError.IsInstance(null));
    }

    [Fact]
    public void InvalidStreamPartError_KeepsTheChunk()
    {
        var chunk = new TextDeltaStreamPart("text-1", "hello");
        var error = new InvalidStreamPartError(chunk, "Bad chunk.");

        Assert.Equal("AI_InvalidStreamPartError", error.ErrorName);
        Assert.Equal("Bad chunk.", error.Message);
        Assert.Same(chunk, error.Chunk);
        Assert.True(InvalidStreamPartError.IsInstance(error));
    }

    [Fact]
    public void InvalidMessageRoleError_DefaultsItsMessage()
    {
        var error = new InvalidMessageRoleError("custom");

        Assert.Equal("AI_InvalidMessageRoleError", error.ErrorName);
        Assert.Equal("custom", error.Role);
        Assert.Equal(
            "Invalid message role: 'custom'. Must be one of: \"system\", \"user\", \"assistant\", \"tool\".",
            error.Message
        );
        Assert.True(InvalidMessageRoleError.IsInstance(error));
    }

    [Fact]
    public void ConvertToLanguageModelMessage_ThrowsForAnUnknownRole()
    {
        var error = Assert.Throws<InvalidMessageRoleError>(() =>
            LanguageModelPrompts.ConvertToLanguageModelMessage(
                new OddRoleMessage(),
                new Dictionary<string, DownloadResult>()
            )
        );

        Assert.Equal("custom", error.Role);
    }

    private sealed class OddRoleMessage : ModelMessage
    {
        public OddRoleMessage()
            : base("custom") { }
    }
}
