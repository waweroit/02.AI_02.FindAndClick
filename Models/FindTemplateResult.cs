namespace FindAndClick.Models
{
    public sealed class FindTemplateResult
    {
        public bool Found { get; set; }
        public double Confidence { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public int CenterX { get; set; }
        public int CenterY { get; set; }
        public bool Clicked { get; set; }
        public string? DebugScreenshotPath { get; set; }
        public string? Error { get; set; }
    }
}