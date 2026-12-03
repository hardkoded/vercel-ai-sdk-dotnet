// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.WebFetch.MathMlToLatex;

/// <summary>Pairs sibling fence operators such as ( ) and | | into mfenced elements.</summary>
internal sealed class FenceNormalizer(MathMLElement root)
{
    public void Normalize()
    {
        var stack = new Stack<MathMLElement>();
        stack.Push(root);
        while (stack.Count > 0)
        {
            var node = stack.Pop();
            var children = node.Children;
            if (children == null || children.Count == 0)
            {
                continue;
            }

            var paired = new FencePairing(children).Pair();
            if (!ReferenceEquals(paired, children))
            {
                children.Clear();
                children.AddRange(paired);
            }

            foreach (var child in children)
            {
                stack.Push(child);
            }
        }
    }
}

internal sealed class FencePairing(List<MathMLElement> children)
{
    private static readonly HashSet<string> Openers = ["(", "[", "{"];
    private static readonly HashSet<string> Closers = [")", "]", "}"];

    // Single bar plus the double-bar family: bars toggle, so a sibling pair is read as an absolute
    // value or norm, while an odd leftover spills back and keeps its standalone meaning.
    private static readonly HashSet<string> Bars = ["|", .. MathMlConstants.DoubleBarFenceGlyphs];

    private static readonly HashSet<string> ScriptElements = ["msub", "msup", "msubsup"];

    private sealed class Frame(MathMLElement opener)
    {
        public MathMLElement Opener { get; } = opener;

        public List<MathMLElement> Content { get; } = [];
    }

    public List<MathMLElement> Pair()
    {
        var root = new List<MathMLElement>();
        var openFrames = new List<Frame>();
        var current = root;
        var paired = false;
        foreach (var child in children)
        {
            var top = openFrames.Count > 0 ? openFrames[openFrames.Count - 1] : null;
            if (OpensFrame(child, top))
            {
                var frame = new Frame(child);
                openFrames.Add(frame);
                current = frame.Content;
                continue;
            }

            if (ClosesFrame(child, top))
            {
                var frame = Pop(openFrames);
                current = openFrames.Count > 0 ? openFrames[openFrames.Count - 1].Content : root;
                current.Add(MakeFence(frame.Opener, child, frame.Content));
                paired = true;
                continue;
            }

            var scriptCloser = ScriptBaseCloser(child, top);
            if (scriptCloser != null)
            {
                var frame = Pop(openFrames);
                current = openFrames.Count > 0 ? openFrames[openFrames.Count - 1].Content : root;
                var fence = MakeFence(frame.Opener, scriptCloser, frame.Content);
                current.Add(
                    new MathMLElement
                    {
                        Name = child.Name,
                        Value = child.Value,
                        Attributes = child.Attributes,
                        Children = [fence, .. child.Children.Skip(1)],
                    }
                );
                paired = true;
                continue;
            }

            current.Add(child);
        }

        if (!paired)
        {
            return children;
        }

        foreach (var frame in openFrames)
        {
            root.Add(frame.Opener);
            root.AddRange(frame.Content);
        }

        return root;
    }

    private static Frame Pop(List<Frame> frames)
    {
        var frame = frames[frames.Count - 1];
        frames.RemoveAt(frames.Count - 1);
        return frame;
    }

    private static MathMLElement MakeFence(
        MathMLElement opener,
        MathMLElement closer,
        List<MathMLElement> content
    ) =>
        new()
        {
            Name = "mfenced",
            Value = string.Empty,
            Children = [content.Count == 1 ? content[0] : WrapInRow(content)],
            Attributes = new Dictionary<string, string>
            {
                ["open"] = opener.Value.TrimJs(),
                ["close"] = closer.Value.TrimJs(),
            },
        };

    private static MathMLElement WrapInRow(List<MathMLElement> rowChildren) =>
        new()
        {
            Name = "mrow",
            Value = string.Empty,
            Children = rowChildren,
        };

