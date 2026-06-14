class Mobile
{
    int price;
    string storage;
    string colour;

    public void calling()
    {
        Console.WriteLine("Voice Message");
    }

    public void chatting()
    {
        Console.WriteLine("Text Message");
    }

    public void music()
    {
        Console.WriteLine("Play song");
    }

    public static void Main(String[] args)
    {
        Mobile m = new Mobile();
        m.price = 10000;
        m.storage = "12 GB RAM";
        m.colour = "Black";

        Console.WriteLine(m.price);
        Console.WriteLine(m.storage);
        Console.WriteLine(m.colour);

        Console.WriteLine();
        m.calling();
        m.chatting();
        m.music();
    }
} 