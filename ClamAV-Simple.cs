using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
[assembly: AssemblyTitle("ClamAV Simple Launcher")]
[assembly: AssemblyProduct("ClamAV Simple Launcher")]
class Program {
    static void Main(string[] args) {
        string dir = AppDomain.CurrentDomain.BaseDirectory;
        string script = Path.Combine(dir, "ClamAV-Simple.ps1");
        string extra = args.Length > 0 ? " " + string.Join(" ", Array.ConvertAll(args, a => "\"" + a + "\"")) : "";
        var psi = new ProcessStartInfo("powershell.exe",
            "-ExecutionPolicy Bypass -WindowStyle Hidden -File \"" + script + "\"" + extra);
        psi.UseShellExecute = false;
        psi.CreateNoWindow = true;
        var proc = Process.Start(psi);
        proc.WaitForExit();
    }
}
