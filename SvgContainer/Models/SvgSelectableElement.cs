using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SvgComponents.Models;

public abstract class SvgSelectableElement : SvgElement
{
    [Parameter] public string SelectedClassId { get; set; } = "svgelement-selected";
    [Parameter] public bool IsSelected { get; set; } = false;
    [Parameter] public bool IsSelectable { get; set; } = false;

    protected override Task OnClick(string type)
    {
        if (IsSelectable)
        {
            IsSelected = !IsSelected;
            //return Notify(type, "selected");
            return NotifySelectionChanged();
        }
        return base.OnClick(type);
    }

    protected Task NotifySelectionChanged()
    {
        return Parent.NotifySelectionChanged(this);
    }

    protected override string GetClassString()
    {
        if (IsSelected)
        {
            return $"{DefaultClassId} {SelectedClassId}";
        }
        else
        {
            return DefaultClassId;
        }

        //var classString = base.GetClassString();
        //if (IsSelected)
        //    classString += $" {SelectedClassId}";
        //return classString;
    }

}
