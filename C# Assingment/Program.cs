// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

//Create celcias to fahrenheit and fahrenheit to celcias converter

bool temp1 = true;
bool temp2 = false;

while (temp1)
{
    Console.WriteLine("Enter temperature in Celsius: ");
    string input = Console.ReadLine();
    double celsius;
    if (double.TryParse(input, out celsius))
    {
        double fahrenheit = (celsius * 9 / 5) + 32;
        Console.WriteLine($"{celsius} Celsius is {fahrenheit} Fahrenheit.");
    }
    else
    {
        Console.WriteLine("Invalid input. Please enter a numeric value.");
    }

    Console.WriteLine("Do you want to convert another temperature? (yes/no): ");
    string response = Console.ReadLine().ToLower();
    if (response == "no")
    {
        temp1 = false;
        temp2 = true;
    }
}

while (temp2)
{
    Console.WriteLine("Enter temperature in Fahrenheit:");
    string input = Console.ReadLine();
    double fahrenheit;
    if (double.TryParse(input, out fahrenheit))
    {
        double celsius = (fahrenheit - 32) * 5 / 9;
        Console.WriteLine($"{fahrenheit} Fahrenheit is {celsius} Celsius.");
    }
    else
    {
        Console.WriteLine("Invalid input. Please enter a numeric value.");
    }

    Console.WriteLine("Do you want to convert another temperature? (yes/no):");
    string response = Console.ReadLine().ToLower();
    if (response == "no")
    { 
    Console.WriteLine("Thank you for using the temperature converter!");
        temp2 = false;
        temp1 = false;
    }
    
}







