using System;

double cem = 0;

for (int i = 1; i <= 5; i++)
{
    Console.Write("{i}-ci ədədi daxil edin: ");
    double eded = double.Parse(Console.ReadLine());
    cem += eded;
}

double ortaQiymet = cem / 5;
Console.WriteLine("Orta qiymət:" + ortaQiymet);1
