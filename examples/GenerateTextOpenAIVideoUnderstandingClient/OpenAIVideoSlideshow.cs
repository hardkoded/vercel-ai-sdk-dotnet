// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using SkiaSharp;
using Vercel.AI;
using Vercel.AI.OpenAI;
using Vercel.AI.Prompt;
using Vercel.AI.Provider;

/// <summary>The slideshow helper of the example. Maps to <c>lib/openai-video-slideshow.ts</c>.</summary>
internal static class OpenAIVideoSlideshow
{
    // Each image is one second of a silent, 1 fps video.
    private static readonly string[] s_slides = ["data/comic-dog.png", "data/comic-owl.png"];
    private const string VideoId = "slideshow";

    /// <summary>Maps to <c>slideshowMessage</c>.</summary>
    public static UserModelMessage SlideshowMessage { get; } =
        new(
            new UserContentPart[]
            {
                FileContentPart.FromProviderReference(
                    "video/mp4",
                    new Dictionary<string, string> { ["openai"] = VideoId },
                    providerOptions: new OpenAIResponsesFilePartOptions
                    {
                        Execution = "client",
                    }.ToProviderOptions()
                ),
                new TextContentPart("Which two animals appear in the video, in order?"),
            }
        );

    /// <summary>Maps to <c>readSlideshow</c>.</summary>
    public static async Task<OpenAIVideoReadOutput> ReadSlideshowAsync(
        OpenAIVideoReadInput input,
        ToolExecutionOptions options
    )
    {
        if (input.VideoId != VideoId)
        {
            throw new InvalidOperationException("Unknown video ID.");
        }

        if (input.Type == "metadata")
        {
            return new OpenAIVideoReadOutput
            {
                Type = "metadata",
                Output = new OpenAIVideoReadOutputValue
                {
                    Metadata = new OpenAIVideoMetadata
                    {
                        DurationSeconds = s_slides.Length,
                        Width = 1024,
                        Height = 1024,
                        SourceFps = 1,
                        HasAudio = false,
                    },
                },
            };
        }

        if (input.Modalities?.Contains("frames") != true)
        {
            return new OpenAIVideoReadOutput
            {
                Type = "read",
                Output = new OpenAIVideoReadOutputValue { Text = "This slideshow has no audio." },
            };
        }

        var start = Math.Max(0, input.StartSeconds ?? 0);
        var end = Math.Min(s_slides.Length, input.EndSeconds ?? s_slides.Length);
        var fps = input.Frames?.Fps is > 0 ? input.Frames.Fps : 1;
        var crop = input.Frames?.Crop;
        var size = input.Frames?.Size;
        var frames = new List<OpenAIVideoFrame>();

        for (var i = 0; i < Math.Ceiling((end - start) * fps); i++)
        {
            var timestampSeconds = start + i / fps;
            using var source = SKBitmap.Decode(s_slides[(int)Math.Floor(timestampSeconds)]);
            using var frame = Process(source, crop, size);
            using var image = SKImage.FromBitmap(frame);
            using var jpeg = image.Encode(SKEncodedImageFormat.Jpeg, 100);
            frames.Add(
                new OpenAIVideoFrame
                {
                    TimestampSeconds = timestampSeconds,
                    ImageUrl = "data:image/jpeg;base64," + Convert.ToBase64String(jpeg.ToArray()),
                }
            );
        }

        return new OpenAIVideoReadOutput
        {
            Type = "read",
            Output = new OpenAIVideoReadOutputValue { Frames = frames },
        };
    }

    // sharp's extract (crop) and resize with fit: 'fill'.
    private static SKBitmap Process(
        SKBitmap source,
        OpenAIVideoFrameCrop? crop,
        OpenAIVideoFrameSize? size
    )
    {
        var current = source;
        if (crop != null)
        {
            var rect = new SKRectI(
                (int)crop.X,
                (int)crop.Y,
                (int)(crop.X + crop.Width),
                (int)(crop.Y + crop.Height)
            );
            var cropped = new SKBitmap(rect.Width, rect.Height);
            if (!current.ExtractSubset(cropped, rect))
            {
                cropped.Dispose();
                throw new InvalidOperationException("The crop is outside the frame.");
            }

            current = cropped;
        }

        if (size != null)
        {
            var resized = current.Resize(
                new SKImageInfo((int)size.Width, (int)size.Height),
                new SKSamplingOptions(SKFilterMode.Linear)
            );
            if (!ReferenceEquals(current, source))
            {
                current.Dispose();
            }

            current = resized;
        }

        // The caller disposes the result and the source: copy when nothing changed.
        return ReferenceEquals(current, source) ? source.Copy() : current;
    }
}
