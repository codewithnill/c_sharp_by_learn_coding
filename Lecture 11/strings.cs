namespace program
{
    class Program
    {
        public static void Main(String[] args)
        {
            string name = "NILL";
            Console.WriteLine(name);

            // accessing I
            Console.WriteLine(name[1]);

            // finding length/no. of characters
            Console.WriteLine(name.Length);

            string name2 = "NB";
            Console.WriteLine(name.Equals(name2));

            Console.WriteLine(name2 + " " + name);

            Console.WriteLine(name.ToLower());
        }
    }
}