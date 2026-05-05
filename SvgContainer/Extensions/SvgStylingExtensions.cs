using SvgComponents.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SvgComponents.Extensions;

public static class SvgStylingExtensions
{
    private static SvgElement AddStyle(this SvgElement element, string key, string value)
    {
        if (element.Styles.ContainsKey(key))
        {
            element.Styles[key] = value;
        }
        else
        {
            element.Styles.Add(key, value);
        }
        return element;
    }

    public static SvgElement WithStyle(this SvgElement element, string key, string value)
    {
        element.AddStyle(key, value);
        return element;
    }

    public static SvgElement WithBackgroundColor(this SvgElement element, string color)
    {
        element.AddStyle("background-color", color);
        return element;
    }

    public static SvgElement WithBorder(this SvgElement element, string border)
    {
        element.AddStyle("border", border);
        return element;
    }

    public static SvgElement WithBorderColor(this SvgElement element, string color)
    {
        element.AddStyle("border-color", color);
        return element;
    }

    public static SvgElement WithBorderWidth(this SvgElement element, string width)
    {
        element.AddStyle("border-width", width);
        return element;
    }

    public static SvgElement WithBorderRadius(this SvgElement element, string radius)
    {
        element.AddStyle("border-radius", radius);
        return element;
    }

    public static SvgElement WithOpacity(this SvgElement element, string opacity)
    {
        element.AddStyle("opacity", opacity);
        return element;
    }
    public static SvgElement WithFill(this SvgElement element, string fill)
    {
        element.AddStyle("fill", fill);
        return element;
    }
    public static SvgElement WithStroke(this SvgElement element, string stroke)
    {
        element.AddStyle("stroke", stroke);
        return element;
    }
    public static SvgElement WithStrokeWidth(this SvgElement element, string strokeWidth)
    {
        element.AddStyle("stroke-width", strokeWidth);
        return element;
    }

    public static SvgElement WithFontSize(this SvgElement element, string fontSize)
    {
        element.AddStyle("font-size", fontSize);
        return element;
    }
    public static SvgElement WithFontFamily(this SvgElement element, string fontFamily)
    {
        element.AddStyle("font-family", fontFamily);
        return element;
    }
    public static SvgElement WithFontWeight(this SvgElement element, string fontWeight)
    {
        element.AddStyle("font-weight", fontWeight);
        return element;
    }

    public static SvgElement WithTextColor(this SvgElement element, string color)
    {
        element.AddStyle("color", color);
        return element;
    }

    public static SvgElement WithTextAlign(this SvgElement element, string textAlign)
    {
        element.AddStyle("text-align", textAlign);
        return element;
    }

    public static SvgElement WithTextDecoration(this SvgElement element, string textDecoration)
    {
        element.AddStyle("text-decoration", textDecoration);
        return element;
    }

    public static SvgElement WithZIndex(this SvgElement element, string zIndex)
    {
        element.AddStyle("z-index", zIndex);
        return element;
    }
}
