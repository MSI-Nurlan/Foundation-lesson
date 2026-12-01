using System;

class Program
{
    static void Main()
    {
        string result = "urtu";
        bool Ispalindrome = true;
        int left = 0;
        int right = result.Length - 1;

        while (left <= right)
        {
            if (result[left] != result[right])
            {
                Ispalindrome = false;
                break;
            }
        }

        if (Ispalindrome)
        {
            Console.WriteLine(result);
        }
    }
}