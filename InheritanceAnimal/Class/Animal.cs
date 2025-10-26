namespace InheritanceAnimal.Class;

internal class Animal
{
    public string Name;
    public byte Age;
    public string Sound;

    public Animal(string name, byte age, string sound)
    {
        if(string.IsNullOrWhiteSpace(name) && name.Length < 1)
        {
            
            name = "XXXXXXX";
        }
        if((age<0))
        {
           
            age = 0;
        }
        if (string.IsNullOrWhiteSpace(sound))
        {
            
            sound = "XXXXXXX";
        }


        Name = name;
        Age = age;
        Sound = sound;
    }


    public void GetInfo()
    {
        Console.WriteLine($"Name: {Name}\n Age: {Age}\n Sound:{Sound}");
    }
    
    

}
