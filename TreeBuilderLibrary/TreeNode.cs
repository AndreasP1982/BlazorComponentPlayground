using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TreeBuilderLibrary;

public class TreeNode
{
    public string Id { get; set; } = "";
    public List<TreeNode> Children { get; } = new List<TreeNode>();

    // Ergebnis-Koordinaten (für das Zeichnen)
    public double X { get; set; }
    public double Y { get; set; }

    public double Middle { get; set; } = 0.0;
    public double Offset { get; set; } = 0.0;
    public double ChildrenWidth { get; set; } = 0.0;

    // Interne Felder für den Algorithmus
    public TreeNode? Parent { get; set; } = null;

}
