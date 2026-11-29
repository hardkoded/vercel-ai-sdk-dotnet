// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Tests.Upstream.Middleware.WrapImageModel;

/// <summary>Port of <c>wrap-image-model.test.ts</c> &gt; <c>wrapImageModel</c> &gt; <c>image editing capabilities</c>.</summary>
public sealed class ImageEditingCapabilitiesTests
{
    private const string Id =
        "packages/ai/src/middleware/wrap-image-model.test.ts::wrapImageModel > image editing capabilities::";

    [Fact]
    [UpstreamTest(
        Id + "should preserve asynchronously resolved unknown capabilities",
        Coverage = UpstreamCoverage.Covered,
        Commit = "525efc552b",
        Note = "The upstream promise-valued capability is IImageCaller.ResolveSupports*InputsAsync."
    )]
    public async Task Should_preserve_asynchronously_resolved_unknown_capabilities()
    {
        var wrappedModel = new MockImageModel
        {
            SupportsFileInputsTask = Task.FromResult<bool?>(null),
            SupportsMaskInputsTask = Task.FromResult<bool?>(null),
        }.WrapImageModel(new LambdaImageMiddleware());

        Assert.Null(await wrappedModel.ResolveSupportsFileInputsAsync(CancellationToken.None));
        Assert.Null(await wrappedModel.ResolveSupportsMaskInputsAsync(CancellationToken.None));
    }

    [Fact]
    [UpstreamTest(
        Id + "should allow asynchronous overrides to mark support as unknown",
        Coverage = UpstreamCoverage.Covered,
        Commit = "525efc552b"
    )]
    public async Task Should_allow_asynchronous_overrides_to_mark_support_as_unknown()
    {
        var wrappedModel = new MockImageModel
        {
            SupportsFileInputs = true,
            SupportsMaskInputs = false,
        }.WrapImageModel(
            new LambdaImageMiddleware
            {
                OnOverrideSupportsFileInputsAsync = _ => Task.FromResult<bool?>(null),
                OnOverrideSupportsMaskInputsAsync = _ => Task.FromResult<bool?>(null),
            }
        );

        Assert.Null(await wrappedModel.ResolveSupportsFileInputsAsync(CancellationToken.None));
        Assert.Null(await wrappedModel.ResolveSupportsMaskInputsAsync(CancellationToken.None));
    }

    [Fact]
    [UpstreamTest(
        Id + "should pass through capabilities by default",
        Coverage = UpstreamCoverage.Covered,
        Commit = "525efc552b"
    )]
    public async Task Should_pass_through_capabilities_by_default()
    {
        var wrappedModel = new MockImageModel
        {
            SupportsFileInputsTask = Task.FromResult<bool?>(true),
            SupportsMaskInputs = false,
        }.WrapImageModel(new LambdaImageMiddleware());

        Assert.True(await wrappedModel.ResolveSupportsFileInputsAsync(CancellationToken.None));
        Assert.False(wrappedModel.SupportsMaskInputs);
    }

    [Fact]
    [UpstreamTest(
        Id + "should use middleware capability overrides",
        Coverage = UpstreamCoverage.Covered,
        Commit = "525efc552b"
    )]
    public async Task Should_use_middleware_capability_overrides()
    {
        var wrappedModel = new MockImageModel
        {
            SupportsFileInputs = false,
            SupportsMaskInputs = false,
        }.WrapImageModel(
            new LambdaImageMiddleware
            {
                OnOverrideSupportsFileInputs = _ => true,
                OnOverrideSupportsMaskInputsAsync = _ => Task.FromResult<bool?>(true),
            }
        );

        Assert.True(wrappedModel.SupportsFileInputs);
        Assert.True(await wrappedModel.ResolveSupportsMaskInputsAsync(CancellationToken.None));
    }

    [Fact]
    [UpstreamTest(
        Id + "should allow middleware to override known capabilities to unknown",
        Coverage = UpstreamCoverage.Covered,
        Commit = "525efc552b"
    )]
    public void Should_allow_middleware_to_override_known_capabilities_to_unknown()
    {
        var wrappedModel = new MockImageModel
        {
            SupportsFileInputs = true,
            SupportsMaskInputs = false,
        }.WrapImageModel(
            new LambdaImageMiddleware
            {
                OnOverrideSupportsFileInputs = _ => null,
                OnOverrideSupportsMaskInputs = _ => null,
            }
        );

        Assert.Null(wrappedModel.SupportsFileInputs);
        Assert.Null(wrappedModel.SupportsMaskInputs);
    }

    [Fact]
    [UpstreamTest(
        Id + "should preserve unknown capabilities",
        Coverage = UpstreamCoverage.Covered,
        Commit = "525efc552b"
    )]
    public void Should_preserve_unknown_capabilities()
    {
        var wrappedModel = new MockImageModel().WrapImageModel(new LambdaImageMiddleware());

        Assert.Null(wrappedModel.SupportsFileInputs);
        Assert.Null(wrappedModel.SupportsMaskInputs);
    }
}
