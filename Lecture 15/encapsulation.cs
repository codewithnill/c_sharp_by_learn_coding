class A
{
    private int Pin;

    public int getPin()
    {
        return Pin;
    }

    public void setPin(int pin)
    {
        Pin = pin;
    }
}

class B
{
    public static void Main(String[] args)
    {
        A obj = new A();
        // B obj = new B(); // can't be accessed by obj of other class
        obj.setPin(6969);
        Console.WriteLine("Pin : " + obj.getPin());

        // Console.Write(obj.Pin); // can't be accessed from other classes
    }
}