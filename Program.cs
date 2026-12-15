using System.Globalization;

double a = ReadNumber("Първо число: ");

Console.Write("Операция (+ - * /): ");
string op = Console.ReadLine()?.Trim() ?? "";

double b = ReadNumber("Второ число: ");

string message = op switch
{
    "+" => $"Сбор: {a + b}",
    "-" => $"Изваждане: {a - b}",
    "*" => $"Умножение: {a * b}",
    "/" when b == 0 => "Не може да се дели на 0.",
    "/" => $"Деление: {a / b}",
    _ => $"Непозната операция: \"{op}\""
};

Console.WriteLine(message);

static double ReadNumber(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string input = (Console.ReadLine() ?? "").Replace(',', '.');

        if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
            return value;

        Console.WriteLine("Невалидно число, опитай пак.");
    }
}
