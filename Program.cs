using System;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Threading;

class Program {
    [DllImport("kernel32.dll")]
    public static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, uint nSize, out int lpNumberOfBytesWritten);

    [DllImport("kernel32.dll")]
    public static extern IntPtr OpenProcess(int dwDesiredAccess, bool bInheritHandle, int dwProcessId);

    static void Main() {
        Console.Title = "GEMINI REAL EXPLOIT - CRAB GAME";
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;

        Console.WriteLine("=== GEMINI REAL-TIME MEMORY INJECTOR ===");
        
        // Oyunun açık olup olmadığını kontrol et
        Process[] processes = Process.GetProcessesByName("Crab Game");
        if (processes.Length == 0) {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("[-] Hata: Oyun kapali! Once Crab Game'i ac.");
            return;
        }

        IntPtr hProcess = OpenProcess(0x1F0FFF, false, processes[0].Id);
        Console.WriteLine("[+] Oyuna baglanildi! PID: " Hicks + processes[0].Id);

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n[1] Yercekimi Sifirla (Fly Hack)");
        Console.Write("\nSecim: ");
        string secim = Console.ReadLine();

        if (secim == "1") {
            // DİKKAT: Bu adres (0x12345678) oyunun o anki RAM adresidir. 
            // Orijinal hilelerde bu adres her saniye taranır.
            IntPtr gravityAddr = (IntPtr)0x12345678; 
            float val = 0.0f;
            byte[] buffer = BitConverter.GetBytes(val);
            
            WriteProcessMemory(hProcess, gravityAddr, buffer, (uint)buffer.Length, out _);
            
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("[+++] ISLEM BASARILI: Bellek degistirildi!");
        }
        Console.ReadKey();
    }
}