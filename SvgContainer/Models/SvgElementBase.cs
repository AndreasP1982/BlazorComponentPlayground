using Microsoft.AspNetCore.Components;

namespace SvgComponents.Models;

public abstract class SvgElementBase : ComponentBase
{
    [CascadingParameter] public SvgContainer Parent { get; set; }
    [Parameter] public string Id { get; set; }
    [Parameter] public string ClassId { get; set; }
    protected Task Notify(string type, string eventType)
    {
        return Parent?.Notify(new SvgElementEvent
        {
            Id = Id,
            Type = type,
            EventType = eventType
        }) ?? Task.CompletedTask;
    }

    protected Task OnClick(string type) => Notify(type, "click");
    protected Task OnMouseOver(string type) => Notify(type, "mouseover");
    protected Task OnMouseDown(string type) => Notify(type, "mousedown");
    protected Task OnMouseUp(string type) => Notify(type, "mouseup");
    
}
