// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.WebFetch;

namespace Vercel.AI.Tests.Markdown;

/// <summary>
/// Port of defuddle's <c>tests/markdown.test.ts</c> &gt; <c>createMarkdownContent</c> &gt; <c>math conversion</c>.
/// Defuddle's own tests are not part of vercel/ai, so these carry no <c>UpstreamTest</c> link.
/// </summary>
public sealed class MathConversionTests
{
    [Fact]
    public void ShouldPreferMathMlOverDegradedDataLatex()
    {
        var markdown = DefuddleMarkdown.CreateMarkdownContent(
            """
            <p>
                Test
                <math data-latex="fan-outfan-in">
                    <mrow>
                        <msqrt><mi>x</mi></msqrt>
                        <mo>&#x2190;</mo>
                        <mi>y</mi>
                    </mrow>
                </math>
            </p>
            """
        );

        Assert.Contains("\\sqrt", markdown);
        Assert.Contains("\\leftarrow", markdown);
        Assert.DoesNotContain("fan-outfan-in", markdown);
    }

    [Fact]
    public void ShouldPreferComplexMathMlOverRenderedTextDataLatex()
    {
        var markdown = DefuddleMarkdown.CreateMarkdownContent(
            """
            <p>
                <math display="inline" data-latex="rt(θ)=πθ(at|st)πθold(at|st)">
                    <mrow>
                        <msub><mi>r</mi><mi>t</mi></msub>
                        <mo stretchy="false">(</mo><mi>θ</mi><mo stretchy="false">)</mo>
                        <mo>=</mo>
                        <mfrac>
                            <mrow>
                                <msub><mi>π</mi><mrow><mi>θ</mi></mrow></msub>
                                <mo stretchy="false">(</mo>
                                <msub><mi>a</mi><mi>t</mi></msub>
                                <mo stretchy="false">|</mo>
                                <msub><mi>s</mi><mi>t</mi></msub>
                                <mo stretchy="false">)</mo>
                            </mrow>
                            <mrow>
                                <msub>
                                    <mi>π</mi>
                                    <mrow><msub><mi>θ</mi><mrow><mtext>old</mtext></mrow></msub></mrow>
                                </msub>
                                <mo stretchy="false">(</mo>
                                <msub><mi>a</mi><mi>t</mi></msub>
                                <mo stretchy="false">|</mo>
                                <msub><mi>s</mi><mi>t</mi></msub>
                                <mo stretchy="false">)</mo>
                            </mrow>
                        </mfrac>
                    </mrow>
                </math>
            </p>
            """
        );

        Assert.Contains("$$", markdown);
        Assert.Contains("\\frac", markdown);
        Assert.Contains("r_{t}", markdown);
        Assert.Contains("\\pi_{\\theta}", markdown);
        Assert.Contains("\\theta_{\\text{old}}", markdown);
        Assert.DoesNotContain("rt(θ)=πθ(at|st)πθold(at|st)", markdown);
    }

    [Fact]
    public void ShouldWrapBlockAlignedMathMlInAnAlignedEnvironment()
    {
        var markdown = DefuddleMarkdown.CreateMarkdownContent(
            """
            <p>
                <math display="block">
                    <mtable>
                        <mtr>
                            <mtd><mi>a</mi></mtd>
                            <mtd><mo>=</mo></mtd>
                            <mtd><mi>b</mi></mtd>
                        </mtr>
                        <mtr>
                            <mtd><mi>c</mi></mtd>
                            <mtd><mo>=</mo></mtd>
                            <mtd><mi>d</mi></mtd>
                        </mtr>
                    </mtable>
                </math>
            </p>
            """
        );

        Assert.Contains("$$", markdown);
        Assert.Contains("\\begin{aligned}", markdown);
        Assert.Contains("&", markdown);
        Assert.Contains("\\\\", markdown);
        Assert.Contains("\\end{aligned}", markdown);
    }

    [Fact]
    public void ShouldTreatParagraphOnlyInlineMathAsBlockMath()
    {
        var markdown = DefuddleMarkdown.CreateMarkdownContent(
            """<p><math display="inline" data-latex="x^2">x2</math></p>"""
        );

        Assert.Equal("$$\nx^2\n$$", markdown.Trim());
    }

    [Fact]
    public void ShouldPreserveValidInlineDataLatexWithoutMathMl()
    {
        var markdown = DefuddleMarkdown.CreateMarkdownContent(
            """<p>Value <math data-latex="x^2">x2</math> now.</p>"""
        );

        Assert.Contains("Value $x^2$ now.", markdown);
    }

    [Fact]
    public void ShouldNotDoubleWrapExistingLatexEnvironments()
    {
        const string latex = "\\begin{align*}a&=b\\\\c&=d\\end{align*}";
        var markdown = DefuddleMarkdown.CreateMarkdownContent(
            $"""<p><math data-latex="{latex}">{latex}</math></p>"""
        );

        Assert.Contains("\\begin{align*}", markdown);
        Assert.Contains("\\end{align*}", markdown);
        Assert.DoesNotContain("\\begin{aligned}", markdown);
    }
}
