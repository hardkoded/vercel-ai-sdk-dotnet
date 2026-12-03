// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Deepgram;

namespace Vercel.AI.Tests.Upstream.Deepgram.DeepgramWarningText;

/// <summary>Port of <c>deepgram-warning-text.test.ts</c> &gt; <c>sanitizeWarningText</c>.</summary>
public sealed class SanitizeWarningTextTests
{
    private const char LineSeparator = (char)0x2028;

    private const char ParagraphSeparator = (char)0x2029;

    private const string Prefix =
        "packages/deepgram/src/deepgram-warning-text.test.ts::sanitizeWarningText::";

    [Fact]
    [UpstreamTest(Prefix + "leaves plain values unchanged", Coverage = UpstreamCoverage.Covered)]
    public void Leaves_plain_values_unchanged()
    {
        Assert.Equal("haley", Vercel.AI.Deepgram.DeepgramWarningText.SanitizeWarningText("haley"));
        Assert.Equal(
            "aura-2-helena-en",
            Vercel.AI.Deepgram.DeepgramWarningText.SanitizeWarningText("aura-2-helena-en")
        );
        Assert.Equal(
            "providerOptions.deepgram.smartFormat",
            Vercel.AI.Deepgram.DeepgramWarningText.SanitizeWarningText(
                "providerOptions.deepgram.smartFormat"
            )
        );
        Assert.Equal(
            "Grüße, 世界",
            Vercel.AI.Deepgram.DeepgramWarningText.SanitizeWarningText("Grüße, 世界")
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "replaces line breaks, separators, and other control characters with visible escapes",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Replaces_line_breaks_separators_and_other_control_characters_with_visible_escapes()
    {
        Assert.Equal(
            "a\\nb\\rc",
            Vercel.AI.Deepgram.DeepgramWarningText.SanitizeWarningText("a\nb\rc")
        );
        Assert.Equal("a\\tb", Vercel.AI.Deepgram.DeepgramWarningText.SanitizeWarningText("a\tb"));
        Assert.Equal(
            "a\\u2028b\\u2029c",
            Vercel.AI.Deepgram.DeepgramWarningText.SanitizeWarningText(
                "a" + LineSeparator + "b" + ParagraphSeparator + "c"
            )
        );
        Assert.Equal(
            "a\\u0000b\\u001bc\\u007fd\\u0085e",
            Vercel.AI.Deepgram.DeepgramWarningText.SanitizeWarningText(
                "a\u0000b\u001bc\u007fd\u0085e"
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "keeps key-shaped values used in warning features on one line",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Keeps_key_shaped_values_used_in_warning_features_on_one_line()
    {
        var key = "evil\nAI SDK Warning (deepgram.transcription / flux-general-en): forged";
        var sanitized = Vercel.AI.Deepgram.DeepgramWarningText.SanitizeWarningText(key);
        Assert.Equal(
            "evil\\nAI SDK Warning (deepgram.transcription / flux-general-en): forged",
            sanitized
        );
        Assert.DoesNotContain('\n', sanitized);
        Assert.DoesNotContain('\r', sanitized);
        Assert.DoesNotContain(LineSeparator, sanitized);
        Assert.DoesNotContain(ParagraphSeparator, sanitized);
    }
}
