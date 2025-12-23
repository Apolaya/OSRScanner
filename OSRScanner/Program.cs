// See https://aka.ms/new-console-template for more information
using OSRScanner.FilePicker; //For choosing files 
using OSRScanner.OsSingle;
using OSRScanner.FileManager; //Used for managing existing and new files 

Console.WriteLine("ADD the files you want to add to the OSR text reader searcher thing.");

//Get what os the application is runnig on. 
string  operatingSystem = WhatOperatingSystem.Instance;
System.Console.WriteLine($"{operatingSystem}");

//Here i want to create a class where the user can select individial files
///TODO: Should probably be a service application -> should not re-read files it has already read. 
///TODO: Keep a SQLlite on the clients pc, where we can save the files we have already processed, 
///TODO: When the user searches for a word, how do i link that word to all the pictures that will be uploaded to the SQLLite Database 

//IDEA: MAYBE:
//1.The OSR Scanner SCANS the image,
//2. Hashes the image to save it, 
//3. SAVES the words accociated with that image, adds the hashed image to the database with its keywords found.  
//3. When the user CTRL - F, it will grab all the keywords from the DataBase and PUll up the associated pictures. 


System.Console.WriteLine("Have to Open up the files or set the files up that will be read if its updated");
var chooseFiles = new ChooseFiles();
await chooseFiles.ChooseFilesAsync(operatingSystem);
//Initilizing the singleton SeenFile Hash 
var seenFiles = SeenFiles.createSeenFileHash;




Thread threadFileExplorer = new Thread();


Console.WriteLine("jonathan");