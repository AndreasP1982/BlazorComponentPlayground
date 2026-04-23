namespace SvgControls.Models;

public class LayoutDistance
{
    public double Top { get; set; }
    public double Left { get; set; }
    public double Right { get; set; }
    public double Bottom { get; set; }

    public LayoutDistance()
    {
    }

    public LayoutDistance(double left, double top, double right, double bottom)
    {
        Left = left;
        Top = top;
        Right = right;
        Bottom = bottom;
    }

    public LayoutDistance(double horizontal, double vertical)
    {
        Top = vertical;
        Bottom = vertical;
        Left = horizontal;
        Right = horizontal;
    }
}
