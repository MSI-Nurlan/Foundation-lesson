Console.WriteLine("Hello My Average Calculator!");
var num1 = GetNumber("Enter the first number: ");
 var num2 = GetNumber("Enter the second number: ");
 var num3 = 45;
 var num5 = 47;

var list = new List<double>();
Console.WriteLine("Empty or type 'done' to finish)");

var isGoing = true;
while (isGoing)
{
    Console.Write("Enter num : ");
    var input = Console.ReadLine();
    
    if (input == "" || input == "done")
    {
        isGoing = false;
    }
    else
    {
        double.TryParse(input, out var num);
        list.Add(num);
    }
}

double[] numArr = list.ToArray();

var average = Average(numArr);
Console.WriteLine($"The average is: {average}");

return;


double GetNumber(string prompt)
{
    Console.Write(prompt);
    var input = Console.ReadLine();
    if (double.TryParse(input, out var number))
    {
        return number;
    }
    else
    {
        Console.WriteLine("Invalid input. Please enter a valid number.");
        return GetNumber(prompt);
    }
}

double Average (params double[] numbers)
{
    if(numbers.Length == 0)
        return 0;
    
    double total = 0;
    foreach (var number in numbers)
    {
        total += number;
    }
    return total / numbers.Length;
}