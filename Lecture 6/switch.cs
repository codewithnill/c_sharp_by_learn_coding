class Program2
{
    public static void Main(String[] args)
    {
        int choice;
        Console.Write("Enter your choice : ");
        choice = Convert.ToInt32(Console.ReadLine());

        switch (choice)
        {
            case 1:
                Console.Write("Pressed 1.");
                break;
            case 2:
                Console.Write("Pressed 2.");
                break;
            default: 
                Console.Write("Pressed a number except 1 and 2.");
                break;
        }
    }
}