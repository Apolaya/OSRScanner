using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace OSRScanner.FilePicker
{
    public class ChooseFiles : MyFileExplorerManager
    {
        public  async override  Task<bool> ChooseFilesAsync(string os)
        {
            try
            {
                var process = new ProcessStartInfo(@"explorer.exe");
                process.WindowStyle = ProcessWindowStyle.Normal;
                Process.Start(process);
                
                if (process == null)
                {
                    Console.WriteLine("COULD NOT OPEN FILE ExPLORER");
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error opening Explorere {ex}");
            }
            return true;
        }
    }
}
