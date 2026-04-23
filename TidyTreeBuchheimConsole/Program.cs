using System.Text;
using TidyTreeBuchheimConsole.Models;

namespace TidyTreeBuchheimConsole;

internal class Program
{
    const double LevelHeight = 80;
    const double SiblingSpacing = 40;
    
    const double XOffset = 20;
    const double YOffset = 20;


    static void Main()
    {
        var root = BuildSampleTree();

        AssignNumbers(root);
        FirstWalk(root);
        SecondWalk(root);

        ApplyOffset(root, XOffset, YOffset);

        var svg = GenerateSvg(root);
        File.WriteAllText("tree.svg", svg);

        Console.WriteLine("SVG generated: tree.svg");
    }

    static TreeNode BuildSampleTree()
    {
        var root = new TreeNode { Label = "A" };

        var b = new TreeNode { Label = "B" };
        var c = new TreeNode { Label = "C" };

        var n = new TreeNode { Label = "N" };

        root.Children.AddRange(new[] { b, c, n });

        var d = new TreeNode { Label = "D" };
        var e = new TreeNode { Label = "E" };
        var f = new TreeNode { Label = "F" };
        var g = new TreeNode { Label = "G" };
        var h = new TreeNode { Label = "H" };

        var m = new TreeNode { Label = "M" };
        var o = new TreeNode { Label = "O" };
        var p = new TreeNode { Label = "P" };

        n.Children.AddRange(new[] {m, o, p });

        b.Children.Add(d);
        b.Children.Add(e);
        b.Children.Add(g);

        c.Children.Add(f);
        c.Children.Add(h);



        return root;
    }

    static void AssignNumbers(TreeNode node)
    {
        for (int i = 0; i < node.Children.Count; i++)
        {
            node.Children[i].Number = i;
            node.Children[i].Parent = node;
            AssignNumbers(node.Children[i]);
        }
    }

    static void FirstWalk(TreeNode v)
    {
        if (v.Children.Count == 0)
        {
            if (v.Number > 0)
                v.X = v.Parent.Children[v.Number - 1].X + SiblingSpacing;
            else
                v.X = 0;
        }
        else
        {
            TreeNode defaultAncestor = v.Children[0];

            foreach (var w in v.Children)
            {
                FirstWalk(w);
                defaultAncestor = Apportion(w, defaultAncestor);
            }

            ExecuteShifts(v);

            double midpoint = (v.Children.First().X + v.Children.Last().X) / 2;

            if (v.Number > 0)
            {
                v.X = v.Parent.Children[v.Number - 1].X + SiblingSpacing;
                v.Mod = v.X - midpoint;
            }
            else
            {
                v.X = midpoint;
            }
        }
    }

    static TreeNode Apportion(TreeNode v, TreeNode defaultAncestor)
    {
        if (v.Number == 0)
            return defaultAncestor;

        var leftSibling = v.Parent.Children[v.Number - 1];

        var vir = v;
        var vor = v;
        var vil = leftSibling;
        var vol = v.Parent.Children[0];

        double sir = v.Mod;
        double sor = v.Mod;
        double sil = vil.Mod;
        double sol = vol.Mod;

        while (NextRight(vil) != null && NextLeft(vir) != null)
        {
            vil = NextRight(vil);
            vir = NextLeft(vir);
            vol = NextLeft(vol);
            vor = NextRight(vor);

            double shift = (vil.X + sil) - (vir.X + sir) + SiblingSpacing;

            if (shift > 0)
            {
                MoveSubtree(Ancestor(vil, v, defaultAncestor), v, shift);
                sir += shift;
                sor += shift;
            }

            sil += vil.Mod;
            sir += vir.Mod;
            sol += vol.Mod;
            sor += vor.Mod;
        }

        if (NextRight(vil) != null && NextRight(vor) == null)
        {
            vor.Thread = NextRight(vil);
            vor.Mod += sil - sor;
        }

        if (NextLeft(vir) != null && NextLeft(vol) == null)
        {
            vol.Thread = NextLeft(vir);
            vol.Mod += sir - sol;
            defaultAncestor = v;
        }

        return defaultAncestor;
    }

    static TreeNode NextLeft(TreeNode node)
        => node.Children.Count > 0 ? node.Children[0] : node.Thread;

    static TreeNode NextRight(TreeNode node)
        => node.Children.Count > 0 ? node.Children[^1] : node.Thread;

    static void MoveSubtree(TreeNode wl, TreeNode wr, double shift)
    {
        int subtrees = wr.Number - wl.Number;

        wr.Change -= shift / subtrees;
        wr.Shift += shift;

        wl.Change += shift / subtrees;

        wr.X += shift;
        wr.Mod += shift;
    }

    static void ExecuteShifts(TreeNode v)
    {
        double shift = 0;
        double change = 0;

        for (int i = v.Children.Count - 1; i >= 0; i--)
        {
            var w = v.Children[i];

            w.X += shift;
            w.Mod += shift;

            change += w.Change;
            shift += w.Shift + change;
        }
    }

    static TreeNode Ancestor(TreeNode vil, TreeNode v, TreeNode defaultAncestor)
    {
        if (v.Parent.Children.Contains(vil.Ancestor))
            return vil.Ancestor;

        return defaultAncestor;
    }

    static void SecondWalk(TreeNode v, double m = 0, int depth = 0)
    {
        v.X += m;
        v.Y = depth * LevelHeight;

        foreach (var w in v.Children)
            SecondWalk(w, m + v.Mod, depth + 1);
    }

    static void ApplyOffset(TreeNode v, double xOffset, double yOffset)
    {
        v.X += xOffset;
        v.Y += yOffset;

        foreach (var w in v.Children)
        {
            ApplyOffset(w, xOffset, yOffset);
        }
    }

    static string GenerateSvg(TreeNode root)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<svg xmlns='http://www.w3.org/2000/svg'>");

        DrawEdges(root, sb);
        DrawNodes(root, sb);

        sb.AppendLine("</svg>");
        return sb.ToString();
    }

    static void DrawEdges(TreeNode node, StringBuilder sb)
    {
        foreach (var child in node.Children)
        {
            sb.AppendLine($"<line x1='{node.X}' y1='{node.Y}' x2='{child.X}' y2='{child.Y}' stroke='black' />");
            DrawEdges(child, sb);
        }
    }

    static void DrawNodes(TreeNode node, StringBuilder sb)
    {
        sb.AppendLine($"<circle cx='{node.X}' cy='{node.Y}' r='10' fill='lightblue' stroke='black' />");
        sb.AppendLine($"<text x='{node.X}' y='{node.Y + 4}' text-anchor='middle' font-size='10'>{node.Label}</text>");

        foreach (var child in node.Children)
            DrawNodes(child, sb);
    }
}
