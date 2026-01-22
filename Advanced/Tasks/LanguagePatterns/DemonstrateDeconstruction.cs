namespace Advanced.Tasks.LanguagePatterns;

public class DemonstrateDeconstruction
{
    public static void DeconstructPerson()
    {
        var person = new Person("Goga", 30);

        (string name, int age) = person;

        Console.WriteLine($"Hello! My name is {name}. I'm {age} years old.");

        (string firstParam, _) = person;
        Console.WriteLine($"Name: {firstParam}");
    }
}