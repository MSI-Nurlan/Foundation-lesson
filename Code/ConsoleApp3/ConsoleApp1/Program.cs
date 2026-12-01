using System;

class Program
{
    static void Main()
    {
        string s = "hello";

        string result = "";
        for (int i = s.Length - 1; i >= 0; i--)
        {
            result += s[i];
        }

        Console.WriteLine(result);
    }
}