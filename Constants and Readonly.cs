using System;

class Program
{
    const double PI = 3.14;   // constant

    readonly int value;       // readonly variable

    public Program()
    {
        value = 100;  // can assign in constructor
    }

    static void Main()
    {
        Program obj = new Program();

        Console.WriteLine("Constant PI = " + PI);
        Console.WriteLine("Readonly value = " + obj.value);
    }
}