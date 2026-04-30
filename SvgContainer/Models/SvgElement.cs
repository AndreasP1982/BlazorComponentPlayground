using Microsoft.AspNetCore.Components;

namespace SvgComponents.Models;

public abstract class SvgElement : ComponentBase
{
    [Parameter] public string Id { get; set; }
    [Parameter] public string ClassId { get; set; }
    [Parameter] public Dictionary<string, string> Styles { get; set; } = new();


}
