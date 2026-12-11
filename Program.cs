Console.Write("Введите первое число: ");
double a = double.Parse(Console.ReadLine() ?? "0");
Console.Write("Введите второе число: ");
double b = double.Parse(Console.ReadLine() ?? "0");
Console.Write("Операция (+ - * /): ");
string op = Console.ReadLine() ?? "";

double result = op switch
{
    "+" => a + b,
    "-" => a - b,
    "/" => b != 0 ? a / b : double.NaN,
    "*" => a * b,
    _ => double.NaN
};

Console.WriteLine(double.IsNaN(result) ? "Ошибка: неизвестная операция или деление на ноль" : $"Результат: {result}");
