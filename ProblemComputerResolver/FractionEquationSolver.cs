using System;
using System.Globalization;
using System.Text.RegularExpressions;

public static class FractionEquationSolver
{
    /// <summary>
    /// Решает уравнения вида "A/(Bx) = C", возвращает x, округлённый вниз.
    /// Если уравнение невалидно (деление на 0 и т.п.) — возвращает "0".
    /// </summary>
    public static string ParseAndSolve(string input)
    {
        // Обрезаем всё после точки
        int dotIndex = input.IndexOf('.');
        string expr = dotIndex >= 0 ? input.Substring(0, dotIndex) : input;

        // Убираем пробелы
        expr = expr.Replace(" ", "");

        // Заменяем двойные знаки
        expr = expr.Replace("+-", "-").Replace("--", "+").Replace("-+", "-");

        Console.WriteLine($"[DEBUG] Очищенное выражение: {expr}");

        // Паттерн: A/(Bx)=C
        var pattern = @"([+-]?\d*\.?\d*)/\(([+-]?\d*\.?\d*)x\)=([+-]?\d*\.?\d*)";
        var match = Regex.Match(expr, pattern);

        if (!match.Success)
        {
            Console.WriteLine("[DEBUG] Не удалось распарсить уравнение.");
            Thread.Sleep(10000);
            return "0";
        }

        string aStr = match.Groups[1].Value;
        string bStr = match.Groups[2].Value;
        string cStr = match.Groups[3].Value;

        Console.WriteLine($"[DEBUG] A = {aStr}, B = {bStr}, C = {cStr}");

        // Парсим числа
        if (!double.TryParse(aStr, NumberStyles.Float, CultureInfo.InvariantCulture, out double A) ||
            !double.TryParse(bStr, NumberStyles.Float, CultureInfo.InvariantCulture, out double B) ||
            !double.TryParse(cStr, NumberStyles.Float, CultureInfo.InvariantCulture, out double C))
        {
            Console.WriteLine("[DEBUG] Ошибка при парсинге чисел.");
            return "0";
        }

        // Проверки на деление на 0
        if (Math.Abs(B) < 1e-10)
        {
            Console.WriteLine("[DEBUG] B = 0 → деление на 0.");
            return "0";
        }

        if (Math.Abs(C) < 1e-10)
        {
            Console.WriteLine("[DEBUG] C = 0 → деление на 0.");
            return "0";
        }

        // Решаем: x = A / (B * C)
        double x = A / (B * C);
        Console.WriteLine($"[DEBUG] x = {x}");

        // Округляем вниз
        int result = (int)Math.Floor(x);
        return result.ToString();
    }

    // ========= ТЕСТ =========
    public static void Main()
    {
        string[] tests = {
            "4/(2x) = 4. Solve for x...",
            "8/(4x) = 1. Solve for x...",
            "-6/(3x) = -1. Solve for x...",
            "9/(-3x) = 3. Solve for x...",
            "5/(0x) = 1. Solve for x...",   // B=0 → 0
            "7/(2x) = 0. Solve for x...",   // C=0 → 0
            "-12/(-4x) = 3. Solve for x..." // x = -12 / (-4*3) = 1 → 1
        };

        foreach (var test in tests)
        {
            Console.WriteLine($"\nТест: {test}");
            string result = ParseAndSolve(test);
            Console.WriteLine($"✅ Ответ: {result}");
        }
    }
}