using System;
public class Triangle
{
    public double A { get; }
    public double B { get; }
    public double C { get; }
    public Triangle(double a, double b, double c)
    {
        if (a <= 0 || b <= 0 || c <= 0)
            throw new ArgumentException("Длины сторон должны быть положительными.");

        if (!IsValidTriangle(a, b, c))
            throw new ArgumentException("Треугольник с такими сторонами не существует.");
        A = a;
        B = b;
        C = c;
    }
    private bool IsValidTriangle(double a, double b, double c) =>
        (a + b > c) && (a + c > b) && (b + c > a);
    private double AngleA() =>
        ToDegrees(Math.Acos((B * B + C * C - A * A) / (2 * B * C)));
    private double AngleB() =>
        ToDegrees(Math.Acos((A * A + C * C - B * B) / (2 * A * C)));
    private double AngleC() =>
        ToDegrees(Math.Acos((A * A + B * B - C * C) / (2 * A * B)));
    public double CalculateAngleA() => AngleA();
    public double CalculateAngleB() => AngleB();
    public double CalculateAngleC() => AngleC();
    public double SinA() => Math.Sin(ToRadians(AngleA()));
    public double SinB() => Math.Sin(ToRadians(AngleB()));
    public double SinC() => Math.Sin(ToRadians(AngleC()));
    public double CosA() => Math.Cos(ToRadians(AngleA()));
    public double CosB() => Math.Cos(ToRadians(AngleB()));
    public double CosC() => Math.Cos(ToRadians(AngleC()));
    public double TanA() => Math.Tan(ToRadians(AngleA()));
    public double TanB() => Math.Tan(ToRadians(AngleB()));
    public double TanC() => Math.Tan(ToRadians(AngleC()));
    public double CalculateArea()
    {
        double p = (A + B + C) / 2;
        return Math.Sqrt(p * (p - A) * (p - B) * (p - C));
    }
    public double CalculatePerimeter() => A + B + C;
    public string GetTriangleType()
    {
        if (A == B && B == C)
            return "равносторонний";
        if (A == B || A == C || B == C)
            return "равнобедренный";
        return "разносторонний";
    }
    private static double ToDegrees(double radians) => radians * (180.0 / Math.PI);
    private static double ToRadians(double degrees) => degrees * (Math.PI / 180.0);
    public static double Asin(double value) => ToDegrees(Math.Asin(value));
    public static double Acos(double value) => ToDegrees(Math.Acos(value));
    public static double Atan(double value) => ToDegrees(Math.Atan(value));
}
class Program
{
    static void Main()
    {
        Console.WriteLine("Добрый день! Добро пожаловать в приложение для работы с геометрической фигурой «треугольник»");
        Console.WriteLine("Для выхода введите «Стоп»");
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Введите стороны треугольника:");
            if (Try("Сторона a: ", out double a))
                break;
            if (Try("Сторона b: ", out double b))
                break;
            if (Try("Сторона c: ", out double c))
                break;
            try
            {
                var triangle = new Triangle(a, b, c);
                Console.WriteLine();
                Console.WriteLine("Результаты расчёта:");
                Console.WriteLine($"Угол A = {triangle.CalculateAngleA()}°");
                Console.WriteLine($"Угол B = {triangle.CalculateAngleB()}°");
                Console.WriteLine($"Угол C = {triangle.CalculateAngleC()}°");
                Console.WriteLine($"Площадь = {triangle.CalculateArea()}");
                Console.WriteLine($"Периметр = {triangle.CalculatePerimeter()}");
                Console.WriteLine($"Тип треугольника: {triangle.GetTriangleType()}");
                Console.WriteLine();
                Console.WriteLine("Тригонометрические функции:");
                Console.WriteLine($"sin(A) = {triangle.SinA()}");
                Console.WriteLine($"sin(B) = {triangle.SinB()}");
                Console.WriteLine($"sin(C) = {triangle.SinC()}");
                Console.WriteLine($"cos(A) = {triangle.CosA()}");
                Console.WriteLine($"cos(B) = {triangle.CosB()}");
                Console.WriteLine($"cos(C) = {triangle.CosC()}");
                Console.WriteLine($"tan(A) = {triangle.TanA()}");
                Console.WriteLine($"tan(B) = {triangle.TanB()}");
                Console.WriteLine($"tan(C) = {triangle.TanC()}");
                Console.WriteLine();
                Console.WriteLine("Обратные тригонометрические функции (для угла A):");
                Console.WriteLine($"arcsin(sin(A)) = {Triangle.Asin(triangle.SinA())}°");
                Console.WriteLine($"arccos(cos(A)) = {Triangle.Acos(triangle.CosA())}°");
                Console.WriteLine($"arctan(tan(A)) = {Triangle.Atan(triangle.TanA())}°");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Непредвиденная ошибка: {ex.Message}");
            }
            Console.WriteLine();
            Console.WriteLine("Нажмите любую клавишу для нового расчёта или введите «Стоп» для выхода...");
            string input = Console.ReadLine();
            if (input?.Trim().ToLower() == "стоп")
                break;
        }
        Console.WriteLine("Программа завершена.");
    }
    private static bool Try(string p, out double value)
    {
        while (true)
        {
            Console.Write(p);
            string input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Ошибка: ввод не может быть пустым.");
                continue;
            }
            if (input.Trim().ToLower() == "стоп")
            {
                value = 0;
                return true;
            }
            if (double.TryParse(input, out double result) && result > 0)
            {
                value = result;
                return false;
            }
            else
            {
                Console.WriteLine("Ошибка: введите положительное число.");
            }
        }
    }
}