using Microsoft.AspNetCore.Components;

namespace SvgComponents.Models;

public abstract class SvgContainer : SvgElement
{
    [Parameter] public SvgElement? Selected { get; set; } = null;

    [Parameter] public RenderFragment? ChildContent { get; set; }
    [Parameter] public SvgContainer? Parent { get; set; } = null;


}
