using System;

Console.Write("Ədəd daxil edin: ");
int eded = int.Parse(Console.ReadLine());

for (int i = 1; i <= 10; i++)
{
    Console.WriteLine($"{eded} x {i} = {eded * i}");
}