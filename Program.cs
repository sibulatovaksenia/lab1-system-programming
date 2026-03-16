using System;
using System.Threading;
using WinApi;

//Створити три процеси. Перший процес завершити через 5 сек., усі інші через 10 сек.
//після завершення першого. Стан роботи процесів відображати у консольному вікні.

internal class Program
{
    static void Main(string[] args)
    {
        var p1 = WinApiFuncs.CreateProcess("C:\\Users\\Ксеня\\sustemprogram\\Lab1Sys\\bin\\Debug\\net8.0\\ConsoleTest.exe a1 a2 a3", WinApiFuncs.CREATE_NEW_CONSOLE);
        var p2 = WinApiFuncs.CreateProcess("C:\\Users\\Ксеня\\sustemprogram\\Lab1Sys\\bin\\Debug\\net8.0\\ConsoleTest.exe b1", WinApiFuncs.CREATE_NEW_CONSOLE);
        var p3 = WinApiFuncs.CreateProcess("C:\\Users\\Ксеня\\sustemprogram\\Lab1Sys\\bin\\Debug\\net8.0\\ConsoleTest.exe c1 c2", WinApiFuncs.CREATE_NEW_CONSOLE);

        Console.WriteLine("Processes started");

        WinApiFuncs.CloseHandle(p1.hThread);
        WinApiFuncs.CloseHandle(p2.hThread);
        WinApiFuncs.CloseHandle(p3.hThread);

        var r1 = WinApiFuncs.WaitForSingleObject(p1.hProcess, 5000);

        if (r1 == WinApiFuncs.WAIT_TIMEOUT)
        {
            Console.WriteLine("5 seconds passed. Terminate first process.");
            WinApiFuncs.TerminateProcess(p1.hProcess, 0);
        }
        else
        {
            Console.WriteLine("First process finished earlier.");
        }

        IntPtr[] nints = new IntPtr[2];
        nints[0] = p2.hProcess;
        nints[1] = p3.hProcess;

        var r2 = WinApiFuncs.WaitForMultipleObjects(2, nints, true, 10000);

        if (r2 == WinApiFuncs.WAIT_TIMEOUT)
        {
            if (WinApiFuncs.WaitForSingleObject(p2.hProcess, 0) == WinApiFuncs.WAIT_TIMEOUT)
            {
                Console.WriteLine("Terminate second process.");
                WinApiFuncs.TerminateProcess(p2.hProcess, 0);
            }

            if (WinApiFuncs.WaitForSingleObject(p3.hProcess, 0) == WinApiFuncs.WAIT_TIMEOUT)
            {
                Console.WriteLine("Terminate third process.");
                WinApiFuncs.TerminateProcess(p3.hProcess, 0);
            }
        }
        else
        {
            Console.WriteLine("Second and third processes finished earlier.");
        }

        WinApiFuncs.CloseHandle(p1.hProcess);
        WinApiFuncs.CloseHandle(p2.hProcess);
        WinApiFuncs.CloseHandle(p3.hProcess);

        Console.WriteLine("All processes finished");
        Console.ReadLine();
    }
}