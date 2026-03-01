namespace Uni_Lesson_3
{
    // Abstract base class - demonstrates abstraction
    public abstract class Shape
    {
        public string Name { get; set; }
        public string Color { get; set; }

        protected Shape(string name, string color)
        {
            Name = name;
            Color = color;
        }

        // Abstract methods - must be implemented by derived classes
        public abstract double CalculateArea();
        public abstract double CalculatePerimeter();

        // Virtual method - can be overridden
        public virtual void Display()
        {
            Console.WriteLine($"\nShape: {Name}");
            Console.WriteLine($"Color: {Color}");
            Console.WriteLine($"Area: {CalculateArea():F2}");
            Console.WriteLine($"Perimeter: {CalculatePerimeter():F2}");
        }
    }

    // Concrete class - implements abstract methods
    public class Circle : Shape
    {
        public double Radius { get; set; }

        public Circle(double radius, string color) : base("Circle", color)
        {
            Radius = radius;
        }

        public override double CalculateArea()
        {
            return Math.PI * Radius * Radius;
        }

        public override double CalculatePerimeter()
        {
            return 2 * Math.PI * Radius;
        }
    }

    public class Rectangle : Shape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(double width, double height, string color) : base("Rectangle", color)
        {
            Width = width;
            Height = height;
        }

        public override double CalculateArea()
        {
            return Width * Height;
        }

        public override double CalculatePerimeter()
        {
            return 2 * (Width + Height);
        }

        public bool IsSquare()
        {
            return Math.Abs(Width - Height) < 0.001;
        }
    }

    public class Triangle : Shape
    {
        public double SideA { get; set; }
        public double SideB { get; set; }
        public double SideC { get; set; }

        public Triangle(double sideA, double sideB, double sideC, string color) : base("Triangle", color)
        {
            SideA = sideA;
            SideB = sideB;
            SideC = sideC;
        }

        public override double CalculateArea()
        {
            // Using Heron's formula
            double s = (SideA + SideB + SideC) / 2;
            return Math.Sqrt(s * (s - SideA) * (s - SideB) * (s - SideC));
        }

        public override double CalculatePerimeter()
        {
            return SideA + SideB + SideC;
        }
    }
}