
namespace NewTreeBuilder
{
    public class TreeNode<T> where T : class
    {
        public double X { get; set; }
        public int Y { get; set; }
        public double Mod { get; set; }
        public TreeNode<T> Parent { get; set; }
        public List<TreeNode<T>> Children { get; set; }
        public double Width { get; set; }
        public int Height { get; set; }
        public T Item { get; set; }

        public TreeNode(T item, TreeNode<T> parent)
        {
            Item = item;
            Parent = parent;
            Children = new List<TreeNode<T>>();
        }

        public bool IsLeaf()
        {
            return this.Children.Count == 0;
        }

        public bool IsLeftMost()
        {
            if (this.Parent == null)
                return true;

            return this.Parent.Children[0] == this;
        }

        public bool IsRightMost()
        {
            if (this.Parent == null)
                return true;

            return this.Parent.Children[this.Parent.Children.Count - 1] == this;
        }

        public TreeNode<T> GetPreviousSibling()
        {
            if (Parent == null || IsLeftMost()) return null;

            return Parent.Children[Parent.Children.IndexOf(this) - 1];
        }

        public TreeNode<T> GetNextSibling()
        {
            if (Parent == null || IsRightMost()) return null;

            return Parent.Children[Parent.Children.IndexOf(this) + 1];
        }

        public TreeNode<T> GetLeftMostSibling()
        {
            if (this.Parent == null)
                return null;

            if (this.IsLeftMost())
                return this;

            return this.Parent.Children[0];
        }

        public TreeNode<T> GetLeftMostChild()
        {
            if (this.Children.Count == 0)
                return null;

            return this.Children[0];
        }

        public TreeNode<T> GetRightMostChild()
        {
            if (this.Children.Count == 0)
                return null;

            return this.Children[Children.Count - 1];
        }

        public override string ToString()
        {
            return Item.ToString();
        }
    }
}
