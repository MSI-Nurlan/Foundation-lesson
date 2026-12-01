using System;
using System.Globalization;
using Lesson1.Studen


class Program
{
    static void Main(string[] args)
    {
        var numString = Console.ReadLine();
        //var num = Convert.ToInt32(numString);
        bool canParse = int.TryParse(numString, out int num);
        Add3Ref(ref num);
        Console.WriteLine("num is " + num);
       
        AddStartPointTo30Out(out int startPoint);
        Console.WriteLine("startPoint is " + startPoint);
    }

    static void AddStartPointTo30Out(out int x)
    {
        var start = 45;
        x = start - 15;


    }

    
    static void Add3Ref(ref int x) //  num 
    {
        if (x == 3)
        {
            x = x + 3;
        }
        

    }
    
    static int Add3(int num)
    {
        return num + 3;
    }


 


}