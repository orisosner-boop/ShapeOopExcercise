using System;
using ShapeOopExcercise.Interfaces;

namespace ShapeOopExcercise.Models
{
    public class Circle : Shape, IRollable
    {
        public double Radius { get; set; }

        public Circle(double radius) : base()
        {
            this.Radius = radius;
        }

        public override double GetPerimeter()
        {
            return 2 * Math.PI * this.Radius;
        }

        public override double GetArea()
        {
            return Math.PI * this.Radius * this.Radius;
        }

        public void Roll()
        {
            Console.WriteLine("The circle is rolling");
        }

        public override string ToString()
        {
            return $"Circle, Radius: {this.Radius}, " +
                   base.ToString();
        }
    }
}