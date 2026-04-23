using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DrawTreeAlgConsole
{
    internal class TreeNode
    {
        public double X { get; set; }
        public double Y { get; set; }
        public string Text { get; set; }
        public List<TreeNode> Children { get; set; } = new();
        public TreeNode Parent { get; set; }

        public bool IsLeftMost()
        {
            if (Parent == null) return true;

            if (Parent.Children.Count > 0 && Parent.Children[0] == this) return true;

            return false;
        }

        public bool IsRightMost()
        {
            if (Parent == null) return true;

            if (Parent.Children.Count > 0 && Parent.Children[^1] == this) return true;

            return false;
        }

        public TreeNode GetPreviousSibling()
        {
            if (Parent == null) return true;

        }
    }
}
