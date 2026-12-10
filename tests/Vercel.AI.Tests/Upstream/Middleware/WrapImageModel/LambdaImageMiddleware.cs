// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.Middleware.WrapImageModel;

/// <summary>An image middleware object literal: each member is a delegate, like the upstream tests build them.</summary>
internal sealed class LambdaImageMiddleware : ImageModelMiddleware
{
    public Func<ImageModelCall, IImageModel, ImageModelCall>? OnTransformParams { get; init; }

    public Func<ImageModelWrapContext, Task<ImageModelResult>>? OnWrapGenerate { get; init; }

    public Func<IImageModel, string?>? OnOverrideProvider { get; init; }

    public Func<IImageModel, string?>? OnOverrideModelId { get; init; }

    public Func<IImageModel, int?>? OnOverrideMaxImagesPerCall { get; init; }

    public Func<IImageModel, bool?>? OnOverrideSupportsFileInputs { get; init; }

    public Func<IImageModel, bool?>? OnOverrideSupportsMaskInputs { get; init; }

    public Func<IImageModel, Task<bool?>>? OnOverrideSupportsFileInputsAsync { get; init; }

    public Func<IImageModel, Task<bool?>>? OnOverrideSupportsMaskInputsAsync { get; init; }

    public override Func<IImageModel, bool?>? OverrideSupportsFileInputs =>
        OnOverrideSupportsFileInputs;

    public override Func<IImageModel, bool?>? OverrideSupportsMaskInputs =>
        OnOverrideSupportsMaskInputs;

    public override Func<IImageModel, Task<bool?>>? OverrideSupportsFileInputsAsync =>
        OnOverrideSupportsFileInputsAsync;

    public override Func<IImageModel, Task<bool?>>? OverrideSupportsMaskInputsAsync =>
        OnOverrideSupportsMaskInputsAsync;

    public override Task<ImageModelCall> TransformParamsAsync(
        ImageModelCall call,
        IImageModel model,
        CancellationToken cancellationToken
    ) =>
        OnTransformParams is null
            ? base.TransformParamsAsync(call, model, cancellationToken)
            : Task.FromResult(OnTransformParams(call, model));

    public override Task<ImageModelResult> WrapGenerateAsync(
        ImageModelWrapContext context,
        CancellationToken cancellationToken
    ) =>
        OnWrapGenerate is null
            ? base.WrapGenerateAsync(context, cancellationToken)
            : OnWrapGenerate(context);

    public override string? OverrideProvider(IImageModel model) =>
        OnOverrideProvider?.Invoke(model);

    public override string? OverrideModelId(IImageModel model) => OnOverrideModelId?.Invoke(model);

    public override int? OverrideMaxImagesPerCall(IImageModel model) =>
        OnOverrideMaxImagesPerCall?.Invoke(model);
}
