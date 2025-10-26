namespace InheritanceAnimal.Class;

internal class Dog:Animal
{
    public string Breed;
    public Dog(string name, byte age, string sound, string breed):base(name, age, sound)
    {

        if (string.IsNullOrWhiteSpace(breed) && breed.Length<1)
        {
            
            breed = "XXXXXXX";
        }
        Breed = breed;
    }

}
