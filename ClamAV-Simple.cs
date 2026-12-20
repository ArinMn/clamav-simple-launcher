using System;
using System.Diagnostics;
using System.IO;
class Program {
    static void Main() {
        string dir = AppDomain.CurrentDomain.BaseDirectory;
        string script = Path.Combine(dir, "ClamAV-Simple.ps1");
        var psi = new ProcessStartInfo("powershell.exe",
            "-ExecutionPolicy Bypass -WindowStyle Hidden -File \"" + script + "\"");
        psi.UseShellExecute = false;
        psi.CreateNoWindow = true;
        Process.Start(psi);
    }
}
