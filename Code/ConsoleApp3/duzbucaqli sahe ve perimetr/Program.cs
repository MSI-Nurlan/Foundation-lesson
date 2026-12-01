using System;

Console.Write("Uzunluğu daxil edin: ");
double uzunluq = double.Parse(Console.ReadLine());

Console.Write("Eni daxil edin: ");
double en = double.Parse(Console.ReadLine());

double sahe = uzunluq * en;
double perimetr = 2 * (uzunluq + en);

Console.WriteLine("Sahə:" + sahe);
Console.WriteLine("Perimetr:" + perimetr);