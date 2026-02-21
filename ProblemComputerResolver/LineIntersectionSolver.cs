using System;
using System.Globalization;
using System.Text.RegularExpressions;

public static class LineIntersectionSolver
{
    public static string ParseAndSolve(string input)
    {
        Console.WriteLine($"[DEBUG] Исходная строка: {input}");

        // ✅ ИСПРАВЛЕНО: захватываем ВСЁ после "x" до конца выражения или до "and"
        var pattern = @"y\s*=\s*([+-]?\d*\.?\d*)x\s*([+-].*?)\s*(?:and|AND)\s*y\s*=\s*([+-]?\d*\.?\d*)x\s*([+-].*?)(?:\s|$)";
        var match = Regex.Match(input, pattern, RegexOptions.IgnoreCase);

        if (!match.Success)
        {
            Console.WriteLine("[DEBUG] Не удалось распарсить уравнения — пробуем альтернативный паттерн...");

            // Альтернативный паттерн — более простой, но надёжный
            pattern = @"y\s*=\s*([+-]?\d*\.?\d*)x\s*([+-]\s*\d*\.?\d*).*?y\s*=\s*([+-]?\d*\.?\d*)x\s*([+-]\s*\d*\.?\d*)";
            match = Regex.Match(input, pattern, RegexOptions.IgnoreCase);

            if (!match.Success)
            {
                Console.WriteLine("[DEBUG] И альтернативный паттерн не сработал.");
                return "0";
            }
        }

        string k1Str = NormalizeSign(match.Groups[1].Value);
        string b1Str = NormalizeSign(match.Groups[2].Value);
        string k2Str = NormalizeSign(match.Groups[3].Value);
        string b2Str = NormalizeSign(match.Groups[4].Value);

        Console.WriteLine($"[DEBUG] k1={k1Str}, b1={b1Str}, k2={k2Str}, b2={b2Str}");

        if (!int.TryParse(k1Str, NumberStyles.Float, CultureInfo.InvariantCulture, out int k1) ||
            !int.TryParse(b1Str, NumberStyles.Float, CultureInfo.InvariantCulture, out int b1) ||
            !int.TryParse(k2Str, NumberStyles.Float, CultureInfo.InvariantCulture, out int k2) ||
            !int.TryParse(b2Str, NumberStyles.Float, CultureInfo.InvariantCulture, out int b2))
        {
            Console.WriteLine("[DEBUG] Ошибка парсинга коэффициентов.");
            return "0";
        }

        Console.WriteLine($"[DEBUG] Уравнения: y = {k1}x + {b1} и y = {k2}x + {b2}");

        // Проверка на параллельность
        if (Math.Abs(k1 - k2) < 1e-10)
        {
            if (Math.Abs(b1 - b2) < 1e-10)
            {
                Console.WriteLine("[DEBUG] Прямые совпадают → 0");
            }
            else
            {
                Console.WriteLine("[DEBUG] Прямые параллельны → 0");
            }
            return "0";
        }

        // Находим x пересечения
        double x = (b2 - b1) / (k1 - k2);
        double y = k1 * x + b1;

        Console.WriteLine($"[DEBUG] Точка пересечения: x={x}, y={y}");

        // Возвращаем x, округлённый вниз — как требуется в задании
        int result = (int)Math.Floor(x);
        return result.ToString();
    }

    private static string NormalizeSign(string s)
    {
        if (string.IsNullOrEmpty(s)) return "0";

        // ✅ Сначала убираем пробелы
        s = s.Replace(" ", "");

        // ✅ Заменяем двойные знаки
        s = s.Replace("+-", "-").Replace("-+", "-").Replace("--", "+");

        // Если остался просто "+" → "1", "-" → "-1"
        if (s == "+" || s == "") return "1";
        if (s == "-") return "-1";

        return s;
    }

    public static void Main()
    {
        string[] tests = {
            "Given the lines y=-1x+2 and y=-2x+-2, what is the x-value of their intersection point? Fill in 0 for no intersection. Rounded down if applicable.",
            "Given the lines y=2x+-2 and y=0x+-5, what is the x-value of their intersection point? ...",
            "Given the lines y=-4x+-3 and y=-4x+4, what is the x-value...?"
        };

        foreach (var test in tests)
        {
            Console.WriteLine($"\nТест: {test}");
            string result = ParseAndSolve(test);
            Console.WriteLine($"✅ Ответ: {result}");
        }
    }
}