using System;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace SmarthisTemplatePerformerPedroC._02Framework
{
    public static class EnvironmentInitializer
    {
        public static void KillAllProcesses(string[] processesNames)
        {
            if (processesNames != null)
            {
                Console.WriteLine(string.Format("Killing processes {0} ...", string.Join(", ", processesNames)));
                foreach (string processName in processesNames)
                {
                    // Normalize the name: remove ".exe" if present
                    string normalizedName = processName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)
                        ? Path.GetFileNameWithoutExtension(processName)
                        : processName;
                    
                    foreach (var process in Process.GetProcessesByName(normalizedName))
                    {
                        process.Kill();
                        process.WaitForExit();
                        Console.WriteLine($"Process {processName} has been killed.");
                    }
                }
            }
        }

        public static void ClearTempFolder(string tempFolderPath)
        {
            Console.WriteLine(string.Format("Starting folder cleanup {0}", tempFolderPath));
            if (Directory.Exists(tempFolderPath))
            {
                Directory.Delete(tempFolderPath, true);
                Thread.Sleep(2000);
            }
            Directory.CreateDirectory(tempFolderPath);
        }

        public static void MinimizeAllApplications()
        {
            MinimizeAllOpenWindows.Execute();
        }
    }
}