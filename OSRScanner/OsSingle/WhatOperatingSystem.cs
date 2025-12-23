using System;
using System.Collections.Generic;
using System.Text;

namespace OSRScanner.OsSingle
{
    public class WhatOperatingSystem
    {
        /// <summary>
        /// Singleton Reference to the instance of operating system
        /// </summary>
        private static string instance { get; set; }
        private static bool singletonChecker { get; set; } = false;
        
        private static readonly object padlock = new object();
        private WhatOperatingSystem()
        {
            
            System.Console.Write($"The OS is {System.Environment.OSVersion}");
            System.Console.WriteLine("__________________________________________________");
        }
        
        public static string Instance
        {
            get 
            {
                lock (padlock)
                {
                    if (singletonChecker == false)
                    {
                        Console.WriteLine($"This will be a {Environment.OSVersion}");
                        var os = Environment.OSVersion;
                        PlatformID Rawinstance = os.Platform;
                        instance = Rawinstance.ToString();
                        singletonChecker = true;
                    }

                    return instance;
                }
            }
        }
    }
}
