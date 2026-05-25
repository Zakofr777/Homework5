// See https://aka.ms/new-console-template for more information

public static class implementation
{

    static void Main() {
        divisable();
        mathOperations();
        swap();
        multiplies();
        squares();
    }

    private static void divisable()
    {
        var a = int.Parse(Console.ReadLine());

        Console.WriteLine(a % 5 == 0 ? "YES" : "NO");
    }

    private static void mathOperations()
    {
        var a = int.Parse(Console.ReadLine());
        var b = int.Parse(Console.ReadLine());
        
        var sum = a + b;
        Console.WriteLine("sum = " + sum);
        
        var multiply = a * b;
        Console.WriteLine("multiply = " + multiply);
        
        var subtract = a > b ? a - b : b - a;
        Console.WriteLine("subtract = " + subtract);
        
        var max = Math.Max(a, b);
        var min = Math.Min(a, b);
        
        if (min == 0) {
            Console.WriteLine("divide = undefined (division by zero)");
        }
        else {
            int divide = max / min;
            Console.WriteLine("divide = " + divide);
        }
        
        
    }

    private static void swap() {
        var a =  int.Parse(Console.ReadLine());
        var b =  int.Parse(Console.ReadLine());

        var save = a;
        a = b;
        b = save;
        
        Console.WriteLine("a : " + a);
        Console.WriteLine("b : " + b);
    }

    private static void multiplies() {
        var a = int.Parse(Console.ReadLine());
        
        for (int i = 1; i < 10; i++) {
            Console.WriteLine(a * i);
        }
    }
    
    private static void squares() {
        var n = int.Parse(Console.ReadLine());

        for (int i = 1; i < n; i++) {
            if (i % 2 == 0) {
                Console.WriteLine(i * i);
            }
        }
    }
    
}