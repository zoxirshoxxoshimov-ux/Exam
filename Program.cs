using System;
using System.Runtime.Serialization;

class Program
{
    static void Main ()
    {
        StudentService service = new StudentService();

        Console.WriteLine("Id kiriting:");
        string id = Console.ReadLine()??"";

        Student student = service.GetById(id);

        Console.WriteLine("ID:" + student.Id);
        Console.WriteLine("Name:" + student.Name);
    }
}