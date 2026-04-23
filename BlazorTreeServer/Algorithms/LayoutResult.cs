
namespace BlazorTreeServer.Algorithms;

public class LayoutResult
{
    public double MinX { get; internal set; }
    public double MaxX { get; internal set; }
    public double MinY { get; internal set; }
    public double MaxY { get; internal set; }

    public double Width => MaxX - MinX;
    public double Height => MaxY - MinY;
}
