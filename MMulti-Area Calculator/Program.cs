namespace Multi_Area_Calculator;

class Program
{
    static void Main(string[] args)
    {
        // user input here later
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