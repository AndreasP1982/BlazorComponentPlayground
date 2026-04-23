namespace BlazorPlayground.Models
{
    public abstract class SvgElementDefinition
    {
        public string Id { get; set; }
    }

    public class SvgCircleDefinition : SvgElementDefinition
    {
        public double Cx { get; set; }
        public double Cy { get; set; }
        public double R { get; set; }
        public string Fill { get; set; }
    }

    public class SvgRectDefinition : SvgElementDefinition
    {
        public double Width { get; set; }
        public double Height { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double RX { get; set; }
        public double RY { get; set; }
        public string Fill { get; set; }
    }
}
