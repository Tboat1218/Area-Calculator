using System.Collections;

namespace Multi_Area_Calculator;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter the radius of the circle");
        double radius = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine($"Area of circle:{CalculateArea(radius)}");
        Console.WriteLine("Enter the base of the triangle");
        double baseLength = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Enter the height of the triangle");
        double height = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine($"Area of triangle:{CalculateTriangleArea(baseLength, height)}");
        Console.WriteLine("Enter the side of the square: ");
        double side = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Enter the length of the rectangle");
        double length = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Enter the width of the rectangle: ");
        double width = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine($"Area of rectangle:{CalculateRectangleArea(length, width)}");
        
    }
    //Circle area
    static double CalculateArea(double radius)
    {
        return Math.PI * radius * radius;
    }
    //Triangle area
    static double CalculateTriangleArea(double baseLength, double height)
    {
        return 0.5 * baseLength * height;
    }
    // Square Area
    static double CalculateSquareArea(double side)
    {
        return side * side;
    }
    //retangle area
    static double CalculateRectangleArea(double length, double width)
    {
        return width * length;
    }
}