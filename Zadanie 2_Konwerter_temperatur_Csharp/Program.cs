using System;

class P
{
    static void Main()
    {
        Console.WriteLine("C albo F?");
        string w = Console.ReadLine();

        Console.WriteLine("Temperatura:");
        double t = Convert.ToDouble(Console.ReadLine());

        if (w == "C")
        {
            double f = t * 1.8 + 32;
            Console.WriteLine(t + "C = " + f + "F");
        }
        else if (w == "F")
        {
            double c = (t - 32) / 1.8;
            Console.WriteLine(t + "F = " + c + "C");
        }
        else
        {
            Console.WriteLine("Zly wybor");
        }
    }
}
