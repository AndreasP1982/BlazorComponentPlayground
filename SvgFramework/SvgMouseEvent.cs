using Microsoft.AspNetCore.Components.Web;

namespace SvgFramework;

public class SvgMouseEvent
{
    public MouseEventArgs Args { get; }
    public SvgNode Target { get; }

    public SvgMouseEvent(MouseEventArgs args, SvgNode target)
    {
        Args = args;
        Target = target;
    }
}
