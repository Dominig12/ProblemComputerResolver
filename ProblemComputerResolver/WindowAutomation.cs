using System.Diagnostics;

namespace ProblemComputerResolver;

using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

public class WindowUtility
{
    public IntPtr NewestWindowHandle = IntPtr.Zero;
    public DateTime NewestWindowTime = DateTime.MinValue;

    public delegate void EventNewWindow();
    
    public event EventNewWindow NewWindow;

    public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);
    
    [DllImport("user32.dll", SetLastError = true)]
    public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

    [DllImport("user32.dll")]
    public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

    [DllImport("user32.dll")]
    public static extern int GetWindowText(IntPtr hWnd, System.Text.StringBuilder lpString, int nMaxCount);

    [DllImport("user32.dll")]
    public static extern int GetWindowTextLength(IntPtr hWnd);

    [DllImport("user32.dll")]
    public static extern bool IsWindowVisible(IntPtr hWnd);

    [DllImport("user32.dll", SetLastError = true)]
    public static extern IntPtr FindWindowEx(IntPtr hwndParent, IntPtr hwndChildAfter, string lpszClass, string lpszWindow);

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    public static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, StringBuilder lParam);
    
    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool SetForegroundWindow(IntPtr hWnd);

    public WindowUtility(Process process)
    {
        EnumWindows(EnumWindowsCallback, process.Handle);
    }

    public IntPtr GetNewestWindowHandle()
    {
        return NewestWindowHandle;
    }

    private bool EnumWindowsCallback(IntPtr hWnd, IntPtr lParam)
    {
        if (IsWindowVisible(hWnd))
        {
            int windowProcessId;
            GetWindowThreadProcessId(hWnd, out windowProcessId);

            if (windowProcessId == (int)lParam)
            {
                Console.WriteLine(GetWindowTextLength(hWnd));
                DateTime windowCreationTime = GetWindowCreationTime(hWnd);
                if (windowCreationTime > NewestWindowTime)
                {
                    NewestWindowTime = windowCreationTime;
                    NewestWindowHandle = hWnd;
                }
            }
        }
        return true;
    }

    private DateTime GetWindowCreationTime(IntPtr hWnd)
    {
        int pid;
        GetWindowThreadProcessId(hWnd, out pid);
        Process process = Process.GetProcessById(pid);
        return process.StartTime;
    }
    
    // Чтение текста из окна
    public static string GetWindowText(IntPtr hWnd)
    {
        const int nChars = 256;
        StringBuilder buffer = new StringBuilder(nChars);
        if (GetWindowText(hWnd, buffer, nChars) > 0)
            return buffer.ToString();
        return null;
    }
    
    // Ожидание появления нового окна (по заголовку)
    public static IntPtr WaitForNewWindow(string windowTitle, int timeoutMs = 5000)
    {
        var startTime = DateTime.Now;
        while ((DateTime.Now - startTime).TotalMilliseconds < timeoutMs)
        {
            IntPtr hwnd = FindWindow(null, windowTitle);
            if (hwnd != IntPtr.Zero)
                return hwnd;
            Thread.Sleep(100);
        }
        return IntPtr.Zero;
    }

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out int lpdwProcessId);
}

public class SendInputExample
{
    [DllImport("user32.dll")]
    static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

    [StructLayout(LayoutKind.Sequential)]
    struct INPUT
    {
        public uint type;
        public InputUnion U;
        public static int Size => Marshal.SizeOf<INPUT>();
    }

    [StructLayout(LayoutKind.Explicit)]
    struct InputUnion
    {
        [FieldOffset(0)]
        public MOUSEINPUT mi;
        [FieldOffset(0)]
        public KEYBDINPUT ki;
        [FieldOffset(0)]
        public HARDWAREINPUT hi;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct KEYBDINPUT
    {
        public ushort wVk;
        public ushort wScan;
        public uint dwFlags;
        public uint time;
        public IntPtr dwExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct MOUSEINPUT
    {
        public int dx;
        public int dy;
        public uint mouseData;
        public uint dwFlags;
        public uint time;
        public IntPtr dwExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct HARDWAREINPUT
    {
        public uint uMsg;
        public ushort wParamL;
        public ushort wParamH;
    }

    const uint INPUT_KEYBOARD = 1;
    const uint KEYEVENTF_KEYUP = 0x0002;
    const uint KEYEVENTF_UNICODE = 0x0004;

    public static void PressKey(ushort virtualKeyCode)
    {
        INPUT[] inputs = new INPUT[2];

        // Key down
        inputs[0].type = INPUT_KEYBOARD;
        inputs[0].U.ki.wVk = virtualKeyCode;
        inputs[0].U.ki.dwFlags = 0;

        // Key up
        inputs[1].type = INPUT_KEYBOARD;
        inputs[1].U.ki.wVk = virtualKeyCode;
        inputs[1].U.ki.dwFlags = KEYEVENTF_KEYUP;

        SendInput(2, inputs, INPUT.Size);
    }
    
    /// <summary>
    /// Отправляет строку как последовательность Unicode-нажатий
    /// </summary>
    public static void SendString(string text)
    {
        var inputs = new INPUT[text.Length * 2]; // для каждого символа: key down + key up

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];

            // Key down
            inputs[i * 2] = new INPUT
            {
                type = INPUT_KEYBOARD,
                U = new InputUnion
                {
                    ki = new KEYBDINPUT
                    {
                        wScan = c,
                        dwFlags = KEYEVENTF_UNICODE
                    }
                }
            };

            // Key up
            inputs[i * 2 + 1] = new INPUT
            {
                type = INPUT_KEYBOARD,
                U = new InputUnion
                {
                    ki = new KEYBDINPUT
                    {
                        wScan = c,
                        dwFlags = KEYEVENTF_UNICODE | KEYEVENTF_KEYUP
                    }
                }
            };
        }

        SendInput((uint)inputs.Length, inputs, INPUT.Size);
    }
}