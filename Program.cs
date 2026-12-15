Console.Write("Първо число: ");
double a = double.Parse(Console.ReadLine()!);

Console.Write("Операция (+ - * /): ");
string op = Console.ReadLine()!;

Console.Write("Второ число: ");
double b = double.Parse(Console.ReadLine()!);

if (op == "+")
{
   Console.WriteLine($"Сбор: {a + b}");
}

if (op == "-")
{
   Console.WriteLine($"Izvajdane: {a - b}");
}

if (op == "*")
{
   Console.WriteLine($"Umnojenie: {a * b}");
}

if (op == "/")
{
   Console.WriteLine($"Delenie: {a / b}");
}