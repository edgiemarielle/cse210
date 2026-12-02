using System;

class Program
{
    static void Main(string[] args)
    {
        List<Shape> shapes = new List<Shape>();

        shapes.Add(new Square("green", 5));
        shapes.Add(new Rectangle(2.3, 4.2, "black"));
        shapes.Add(new Circle(3.2, "red"));

        foreach (Shape shape in shapes)
        {
            string color = shape.GetColor();
            double area = shape.GetArea();
            Console.WriteLine($"Color: {color}");
            Console.WriteLine($"Area: {area}");
            Console.WriteLine();
        }
    }
}