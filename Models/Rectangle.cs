namespace ShapeOopExcercise.Models
{
    public class Rectangle : Shape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(double width, double height) : base()
        {
            this.Width = width;
            this.Height = height;
        }

        public override double GetPerimeter()
        {
            return 2 * (this.Width + this.Height);
        }

        public override double GetArea()
        {
            return this.Width * this.Height;
        }

        public override string ToString()
        {
            return $"Rectangle, Width: {this.Width}, " +
                   $"Height: {this.Height}, " +
                   base.ToString();
        }
    }
}