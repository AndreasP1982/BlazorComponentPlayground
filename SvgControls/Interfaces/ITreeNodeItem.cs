using Microsoft.AspNetCore.Components;

namespace SvgControls.Interfaces;

public interface ITreeNodeItem
{
    public double Width { get; set; }
    public double Height { get; set; }
    public bool UseCssClassName { get; set; }
    public string CssClassName { get; set; }
    public RenderFragment RenderControl();
}
