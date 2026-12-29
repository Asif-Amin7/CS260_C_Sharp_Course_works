using System.IO;
using System;
public class Program(){

    public static void Main()
    
    {
        using StreamReader reader = new StreamReader("students.txt");

        string? line;
        List <Student> studentlist = new List<Student>();

        while((line = reader.ReadLine()) != null) 
        {
      

         String [] values = line.Split('|');

         int.TryParse(values[0], out int ids);
         string names = values[1];
         string departments = values[2];
         double.TryParse(values[3], out double marks1);
         double.TryParse(values[4], out double marks2);
         double.TryParse(values[5], out double marks3);

          studentlist.Add 
          (
            new Student(departments, marks1, marks2,marks3,ids, names)
          );
        }
       

        foreach(Student student in studentlist)
        {

            Console.WriteLine(student.GetDetails());

        }


    }
























}