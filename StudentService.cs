using System.Collections.Generic;

public class StudentService
{
    private List<Student> students
        = new List<Student>();

    public void AddStudent(Student student)
    {
        students.Add(student);
    }
}