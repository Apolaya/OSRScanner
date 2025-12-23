using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace OSRScanner.FileManager
{
    public class SeenFiles
    {
        //I think ill be getting the file hashcode and entering it in this set once it has been OCR'D
        private static HashSet<int> seenFilesHash { get; set; } = null;
        private static readonly object thing = new object();

        public  SeenFiles() { }

        //Make this a singleton to only have ONE seen SET, 
        //Remeber that this is not a function its a instance variable that gets the other instance variable that private. 
        public static HashSet<int> createSeenFileHash 
        {
            get {
                lock (thing)
                {
                    if (seenFilesHash == null)
                    {
                        seenFilesHash = new HashSet<int>();
                        return seenFilesHash;
                    }
                    Console.WriteLine("Seen file Hash Set has already been created");
                    return seenFilesHash;
                }
            } 
        } 

        public void verifyHash(int file)
        {
            ///TODO: verify that has 
        }
        
        public void AddToSeenFileHash(int file)
        {
            lock (thing)
            {
                seenFilesHash.Add(file);
            }
        }
    }
}
