using System;

namespace ShapeOopExcercise.Models
{
    public class Triangle : Shape
    {
        public double A { get; set; }
        public double B { get; set; }
        public double C { get; set; }

        public Triangle(double a, double b, double c) : base()
        {
            this.A = a;
            this.B = b;
            this.C = c;
        }

        public override double GetPerimeter()
        {
            return this.A + this.B + this.C;
        }

        public override double GetArea()
        {
            double s = GetPerimeter() / 2;

            return Math.Sqrt(s * (s - this.A) *
                             (s - this.B) * (s - this.C));
        }

        public override string ToString()
        {
            return $"Triangle, A: {this.A}, " +
                   $"B: {this.B}, C: {this.C}, " +
                   base.ToString();
        }
    }
}