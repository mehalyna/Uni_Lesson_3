namespace Uni_Lesson_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Object-Oriented Programming Examples ===\n");

            // Example 1: Animal Inheritance and Polymorphism
            Console.WriteLine("--- Animal Examples ---");
            
            Dog myDog = new Dog("Buddy", 5, "Golden Retriever");
            myDog.DisplayInfo();
            myDog.MakeSound();
            myDog.Fetch();

            Console.WriteLine();

            Cat myCat = new Cat("Whiskers", 3, true);
            myCat.DisplayInfo();
            myCat.MakeSound();
            myCat.Scratch();

            Console.WriteLine();

            // Polymorphism - treating derived classes as base class
            Animal[] animals = { myDog, myCat, new Dog("Max", 2, "Beagle") };
            Console.WriteLine("Polymorphism Demo:");
            foreach (Animal animal in animals)
            {
                animal.MakeSound();
            }

            // Example 2: BankAccount Encapsulation
            Console.WriteLine("\n--- Bank Account Examples ---");
            
            BankAccount account = new BankAccount("ACC001", "John Doe", 1000m);
            account.DisplayAccountInfo();
            account.Deposit(500m);
            account.Withdraw(200m);
            account.Withdraw(2000m); // This will fail - insufficient funds
            account.DisplayAccountInfo();

            Console.WriteLine();

            SavingsAccount savings = new SavingsAccount("SAV001", "Jane Smith", 5000m, 0.05m);
            savings.DisplayAccountInfo();
            savings.ApplyInterest();
            savings.DisplayAccountInfo();

            // Example 3: Shape Abstraction and Polymorphism
            Console.WriteLine("\n--- Shape Examples ---");
            
            Circle circle = new Circle(5.0, "Red");
            circle.Display();

            Rectangle rectangle = new Rectangle(4.0, 6.0, "Blue");
            rectangle.Display();
            Console.WriteLine($"Is Square: {rectangle.IsSquare()}");

            Triangle triangle = new Triangle(3.0, 4.0, 5.0, "Green");
            triangle.Display();

            Console.WriteLine();

            // Polymorphism with shapes
            Shape[] shapes = { circle, rectangle, triangle };
            Console.WriteLine("All Shapes Total Area:");
            double totalArea = 0;
            foreach (Shape shape in shapes)
            {
                totalArea += shape.CalculateArea();
            }
            Console.WriteLine($"Total Area: {totalArea:F2}");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
