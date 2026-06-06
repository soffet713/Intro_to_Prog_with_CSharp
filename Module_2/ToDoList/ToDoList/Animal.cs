
namespace Animals {

    public interface IAnimal
    {
        void Eat();
    }

    public class Animal : IAnimal
    {
        public virtual void MakeSound()
        {
            Console.WriteLine("Make Animal Sounds.");
        }

        public virtual void Eat()
        {
            Console.WriteLine("Animal Eating Food.");
        }
    }

    public class Dog : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Bark.");
        }

        public override void Eat()
        {
            Console.WriteLine("Dog Eating a Bone.");
        }
    }

    public class Cat : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Meow.");
        }

        public override void Eat()
        {
            Console.WriteLine("Cat Eating Tuna.");
        }
    }
}