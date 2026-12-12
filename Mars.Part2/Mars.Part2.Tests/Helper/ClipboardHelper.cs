using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.Part2.Tests.Helper
{
    internal class ClipboardHelper
    {
        public static void SetClipboardText(string text)
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = "-NoProfile -NonInteractive -STA -Command " +
                            "\"Set-Clipboard -Value ([Console]::In.ReadToEnd())\"",
                UseShellExecute = false,
                RedirectStandardInput = true,
                CreateNoWindow = true
            };

            using var process = Process.Start(startInfo)
                ?? throw new InvalidOperationException("Could not start PowerShell.");

            process.StandardInput.Write(text);
            process.StandardInput.Close();
            process.WaitForExit();

            if (process.ExitCode != 0)
                throw new InvalidOperationException("Could not set the clipboard text.");
        }
    }
}
