using System;

namespace Inheritance
{
    class Animal
    {
        public string name;

        public Animal()
        {
            name = "";
        }

        public Animal(string name)
        {
            this.name = name;
        }

        public void display()
        {
            Console.WriteLine($"I am an animal, my name is {name}");
        }
    }

    class Horse : Animal
    {
        public string breed;
        public int age;
        public string color;

        public Horse() : base()
        {
            breed = "";
            age = 0;
            color = "";
        }

        public Horse(string name, string breed, int age, string color)
            : base(name)
        {
            this.breed = breed;
            this.age = age;
            this.color = color;
        }

        public void displayHorse()
        {
            Console.WriteLine($"Horse Name: {name}");
            Console.WriteLine($"Breed: {breed}");
            Console.WriteLine($"Age: {age}");
            Console.WriteLine($"Color: {color}");
        }
    }

    class Cat : Animal
    {
        public string breed;
        public int age;
        public string favoriteToy;

        public Cat() : base()
        {
            breed = "";
            age = 0;
            favoriteToy = "";
        }

        public Cat(string name, string breed, int age, string favoriteToy)
            : base(name)
        {
            this.breed = breed;
            this.age = age;
            this.favoriteToy = favoriteToy;
        }

        public void displayCat()
        {
            Console.WriteLine($"Cat Name: {name}");
            Console.WriteLine($"Breed: {breed}");
            Console.WriteLine($"Age: {age}");
            Console.WriteLine($"Favorite Toy: {favoriteToy}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Animal myPet = new Animal();
            myPet.name = "Sparky";
            myPet.display();

            Console.WriteLine();

            Horse horse1 = new Horse();
            horse1.name = "Maximus";
            horse1.breed = "Quarter Horse";
            horse1.age = 5;
            horse1.color = "Tan";
            horse1.displayHorse();

            Console.WriteLine();

            Horse horse2 = new Horse("Lightning", "Arabian", 7, "Black");
            horse2.displayHorse();

            Console.WriteLine();

            Cat cat1 = new Cat();
            cat1.name = "Kitty";
            cat1.breed = "Tabby";
            cat1.age = 3;
            cat1.favoriteToy = "wind-up mouse";
            cat1.displayCat();

            Console.WriteLine();

            Cat cat2 = new Cat("Mocha", "Siamese", 2, "Laser Pointer");
            cat2.displayCat();

            Console.ReadLine();
        }
    }
}
