// See https://aka.ms/new-console-template for more information
using OSRScanner.OsSingle;

Console.WriteLine("Running");

//Get what os the application is runnig on. 
PlatformID operatingSystem = WhatOperatingSystem.Instance;
System.Console.WriteLine($"{operatingSystem}");
Console.WriteLine("saldkfj");