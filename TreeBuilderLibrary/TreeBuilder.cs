using Serilog;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TreeBuilderLibrary;

public class TreeBuilder
{
    private readonly ILogger _logger;

    public TreeBuilder(ILogger logger)
    {
        _logger = logger;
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

    public TreeDimensions GetTreeDimensions(TreeNode n,
        double nodeWidth,
        double nodeHeight,
        double horizontalSpacing,
        double verticalSpacing)
    {
        _logger.Information("GetTreeDimensions of node {id}", n.Id);

        if (n.Children.Count > 0)
        {
            //_logger.Information("Node {id} has {number} children", n.Id, n.Children.Count);
            double childrenWidth = 0.0;

            TreeDimensions dim = null;

            foreach (var child in n.Children)
            {
                child.Parent = n;
                dim = GetTreeDimensions(child, nodeWidth, nodeHeight, horizontalSpacing, verticalSpacing);
                childrenWidth += dim.Width;

                //_logger.Information("Childrenwidth of node {id} is {width}", n.Id, childrenWidth);
            }

            childrenWidth += (n.Children.Count - 1) * horizontalSpacing;
            _logger.Information("Childrenwidth including spacing of node {id} is {width}", n.Id, childrenWidth);

            n.ChildrenWidth = childrenWidth;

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

    public void Layout(TreeNode n, double nodeWidth)
    {
        _logger.Information("GetTreeDimensions of node {id}", n.Id);

        if (n.ChildrenWidth > 0)
        {
            if (n.Parent == null)
            {
                _logger.Information("Found ROOT node");
                n.Middle = n.ChildrenWidth / 2;
                n.Offset = 0.0;
            }
            else
            {
                _logger.Information("Childrenwidth={cw}", n.ChildrenWidth);
                n.Middle = n.Parent.Offset + (n.ChildrenWidth / 2);
                n.Parent.Offset += n.ChildrenWidth;
            }

            foreach (TreeNode c in n.Children)
            {
                Layout(c, nodeWidth);
            }
        }
        else
        {
            _logger.Information("Node {id} has no children. Setting nodewidth.", n.Id);
            n.Middle = n.Parent.Offset + (nodeWidth / 2);
            n.Parent.Offset += nodeWidth;
            _logger.Information("Node {id}: Middle={middle}, Parent Offset={offset}", n.Id, n.Middle, n.Parent.Offset);
        }
    
    }

}
