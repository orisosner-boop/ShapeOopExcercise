using System;
using System.Collections.Generic;
using ShapeOopExcercise.Models;
using ShapeOopExcercise.Enums;

namespace ShapeOopExcercise
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Rectangle rectangle = new Rectangle(5, 3);
            Circle circle = new Circle(4);
            Triangle triangle = new Triangle(3, 4, 5);

            rectangle.Color = ShapeColor.Red;
            circle.Color = ShapeColor.Blue;
            triangle.Color = ShapeColor.Green;

            List<Shape> shapes = new List<Shape>();

            shapes.Add(rectangle);
            shapes.Add(circle);
            shapes.Add(triangle);

            foreach (Shape shape in shapes)
            {
                Console.WriteLine(shape.ToString());
            }

            circle.Roll();

            Dictionary<string, Shape> shapesDictionary =
                new Dictionary<string, Shape>();

            foreach (Shape shape in shapes)
            {
                shapesDictionary.Add(shape.Id, shape);
            }

            Console.WriteLine();
            Console.WriteLine("Dictionary:");

            foreach (KeyValuePair<string, Shape> pair in shapesDictionary)
            {
                Console.WriteLine($"Key: {pair.Key}, Value: {pair.Value}");
            }
        }
    }
}