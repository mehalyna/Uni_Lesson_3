namespace Uni_Lesson_3
{
    // Base class demonstrating encapsulation and inheritance
    public class Animal
    {
        // Private field - encapsulation
        private string _name;
        private int _age;

        // Public properties with validation
        public string Name
        {
            get => _name;
            set => _name = string.IsNullOrWhiteSpace(value) ? "Unknown" : value;
        }

        public int Age
        {
            get => _age;
            set => _age = value >= 0 ? value : 0;
        }

        // Constructor
        public Animal(string name, int age)
        {
            Name = name;
            Age = age;
        }

        // Virtual method - enables polymorphism
        public virtual void MakeSound()
        {
            Console.WriteLine($"{Name} makes a generic animal sound.");
        }

        // Regular method
        public void DisplayInfo()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}");
        }
    }

    // Derived class - demonstrates inheritance
    public class Dog : Animal
    {
        public string Breed { get; set; }

        public Dog(string name, int age, string breed) : base(name, age)
        {
            Breed = breed;
        }

        // Method overriding - demonstrates polymorphism
        public override void MakeSound()
        {
            Console.WriteLine($"{Name} the {Breed} barks: Woof! Woof!");
        }

        public void Fetch()
        {
            Console.WriteLine($"{Name} is fetching the ball!");
        }
    }

    // Another derived class
    public class Cat : Animal
    {
        public bool IsIndoor { get; set; }

        public Cat(string name, int age, bool isIndoor) : base(name, age)
        {
            IsIndoor = isIndoor;
        }

        // Method overriding - demonstrates polymorphism
        public override void MakeSound()
        {
            Console.WriteLine($"{Name} meows: Meow! Meow!");
        }

        public void Scratch()
        {
            Console.WriteLine($"{Name} is scratching the furniture!");
        }
    }
}