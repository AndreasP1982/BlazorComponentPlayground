using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SvgFramework;

public abstract class SvgNode
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public Dictionary<string, object> Attributes { get; set; } = new();

    public List<SvgNode> Children { get; set; } = new();

    // Events
    public Action<SvgMouseEvent>? OnClick { get; set; }
    public Action<SvgMouseEvent>? OnMouseOver { get; set; }
    public Action<SvgMouseEvent>? OnMouseOut { get; set; }
    public Action<SvgMouseEvent>? OnMouseDown { get; set; }
    public Action<SvgMouseEvent>? OnMouseUp { get; set; }
}
