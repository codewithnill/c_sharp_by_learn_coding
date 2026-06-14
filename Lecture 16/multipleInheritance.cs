// we use interfaces when we don't know what to implement

interface A
{
    void add(); // interface methods does not have body
    // interface methods are by default public
}

interface B
{
    void sub(); // interface methods does not have body
    // interface methods are by default public
}

class C : A, B
{
    public void add() // must mention public
    {
        int a = 10, b = 20, c;
        Console.WriteLine(a + b);
    }

    public void sub()
    {
        int a = 10, b = 20, c;
        Console.WriteLine(a - b);
    }

    static void Main(String[] args)
    {
        C r = new C(); // object of class C (object for interfaces does'nt exist)
        r.add();
        r.sub();
    }
}