namespace Linq2; 

internal class Program
{
    static void Main()
    {
        string[] countries1 = { "Georgia", "USA", "France", "Germany", "Italy", "USA" };
        string[] countries2 = { "USA", "Spain", "Italy", "Canada", "France" };

        var difference = countries1.Except(countries2);

        var intersection = countries1.Intersect(countries2);

        var union = countries1.Union(countries2);

        var distinctFirst = countries1.Distinct();

        Console.WriteLine("sxvaoba:");
        Console.WriteLine(string.Join(", ", difference));

        Console.WriteLine("kveta:");
        Console.WriteLine(string.Join(", ", intersection));

        Console.WriteLine("gaertianeba:");
        Console.WriteLine(string.Join(", ", union));

        Console.WriteLine("\npirveli masivi unikalurad:");
        Console.WriteLine(string.Join(", ", distinctFirst));
    }
}
