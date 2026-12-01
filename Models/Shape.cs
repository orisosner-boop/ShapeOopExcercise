using ShapeOopExcercise.Enums;

namespace ShapeOopExcercise.Models
{
    public abstract class Shape
    {
        private static int counter = 0;

        public string Id { get; private set; }

        public ShapeColor Color { get; set; }

        public Shape()
        {
            counter++;
            this.Id = counter.ToString("D9");
        }

        public abstract double GetPerimeter();

        public abstract double GetArea();

        public override string ToString()
        {
            return $"Id: {this.Id}, " +
                   $"Color: {this.Color}, " +
                   $"Perimeter: {GetPerimeter():F2}, " +
                   $"Area: {GetArea():F2}";
        }
    }
}