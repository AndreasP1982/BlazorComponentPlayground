using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TidyTreeBuchheimConsole.Models;

public class TreeNode
{
    public string Label;

    public TreeNode Parent;
    public List<TreeNode> Children = new();

    public double X;
    public double Y;

    public double Mod;
    public double Shift;
    public double Change;

    public TreeNode Thread;
    public TreeNode Ancestor;

    public int Number;
}
