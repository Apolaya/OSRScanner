using System;
using System.Collections.Generic;
using System.Text;
using OSRScanner.FilePicker;
using OSRScanner.OsSingle;

namespace OSRScanner.FilePicker
{ 
    /// <summary>
    /// Set the functinos that will be inhereted by its children , open, close, read, CheckIFRead
    /// </summary>
    public class MyFileExplorerManager
    {
        string os = WhatOperatingSystem.Instance;

        public virtual async Task<bool> ChooseFilesAsync(string os)
        {
            Console.WriteLine(@"USE THE CHILDREN CLASS TO CALL THIS METHOD");
            return false;
        }
        
    }
}

