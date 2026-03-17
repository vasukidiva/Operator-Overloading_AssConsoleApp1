using System;

class Number
{
    public int value;

    // Constructor
    public Number(int v)
    {
        value = v;
    }

    // Operator overloading (+)
    public static Number operator +(Number n1, Number n2)
    {
        return new Number(n1.value + n2.value);
    }

    // Display method
    public void Display()
    {
        Console.WriteLine("Result: " + value);
    }
}

class Program
{
    static void Main()
    {
        Number n1 = new Number(10);
        Number n2 = new Number(20);

        Number result = n1 + n2;  // Using overloaded operator

        result.Display();
    }
}
