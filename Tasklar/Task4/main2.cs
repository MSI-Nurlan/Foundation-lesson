using System;
using System.Text
class Program
{
    static void Main()
    {
        Console.WriteLine("=== KALKULYATOR ===");

        Console.Write("Birinci ededi daxil edin: ");
        double a = Console.ReadLine();

        Console.Write("Ikinci ededi daxil edin: ");
        double b = Console.ReadLine();

        Console.Write("Emeliyyati secin (+, -, *, /): ");
        string emeliyyat = Console.ReadLine();

        double netice = 0

        switch (emeliyyat)
        {
            case "+":
                netice = Topla(a, b);
                break;

            case "-":
                netice = Cix(a, b);
                break;

            case "*":
                netice = Vur(a, b);
                break;

            case "/":
                netice = Bol(a, b);
                break;

            default:
                Console.Writeline("Yanlis emeliyyat!");
                return;
        }

        
        object qutu = netice;

        
        double hesablananNetice = (double)qutu;

        StringBuilder metn = new StringBuilder();

        metn.Append("Netice: ");
        metn.Append(hesablananNetice);

        Console.WriteLine(metn.ToString());

        int Netice = (int)hesablananNetice;

        Console.Writeline("Tam eded formasinda: " + Netice);
    }

    static double Topla(double a, double b)
    {
        return a + b;
    }

    static double Cix(double a, double b)
    {
        return a - b;
    }

    static double Vur(double a, double b)
    {
        return a * b;
    }

    static double Bol(double a, double b)
    {
        if (b == 0)
        {
            Console.WriteLine("Sifira bolmek olmaz!");
            return 0;
        }

        return a / b;
    }

}
