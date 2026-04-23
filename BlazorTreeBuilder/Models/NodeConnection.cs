namespace BlazorTreeBuilder.Models
{
    public class NodeConnection
    {
        public double StartX { get; set; }
        public double StartY { get; set; }
        public double EndX { get; set; }
        public double EndY { get; set; }

        public bool UseCurve => StartX != EndX;
    }
}
