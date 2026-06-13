class Program {
    public static void Main(string[] args)
    {
        string name;
        Console.Write("Enter your name : ");
        // Write -> Does not add a new line after the output.
        // WriteLine -> It adds a newline character (\n) at the end.
        name = Console.ReadLine();
        // ReadLine -> reads the entire line of input as a string.
        // always returns a string.
        Console.WriteLine("My name is : " + name);

        Console.WriteLine();
        // taking integer value as input

        string num;
        Console.Write("Enter a number : ");
        num = Console.ReadLine();
        int num2 = Convert.ToInt32(num);
        Console.WriteLine("The value of num is : " + num2);

        // or
        // int num;
        // Console.Write("Enter a number : ");
        // num = Convert.ToInt32(Console.ReadLine());
        // Console.WriteLine("The value of num is : " + num);
    }

}

