namespace Persons
{
    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
        
        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public void DisplayInfo()
    {
        Console.WriteLine($"Person Name: {Name} | Age: {Age}");
    }

        public void Greet()
        {
            Console.WriteLine($"Hello, {Name}!");
        }
    }
}