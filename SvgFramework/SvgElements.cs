using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SvgFramework;

public class GroupNode : SvgNode { }

public class RectNode : SvgNode
{
    public double X { get; set; }
    public double Y { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
}

public class CircleNode : SvgNode
{
    public double Cx { get; set; }
    public double Cy { get; set; }
    public double R { get; set; }
}

public class LineNode : SvgNode
{
    public double X1 { get; set; }
    public double Y1 { get; set; }
    public double X2 { get; set; }
    public double Y2 { get; set; }
}

public class PathNode : SvgNode
{
    public string Data { get; set; } = string.Empty;
}
