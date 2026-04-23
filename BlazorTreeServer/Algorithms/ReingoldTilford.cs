
namespace BlazorTreeServer.Algorithms;

using BlazorTreeServer.Models;
using System;

public static class ReingoldTilford
{
    public static LayoutResult Layout(
        TreeNode root,
        double horizontalSpacing,
        double verticalSpacing,
        double? centerX = null)
    {
        if (root == null) throw new ArgumentNullException(nameof(root));

        Initialize(root, parent: null);

        FirstWalk(root, horizontalSpacing);

        double minX = double.PositiveInfinity, maxX = double.NegativeInfinity;
        double minY = double.PositiveInfinity, maxY = double.NegativeInfinity;
        SecondWalk(root, m: 0.0, depth: 0, verticalSpacing,
                   ref minX, ref maxX, ref minY, ref maxY);

        double shift;
        if (centerX.HasValue)
        {
            double mid = (minX + maxX) / 2.0;
            shift = centerX.Value - mid;
        }
        else
        {
            shift = (minX == double.PositiveInfinity) ? 0 : -minX;
        }

        if (Math.Abs(shift) > 1e-9)
        {
            ApplyHorizontalShift(root, shift);
            minX += shift;
            maxX += shift;
        }

        return new LayoutResult
        {
            MinX = double.IsInfinity(minX) ? 0 : minX,
            MaxX = double.IsInfinity(maxX) ? 0 : maxX,
            MinY = double.IsInfinity(minY) ? 0 : minY,
            MaxY = double.IsInfinity(maxY) ? 0 : maxY
        };
    }

    private static void Initialize(TreeNode v, TreeNode parent)
    {
        v.Parent = parent;
        v.Prelim = 0;
        v.Mod = 0;
        v.Change = 0;
        v.Shift = 0;
        v.Thread = null;
        v.Ancestor = v;

        for (int i = 0; i < v.Children.Count; i++)
        {
            var child = v.Children[i];
            child.Number = i + 1; // 1-basiert
            Initialize(child, v);
        }
    }

    private static void FirstWalk(TreeNode v, double distance)
    {
        if (v.Children.Count == 0)
        {
            var leftSibling = LeftSibling(v);
            v.Prelim = leftSibling != null ? leftSibling.Prelim + distance : 0.0;
        }
        else
        {
            var defaultAncestor = v.Children[0];

            foreach (var w in v.Children)
            {
                FirstWalk(w, distance);
                defaultAncestor = Apportion(w, defaultAncestor, distance);
            }

            ExecuteShifts(v);

            double midpoint = (v.Children[0].Prelim + v.Children[v.Children.Count - 1].Prelim) / 2.0;
            var leftSibling = LeftSibling(v);

            if (leftSibling != null)
            {
                v.Prelim = leftSibling.Prelim + distance;
                v.Mod = v.Prelim - midpoint;
            }
            else
            {
                v.Prelim = midpoint;
            }
        }
    }

    private static TreeNode Apportion(TreeNode v, TreeNode defaultAncestor, double distance)
    {
        var w = LeftSibling(v);
        if (w == null) return defaultAncestor;

        var vir = v;
        var vor = v;
        var vil = w;
        var vol = v.LeftMostSibling;

        double sir = v.Mod;
        double sor = v.Mod;
        double sil = vil.Mod;
        double sol = vol.Mod;

        var nextRight = NextRight(vil);
        var nextLeft = NextLeft(vir);

        while (nextRight != null && nextLeft != null)
        {
            vil = nextRight;
            vir = nextLeft;
            vol = NextLeft(vol);
            vor = NextRight(vor);
            if (vor != null) vor.Ancestor = v;

            double shift = (vil.Prelim + sil) - (vir.Prelim + sir) + distance;
            if (shift > 0)
            {
                var a = Ancestor(vil, v, defaultAncestor);
                MoveSubtree(a, v, shift);
                sir += shift;
                sor += shift;
            }

            sil += vil.Mod;
            sir += vir.Mod;
            if (vol != null) sol += vol.Mod;
            if (vor != null) sor += vor.Mod;

            nextRight = NextRight(vil);
            nextLeft = NextLeft(vir);
        }

        if (nextRight != null && NextRight(vor) == null && vor != null)
        {
            vor.Thread = nextRight;
            vor.Mod += sil - sor;
        }

        if (nextLeft != null && NextLeft(vol) == null && vol != null)
        {
            vol.Thread = nextLeft;
            vol.Mod += sir - sol;
        }

        return defaultAncestor;
    }

    private static void MoveSubtree(TreeNode wl, TreeNode wr, double shift)
    {
        int subtrees = wr.Number - wl.Number;
        if (subtrees <= 0) subtrees = 1;

        double ratio = shift / subtrees;
        wr.Change -= ratio;
        wr.Shift += shift;
        wl.Change += ratio;

        wr.Prelim += shift;
        wr.Mod += shift;
    }

    private static void ExecuteShifts(TreeNode v)
    {
        double shift = 0.0;
        double change = 0.0;

        for (int i = v.Children.Count - 1; i >= 0; i--)
        {
            var w = v.Children[i];
            w.Prelim += shift;
            w.Mod += shift;
            change += w.Change;
            shift += w.Shift + change;
        }
    }

    private static TreeNode Ancestor(TreeNode vil, TreeNode v, TreeNode defaultAncestor)
    {
        if (vil.Ancestor != null && vil.Ancestor.Parent == v.Parent)
            return vil.Ancestor;

        return defaultAncestor;
    }

    private static TreeNode LeftSibling(TreeNode v)
    {
        if (v.Parent == null) return null;
        if (v.Number <= 1) return null;
        return v.Parent.Children[v.Number - 2];
    }

    private static TreeNode NextLeft(TreeNode v)
    {
        return v.Children.Count > 0 ? v.Children[0] : v.Thread;
    }

    private static TreeNode NextRight(TreeNode v)
    {
        return v.Children.Count > 0 ? v.Children[v.Children.Count - 1] : v.Thread;
    }

    private static void SecondWalk(
        TreeNode v,
        double m,
        int depth,
        double verticalSpacing,
        ref double minX, ref double maxX, ref double minY, ref double maxY)
    {
        v.X = v.Prelim + m;
        v.Y = (depth + 1) * verticalSpacing;

        if (v.X < minX) minX = v.X;
        if (v.X > maxX) maxX = v.X;
        if (v.Y < minY) minY = v.Y;
        if (v.Y > maxY) maxY = v.Y;

        foreach (var w in v.Children)
        {
            SecondWalk(w, m + v.Mod, depth + 1, verticalSpacing,
                       ref minX, ref maxX, ref minY, ref maxY);
        }
    }

    private static void ApplyHorizontalShift(TreeNode v, double shift)
    {
        v.X += shift;
        foreach (var child in v.Children)
            ApplyHorizontalShift(child, shift);
    }
}
