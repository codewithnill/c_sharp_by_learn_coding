// class A
// {
//     protected int a=500, b=300, c; // throws error when default (private)

//     public void add()
//     {
//         c = a + b;
//         Console.WriteLine("Addition : " + c);
//     }

//     public void sub()
//     {
//         c = a - b;
//         Console.WriteLine("Subtraction : " + c);
//     }
// }

// class B : A
// {

//     public void multi()
//     {
//         c = a * b; // by default private
//         Console.WriteLine("Multiplication : " + c);
//     }
//     public void div()
//     {
//         c = a / b;
//         Console.WriteLine("Divison : " + c);
//     }
    
//     public static void Main(String[] args)
//     {
//         // A r = new A(); // throws error cause 2 new methods were declared in class B
//         B r = new B();
//         r.add(); r.sub(); r.multi(); r.div();
//     }
// }