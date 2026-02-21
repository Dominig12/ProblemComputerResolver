using System;
using System.Globalization;
using System.Text.RegularExpressions;

public static class LinearFractionEquationSolver
{
    /// <summary>
    /// Решает уравнения вида "(A ± Bx)/C = (D ± Ex)/F"
    /// Поддерживает: (3-x)/5 = x/4, (2+3x)/4 = (x-1)/2 и т.д.
    /// Возвращает x, округлённый вниз. При ошибках — "0".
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

        // Паттерн: (A±Bx)/C=(D±Ex)/F
        var pattern = @"\(([+-]?\d*\.?\d*)([+-]\d*\.?\d*)?x\)/([+-]?\d*\.?\d*)=\(([+-]?\d*\.?\d*)([+-]\d*\.?\d*)?x\)/([+-]?\d*\.?\d*)";
        var match = Regex.Match(expr, pattern);
        
        string A;
        string Bsign; // может быть пустым
        string C;
        string E; // коэффициент перед x справа (может быть пустым)
        string F;

        if (!match.Success)
        {
            // Пробуем упрощённый паттерн: правая часть без скобок: ... = Ex/F
            pattern = @"\(([+-]?\d*\.?\d*)([+-]\d*\.?\d*)?x\)/([+-]?\d*\.?\d*)=([+-]?\d*\.?\d*)?x/([+-]?\d*\.?\d*)";
            match = Regex.Match(expr, pattern);

            if (!match.Success)
            {
                Console.WriteLine("[DEBUG] Не удалось распарсить уравнение.");
                return "0";
            }

            // Для случая без скобок справа: D = 0, E = коэффициент перед x, F = знаменатель
            A = match.Groups[1].Value;
            Bsign = match.Groups[2].Value; // может быть пустым
            C = match.Groups[3].Value;
            E = match.Groups[4].Value; // коэффициент перед x справа (может быть пустым)
            F = match.Groups[5].Value;

            // Если E пустой — значит, просто "x", т.е. 1
            if (string.IsNullOrEmpty(E) || E == "+" || E == "-")
                E = E == "-" ? "-1" : "1";

            // D = 0 для правой части без константы
            return SolveCore(A, Bsign, C, "0", E, F);
        }

        // Обычный случай: обе части в скобках
        A = match.Groups[1].Value;
        Bsign = match.Groups[2].Value; // например, "-" или "+3.5"
        C = match.Groups[3].Value;
        string D = match.Groups[4].Value;
        string Esign = match.Groups[5].Value;
        F = match.Groups[6].Value;

        return SolveCore(A, Bsign, C, D, Esign, F);
    }

    private static string SolveCore(
        string A_str, string Bsign, string C_str,
        string D_str, string Esign, string F_str)
    {
        Console.WriteLine($"[DEBUG] Левая: ({A_str}{Bsign}x)/{C_str}, Правая: ({D_str}{Esign}x)/{F_str}");

        // Парсим A, C, D, F
        if (!double.TryParse(A_str, NumberStyles.Float, CultureInfo.InvariantCulture, out double A) ||
            !double.TryParse(C_str, NumberStyles.Float, CultureInfo.InvariantCulture, out double C) ||
            !double.TryParse(D_str, NumberStyles.Float, CultureInfo.InvariantCulture, out double D) ||
            !double.TryParse(F_str, NumberStyles.Float, CultureInfo.InvariantCulture, out double F))
        {
            Console.WriteLine("[DEBUG] Ошибка парсинга чисел.");
            return "0";
        }

        // Парсим B: если Bsign пустой — B = 1 или -1 (если знак "-")
        double B = 1.0;
        if (!string.IsNullOrEmpty(Bsign))
        {
            if (Bsign == "+" || Bsign == "-")
                B = Bsign == "-" ? -1 : 1;
            else if (!double.TryParse(Bsign, NumberStyles.Float, CultureInfo.InvariantCulture, out B))
            {
                Console.WriteLine("[DEBUG] Ошибка парсинга B.");
                return "0";
            }
        }
        else
        {
            // Если нет знака — подразумевается +1x, но в выражении типа (3-x) — Bsign = "-"
            // В текущей логике Bsign захватывает знак и число, так что если пусто — это ошибка.
            // Но в паттерне выше — если только "x", то Bsign пустой → ставим B=1
            B = 1;
        }

        // Парсим E аналогично
        double E = 1.0;
        if (!string.IsNullOrEmpty(Esign))
        {
            if (Esign == "+" || Esign == "-")
                E = Esign == "-" ? -1 : 1;
            else if (!double.TryParse(Esign, NumberStyles.Float, CultureInfo.InvariantCulture, out E))
            {
                Console.WriteLine("[DEBUG] Ошибка парсинга E.");
                return "0";
            }
        }
        else
        {
            E = 1;
        }

        Console.WriteLine($"[DEBUG] A={A}, B={B}, C={C}, D={D}, E={E}, F={F}");

        // Проверка деления на 0
        if (Math.Abs(C) < 1e-10 || Math.Abs(F) < 1e-10)
        {
            Console.WriteLine("[DEBUG] Деление на 0 в знаменателе.");
            return "0";
        }

        // Приводим к виду: F*(A + Bx) = C*(D + Ex)
        // → F*A + F*B*x = C*D + C*E*x
        // → (F*B - C*E)*x = C*D - F*A

        double leftCoeff = F * B - C * E;   // коэффициент при x
        double rightConst = C * D - F * A;  // свободный член

        Console.WriteLine($"[DEBUG] Уравнение: {leftCoeff}x = {rightConst}");

        if (Math.Abs(leftCoeff) < 1e-10)
        {
            // 0*x = rightConst
            if (Math.Abs(rightConst) < 1e-10)
            {
                Console.WriteLine("[DEBUG] 0=0 → бесконечно решений → возвращаем 0 по условию");
                return "0";
            }
            else
            {
                Console.WriteLine("[DEBUG] 0 = не_0 → нет решений");
                return "0";
            }
        }

        double x = rightConst / leftCoeff;
        Console.WriteLine($"[DEBUG] x = {x}");

        int result = (int)Math.Floor(x);
        return result.ToString();
    }

    // ========= ТЕСТ =========
    public static void Main()
    {
        string[] tests = {
            "(3-x)/5 = x/4. Solve for x...",
            "(2+3x)/4 = (x-1)/2. Solve for x...",
            "(-5+x)/3 = (2x)/6. Solve for x...",
            "(4)/2 = (2x)/1. Solve for x...", // 4/2 = 2x/1 → 2 = 2x → x=1
            "(0-x)/2 = x/2. Solve for x...",   // -x/2 = x/2 → -x = x → 2x=0 → x=0
            "(1+x)/1 = (1-x)/1. Solve for x..." // 1+x = 1-x → 2x=0 → x=0
        };

        foreach (var test in tests)
        {
            Console.WriteLine($"\nТест: {test}");
            string result = ParseAndSolve(test);
            Console.WriteLine($"✅ Ответ: {result}");
        }
    }
}