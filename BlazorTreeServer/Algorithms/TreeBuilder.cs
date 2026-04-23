using BlazorTreeServer.Models;

namespace BlazorTreeServer.Algorithms;

public class TreeBuilder
{
    private readonly ILogger<TreeBuilder> _logger;

    public TreeBuilder(ILogger<TreeBuilder> logger)
    {
        _logger = logger;
    }

    public LayoutResult Layout(
        TreeNode root,
        double horizontalSpacing,
        double verticalSpacing,
        double? centerX = null)
    {
        _logger.LogInformation("Layout");

        if (root == null) throw new ArgumentNullException(nameof(root));

        var clone = CloneTreeNode(root);

        var dim = GetTreeDimensions(root, 80, 100, 20, 20);



        //Initialize(root, parent: null);

        //FirstWalk(root, horizontalSpacing);

        return new LayoutResult();

    }

    private TreeNode CloneTreeNode(TreeNode root)
    {
        TreeNode result = new TreeNode();
        result.Id = root.Id;

        foreach (var child in root.Children)
        {
            var node = CloneTreeNode(child);
            result.Children.Add(node);
        }

        return result;
    }

    private TreeDimensions GetTreeDimensions(TreeNode n,
        double nodeWidth,
        double nodeHeight,
        double horizontalSpacing,
        double verticalSpacing)
    {
        _logger.LogInformation("GetTreeDimensions of node {id}", n.Id);

        if (n.Children.Count > 0)
        {
            _logger.LogInformation("Node {id} has {number} children", n.Id, n.Children.Count);
            double childrenWidth = 0.0;

            TreeDimensions dim = null;

            foreach (var child in n.Children)
            {
                dim = GetTreeDimensions(child, nodeWidth, nodeHeight, horizontalSpacing, verticalSpacing);
                childrenWidth += dim.Width;
                
                _logger.LogInformation("Childrenwidth of node {id} is {width}", n.Id, childrenWidth);
            }

            childrenWidth += (n.Children.Count - 1) * horizontalSpacing;
            _logger.LogInformation("Childrenwidth including spacing of node {id} is {width}", n.Id, childrenWidth);

            if (dim != null)
            {
                return new TreeDimensions() { Heigth = nodeHeight + dim.Heigth + verticalSpacing, Width = childrenWidth };
            }
            else
            {
                return new TreeDimensions() { Heigth = nodeHeight + verticalSpacing, Width = childrenWidth };
            }

        }
        else
        {
            return new TreeDimensions() { Heigth = nodeHeight, Width = nodeWidth };
        }
    }

    private void SetLayout(TreeNode n, 
        double nodeWidth,
        double nodeHeight,
        double horizontalSpacing,
        double verticalSpacing)
    {
        _logger.LogInformation("SetLayout of node {id}", n.Id);



    }

    private void Initialize(TreeNode v, TreeNode parent)
    {
        v.Parent = parent;
        v.Prelim = 0;
        v.Mod = 0;
        v.Change = 0;
        v.Shift = 0;
        v.Thread = null;
        v.Ancestor = v;

        _logger.LogInformation("Node {id}", v.Id);

        for (int i = 0; i < v.Children.Count; i++)
        {
            var child = v.Children[i];
            child.Number = i + 1; // 1-basiert
            _logger.LogInformation("Child Number {id}", child.Number);
            Initialize(child, v);
        }
    }

    private void FirstWalk(TreeNode v, double distance)
    {
        _logger.LogInformation("FirstWalk for node {id}", v.Id);

        if (v.Children.Count == 0)
        {
            _logger.LogInformation("No children for node {id}", v.Id);
            var leftSibling = LeftSibling(v);
            v.Prelim = leftSibling != null ? leftSibling.Prelim + distance : 0.0;
        }
        else
        {
            var defaultAncestor = v.Children[0];
            _logger.LogInformation("defaultAncestor for node {id}: {defaultAncestor}", v.Id, defaultAncestor.Id);

            foreach (var w in v.Children)
            {
                _logger.LogInformation("Looping children for node {id}", v.Id);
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

    private TreeNode LeftSibling(TreeNode v)
    {
        _logger.LogInformation("Getting left sibling of node {id}", v.Id);

        if (v.Parent == null)
        {
            _logger.LogInformation("Node {id} has no parent. Returning null", v.Id);
            return null;
        }

        if (v.Number <= 1)
        {
            _logger.LogInformation("Number of node {id} is {number}. Returning null.", v.Id, v.Number);
            return null;
        }

        _logger.LogInformation("Found node {id}.", v.Parent.Children[v.Number - 2].Id);

        return v.Parent.Children[v.Number - 2];
    }

    private void ExecuteShifts(TreeNode v)
    {
        _logger.LogInformation("ExecuteShifts of node {id}", v.Id);

        double shift = 0.0;
        double change = 0.0;

        _logger.LogInformation("Starting shift of node {id}: {shift}", v.Id, shift);
        _logger.LogInformation("Starting change of node {id}: {change}", v.Id, change);

        for (int i = v.Children.Count - 1; i >= 0; i--)
        {
            var w = v.Children[i];
            w.Prelim += shift;
            w.Mod += shift;
            change += w.Change;
            shift += w.Shift + change;

            _logger.LogInformation("Iterated shift of node {id}: {shift}", v.Id, shift);
            _logger.LogInformation("Iterated change of node {id}: {change}", v.Id, change);
        }
    }

    private TreeNode Apportion(TreeNode v, TreeNode defaultAncestor, double distance)
    {
        _logger.LogInformation("Getting Apportion of node {id}", v.Id);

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

    private void MoveSubtree(TreeNode wl, TreeNode wr, double shift)
    {
        _logger.LogInformation("MoveSubtree");
        _logger.LogInformation("Node wl = {id}", wl.Id);
        _logger.LogInformation("Node wr = {id}", wr.Id);


        int subtrees = wr.Number - wl.Number;

        _logger.LogInformation("Number subtrees = {number}", subtrees);

        if (subtrees <= 0) subtrees = 1;

        double ratio = shift / subtrees;

        _logger.LogInformation("ratio = {ratio}", ratio);

        wr.Change -= ratio;
        wr.Shift += shift;
        wl.Change += ratio;

        wr.Prelim += shift;
        wr.Mod += shift;
    }

    private TreeNode Ancestor(TreeNode vil, TreeNode v, TreeNode defaultAncestor)
    {
        _logger.LogInformation("Getting Ancestor of node {id}", v.Id);
        _logger.LogInformation("Node vil = {id}", vil.Id);
        _logger.LogInformation("Node defaultAncestor = {id}", defaultAncestor.Id);

        if (vil.Ancestor != null && vil.Ancestor.Parent == v.Parent)
        {
            _logger.LogInformation("Returning vil");
            return vil.Ancestor;
        }

        _logger.LogInformation("Returning defaultAncestor");
        return defaultAncestor;
    }

    private TreeNode NextLeft(TreeNode v)
    {
        _logger.LogInformation("NextLeft node {id}", v.Id);
        _logger.LogInformation("Node is {id}", v.Children.Count > 0 ? v.Children[0]?.Id : v.Thread?.Id);

        return v.Children.Count > 0 ? v.Children[0] : v.Thread;
    }

    private TreeNode NextRight(TreeNode v)
    {
        _logger.LogInformation("NextRight of node {id}", v.Id);

        _logger.LogInformation("Node is {id}", v.Children.Count > 0 ? v.Children[v.Children.Count - 1]?.Id : v.Thread?.Id);
        return v.Children.Count > 0 ? v.Children[v.Children.Count - 1] : v.Thread;
    }


}
