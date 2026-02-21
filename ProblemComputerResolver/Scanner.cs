namespace ProblemComputerResolver;

using System;
using System.Runtime.InteropServices;
using System.Text;

class Win32WindowScanner
{
    // WinAPI imports
    [DllImport("user32.dll", SetLastError = true)]
    public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool EnumChildWindows(IntPtr hwndParent, EnumWindowsProc lpEnumFunc, IntPtr lParam);

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    public static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, StringBuilder lParam);

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    public static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

    const uint WM_GETTEXT = 0x000D;
    const uint WM_GETTEXTLENGTH = 0x000E;

    // Делегат для EnumChildWindows
    public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

    // Функция для чтения текста из контрола
    public static string GetControlText(IntPtr hwndControl)
    {
        if (hwndControl == IntPtr.Zero) return null;

        // Получаем длину текста
        IntPtr lenPtr = SendMessage(hwndControl, WM_GETTEXTLENGTH, IntPtr.Zero, IntPtr.Zero);
        int len = lenPtr.ToInt32();

        if (len == 0) return null; // Нет текста

        // Создаем буфер
        StringBuilder sb = new StringBuilder(len + 1);

        // Получаем текст
        SendMessage(hwndControl, WM_GETTEXT, (IntPtr)sb.Capacity, sb);

        string text = sb.ToString();
        return string.IsNullOrWhiteSpace(text) ? null : text;
    }

    // Callback для перебора дочерних окон
    public static bool EnumChildProc(IntPtr hWnd, IntPtr lParam)
    {
        string text = GetControlText(hWnd);
        if (!string.IsNullOrEmpty(text))
        {
            // Можно также получить класс элемента для отладки:
            StringBuilder className = new StringBuilder(256);
            GetClassName(hWnd, className, className.Capacity);
            Console.WriteLine($"[HWND: {hWnd}] Класс: {className} → Текст: \"{text}\"");
        }
        return true; // продолжать перечисление
    }

    [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
    public static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

    public static void Main()
    {
        Console.WriteLine("Введите заголовок окна:");
        string windowTitle = Console.ReadLine();

        IntPtr hwndMain = FindWindow(null, windowTitle);
        if (hwndMain == IntPtr.Zero)
        {
            Console.WriteLine("Окно не найдено.");
            return;
        }

        Console.WriteLine($"\n🔍 Найдено окно: HWND={hwndMain}\n");
        Console.WriteLine("Сканируем все дочерние элементы...\n");

        // Перебираем все дочерние элементы
        EnumChildWindows(hwndMain, EnumChildProc, IntPtr.Zero);

        Console.WriteLine("\n✅ Сканирование завершено.");
    }
}