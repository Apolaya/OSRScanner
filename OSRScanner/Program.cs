// See https://aka.ms/new-console-template for more information
using OSRScanner.FilePicker;
using OSRScanner.OsSingle;

Console.WriteLine("Running");

//Get what os the application is runnig on. 
string  operatingSystem = WhatOperatingSystem.Instance;

System.Console.WriteLine($"{operatingSystem}");

//Here i want to create a class where the user can select individial files
///TODO: Should probably be a service application -> should not re-read files it has already read. 
///TODO: Keep a SQLlite on the clients pc, where we can save the files we have already processed, 
///TODO:  
System.Console.WriteLine("Have to Open up the files or set the files up that will be read if its updated");
var chooseFiles = new ChooseFiles();
await chooseFiles.ChooseFilesAsync(operatingSystem);

Console.WriteLine("jonathan");