class Program
{
    public static void Main(String[] args)
    {
        int a = 100, b = 50;
        Console.WriteLine("a+b = " + (a + b));
        Console.WriteLine("a-b = " + (a - b));
        Console.WriteLine("a*b = " + (a * b));
        Console.WriteLine("a/b = " + (a / b));
        Console.WriteLine("a%b = " + (a % b));

        Console.WriteLine();
        Console.WriteLine("a<b = " + (a < b));
        Console.WriteLine("a>b = " + (a > b));
        Console.WriteLine("a<=b = " + (a <= b));
        Console.WriteLine("a>=b = " + (a >= b));

        Console.WriteLine();
        Console.WriteLine(a < b && a > b);
        Console.WriteLine(a < b || a > b);
        Console.WriteLine(!(a < b));

        Console.WriteLine();
        int r = (a < b) ? a : b;// returns the value which is bigger written inside parenthesis
        Console.WriteLine(r);

        Console.WriteLine();
        Console.WriteLine(++a);
        Console.WriteLine(a++);
        Console.WriteLine(a--);
        Console.WriteLine(--a);
    }
}