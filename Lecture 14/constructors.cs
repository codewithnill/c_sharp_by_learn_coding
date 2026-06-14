class A
{
    int num;
    // A()
    // {
    //     //default constructor
    //     Console.WriteLine("default constructor called");
    // }

    A(int num)
    {
        Console.WriteLine(num);
    }

    // public void show()
    // {
    //     Console.WriteLine(num);
    // }

    public static void Main(String[] args)
    {
        A r = new A(50);
        //r.show();
    } 
}