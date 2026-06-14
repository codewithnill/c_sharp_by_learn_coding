// class A
// {
//     int a = 10, b = 20;
//     public void add()
//     {
//         int sum = a + b;
//         Console.WriteLine(sum);
//     }

//     public void add(int a, int b)
//     {
//         int sum = a + b;
//         Console.WriteLine(sum);
//     }
// }

// class main
// {
//     public static void Main(String[] args)
//     {
//         A r = new A();
//         r.add(); // this will be called first
//         r.add(40, 60);
        
//         // when we can tell which method will be called first by 
//         // looking at the nature of methods, it is known as compile time polymorphism
//     }
// }