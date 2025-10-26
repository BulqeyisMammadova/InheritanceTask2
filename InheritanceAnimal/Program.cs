using InheritanceAnimal.Class;

namespace InheritanceAnimal
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Animal[] animals =
            {
                new Dog("Max", 3, "Haw", "Husky"),
                new Dog("Shila", 2, "Haw","PitBull"),
                new Cat("Leo",4,"Miau","Yellow"),
                new Cat("Fog",5,"Miau","Gary"),
                new Bird("Eagle",4,"Cikcik",15.5),
                new Bird("Parrot",2,"Cikcik",8.3)
            };

            foreach(var animal in animals)
            {
                animal.GetInfo();
            }
           
        }
    }
}
