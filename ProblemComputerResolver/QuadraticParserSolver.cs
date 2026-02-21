using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Linq;

class QuadraticSolverSingleRoot
{
    public static string ParseAndSolveSingle(string input)
    {
        // Убираем всё после точки
        int dotIndex = input.IndexOf('.');
        string expr = dotIndex >= 0 ? input.Substring(0, dotIndex) : input;

        // Убираем пробелы
        expr = expr.Replace(" ", "");

        // 🔑 Заменяем двойные знаки
        expr = expr.Replace("+-", "-").Replace("--", "+").Replace("-+", "-");

        Console.WriteLine($"[DEBUG] Очищенное и нормализованное выражение: {expr}");

        double a = 0, b = 0, c = 0;

        // ============ ПАРСИМ a ============
        var aMatch = Regex.Match(expr, @"([+-]?\d*\.?\d*)x\^2");
        if (aMatch.Success)
        {
            string aStr = aMatch.Groups[1].Value;
            a = ParseCoefficient(aStr);
            Console.WriteLine($"[DEBUG] Найден a: {a} из '{aMatch.Value}'");
        }
        else
        {
            var implicitAMatch = Regex.Match(expr, @"([+-]?)x\^2");
            if (implicitAMatch.Success)
            {
                a = implicitAMatch.Groups[1].Value == "-" ? -1 : 1;
                Console.WriteLine($"[DEBUG] Найден неявный a: {a} из '{implicitAMatch.Value}'");
            }
        }

        // ============ ПАРСИМ b ============
        var bMatch = Regex.Match(expr, @"([+-]?\d*\.?\d*)x(?!\^)");
        if (bMatch.Success)
        {
            string bStr = bMatch.Groups[1].Value;
            b = ParseCoefficient(bStr);
            Console.WriteLine($"[DEBUG] Найден b: {b} из '{bMatch.Value}'");
        }
        else
        {
            var implicitBMatch = Regex.Match(expr, @"([+-]?)(?<!\^)x(?!\^)");
            if (implicitBMatch.Success)
            {
                b = implicitBMatch.Groups[1].Value == "-" ? -1 : 1;
                Console.WriteLine($"[DEBUG] Найден неявный b: {b} из '{implicitBMatch.Value}'");
            }
        }

        // ============ ПАРСИМ c — ИСПРАВЛЕНО — ОБРЕЗАЕМ НЕЧИСЛОВУЮ ЧАСТЬ ============
        var cCandidates = new List<double>();
        var tokens = SplitByOperators(expr);

        Console.WriteLine($"[DEBUG] Токены: [{string.Join("], [", tokens)}]");

        foreach (string token in tokens)
        {
            if (token.Contains("x")) continue; // Пропускаем, если содержит x

            // 🔧 ИЗВЛЕКАЕМ ЧИСЛО ИЗ НАЧАЛА ТОКЕНА
            string numPart = ExtractNumberFromStart(token);
            if (!string.IsNullOrEmpty(numPart))
            {
                if (double.TryParse(numPart, NumberStyles.Float, CultureInfo.InvariantCulture, out double num))
                {
                    cCandidates.Add(num);
                    Console.WriteLine($"[DEBUG] Найден кандидат на c: {num} из '{token}' → извлечено: '{numPart}'");
                }
            }
        }

        if (cCandidates.Count > 0)
        {
            c = cCandidates[^1]; // Берём последний
            Console.WriteLine($"[DEBUG] Выбран c: {c}");
        }
        else
        {
            Console.WriteLine("[DEBUG] c не найден — используем 0");
        }

        return SolveAndGetSingleRoot(a, b, c);
    }

    // 🔧 Извлекает числовую часть с начала строки (до первого не-цифры, не '.', не '+/-')
    private static string ExtractNumberFromStart(string s)
    {
        if (string.IsNullOrEmpty(s)) return null;

        var sb = new System.Text.StringBuilder();
        bool hasDecimalPoint = false;
        bool hasDigit = false;

        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];

            if (i == 0 && (c == '+' || c == '-'))
            {
                sb.Append(c);
            }
            else if (c == '.' && !hasDecimalPoint)
            {
                sb.Append(c);
                hasDecimalPoint = true;
            }
            else if (char.IsDigit(c))
            {
                sb.Append(c);
                hasDigit = true;
            }
            else
            {
                // Всё, что не цифра, не точка, не знак в начале — обрезаем
                break;
            }
        }

        return hasDigit ? sb.ToString() : null;
    }

    // Разбиваем выражение на токены по + и -, сохраняя знаки
    private static List<string> SplitByOperators(string expr)
    {
        var tokens = new List<string>();
        string current = "";

        for (int i = 0; i < expr.Length; i++)
        {
            char c = expr[i];

            if (c == '+' || c == '-')
            {
                if (!string.IsNullOrEmpty(current))
                {
                    tokens.Add(current);
                    current = "";
                }
            }

            current += c;
        }

        if (!string.IsNullOrEmpty(current))
            tokens.Add(current);

        return tokens;
    }

    private static double ParseCoefficient(string s)
    {
        if (string.IsNullOrEmpty(s) || s == "+" || s == "-")
            return s == "-" ? -1 : 1;

        return double.Parse(s, CultureInfo.InvariantCulture);
    }

    private static string SolveAndGetSingleRoot(double a, double b, double c)
    {
        double x;
        if (a == 0)
        {
            if (b == 0) return "0";
            x = -c / b;
            return ((int)Math.Floor(x)).ToString();
        }

        double discriminant = b * b - 4 * a * c;
        if (discriminant < 0) return "0";

        x = discriminant == 0
            ? -b / (2 * a)
            : (-b + Math.Sqrt(discriminant)) / (2 * a);

        return ((int)Math.Floor(x)).ToString();
    }

    // ========= ТЕСТ =========
    public static void Main()
    {
        string test = "1x^2 + 5x + 13 = 0. Solve for x...";
        Console.WriteLine($"Тестовая строка: {test}");
        string result = ParseAndSolveSingle(test);
        Console.WriteLine($"\n✅ Ответ: {result}");
    }
}