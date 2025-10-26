namespace InheritanceAnimal.Class;

internal class Bird:Animal
{
    public double WingLength;

    public Bird(string name, byte age, string sound, double wingLength):base(name, age, sound)
    {

        if (wingLength < 0 || wingLength > 100)
        {
            wingLength = 0 ;
        }
        WingLength = wingLength;
    }
   
}
