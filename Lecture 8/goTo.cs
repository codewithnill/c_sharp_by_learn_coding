class Program
{
    public static void Main(string[] args)
    {
        int i = 1;
        go :
        if (i <= 100)
        {
            Console.Write(i + " ");
            ++i;
            goto go;
        }
    }
        
}