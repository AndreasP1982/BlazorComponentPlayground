
namespace BlazorTreeServer.Models;

using System.Collections.Generic;

public class TreeNode
{
    public string Id { get; set; } = "";
    public List<TreeNode> Children { get; } = new List<TreeNode>();

    // Ergebnis-Koordinaten (für das Zeichnen)
    public double X { get; internal set; }
    public double Y { get; internal set; }

    // Interne Felder für den Algorithmus
    internal TreeNode Parent;
    internal int Number;               // 1-basiert: Index in Parent.Children
    internal double Prelim;
    internal double Mod;
    internal double Change;
    internal double Shift;
    internal TreeNode Thread;
    internal TreeNode Ancestor;

    internal TreeNode LeftMostSibling =>
        Parent != null && Parent.Children.Count > 0 ? Parent.Children[0] : null;
}
