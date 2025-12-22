using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise_Teacher___Student;

public class Teacher : Person
{
    public List<Student> Students = [];
    public required TeacherCode TeacherCode { get; set; }
    public override string ToString() =>
    base.ToString() + $" TeacherCode: {TeacherCode}";
}
