using Microsoft.AspNetCore.Routing.Constraints;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SvgControls.Models;

public class TreeBuilderOptions
{
    public double NodeWidth { get; set; }
    public double NodeHeight { get; set; }
    public LayoutDistance Margin { get; set; } = new();
    public LayoutDistance Padding { get; set; } = new();
}
