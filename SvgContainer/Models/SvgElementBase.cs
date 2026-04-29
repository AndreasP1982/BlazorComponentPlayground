using Microsoft.AspNetCore.Components;

namespace SvgComponents.Models;

public abstract class SvgElementBase : ComponentBase
{
    [CascadingParameter] public SvgContainer Parent { get; set; }
    [Parameter] public string Id { get; set; }
    [Parameter] public string ClassId { get; set; }
    [Parameter] public double HoverScale { get; set; }
    [Parameter] public bool UseHoverScale { get; set; }
    [Parameter] public bool IsSelected { get; set; }
    protected Task Notify(string type, string eventType)
    {
        return Parent?.Notify(new SvgElementEvent
        {
            Id = Id,
            Type = type,
            EventType = eventType
        }) ?? Task.CompletedTask;
    }


    protected virtual Task OnClick(string type) => Notify(type, "click");
    protected virtual Task OnMouseOver(string type) => Notify(type, "mouseover");
    protected virtual Task OnMouseOut(string type) => Notify(type, "mouseout");
    protected virtual Task OnMouseDown(string type) => Notify(type, "mousedown");
    protected virtual Task OnMouseUp(string type) => Notify(type, "mouseup");
    protected Task OnSelected(string type) => Notify(type, "selected");
    
}
