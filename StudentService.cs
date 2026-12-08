using System.Collections.Generic;
using System.Linq;

public class StudentService
{
    private List<Student> students = new List<Student>
    {
        new Student("1", "Zoxirshoh")
    };

    public Student GetById(string id)
    {
        try
        {
            return students
                .First(student => student.Id == id);
        }
        catch (InvalidOperationException)
        {
            return null;
        } 
    }
}