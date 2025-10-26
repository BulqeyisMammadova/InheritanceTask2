namespace InheritanceAnimal.Class;

internal class Cat:Animal
{
    public string Color;
    public Cat(string name, byte age, string sound, string color):base(name,age,sound)
    {

        if (string.IsNullOrWhiteSpace(color) && color.Length < 3)
        {
            color = "XXXXXXX";
        }
        Color = color;
    }
    
}
