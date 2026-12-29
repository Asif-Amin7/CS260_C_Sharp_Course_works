using System;
// using System.Collections.Generic;
using System.IO;

namespace FileReaderApp
{
    class Program
    {
        static void Main(string[] args)
        {
           using(StreamWriter writer = new StreamWriter("output.txt"))
            {
                writer.WriteLine("Bukh,1,4.00");
                writer.WriteLine("asif,2,2.00");
            }
            using(StreamReader reader = new StreamReader("output.txt"))
            {
                string? line; 
            // int i =0;
               List<string> names = new List<string>();
                while ((line = reader.ReadLine()) != null)
                { 
                    //i++;
                    names.Add(line.Substring(0,4));
                    Console.WriteLine(names[names.Count - 1]);
                }
            }




        
        }
    }
}
