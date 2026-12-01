using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Sadə Kalkulyator ===");

        Console.Write("Birinci ədədi daxil edin: ");
        string input1 = Console.ReadLine();

        Console.Write("İkinci ədədi daxil edin: ");
        string input2 = Console.ReadLine();

        Console.Write("Əməliyyatı seçin (+, -, *, /): ");
        string op = Console.ReadLine();

        
        if (!double.TryParse(input1, out double num1) ||
            !double.TryParse(input2, out double num2))
        {
            Console.WriteLine("Xəta: düzgün ədəd daxil etməmisiniz!");
            return;
        }

        double result;

        switch (op)
        {
            case "+":
                result = num1 + num2;
                break;
            case "-":
                result = num1 - num2;
                break;
            case "*":
                result = num1 * num2;
                break;
            case "/":
                if (num2 == 0)
                {
                    Console.WriteLine("Xəta: sıfıra bölmək olmaz!");
                    return;
                }
                result = num1 / num2;
                break;
            default:
                Console.WriteLine("Xəta: yanlış əməliyyat!");
                return;
        }

        Console.WriteLine($"Nəticə: {num1} {op} {num2} = {result}");
    }
}