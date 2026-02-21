// See https://aka.ms/new-console-template for more information

using System.Diagnostics;
using System.Text;
using ProblemComputerResolver;

Process process = Process.GetProcessesByName("dreamseeker")[0];

WindowUtility windowUtility = new WindowUtility(process);

int count = 0;
do
{
    do
    {
        int wait = 100;
        WindowUtility.SetForegroundWindow(process.MainWindowHandle);
    
        SendInputExample.PressKey(0x5A);
        
        Thread.Sleep(wait);
        IntPtr targetWindow = WindowUtility.WaitForNewWindow("Select Difficulty");
        if (targetWindow == IntPtr.Zero)
        {
            break;
        }
        WindowUtility.SetForegroundWindow(targetWindow);
        SendInputExample.PressKey(0x48);
        SendInputExample.PressKey(0x0D);
    
        Thread.Sleep(wait);
        IntPtr problem = WindowUtility.WaitForNewWindow("Math Problem");
        WindowUtility.SetForegroundWindow(problem);
        
        bool success = false;
        Win32WindowScanner.EnumChildWindows(problem, LpEnumFunc, IntPtr.Zero);
    
        if (success == false)
        {
            SendInputExample.PressKey(0x09);
            SendInputExample.PressKey(0x09);
            SendInputExample.PressKey(0x0D);
        }
    
        bool LpEnumFunc(IntPtr hwnd, IntPtr lparam)
        {
            string text = Win32WindowScanner.GetControlText(hwnd);
            if (!string.IsNullOrEmpty(text))
            {
                if (text.Contains(
                        "Solve for x, give any real solution. Fill in 0 for no real solutions. Answers are rounded down. (-0.25 becomes -1)"))
                {
                    string result = QuadraticSolverSingleRoot.ParseAndSolveSingle(text);
                    Console.WriteLine(result);
                    
                    SendInputExample.SendString(result);
                    SendInputExample.PressKey(0x0D);
                    return false;
                }

                if (text.Contains("Solve for x. Round down if applicable."))
                {
                    string result;
                    if (text.StartsWith("("))
                    {
                        result = LinearFractionEquationSolver.ParseAndSolve(text);
                    }
                    else
                    {
                        result = FractionEquationSolver.ParseAndSolve(text);
                    }
                    Console.WriteLine(result);
                    
                    SendInputExample.SendString(result);
                    SendInputExample.PressKey(0x0D);
                    return false;
                }

                // if (text.Contains("Given the lines"))
                // {
                //     string result = LineIntersectionSolver.ParseAndSolve(text);
                //     Console.WriteLine(result);
                //     
                //     SendInputExample.SendString(result);
                //     Thread.Sleep(30000);
                //     SendInputExample.PressKey(0x0D);
                // }
            }
            return true; // продолжать перечисление
        }
        count++;
        Thread.Sleep(wait);
        Console.ReadLine();
    } while(true);
} while (Console.ReadLine() == "");
