using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SvgFramework;

public class SvgScene
{
    public SvgNode Root { get; set; } = new GroupNode();
    public SelectionMode SelectionMode { get; set; } = SelectionMode.Single;
    private readonly HashSet<SvgNode> _selected = new();
    public IReadOnlyCollection<SvgNode> SelectedElements => _selected;
    public event Action<IReadOnlyCollection<SvgNode>>? OnSelectionChanged;
    public bool IsSelected(SvgNode node) => _selected.Contains(node);
    public void ClearSelection()
    {
        if (_selected.Count == 0) return;

        _selected.Clear();
        RaiseSelectionChanged();
    }

    public void Select(SvgNode node, bool additive = false)
    {
        if (SelectionMode == SelectionMode.Single)
        {
            if (_selected.Count == 1 && _selected.Contains(node))
                return;

            _selected.Clear();
            _selected.Add(node);
        }
        else
        {
            if (!additive)
                _selected.Clear();

            _selected.Add(node);

        }

        RaiseSelectionChanged();
    }

    public void ToggleSelection(SvgNode node)
    {
        if (SelectionMode == SelectionMode.Single)
        {
            Select(node);
            return;
        }

        if (_selected.Contains(node))
            _selected.Remove(node);
        else
            _selected.Add(node);

        RaiseSelectionChanged();
    }

    private void RaiseSelectionChanged()
    {
        OnSelectionChanged?.Invoke(SelectedElements);
    }

    public SvgNode? Hovered { get; set; }

    public double Zoom { get; set; } = 1.0;
    public double PanX { get; set; }
    public double PanY { get; set; }
}
