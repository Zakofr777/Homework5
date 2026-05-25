// See https://aka.ms/new-console-template for more information

public static class divisableBy5
{

    static void Main()
    {
        var a = int.Parse(Console.ReadLine());

        Console.WriteLine(a % 5 == 0 ? "YES" : "NO");
    }
}