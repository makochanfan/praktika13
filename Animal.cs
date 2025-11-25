public abstract class Animal
{
    public string Species { get; set; }
    public int Age { get; set; }
    public string Habitat { get; set; }
    public string Diet { get; set; }

    protected Animal(string species, int age, string habitat, string diet)
    {
        Species = species;
        Age = age;
        Habitat = habitat;
        Diet = diet;
    }

    public abstract void MakeSound();

    public virtual void Feed()
    {
        Console.WriteLine($"{Species} питается: {Diet}");
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"{Species}, {Age} лет, среда: {Habitat}");
    }
}

public class Mammal : Animal
{
    public string FurType { get; set; }
    public int GestationPeriod { get; set; }

    public Mammal(string species, int age, string habitat, string diet, string fur, int gestation)
        : base(species, age, habitat, diet)
    {
        FurType = fur;
        GestationPeriod = gestation;
    }

    public override void MakeSound()
    {
        Console.WriteLine($"{Species} издает характерный звук млекопитающего");
    }

    public void GiveBirth()
    {
        Console.WriteLine($"{Species} вынашивает детеныша {GestationPeriod} месяцев");
    }
}

public class Bird : Animal
{
    public double Wingspan { get; set; }
    public string NestingType { get; set; }

    public Bird(string species, int age, string habitat, string diet, double wingspan, string nesting)
        : base(species, age, habitat, diet)
    {
        Wingspan = wingspan;
        NestingType = nesting;
    }

    public override void MakeSound()
    {
        Console.WriteLine($"{Species} поет");
    }

    public void Fly()
    {
        Console.WriteLine($"{Species} летает с размахом крыльев {Wingspan}м");
    }
}

public class Reptile : Animal
{
    public string SkinType { get; set; }
    public int Temperature { get; set; }

    public Reptile(string species, int age, string habitat, string diet, string skin, int temp)
        : base(species, age, habitat, diet)
    {
        SkinType = skin;
        Temperature = temp;
    }

    public override void MakeSound()
    {
        Console.WriteLine($"{Species} шипит");
    }

    public void Bask()
    {
        Console.WriteLine($"{Species} греется при {Temperature}°C");
    }
}

public class Fish : Animal
{
    public string ScaleType { get; set; }
    public int Depth { get; set; }

    public Fish(string species, int age, string habitat, string diet, string scales, int depth)
        : base(species, age, habitat, diet)
    {
        ScaleType = scales;
        Depth = depth;
    }

    public override void MakeSound()
    {
        Console.WriteLine($"{Species} не издает звуков");
    }

    public void Swim()
    {
        Console.WriteLine($"{Species} плавает на глубине {Depth}м");
    }
}