    private static MathMLElement? ScriptBaseCloser(MathMLElement child, Frame? top)
    {
        if (top == null || !IsBar(top.Opener))
        {
            return null;
        }

        if (!ScriptElements.Contains(child.Name) || child.Children.Count == 0)
        {
            return null;
        }

        var baseElement = child.Children[0];
        var bar =
            baseElement.Name == "mrow" && baseElement.Children.Count == 1
                ? baseElement.Children[0]
                : baseElement;
        if (bar.Name != "mo" || bar.Value.TrimJs() != top.Opener.Value.TrimJs())
        {
            return null;
        }

        return bar;
    }

    private static bool OpensFrame(MathMLElement child, Frame? top)
    {
        if (IsOpener(child))
        {
            return true;
        }

        return IsBar(child) && !ClosesBar(child, top);
    }

    private static bool ClosesFrame(MathMLElement child, Frame? top)
    {
        if (top == null)
        {
            return false;
        }

        if (IsCloser(child) && IsOpener(top.Opener))
        {
            return true;
        }

        return ClosesBar(child, top);
    }

    private static bool ClosesBar(MathMLElement child, Frame? top)
    {
        if (top == null || !IsBar(child) || !IsBar(top.Opener))
        {
            return false;
        }

        return top.Opener.Value.TrimJs() == child.Value.TrimJs();
    }

    private static bool IsOpener(MathMLElement element) =>
        element.Name == "mo" && Openers.Contains(element.Value.TrimJs());

    private static bool IsCloser(MathMLElement element) =>
        element.Name == "mo" && Closers.Contains(element.Value.TrimJs());

    private static bool IsBar(MathMLElement element) =>
        element.Name == "mo" && Bars.Contains(element.Value.TrimJs());
}

/// <summary>Flags tables and rows that are not wrapped by an mfenced or another table.</summary>
internal sealed class TableAnnotator(MathMLElement root)
{
    public void Normalize()
    {
        var stack = new Stack<(MathMLElement Node, bool InsideMtable, bool Wrapped)>();
        stack.Push((root, false, false));
        while (stack.Count > 0)
        {
            var (node, insideMtable, wrapped) = stack.Pop();
            Annotate(node, insideMtable, wrapped);
            PushChildren(node, insideMtable, wrapped, stack);
        }
    }

    private static void Annotate(MathMLElement node, bool insideMtable, bool wrapped)
    {
        if (node.Name == "mtable")
        {
            if (insideMtable)
            {
                node.Attributes["innerTable"] = "innerTable";
            }
            else if (!wrapped)
            {
                node.Attributes["bareTable"] = "bareTable";
            }
        }

        if (node.Name == "mtr" && !insideMtable)
        {
            node.Attributes["bareRow"] = "bareRow";
        }
    }

    private static void PushChildren(
        MathMLElement node,
        bool insideMtable,
        bool wrapped,
        Stack<(MathMLElement Node, bool InsideMtable, bool Wrapped)> stack
    )
    {
        var childInsideMtable = insideMtable || node.Name == "mtable";
        var childWrapped = wrapped || node.Name == "mfenced";
        var linearSystemTable = LinearSystemPattern.Matches(node) ? node.Children[1] : null;
        foreach (var child in node.Children)
        {
            stack.Push(
                (
                    child,
                    childInsideMtable,
                    childWrapped || ReferenceEquals(child, linearSystemTable)
                )
            );
        }
    }
}

internal static class TreeToLatex
{
    /// <summary>Converts a tree iteratively, children before parents, so deep trees stay flat.</summary>
    public static string ConvertTreeToLatex(MathMLElement root)
    {
        new FenceNormalizer(root).Normalize();
        new TableAnnotator(root).Normalize();

        var memo = new ConversionMemo();
        var stack = new Stack<(MathMLElement Node, bool Visited)>();
        stack.Push((root, false));
        while (stack.Count > 0)
        {
            var (node, visited) = stack.Pop();
            if (!visited)
            {
                stack.Push((node, true));
                for (var i = node.Children.Count - 1; i >= 0; i--)
                {
                    stack.Push((node.Children[i], false));
                }

                continue;
            }

            memo.Values[node] = MathMLElementToLatexConverterAdapter
                .ToLatexConverter(node, memo)
                .Convert();
        }

        return memo.Values.TryGetValue(root, out var latex) ? latex : string.Empty;
    }
}
