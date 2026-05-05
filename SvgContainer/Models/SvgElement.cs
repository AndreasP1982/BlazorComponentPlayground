using Microsoft.AspNetCore.Components;

namespace SvgComponents.Models;

public abstract class SvgElement : ComponentBase
{
    [CascadingParameter] public SvgScene Parent { get; set; }
    [Parameter] public string Id { get; set; }    
    [Parameter] public string DefaultClassId { get; set; } = "svgelement-default";
    [Parameter] public Dictionary<string, string> Styles { get; set; } = new();

    public string ClassString => GetClassString();

    protected virtual string GetClassString()
    {
        return DefaultClassId;
    }

    protected string GetStyleString()
    {
        string styleString = string.Join("; ", Styles.Select(kv => $"{kv.Key}: {kv.Value}"));

        return styleString;
    }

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

    protected override void OnInitialized()
    {
        Parent?.RegisterChild(this);        
    }
}
